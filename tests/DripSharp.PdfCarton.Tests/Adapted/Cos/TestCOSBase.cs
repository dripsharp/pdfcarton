// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.Testing;

namespace DripSharp.PdfCarton.Cos;

public abstract class TestCOSBase {
    protected internal static COSBase baseObject = null;

    internal virtual void TestGetCOSObject() {
        JavaAssertions.Equal(baseObject, baseObject.COSObject, null);
    }

    internal abstract void TestAccept();

    internal virtual void TestIsSetDirect() {
        baseObject.IsDirect = true;
        JavaAssertions.True(baseObject.IsDirect, null);
        baseObject.IsDirect = false;
        JavaAssertions.False(baseObject.IsDirect, null);
    }

    protected internal virtual void TestByteArrays(byte[] byteArr1, byte[] byteArr2) {
        JavaAssertions.Equal(byteArr1.Length, byteArr1.Length, null);
        for (int i = 0; i < byteArr1.Length; i++) {
            JavaAssertions.Equal((sbyte)byteArr1[i], (sbyte)byteArr2[i], null);
        }
    }

    internal TestCOSBase() { }
}
