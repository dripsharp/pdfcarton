// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

import java.awt.image.BufferedImage;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.PrintStream;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.security.MessageDigest;
import java.util.HexFormat;
import java.util.Locale;
import java.util.concurrent.Callable;
import javax.imageio.ImageIO;

import org.apache.pdfbox.Loader;
import org.apache.pdfbox.pdmodel.PDDocument;
import org.apache.pdfbox.pdmodel.PDDocumentInformation;
import org.apache.pdfbox.pdmodel.interactive.form.PDAcroForm;
import org.apache.pdfbox.pdmodel.interactive.form.PDField;
import org.apache.pdfbox.rendering.PDFRenderer;
import org.apache.pdfbox.text.PDFTextStripper;

/**
 * Runs the same operations on each PDF as Program.cs does. See corpus.clj.
 * Arguments: list of PDFs (id, tab, path), rows to write, folder for pages,
 * seconds allowed for each PDF.
 */
public final class CorpusOracle {
    private static PrintStream rows;
    private static volatile String current;
    private static volatile long deadline;

    public static void main(String[] args) throws Exception {
        rows = new PrintStream(args[1], StandardCharsets.UTF_8);
        Path pages = Path.of(args[2]);
        long allowed = Long.parseLong(args[3]) * 1_000_000_000L;
        deadline = System.nanoTime() + allowed;
        Thread watchdog = new Thread(CorpusOracle::stopWhenLate);
        watchdog.setDaemon(true);
        watchdog.start();
        for (String line : Files.readAllLines(Path.of(args[0]))) {
            String[] fields = line.split("\t");
            deadline = System.nanoTime() + allowed;
            current = fields[0];
            row("start", "");
            check(new File(fields[1]), pages.resolve(fields[0] + ".png"));
            row("end", "");
        }
        System.exit(0);
    }

    private static void stopWhenLate() {
        while (System.nanoTime() - deadline < 0) {
            try {
                Thread.sleep(200);
            } catch (InterruptedException e) {
                return;
            }
        }
        row("timeout", "");
        Runtime.getRuntime().halt(3);
    }

    private static void check(File file, Path picture) {
        PDDocument[] loaded = new PDDocument[1];
        attempt("load", () -> {
            loaded[0] = Loader.loadPDF(file);
            return "ok";
        });
        if (loaded[0] == null) {
            return;
        }
        try (PDDocument document = loaded[0]) {
            attempt("info", () -> {
                PDDocumentInformation info = document.getDocumentInformation();
                PDAcroForm form = document.getDocumentCatalog().getAcroForm(null);
                int fields = 0;
                if (form != null) {
                    for (PDField field : form.getFieldTree()) {
                        fields++;
                    }
                }
                return document.getNumberOfPages() + " pages, version "
                        + String.format(Locale.ROOT, "%.1f", document.getVersion())
                        + (document.isEncrypted() ? ", encrypted, " : ", ") + fields + " fields, "
                        + hash(info.getTitle() + "\n" + info.getAuthor() + "\n" + info.getProducer());
            });
            attempt("text", () -> {
                PDFTextStripper stripper = new PDFTextStripper();
                stripper.setLineSeparator("\n");
                stripper.setPageEnd("\n");
                stripper.setEndPage(50);
                String text = stripper.getText(document);
                return text.length() + " chars, " + hash(text);
            });
            attempt("render", () -> {
                BufferedImage image = new PDFRenderer(document).renderImageWithDPI(0, 72);
                Files.createDirectories(picture.getParent());
                ImageIO.write(image, "png", picture.toFile());
                return image.getWidth() + "x" + image.getHeight();
            });
            attempt("save", () -> {
                ByteArrayOutputStream saved = new ByteArrayOutputStream();
                document.save(saved);
                try (PDDocument again = Loader.loadPDF(saved.toByteArray())) {
                    return again.getNumberOfPages() + " pages";
                }
            });
        } catch (Throwable error) {
            row("close", "error");
        }
    }

    private static void attempt(String operation, Callable<String> action) {
        String value;
        try {
            value = action.call();
        } catch (Throwable error) {
            value = "error";
            rows.println(current + "\t" + operation + "-error\t"
                    + (error.getClass().getSimpleName() + ": " + error.getMessage())
                            .replaceAll("\\s+", " "));
        }
        row(operation, value);
    }

    // UTF-16, so unpaired surrogates count too.
    private static String hash(String text) throws Exception {
        byte[] digest = MessageDigest.getInstance("SHA-256")
                .digest(utf16(text));
        return HexFormat.of().formatHex(digest, 0, 8);
    }

    private static byte[] utf16(String text) {
        byte[] bytes = new byte[text.length() * 2];
        for (int i = 0; i < text.length(); i++) {
            bytes[2 * i] = (byte) text.charAt(i);
            bytes[2 * i + 1] = (byte) (text.charAt(i) >> 8);
        }
        return bytes;
    }

    private static synchronized void row(String operation, String value) {
        rows.println(current + "\t" + operation + "\t" + value);
        rows.flush();
    }
}
