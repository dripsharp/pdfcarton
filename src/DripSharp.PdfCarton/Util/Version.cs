// Mechanically translated from: org/apache/pdfbox/util/Version.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.Util;

public sealed class Version {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(Version));

    const string PDFBOX_VERSION_PROPERTIES = "/org/apache/pdfbox/resources/version.properties";

    Version() { }

    public static string GetVersion() {
        try {
            using (var resourceAsStream =
                JavaCompat.ClassGetResourceAsStream(typeof(Version), PDFBOX_VERSION_PROPERTIES)
            )
            using (Stream @is = new BufferedStream(resourceAsStream)) {
                var properties = new JavaProperties();
                properties.Load(@is);
                return properties.GetProperty("pdfbox.version", (string)null);
            }
        } catch (IOException io) {
            LOG.LogDebug(io, "Unable to read version from properties - returning null");
            return null;
        }
    }
}
