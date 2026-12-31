#!/usr/bin/env bb
;; Compares PdfCarton with Java PDFBox on about 2,000 downloaded PDFs. See README.md.
;;   bb tests/JavaParity/corpus.clj                  every PDF
;;   bb tests/JavaParity/corpus.clj bitmap- jpx      only ids containing one of these
;;   bb tests/JavaParity/corpus.clj --keep-java ...  reuse Java's results from the last run
(load-file (str (babashka.fs/path (babashka.fs/parent *file*) "parity.clj")))

(def corpus (edn/read-string (slurp (str (fs/path here "corpus.edn")))))
(def work (fs/path target "corpus-run"))
;; pdfjs/issue16263.pdf takes Java 24 s on a fast PC, and over 60 s on GitHub's runners.
(def seconds-per-pdf 240)
;; Share of clearly different pixels allowed on pages without an entry in :known.
(def pixel-limit 0.006)
(def workers (max 2 (min 8 (quot (.availableProcessors (Runtime/getRuntime)) 2))))

(defn source-dir [{:keys [id]}] (fs/path target "corpus" id))

(defn fetch-source! [{:keys [id url commit folder] :as source}]
  (let [dir (source-dir source)
        done (fs/path dir ".git" (str "fetched-" commit))]
    (when-not (fs/exists? done)
      (println "Fetching" id "PDFs")
      (fs/delete-tree dir {:force true})
      (fs/create-dirs dir)
      (doseq [args [["init" "--quiet"]
                    ["config" "core.longpaths" "true"]
                    ["config" "core.autocrlf" "false"]
                    ["remote" "add" "origin" url]
                    ["sparse-checkout" "set" "--no-cone" (str "/" folder "/*.[pP][dD][fF]")]
                    ["fetch" "--quiet" "--depth" "1" "--filter=blob:none" "origin" commit]
                    ["checkout" "--quiet" commit]]]
        (apply sh! {} "git" "-C" dir args))
      (fs/create-file done))))

(defn all-pdfs
  "Sorted map of id to path. PDFBox's own test files come with parity.clj."
  []
  (into (sorted-map)
        (for [[id dir] (cons ["pdfbox" pdfbox]
                             (for [s (:sources corpus)] [(:id s) (fs/path (source-dir s) (:folder s))]))
              file (fs/glob dir "**.[pP][dD][fF]")]
          [(str id "/" (fs/unixify (fs/relativize dir file))) (str file)])))

(defn picture-of
  "The PDF whose page this one must look like: itself, or see :same-picture."
  [id]
  (or (some (fn [[prefix same]] (when (str/starts-with? id prefix) same))
            (:same-picture corpus))
      id))

