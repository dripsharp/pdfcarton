// Mechanically translated from: org/apache/pdfbox/pdmodel/interactive/documentnavigation/outline/PDOutlineItem.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.Drawing;
using DripSharp.PdfCarton.PdModel.DocumentInterchange.LogicalStructure;
using DripSharp.PdfCarton.PdModel.Graphics.Color;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;

namespace DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;

public sealed class PDOutlineItem : PDOutlineNode {
    const int ITALIC_FLAG = 1;

    const int BOLD_FLAG = 2;

    public PDOutlineItem() : base() { }

    public PDOutlineItem(COSDictionary dic) : base(dic) { }

    public void InsertSiblingAfter(PDOutlineItem newSibling) {
        RequireSingleNode(newSibling);
        var parent = Parent;
        newSibling.Parent = parent;
        var next = NextSibling;
        SetNextSibling(newSibling);
        newSibling.SetPreviousSibling(this);
        if (next != null) {
            newSibling.SetNextSibling(next);
            next.SetPreviousSibling(newSibling);
        } else {
            if (parent != null) {
                Parent.SetLastChild(newSibling);
            }
        }
        UpdateParentOpenCountForAddedChild(newSibling);
    }

    public void InsertSiblingBefore(PDOutlineItem newSibling) {
        RequireSingleNode(newSibling);
        var parent = Parent;
        newSibling.Parent = parent;
        var previous = PreviousSibling;
        SetPreviousSibling(newSibling);
        newSibling.SetNextSibling(this);
        if (previous != null) {
            previous.SetNextSibling(newSibling);
            newSibling.SetPreviousSibling(previous);
        } else {
            if (parent != null) {
                Parent.SetFirstChild(newSibling);
            }
        }
        UpdateParentOpenCountForAddedChild(newSibling);
    }

    public PDOutlineItem PreviousSibling => GetOutlineItem(COSName.Prev);

    internal void SetPreviousSibling(PDOutlineNode outlineNode) {
        COSObject.SetItem(COSName.Prev, outlineNode);
    }

    public PDOutlineItem NextSibling => GetOutlineItem(COSName.Next);

    internal void SetNextSibling(PDOutlineNode outlineNode) {
        COSObject.SetItem(COSName.Next, outlineNode);
    }

    public string Title {
        get => COSObject.GetString(COSName.Title);
        set => COSObject.SetString(COSName.Title, value);
    }

    public PDDestination Destination {
        get => PDDestination.Create(COSObject.GetDictionaryObject(COSName.Dest));
        set => COSObject.SetItem(COSName.Dest, value);
    }

    public void SetDestination(PDPage page) {
        PDPageXYZDestination dest = null;
        if (page != null) {
            dest = new PDPageXYZDestination();
            dest.Page = page;
        }
        Destination = dest;
    }

    public PDPage FindDestinationPage(PDDocument doc) {
        var dest = Destination;
        if (dest == null) {
            var outlineAction = Action;
            if (outlineAction is PDActionGoTo) {
                dest = ((PDActionGoTo)outlineAction).Destination;
            }
        }
        if (dest == null) {
            return null;
        }
        PDPageDestination pageDestination = null;
        if (dest is PDNamedDestination) {
            pageDestination = doc.DocumentCatalog.FindNamedDestinationPage((PDNamedDestination)dest);
            if (pageDestination == null) {
                return null;
            }
        } else {
            if (dest is PDPageDestination) {
                pageDestination = (PDPageDestination)dest;
            } else {
                throw new IOException($"Error: Unknown destination type {dest}");
            }
        }
        var page = pageDestination.Page;
        if (page == null) {
            var pageNumber = pageDestination.PageNumber;
            if (pageNumber != -1) {
                page = doc.GetPage(pageNumber);
            }
        }
        return page;
    }

    public PDAction Action {
        get => PDActionFactory.CreateAction(COSObject.GetCOSDictionary(COSName.A));
        set => COSObject.SetItem(COSName.A, value);
    }

    public PDStructureElement StructureElement {
        get {
            var dic = COSObject.GetCOSDictionary(COSName.Se);
            return dic != null ? new PDStructureElement(dic) : (PDStructureElement)null;
        }
        set => COSObject.SetItem(COSName.Se, value);
    }

    public PDColor TextColor {
        get {
            var csValues = COSObject.GetCOSArray(COSName.C);
            if (csValues == null) {
                csValues = new COSArray();
                csValues.GrowToSize(3, new COSFloat(0));
                COSObject.SetItem(COSName.C, csValues);
            }
            return new PDColor(csValues, PDDeviceRGB.Instance);
        }
        set => COSObject.SetItem(COSName.C, value.ToCOSArray());
    }

    public void SetTextColor(RgbColor textColor) {
        var array = new COSArray();
        array.Add(new COSFloat(textColor.Red / 255.0F));
        array.Add(new COSFloat(textColor.Green / 255.0F));
        array.Add(new COSFloat(textColor.Blue / 255.0F));
        COSObject.SetItem(COSName.C, array);
    }

    public bool IsItalic {
        get => COSObject.GetFlag(COSName.F, ITALIC_FLAG);
        set => COSObject.SetFlag(COSName.F, ITALIC_FLAG, value);
    }

    public bool IsBold {
        get => COSObject.GetFlag(COSName.F, BOLD_FLAG);
        set => COSObject.SetFlag(COSName.F, BOLD_FLAG, value);
    }
}
