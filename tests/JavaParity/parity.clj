#!/usr/bin/env bb
;; Compares PdfCarton with the original Java PDFBox. See README.md.
;;   bb tests/JavaParity/parity.clj            every area
;;   bb tests/JavaParity/parity.clj Fonts Xmp  only these
(require '[babashka.fs :as fs]
         '[babashka.process :as p]
         '[clojure.edn :as edn]
         '[clojure.string :as str])

;; PDFBox 3.0.8, the release in pom.xml. The programs read its test files.
(def pdfbox-commit "9286e47d89d6877005c9d2d0f2fd38793a62519a")
(def pdfbox-folders
  ["examples/src/test/resources" "fontbox/src/test/resources"
   "pdfbox/src/main/resources/org/apache/pdfbox/resources/ttf"
   "pdfbox/src/test/resources" "preflight/src/test/resources"
   "tools/src/test/resources" "xmpbox/src/test/resources"])

(def here (fs/parent (fs/canonicalize *file*)))
(def target (fs/path here "target"))
(def pdfbox (fs/path target "pdfbox"))
(def lib (fs/path target "lib"))
(def classes (fs/path target "classes"))
(def test-fonts
  (fs/path here "../DripSharp.PdfCarton.Tests/Fixtures/modules/fontbox/fonts"))
(def os (condp #(str/includes? %2 %1) (str/lower-case (System/getProperty "os.name"))
          "win" :windows, "mac" :macos, :linux))

;; :args is what follows the output file. :exchange areas also read PDFs that the
;; other side wrote, so .NET writes its files first, then Java runs, then .NET.
;; In :java-files areas only Java writes files, and both sides read them.
(def areas
  (let [resources (fs/path pdfbox "pdfbox/src/test/resources")]
    [{:area "IO" :oracle "PdfCartonIoUpstreamOracle"}
     {:area "Fonts" :oracle "FontBoxUpstreamOracle"
      :args [(fs/path pdfbox "fontbox/src/test/resources") test-fonts]}
     {:area "Xmp" :oracle "XmpBoxMetadataUpstreamOracle"
      :args [(fs/path pdfbox "xmpbox/src/test/resources")]}
     {:area "LowLevel" :oracle "PdfBoxLowLevelOracle" :args [resources :exchange]}
     {:area "Lifecycle" :oracle "PdfBoxDocumentLifecycleOracle" :args [:exchange]}
     {:area "FontText" :oracle "PdfBoxFontTextOracle" :args [pdfbox :exchange]}
     {:area "Graphics" :oracle "PdfBoxGraphicsOracle" :args [resources :exchange]}
     {:area "Interaction" :oracle "PdfBoxInteractionOracle" :args [:exchange resources]}
     {:area "Interchange" :oracle "PdfBoxInterchangeOracle" :args [:exchange resources]}
     {:area "Manipulation" :oracle "PdfBoxManipulationOracle" :args [:exchange resources]}
     {:area "Security" :oracle "PdfBoxSecurityOracle" :args [:exchange pdfbox]}
     {:area "Printing" :oracle "PdfBoxPrintingOracle"}
     {:area "Image" :oracle "PdfBoxImageOracle"
      :args [(fs/path pdfbox "tools/src/test/resources/input/ImageIOUtil")]}
     {:area "Rendering" :oracle "PdfBoxRenderingOracle" :args [resources]}
     {:area "Preflight" :oracle "PreflightExecutionOracle" :args [:java-files pdfbox]}]))

(defn sh! [opts & command]
  (let [{:keys [exit out]} (apply p/sh (merge {:dir (str here) :err :out} opts)
                                  (map str command))]
    (when-not (zero? exit)
      (throw (ex-info (str (str/join " " (map str (take 3 command))) " ... exited with "
                           exit "\n" out)
                      {})))
    out))

(defn git! [& args] (apply sh! {} "git" "-C" pdfbox args))

(defn fetch-pdfbox! []
  (let [done (fs/path pdfbox ".git" (str "fetched-" pdfbox-commit))]
    (when-not (fs/exists? done)
      (println "Fetching PDFBox test files")
      (fs/delete-tree pdfbox {:force true})
      (fs/create-dirs pdfbox)
      (git! "init" "--quiet")
      (git! "config" "core.longpaths" "true")
      (git! "config" "core.autocrlf" "false")
      (git! "remote" "add" "origin" "https://github.com/apache/pdfbox.git")
      (apply git! "sparse-checkout" "set" pdfbox-folders)
      (git! "fetch" "--quiet" "--depth" "1" "--filter=blob:none" "origin" pdfbox-commit)
      (git! "checkout" "--quiet" pdfbox-commit)
      ;; Maven downloads these for PDFBox's own tests; ours are checked in.
      (fs/copy-tree test-fonts (fs/path pdfbox "fontbox/target/fonts"))
      (fs/create-file done))))

(defn fetch-jars! []
  (let [pom (fs/path here "pom.xml")
        used (fs/path lib "pom.xml")]
    (when-not (and (fs/exists? used) (= (slurp (str pom)) (slurp (str used))))
      (println "Fetching Java libraries")
      (fs/delete-tree lib {:force true})
      (sh! {} (or (fs/which "mvn") "mvn") "-q" "-B" "dependency:copy-dependencies"
           (str "-DoutputDirectory=" lib))
      (fs/copy pom used))))

(defn classpath [] (str lib fs/file-separator "*" fs/path-separator classes))

(defn font-cache!
  "Java writes its list of fonts here, not to the user's home folder. For .NET see TestFontCache.cs."
  [dir]
  (str "-Dpdfbox.fontcache=" (fs/create-dirs dir)))

(defn build! []
  (println "Building")
  (let [dotnet (future (sh! {} "dotnet" "build" "JavaParity.slnx" "-c" "Release" "-nologo" "-v:q"))
        java (future
               (fs/delete-tree classes {:force true})
               (apply sh! {} "javac" "-nowarn" "-encoding" "UTF-8" "-cp" (classpath)
                      "-d" classes (sort (map str (fs/glob here "{*.java,probes/*/*.java}")))))]
    @java
    @dotnet))

(defn read-rows
  "Output lines are `family <tab> id <tab> value`."
  [file]
  (let [rows (for [line (fs/read-all-lines file)]
               (let [[family id value] (str/split line #"\t" 3)] [[family id] value]))]
    (when-let [twice (seq (keep (fn [[row n]] (when (< 1 n) row)) (frequencies (map first rows))))]
      (throw (ex-info (str file " repeats " (vec twice)) {})))
    (into (sorted-map) rows)))

(defn known-differences [area]
  (into {} (for [known (edn/read-string (slurp (str (fs/path here "known-differences.edn"))))
                 :when (and (= area (:area known)) (contains? #{nil os} (:os known)))]
             [(:row known) (:reason known)])))

(defn compare-rows [area java dotnet]
  (let [known (known-differences area)
        rows (into (sorted-set) (concat (keys java) (keys dotnet)))]
    (concat
     (when (< (count java) 2) ["Java wrote no rows"])
     (for [row (sort (keys known)) :when (= (java row) (dotnet row))]
       (str (str/join " / " row) "\n  now matches Java; remove it from known-differences.edn"))
     (for [row rows :when (and (not= (java row) (dotnet row)) (not (known row)))]
       (str (str/join " / " row)
            "\n  Java: " (get java row "(no such row)")
            "\n  .NET: " (get dotnet row "(no such row)"))))))

(defn compare-pages [work]
  (let [limits (edn/read-string (slurp (str (fs/path here "rendering-limits.edn"))))
        out (sh! {} "java" "-Djava.awt.headless=true" "-cp" (classpath) "RenderingComparison"
                 (fs/path work "java/rows.tsv") (fs/path work "java/java-raw")
                 (fs/path work "dotnet/dotnet-raw") (fs/path work "pictures"))
        pages (for [line (str/split-lines out)
                    :let [[id mean outliers] (str/split line #"\t")]]
                {:id id :mean (parse-double mean) :outliers (parse-double outliers)
                 :limit (limits id)})]
    {:notes (for [{:keys [id mean outliers limit]} (sort-by :id pages)]
              (format "  %-20s mean error %.4f (limit %s)  clearly different pixels %.5f (limit %s)"
                      id mean (:mean limit) outliers (:outliers limit)))
     :problems (for [{:keys [id mean outliers limit]} pages
                     :when (or (nil? limit) (> mean (:mean limit)) (> outliers (:outliers limit)))]
                 (str id (if limit " is less like Java than rendering-limits.edn allows"
                             " has no entry in rendering-limits.edn")
                      "\n  See " (fs/path work "pictures" (str id ".png"))
                      " (Java, .NET, difference)"))}))

(defn run-area [{:keys [area oracle args]}]
  (try
    (let [work (fs/path target "run" area)
          exchange? (some #{:exchange} args)
          command (fn [side]
                    (cons (fs/path work side "rows.tsv")
                          (map #(if (keyword? %) (fs/path work "exchange") %) args)))
          ;; Dates without a zone use the local one. .NET ignores TZ on Windows,
          ;; so there both sides use the computer's zone.
          utc? (not= :windows os)
          env (when utc? {:extra-env {"TZ" "UTC"}})
          dll (fs/path here "probes" area "bin/Release/net10.0" (str "Parity." area ".dll"))
          dotnet (fn [& more] (apply sh! env "dotnet" dll (concat (command "dotnet") more)))]
      (fs/delete-tree work {:force true})
      (run! #(fs/create-dirs (fs/path work %)) ["java" "dotnet" "exchange"])
      (when exchange? (dotnet "--write-only"))
      (apply sh! env "java" "-Djava.awt.headless=true" (font-cache! (fs/path work "java-fonts"))
             "-cp" (classpath) oracle (command "java"))
      (dotnet)
      (let [java (read-rows (fs/path work "java/rows.tsv"))
            net (read-rows (fs/path work "dotnet/rows.tsv"))
            pages (when (= "Rendering" area) (compare-pages work))]
        {:area area :rows (count java) :notes (:notes pages)
         :problems (vec (concat (compare-rows area java net) (:problems pages)))}))
    (catch Exception error
      {:area area :rows 0 :problems [(ex-message error)]})))

(defn prepare!
  "Runs `fetches`, then builds. Exits if something fails."
  [& fetches]
  (try
    (run! #(%) fetches)
    (build!)
    (catch Exception error
      (println (ex-message (or (ex-cause error) error)))
      (System/exit 1))))

(defn -main [& args]
  (let [names (set args)
        unknown (remove (set (map :area areas)) names)
        chosen (filter #(or (empty? names) (names (:area %))) areas)]
    (when (seq unknown)
      (println "Unknown area:" (str/join ", " unknown))
      (println "Areas:" (str/join ", " (map :area areas)))
      (System/exit 2))
    (prepare! fetch-pdfbox! fetch-jars!)
    (let [results (doall (mapcat #(doall (pmap run-area %)) (partition-all 4 chosen)))]
      (doseq [{:keys [area rows problems notes]} results]
        (println (format "%-13s %4d rows  %s" area rows
                         (if (seq problems) (str (count problems) " problem(s)") "ok")))
        (run! println notes)
        (run! #(println (str "- " %)) problems))
      (println (reduce + (map :rows results)) "rows compared")
      (shutdown-agents)
      (System/exit (if (some (comp seq :problems) results) 1 0)))))

;; corpus.clj loads this file for its functions.
(when (= *file* (System/getProperty "babashka.file"))
  (apply -main *command-line-args*))
