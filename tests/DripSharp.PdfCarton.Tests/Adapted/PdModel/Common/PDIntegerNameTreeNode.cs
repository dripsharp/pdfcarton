// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Tests;

namespace DripSharp.PdfCarton.PdModel.Common;

public class PDIntegerNameTreeNode : PDNameTreeNode<COSInteger> {
    public PDIntegerNameTreeNode() { }

    public PDIntegerNameTreeNode(COSDictionary dic) : base(dic) { }

    protected internal override COSInteger ConvertCOSToPD(COSBase @base) {
        if (@base != null && @base is not COSInteger) {
            throw new IOException(
                Support.TestPath("pdfbox", $"integer expected here, but got {@base}")
            );
        }
        return (COSInteger)@base;
    }

    protected internal override PDNameTreeNode<COSInteger> CreateChildNode(COSDictionary dic) {
        return new PDIntegerNameTreeNode(dic);
    }
}
