// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Cos;

public class TestCOSUpdateInfo {
    internal virtual void TestIsSetNeedToBeUpdate() {
        var origin = new COSDocumentState();
        origin.SetParsing(false);
        ICOSUpdateInfo testCOSDictionary = new COSDictionary();
        testCOSDictionary.IsNeedToBeUpdated = true;
        JavaAssertions.False(testCOSDictionary.IsNeedToBeUpdated, null);
        testCOSDictionary.UpdateState.OriginDocumentState = origin;
        testCOSDictionary.IsNeedToBeUpdated = true;
        JavaAssertions.True(testCOSDictionary.IsNeedToBeUpdated, null);
        testCOSDictionary.IsNeedToBeUpdated = false;
        JavaAssertions.False(testCOSDictionary.IsNeedToBeUpdated, null);
        ICOSUpdateInfo testCOSObject;
        testCOSObject = new COSObject((COSBase)null);
        testCOSObject.IsNeedToBeUpdated = true;
        JavaAssertions.False(testCOSObject.IsNeedToBeUpdated, null);
        testCOSObject.UpdateState.OriginDocumentState = origin;
        testCOSObject.IsNeedToBeUpdated = true;
        JavaAssertions.True(testCOSObject.IsNeedToBeUpdated, null);
        testCOSObject.IsNeedToBeUpdated = false;
        JavaAssertions.False(testCOSObject.IsNeedToBeUpdated, null);
    }

    [Xunit.Fact]
    public void __Upstream_1831862979_adf12c40ece81a9a() {
        try {
            TestIsSetNeedToBeUpdate();
        } finally { }
    }
}