(defn read-worker-rows [file]
  (when (fs/exists? file)
    (for [line (fs/read-all-lines file)
          :let [[id op value] (str/split line #"\t" 3)]
          :when value]
      [id (keyword op) value])))

(defn run-worker
  "Runs `command` on `pdfs` and returns {id {op value}}. A PDF that kills the
  process gets :crash, and a new process continues with the PDF after it."
  [side n command pdfs]
  (loop [pdfs pdfs, attempt 0, results {}]
    (if (empty? pdfs)
      results
      (let [stem (str side "-" n "-" attempt)
            listing (fs/path work (str stem ".list"))
            out (fs/path work (str stem ".tsv"))
            log (fs/path work (str stem ".log"))]
        (fs/write-lines listing (for [[id path] pdfs] (str id "\t" path "\t" (picture-of id))))
        @(p/process (map str (command listing out))
                    {:out :write :out-file (fs/file log) :err :out
                     :extra-env {"DOTNET_GCHeapHardLimit" "0x60000000"}})
        (let [found (reduce (fn [m [id op value]] (assoc-in m [id op] value)) {}
                            (read-worker-rows out))
              [done remaining] (split-with (fn [[id]] (get-in found [id :end])) pdfs)
              stuck (ffirst remaining)]
          (when (and stuck (not (found stuck)))
            (throw (ex-info (str side " did not start. See " log) {})))
          (recur (rest remaining)
                 (inc attempt)
                 (cond-> (merge results (select-keys found (map first done)))
                   stuck (assoc stuck (cond-> (found stuck)
                                        (not (get-in found [stuck :timeout]))
                                        (assoc :crash (str "see " log)))))))))))

(defn run-side [side command pdfs]
  (let [start (System/currentTimeMillis)
        shards (for [n (range workers)] (take-nth workers (drop n pdfs)))
        results (->> shards
                     (map-indexed (fn [n shard] (future (run-worker side n command shard))))
                     doall
                     (map deref)
                     (apply merge))]
    (println (format "%s took %d s" side (quot (- (System/currentTimeMillis) start) 1000)))
    results))

(defn differences
  "Rows of [id op java dotnet] where the two sides differ."
  [id java dotnet]
  (let [stopped (fn [side] (cond (:crash side) "crash" (:timeout side) "timeout"))
        limit (cond
                (not= id (picture-of id)) 0.0
                :else (get-in corpus [:known id :pixels :limit] pixel-limit))]
    (concat
     (when (not= (stopped java) (stopped dotnet))
       [[id :run (or (stopped java) "finished")
         (or (some->> (:crash dotnet) (str "crash, ")) (stopped dotnet) "finished")]])
     (when-not (or (stopped java) (stopped dotnet))
       (for [op [:load :info :text :render :save :close]
             :when (not= (op java) (op dotnet))]
         (let [show #(or (get % (keyword (str (name op) "-error"))) (get % op "nothing"))]
           [id op (show java) (show dotnet)])))
     (when-let [share (some-> (:pixels dotnet) parse-double)]
       (when (> share limit)
         [[id :pixels (str "at most " limit) (str share)]])))))

(let [flags (set (filter #(str/starts-with? % "--") *command-line-args*))
      wanted (remove flags *command-line-args*)]
  (when-let [unknown (seq (disj flags "--keep-java"))]
    (println "Unknown option:" (str/join ", " unknown))
    (System/exit 2))
  (prepare! fetch-pdfbox! fetch-jars! #(run! fetch-source! (:sources corpus)))
  (let [everything (all-pdfs)
        stale (remove everything (concat (keys (:skip corpus)) (keys (:known corpus))
                                         (vals (:same-picture corpus))))
        pdfs (for [[id :as pdf] everything
                   :when (and (not (contains? (:skip corpus) id))
                              (or (empty? wanted) (some #(str/includes? id %) wanted)))]
               pdf)
        ;; Java must also draw the pages that :same-picture compares with.
        java-pdfs (into {} (concat pdfs (for [[id] pdfs :let [same (picture-of id)]]
                                          [same (everything same)])))
        java-rows (fs/path work "java.edn")
        java-pages (fs/path work "java-pages")
        pictures (fs/path work "pictures")
        kept (when (and (flags "--keep-java") (fs/exists? java-rows))
               (edn/read-string (slurp (str java-rows))))]
    (when-not kept (fs/delete-tree work {:force true}))
    (fs/delete-tree pictures {:force true})
    (fs/create-dirs work)
    (println (count pdfs) "PDFs," workers "at a time")
    (let [missing (remove (comp (or kept {}) first) java-pdfs)
          fresh (when (seq missing)
                  (run-side "Java"
                            #(vector "java" "-Djava.awt.headless=true" "-Xmx1500m"
                                     (font-cache! (str %1 "-fonts")) "-cp" (classpath)
                                     "CorpusOracle" %1 %2 java-pages seconds-per-pdf)
                            missing))
          java (merge kept fresh)
          _ (spit (str java-rows) (pr-str java))
          dll (fs/path here "probes/Corpus/bin/Release/net10.0/Parity.Corpus.dll")
          dotnet (run-side ".NET"
                           #(vector "dotnet" dll %1 %2 java-pages seconds-per-pdf pictures)
                           pdfs)
          known? (fn [[id op]] (get-in corpus [:known id op]))
          found (mapcat (fn [[id]] (differences id (java id) (dotnet id))) pdfs)
          ;; A pixel difference over its own limit is always a problem.
          problems (remove #(and (known? %) (not= :pixels (second %))) found)
          differing (set (map (juxt first second) found))
          fixed (for [[id] pdfs
                      op (keys (get-in corpus [:known id]))
                      :when (if (= :pixels op)
                              (<= (or (some-> (get-in dotnet [id :pixels]) parse-double) 0.0)
                                  pixel-limit)
                              (not (differing [id op])))]
                  [id op])]
      (spit (str (fs/path work "dotnet.edn")) (pr-str dotnet))
      (doseq [[op rows] (group-by second problems)]
        (println (str "\n" (name op) ": " (count rows)))
        (doseq [[id _ expected actual] rows]
          (println (str "- " id "\n    Java: " expected "\n    .NET: " actual))))
      (doseq [[id op] fixed]
        (println "-" id (name op) "now matches Java; remove it from corpus.edn"))
      (doseq [id stale] (println "- corpus.edn names" id "but there is no such PDF"))
      (println (format "\n%d PDFs compared, %d problem(s). Pictures of differing pages: %s"
                       (count pdfs) (+ (count problems) (count fixed) (count stale)) pictures))
      (shutdown-agents)
      (System/exit (if (or (seq problems) (seq fixed) (seq stale)) 1 0)))))
