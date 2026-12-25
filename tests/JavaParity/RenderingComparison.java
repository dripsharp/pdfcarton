// SPDX-FileCopyrightText: 2026 Isak Sky
// SPDX-License-Identifier: Apache-2.0

import java.awt.image.BufferedImage;
import java.nio.file.Files;
import java.nio.file.Path;
import java.util.List;
import java.util.Locale;
import javax.imageio.ImageIO;

/**
 * Compares the raw RGBA pages the Rendering programs wrote. Prints one line per
 * image: id, mean channel error (0-255) and the share of pixels that are clearly
 * different. Also writes a PNG per image: Java, .NET, and where they differ.
 */
public final class RenderingComparison {
    // A pixel counts as clearly different when any channel is off by more than this.
    private static final int CLEARLY_DIFFERENT = 48;

    public static void main(String[] args) throws Exception {
        List<String> manifest = Files.readAllLines(Path.of(args[0]));
        Path javaPages = Path.of(args[1]);
        Path dotnetPages = Path.of(args[2]);
        Path pictures = Files.createDirectories(Path.of(args[3]));
        for (String line : manifest) {
            String[] fields = line.split("\t");
            if (!fields[0].equals("image")) {
                continue;
            }
            String id = fields[1];
            int width = Integer.parseInt(fields[2]);
            int height = Integer.parseInt(fields[3]);
            byte[] java = Files.readAllBytes(javaPages.resolve(id + ".rgba"));
            byte[] dotnet = Files.readAllBytes(dotnetPages.resolve(id + ".rgba"));
            int pixels = width * height;
            if (java.length != pixels * 4 || dotnet.length != pixels * 4) {
                throw new IllegalStateException(id + ": page sizes differ");
            }

            BufferedImage picture =
                    new BufferedImage(width * 3, height, BufferedImage.TYPE_INT_ARGB);
            long total = 0;
            int outliers = 0;
            for (int pixel = 0; pixel < pixels; pixel++) {
                int worst = 0;
                for (int channel = pixel * 4; channel < pixel * 4 + 4; channel++) {
                    int error = Math.abs((java[channel] & 255) - (dotnet[channel] & 255));
                    total += error;
                    worst = Math.max(worst, error);
                }
                if (worst > CLEARLY_DIFFERENT) {
                    outliers++;
                }
                int x = pixel % width;
                int y = pixel / width;
                picture.setRGB(x, y, argb(java, pixel));
                picture.setRGB(width + x, y, argb(dotnet, pixel));
                int light = 255 - Math.min(255, worst * 4);
                picture.setRGB(2 * width + x, y, 0xffff0000 | light << 8 | light);
            }
            ImageIO.write(picture, "png", pictures.resolve(id + ".png").toFile());
            System.out.printf(Locale.ROOT, "%s\t%.4f\t%.5f%n",
                    id, total / (pixels * 4.0), outliers / (double) pixels);
        }
    }

    private static int argb(byte[] rgba, int pixel) {
        int i = pixel * 4;
        return (rgba[i + 3] & 255) << 24 | (rgba[i] & 255) << 16
                | (rgba[i + 1] & 255) << 8 | rgba[i + 2] & 255;
    }
}
