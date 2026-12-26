// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.Tests;
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Preflight.Actions.PdfA1b;

public abstract class AbstractTestAction {
    protected internal virtual PreflightContext CreateContext() {
        var doc = Loader.LoadPDF(
            Support.TestFile(
                Support.TestPath("preflight", "src/test/resources/pdfa-with-annotations-square.pdf")
            )
        );
        var preflightDocument = new PreflightDocument(doc.Document, Format.PdfA1b);
        var ctx = new PreflightContext();
        ctx.Document = preflightDocument;
        preflightDocument.Context = ctx;
        return ctx;
    }

    protected internal virtual void Valid(PDAction action, bool valid) {
        Valid(action, valid, (string)null);
    }

    protected internal virtual void Valid(COSDictionary action, bool valid) {
        Valid(action, valid, (string)null);
    }

    protected internal virtual void Valid(PDAction action, bool valid, string expectedCode) {
        Valid(action.COSObject, valid, Support.TestPath("preflight", expectedCode));
    }

    protected internal virtual void Valid(COSDictionary action, bool valid, string expectedCode) {
        var fact = new ActionManagerFactory();
        var ctx = CreateContext();
        ctx.Config = PreflightConfiguration.CreatePdfA1BConfiguration();
        var dict = new COSDictionary();
        dict.SetItem(COSName.A, action);
        var actions = fact.GetActionManagers(ctx, dict);
        foreach (var abstractActionManager in actions) {
            _ = abstractActionManager.IsValid;
        }
        var errors = ctx.Document.ValidationErrors;
        if (!valid) {
            JavaAssertions.False(errors.Count == 0, null);
            if (expectedCode != null && expectedCode.Length != 0) {
                bool found = false;
                foreach (var err in errors) {
                    if (err.ErrorCode == expectedCode) {
                        found = true;
                        break;
                    }
                }
                JavaAssertions.True(found, null);
            }
        } else {
            JavaAssertions.True(errors.Count == 0, null);
        }
        ctx.Document.Dispose();
    }

    public AbstractTestAction() { }
}
