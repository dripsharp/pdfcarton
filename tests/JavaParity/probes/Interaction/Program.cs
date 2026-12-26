using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using DripSharp.PdfCarton;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdfWriter.Compress;
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Common;
using DripSharp.PdfCarton.PdModel.Common.FileSpecification;
using DripSharp.PdfCarton.PdModel.Fdf;
using DripSharp.PdfCarton.PdModel.Interactive.Actions;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Destination;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.PdfCarton.PdModel.Interactive.PageNavigation;

internal static class Program
{
    private static readonly List<string> Observations = new();
    private static string exchange = null!;
    private static string fixtures = null!;

    private static int Main(string[] args)
    {
        try
        {
            if (args.Length is < 3 or > 4)
                throw new ArgumentException(
                    "Expected output trace, exchange directory, fixture directory, "
                    + "and optional --write-only.");
            if (args.Length == 4 && args[3] != "--write-only")
                throw new ArgumentException("The only supported probe mode is --write-only.");

            var output = args[0];
            exchange = args[1];
            fixtures = args[2];
            Directory.CreateDirectory(exchange);

            WriteRepresentative(Path.Combine(exchange, "dotnet-interaction.pdf"));
            if (args.Length == 4)
                return 0;

            ObserveFormModel();
            ObserveFormImportExport();
            ObserveFlatten();
            ObserveMalformedForms();
            ObserveAnnotationFixture();
            ObserveAnnotationModel();
            ObserveActions();
            ObserveDestinationsAndOutlines();
            ObservePageLabels();
            ObserveAttachments();
            ObserveCrossRuntimeReopen(
                Path.Combine(exchange, "java-interaction.pdf"));

            File.WriteAllLines(output, Observations, new UTF8Encoding(false));
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static void WriteRepresentative(string path)
    {
        using var document = new PDDocument();
        var first = new PDPage(PDRectangle.A4);
        var second = new PDPage(new PDRectangle(400, 300));
        document.AddPage(first);
        document.AddPage(second);
        var catalog = document.DocumentCatalog;

        var form = new PDAcroForm(document);
        form.SetNeedAppearances(true);
        form.DefaultResources = new PDResources();
        form.DefaultAppearance = "/Helv 0 Tf 0 g";
        catalog.AcroForm = form;
        form = catalog.AcroForm;
        var text = new PDTextField(form);
        text.PartialName = "customer-name";
        text.AlternateFieldName = "Customer name";
        text.IsRequired = true;
        AddWidget(text, first, new PDRectangle(40, 700, 180, 24));
        text.SetValue("Ada Lovelace");
        var choice = new PDComboBox(form);
        choice.PartialName = "customer-plan";
        choice.SetOptions(
            new List<string> { "basic", "pro" },
            new List<string> { "Basic", "Professional" });
        AddWidget(choice, first, new PDRectangle(40, 660, 180, 24));
        choice.SetValue("pro");
        form.Fields = new List<PDField> { text, choice };
        form.CalcOrder = new List<PDField> { text, choice };

        var note = new PDAnnotationText();
        note.Rectangle = new PDRectangle(30, 600, 32, 32);
        note.Contents = "Review this page";
        note.Name = PDAnnotationText.NameComment;
        note.Open = true;
        note.IsPrinted = true;
        first.Annotations.Add(note);

        var uri = new PDActionURI();
        uri.URI = "https://pdfbox.apache.org/";
        uri.ShouldTrackMousePosition = true;
        var chainedScript =
            new PDActionJavaScript("app.alert('stored, not executed');");
        uri.Next = new List<PDAction> { chainedScript };
        var link = new PDAnnotationLink();
        link.Rectangle = new PDRectangle(40, 560, 220, 24);
        link.Contents = "PDFBox";
        link.HighlightMode = PDAnnotationLink.HighlightModeOutline;
        var linkBorder = new PDBorderStyleDictionary();
        linkBorder.Style = PDBorderStyleDictionary.StyleDashed;
        linkBorder.Width = 2;
        var dash = new COSArray();
        dash.Add(COSInteger.Get(3));
        dash.Add(COSInteger.Get(2));
        linkBorder.SetDashStyle(dash);
        link.BorderStyle = linkBorder;
        link.Action = uri;
        first.Annotations.Add(link);

        var square = new PDAnnotationSquare();
        square.Rectangle = new PDRectangle(300, 560, 80, 60);
        square.Contents = "Manual appearance";
        var effect = new PDBorderEffectDictionary();
        effect.Style = PDBorderEffectDictionary.StyleCloudy;
        effect.Intensity = 1.5f;
        square.BorderEffect = effect;
        square.SetRectDifferences(2, 3, 4, 5);
        var appearance = new PDAppearanceStream(document);
        appearance.BBox = new PDRectangle(80, 60);
        appearance.Resources = new PDResources();
        using (var stream = appearance.COSObject.CreateOutputStream())
        {
            var bytes = Encoding.ASCII.GetBytes("0 0 80 60 re S\n");
            stream.Write(bytes, 0, bytes.Length);
        }
        var appearanceDictionary = new PDAppearanceDictionary();
        appearanceDictionary.SetNormalAppearance(appearance);
        square.Appearance = appearanceDictionary;
        first.Annotations.Add(square);

        var xyz = new PDPageXYZDestination();
        xyz.Page = second;
        xyz.Left = 12;
        xyz.Top = 250;
        xyz.Zoom = 1.25f;
        var destinations = new PDDestinationNameTreeNode();
        destinations.Names = new SortedDictionary<string, PDPageDestination>
            {
                ["chapter.two"] = xyz
            };

        var namedScript =
            new PDActionJavaScript("this.print({bUI:false});");
        var scripts = new PDJavascriptNameTreeNode();
        scripts.Names = new SortedDictionary<string, PDActionJavaScript>
            {
                ["print.silent"] = namedScript
            };

        var attachmentBytes =
            Encoding.UTF8.GetBytes("PdfCarton representative attachment\n");
        var embedded =
            new PDEmbeddedFile(document, new MemoryStream(attachmentBytes));
        embedded.Subtype = "text/plain";
        embedded.Size = attachmentBytes.Length;
        embedded.CheckSum = "0123456789abcdef";
        embedded.CreationDate = FixedCalendar();
        embedded.ModDate = FixedCalendar();
        var specification = new PDComplexFileSpecification();
        specification.File = "contract.txt";
        specification.FileUnicode = "contract.txt";
        specification.FileDescription = "Interaction contract";
        specification.EmbeddedFile = embedded;
        specification.EmbeddedFileUnicode = embedded;
        var embeddedFiles = new PDEmbeddedFilesNameTreeNode();
        embeddedFiles.Names = new SortedDictionary<string, PDComplexFileSpecification>
            {
                ["contract.txt"] = specification
            };

        var names = new PDDocumentNameDictionary(catalog);
        names.Dests = destinations;
        names.SetJavascript(scripts);
        names.EmbeddedFiles = embeddedFiles;
        catalog.Names = names;

        var outline = new PDDocumentOutline();
        var chapter = new PDOutlineItem();
        chapter.Title = "Chapter Two";
        chapter.IsBold = true;
        chapter.IsItalic = true;
        chapter.Destination = xyz;
        var child = new PDOutlineItem();
        child.Title = "Named Child";
        var goTo = new PDActionGoTo();
        goTo.Destination = new PDNamedDestination("chapter.two");
        child.Action = goTo;
        chapter.AddLast(child);
        chapter.OpenNode();
        outline.AddLast(chapter);
        outline.OpenNode();
        catalog.DocumentOutline = outline;

        var labels = new PDPageLabels(document);
        var cover = new PDPageLabelRange();
        cover.Prefix = "Cover-";
        labels.SetLabelItem(0, cover);
        var body = new PDPageLabelRange();
        body.Style = PDPageLabelRange.StyleRomanLower;
        body.Prefix = "Body-";
        body.Start = 4;
        labels.SetLabelItem(1, body);
        catalog.PageLabels = labels;

        var thread = new PDThread();
        var threadInfo = new PDDocumentInformation();
        threadInfo.Title = "Review thread";
        thread.ThreadInfo = threadInfo;
        var firstBead = new PDThreadBead();
        firstBead.Page = first;
        firstBead.Rectangle = new PDRectangle(20, 20, 100, 50);
        firstBead.Thread = thread;
        var secondBead = new PDThreadBead();
        secondBead.Page = second;
        secondBead.Rectangle = new PDRectangle(30, 30, 120, 60);
        secondBead.Thread = thread;
        firstBead.AppendBead(secondBead);
        thread.FirstBead = firstBead;
        catalog.Threads = new List<PDThread> { thread };

        catalog.OpenAction = new PDActionJavaScript("console.println('model only');");
        document.DocumentInformation.Title = "Interaction Contract";
        document.Save(new FileInfo(path), CompressParameters.NoCompression);
    }

    private static void AddWidget(
        PDField field,
        PDPage page,
        PDRectangle rectangle)
    {
        var widget = field.Widgets[0];
        widget.Rectangle = rectangle;
        widget.Page = page;
        page.Annotations.Add(widget);
    }

    private static void ObserveFormModel()
    {
        using (var document = Loader.LoadPDF(
                   new FileInfo(Fixture(
                       "org/apache/pdfbox/pdmodel/interactive/form/"
                       + "MultilineFields.pdf"))))
        {
            var form = document.DocumentCatalog.AcroForm;
            var fields = new List<string>();
            var widgets = 0;
            var widgetAppearances = 0;
            foreach (var field in form.FieldTree)
            {
                fields.Add(
                    Render(field.FullyQualifiedName)
                    + ":"
                    + field.GetType().Name);
                widgets += field.Widgets.Count;
                widgetAppearances += field.Widgets.Count(
                    widget => widget.GetNormalAppearanceStream() is not null);
            }
            fields.Sort(StringComparer.Ordinal);
            Observe(
                "form-model",
                "upstream-field-tree",
                form.Fields.Count,
                fields.Count,
                widgets,
                widgetAppearances,
                fields[0],
                fields[^1],
                form.DefaultAppearance,
                form.NeedAppearances);
        }

        using (var document = new PDDocument())
        {
            document.AddPage(new PDPage());
            var form = new PDAcroForm(document);
            form.SetNeedAppearances(true);
            form.DefaultResources = new PDResources();
            document.DocumentCatalog.AcroForm = form;
            form = document.DocumentCatalog.AcroForm;
            var text = new PDTextField(form);
            text.PartialName = "invoice-number";
            text.AlternateFieldName = "Invoice number";
            text.MappingName = "invoice-id";
            text.IsRequired = true;
            text.MaxLen = 12;
            text.IsMultiline = false;
            text.SetValue("INV-42");
            var choice = new PDComboBox(form);
            choice.PartialName = "invoice-status";
            choice.SetOptions(
                new List<string> { "new", "paid" },
                new List<string> { "New", "Paid" });
            choice.SetValue("paid");
            form.Fields = new List<PDField> { text, choice };
            form.CalcOrder = new List<PDField> { choice, text };
            form.SetCacheFields(true);
            Observe(
                "form-model",
                "mutation-and-calculation-order",
                form.Fields.Count,
                form.GetField("invoice-number").ValueAsString,
                form.GetField("invoice-status").ValueAsString,
                text.AlternateFieldName,
                text.MappingName,
                text.IsRequired,
                text.MaxLen,
                choice.HasSeparateExportAndDisplayValues,
                JoinFields(form.CalcOrder),
                form.IsCachingFields);
        }
    }

    private static void ObserveFormImportExport()
    {
        var fdfPath = Path.Combine(exchange, "dotnet-export.fdf");
        var xfdfPath = Path.Combine(exchange, "dotnet-export.xfdf");
        using (var document = new PDDocument())
        {
            document.AddPage(new PDPage());
            var form = new PDAcroForm(document);
            form.SetNeedAppearances(true);
            form.DefaultResources = new PDResources();
            document.DocumentCatalog.AcroForm = form;
            form = document.DocumentCatalog.AcroForm;
            var text = new PDTextField(form);
            text.PartialName = "account-owner";
            text.SetValue("Before");
            form.Fields = new List<PDField> { text };

            using var exported = form.ExportFDF();
            var fields = exported.Catalog.FDF.Fields;
            fields[0].Value = "After";
            form.ImportFDF(exported);
            exported.Save(new FileInfo(fdfPath));
            exported.SaveXFDF(new FileInfo(xfdfPath));
            Observe(
                "form-import-export",
                "export-mutate-import",
                fields.Count,
                fields[0].PartialFieldName,
                fields[0].Value,
                text.Value,
                new FileInfo(fdfPath).Length > 0,
                File.ReadAllText(xfdfPath).Contains(
                    "account-owner",
                    StringComparison.Ordinal));
        }
        using var loadedFdf = Loader.LoadFDF(new FileInfo(fdfPath));
        using var loadedXfdf = Loader.LoadXFDF(new FileInfo(xfdfPath));
        Observe(
            "form-import-export",
            "fdf-xfdf-reopen",
            loadedFdf.Catalog.FDF.Fields.Count,
            loadedFdf.Catalog.FDF.Fields[0].Value,
            loadedXfdf.Catalog.FDF.Fields.Count,
            loadedXfdf.Catalog.FDF.Fields[0].Value);
    }

    private static void ObserveFlatten()
    {
        var source = Fixture(
            "org/apache/pdfbox/pdmodel/interactive/form/MultilineFields.pdf");
        var flattened = Path.Combine(exchange, "dotnet-flattened.pdf");
        int beforeFields;
        int beforeAnnotations;
        using (var document = Loader.LoadPDF(new FileInfo(source)))
        {
            var form = document.DocumentCatalog.AcroForm;
            beforeFields = form.Fields.Count;
            beforeAnnotations = document.GetPage(0).Annotations.Count;
            var field = form.GetField("AlignLeft-Filled");
            form.Flatten(new List<PDField> { field }, false);
            document.Save(
                new FileInfo(flattened),
                CompressParameters.NoCompression);
            Observe(
                "form-flatten",
                "focused-upstream-field",
                beforeFields,
                form.Fields.Count,
                form.GetField("AlignLeft-Filled") is null,
                beforeAnnotations,
                document.GetPage(0).Annotations.Count);
        }
        using var reopened = Loader.LoadPDF(new FileInfo(flattened));
        Observe(
            "form-flatten",
            "serialization-reopen",
            reopened.DocumentCatalog.AcroForm.Fields.Count,
            reopened.DocumentCatalog.AcroForm
                .GetField("AlignLeft-Filled") is null,
            reopened.GetPage(0).Annotations.Count,
            CountContentStreams(reopened.GetPage(0)));
    }

    private static void ObserveMalformedForms()
    {
        using (var document = new PDDocument())
        {
            var form = new PDAcroForm(document);
            document.DocumentCatalog.AcroForm = form;
            form.COSObject.RemoveItem(COSName.Fields);
            Observe(
                "form-malformed",
                "missing-required-fields",
                form.Fields is not null,
                form.Fields!.Count == 0,
                form.GetField("missing") is null);
        }

        string invalidType;
        using (var document = new PDDocument())
        {
            var dictionary = new COSDictionary();
            var fields = new COSArray();
            var field = new COSDictionary();
            field.SetName(COSName.Ft, "UnknownField");
            field.SetString(COSName.T, "broken");
            fields.Add(field);
            dictionary.SetItem(COSName.Fields, fields);
            var form = new PDAcroForm(document, dictionary);
            invalidType = FailureCategory(() => _ = form.Fields);
        }

        string invalidAppearance;
        using (var document = new PDDocument())
        {
            var page = new PDPage();
            document.AddPage(page);
            var form = new PDAcroForm(document);
            document.DocumentCatalog.AcroForm = form;
            form.DefaultResources = new PDResources();
            var text = new PDTextField(form);
            text.PartialName = "SampleField";
            text.DefaultAppearance = "/Helv 0 tf 0 g";
            form.Fields.Add(text);
            AddWidget(text, page, new PDRectangle(50, 750, 200, 20));
            invalidAppearance = FailureCategory(() => text.SetValue("value"));
        }
        Observe(
            "form-malformed",
            "unknown-type-and-bad-appearance",
            invalidType,
            invalidAppearance);
    }

    private static void ObserveAnnotationFixture()
    {
        using var document = Loader.LoadPDF(
            new FileInfo(Fixture(
                "org/apache/pdfbox/pdmodel/interactive/annotation/"
                + "AnnotationTypes.pdf")));
        var subtypes = new SortedDictionary<string, int>(StringComparer.Ordinal);
        var appearances = 0;
        var borderStyles = 0;
        foreach (var page in document.Pages)
        {
            foreach (var annotation in page.Annotations)
            {
                var subtype = Render(annotation.Subtype);
                subtypes[subtype] = subtypes.GetValueOrDefault(subtype) + 1;
                if (annotation.GetNormalAppearanceStream() is not null)
                    appearances++;
                if (annotation.COSObject.ContainsKey(COSName.Bs))
                    borderStyles++;
            }
        }
        Observe(
            "annotation-fixture",
            "upstream-types-and-appearances",
            document.NumberOfPages,
            subtypes.Values.Sum(),
            JoinCounts(subtypes),
            appearances,
            borderStyles);
    }

    private static void ObserveAnnotationModel()
    {
        var text = new PDAnnotationText();
        text.Contents = "A note";
        text.Name = PDAnnotationText.NameKey;
        text.Open = true;
        text.IsHidden = true;
        text.IsPrinted = true;
        text.IsNoZoom = true;
        text.AnnotationName = "note-1";
        text.ModifiedDate = "D:20200102030405Z";
        text.Rectangle = new PDRectangle(1, 2, 30, 40);

        var link = new PDAnnotationLink();
        var uri = new PDActionURI();
        uri.URI = "https://example.test/π";
        link.Action = uri;
        link.HighlightMode = PDAnnotationLink.HighlightModePush;
        link.QuadPoints = new float[] { 1, 2, 3, 4, 5, 6, 7, 8 };
        var border = new PDBorderStyleDictionary();
        border.Style = PDBorderStyleDictionary.StyleUnderline;
        border.Width = 3.5f;
        link.BorderStyle = border;

        Observe(
            "annotation-model",
            "flags-border-link-and-factory",
            text.Subtype,
            text.Contents,
            text.Name,
            text.Open,
            text.IsHidden,
            text.IsPrinted,
            text.IsNoZoom,
            text.AnnotationName,
            text.Rectangle.Width,
            text.Rectangle.Height,
            link.HighlightMode,
            link.BorderStyle.Style,
            link.BorderStyle.Width,
            link.QuadPoints.Length,
            ((PDActionURI)link.Action).URI,
            PDAnnotation.CreateAnnotation(text.COSObject).GetType().Name,
            PDAnnotation.CreateAnnotation(link.COSObject).GetType().Name);

        var supported = new List<PDAnnotation>
        {
            new PDAnnotationFileAttachment(),
            new PDAnnotationLine(),
            new PDAnnotationLink(),
            new PDAnnotationPopup(),
            new PDAnnotationRubberStamp(),
            new PDAnnotationSquare(),
            new PDAnnotationCircle(),
            new PDAnnotationPolygon(),
            new PDAnnotationPolyline(),
            new PDAnnotationInk(),
            new PDAnnotationText(),
            new PDAnnotationHighlight(),
            new PDAnnotationUnderline(),
            new PDAnnotationStrikeout(),
            new PDAnnotationSquiggly(),
            new PDAnnotationWidget(),
            new PDAnnotationFreeText(),
            new PDAnnotationCaret(),
            new PDAnnotationSound()
        };
        var factoryTypes = supported.Select(annotation =>
            annotation.Subtype
            + ":"
            + PDAnnotation.CreateAnnotation(annotation.COSObject)
                .GetType()
                .Name);
        var unsupported = new COSDictionary();
        unsupported.SetName(COSName.Subtype, "3D");
        Observe(
            "annotation-model",
            "supported-and-unknown-subtypes",
            supported.Count,
            string.Join(",", factoryTypes),
            PDAnnotation.CreateAnnotation(unsupported).GetType().Name,
            FailureCategory(
                () => PDAnnotation.CreateAnnotation(new COSString("bad"))));

        using var document = new PDDocument();
        var stream = new PDAppearanceStream(document);
        stream.BBox = new PDRectangle(10, 20);
        stream.Resources = new PDResources();
        var dictionary = new PDAppearanceDictionary();
        dictionary.SetNormalAppearance(stream);
        var square = new PDAnnotationSquare();
        square.Appearance = dictionary;
        var entry = square.Appearance.NormalAppearance;
        Observe(
            "annotation-appearance",
            "stream-dictionary",
            entry.IsStream,
            entry.IsSubDictionary,
            entry.AppearanceStream.BBox.Width,
            entry.AppearanceStream.BBox.Height,
            square.GetNormalAppearanceStream() is not null);
    }

    private static void ObserveActions()
    {
        var fit = new PDPageFitDestination();
        fit.PageNumber = 2;
        fit.FitBoundingBox = true;
        var goTo = new PDActionGoTo();
        goTo.Destination = new PDNamedDestination("page.two");
        var uri = new PDActionURI();
        uri.URI = "https://pdfbox.apache.org/";
        uri.ShouldTrackMousePosition = true;
        var javascript = new PDActionJavaScript("var answer = 42;");
        var named = new PDActionNamed();
        named.N = "NextPage";
        var launch = new PDActionLaunch();
        launch.F = "readme.txt";
        launch.D = "/tmp";
        launch.O = "open";
        launch.P = "--safe";
        var reset = new PDActionResetForm();
        reset.Flags = 1;
        var resetFields = new COSArray();
        resetFields.Add(new COSString("invoice-number"));
        reset.Fields = resetFields;
        var submit = new PDActionSubmitForm();
        submit.Flags = 4;
        var hide = new PDActionHide();
        hide.T = new COSString("invoice-number");
        hide.H = true;
        uri.Next = new List<PDAction> { javascript, named };

        var actions = new List<PDAction>
        {
            goTo,
            uri,
            javascript,
            named,
            launch,
            reset,
            submit,
            hide
        };
        var reconstructed = actions
            .Select(action =>
                ((object)PDActionFactory.CreateAction(action.COSObject))
                    .GetType()
                    .Name
                + ":"
                + action.SubType)
            .ToList();
        Observe(
            "action",
            "factory-and-properties",
            string.Join(",", reconstructed),
            fit.PageNumber,
            fit.FitBoundingBox,
            uri.URI,
            uri.ShouldTrackMousePosition,
            uri.Next.Count,
            javascript.Action,
            named.N,
            launch.F,
            launch.D,
            launch.O,
            launch.P,
            reset.Flags,
            reset.Fields.Size(),
            submit.Flags,
            hide.H);

        var fdfJavaScript = new FDFJavaScript();
        fdfJavaScript.Before = "beforeImport();";
        fdfJavaScript.After = "afterImport();";
        fdfJavaScript.Doc = new Dictionary<string, PDActionJavaScript>
            {
                ["validate"] = new PDActionJavaScript("validate();")
            };
        Observe(
            "javascript",
            "fdf-model",
            fdfJavaScript.Before,
            fdfJavaScript.After,
            fdfJavaScript.Doc.Count,
            !fdfJavaScript.Doc.ContainsKey("validate"));
    }

    private static void ObserveDestinationsAndOutlines()
    {
        using (var document = new PDDocument())
        {
            var first = new PDPage();
            var second = new PDPage();
            document.AddPage(first);
            document.AddPage(second);
            var xyz = new PDPageXYZDestination();
            xyz.Page = second;
            xyz.Left = 25;
            xyz.Top = 700;
            xyz.Zoom = 1.5f;
            var tree = new PDDestinationNameTreeNode();
            tree.Names = new Dictionary<string, PDPageDestination>
                {
                    ["target"] = xyz
                };
            var names = new PDDocumentNameDictionary(
                document.DocumentCatalog);
            names.Dests = tree;
            document.DocumentCatalog.Names = names;

            var outline = new PDDocumentOutline();
            var root = new PDOutlineItem();
            root.Title = "Root";
            root.Destination = xyz;
            root.IsBold = true;
            var child = new PDOutlineItem();
            child.Title = "Child";
            child.Destination = new PDNamedDestination("target");
            root.AddLast(child);
            root.OpenNode();
            outline.AddLast(root);
            outline.OpenNode();
            document.DocumentCatalog.DocumentOutline = outline;

            Observe(
                "destination",
                "xyz-and-named",
                xyz.RetrievePageNumber(),
                xyz.Left,
                xyz.Top,
                xyz.Zoom,
                tree.GetValue("target").RetrievePageNumber(),
                document.DocumentCatalog
                    .FindNamedDestinationPage(new PDNamedDestination("target"))
                    .RetrievePageNumber());
            Observe(
                "named-destination",
                "name-tree-limits-and-lookup",
                tree.Names.Count,
                tree.LowerLimit,
                tree.UpperLimit,
                tree.GetValue("missing") is null);
            Observe(
                "outline",
                "mutation-and-resolution",
                outline.OpenCount,
                root.OpenCount,
                root.IsNodeOpen,
                root.Title,
                root.IsBold,
                root.FirstChild.Title,
                document.Pages.IndexOf(root.FindDestinationPage(document)),
                document.Pages.IndexOf(child.FindDestinationPage(document)));
        }

        using (var document = Loader.LoadPDF(
                   new FileInfo(Fixture(
                       "org/apache/pdfbox/pdmodel/with_outline.pdf"))))
        {
            var outline = document.DocumentCatalog.DocumentOutline;
            var titles = new List<string>();
            CollectOutlineTitles(outline.FirstChild, titles);
            Observe(
                "outline",
                "upstream-fixture",
                titles.Count,
                string.Join(",", titles),
                outline.FirstChild.FindDestinationPage(document) is not null);
        }
    }

    private static void ObservePageLabels()
    {
        using (var document = new PDDocument())
        {
            for (var i = 0; i < 5; i++)
                document.AddPage(new PDPage());
            var labels = new PDPageLabels(document);
            var front = new PDPageLabelRange();
            front.Style = PDPageLabelRange.StyleRomanLower;
            front.Prefix = "Front-";
            labels.SetLabelItem(0, front);
            var body = new PDPageLabelRange();
            body.Style = PDPageLabelRange.StyleDecimal;
            body.Prefix = "P-";
            body.Start = 10;
            labels.SetLabelItem(2, body);
            document.DocumentCatalog.PageLabels = labels;
            Observe(
                "page-label",
                "mutation",
                labels.PageRangeCount,
                Join(labels.GetLabelsByPageIndices()),
                RenderIntegerSet(labels.PageIndices),
                labels.GetPageIndicesByLabels()["P-10"]);
        }

        using (var document = Loader.LoadPDF(
                   new FileInfo(Fixture(
                       "org/apache/pdfbox/pdmodel/test_pagelabels.pdf"))))
        {
            var labels = document.DocumentCatalog.PageLabels;
            var rendered = labels.GetLabelsByPageIndices();
            Observe(
                "page-label",
                "upstream-fixture",
                document.NumberOfPages,
                labels.PageRangeCount,
                rendered.Length,
                rendered[0],
                rendered[^1],
                RenderIntegerSet(labels.PageIndices));
        }
    }

    private static void ObserveAttachments()
    {
        using (var document = Loader.LoadPDF(
                   new FileInfo(Fixture(
                       "org/apache/pdfbox/pdmodel/common/"
                       + "testPDF_multiFormatEmbFiles.pdf"))))
        {
            var tree =
                document.DocumentCatalog.Names.EmbeddedFiles;
            var kids = tree.Kids?.Count ?? 0;
            var names = new List<string>();
            var variants = 0;
            if (tree.Names is { } rootNames)
                names.AddRange(rootNames.Keys);
            if (tree.Kids is { } childNodes)
            {
                foreach (var kid in childNodes)
                {
                    if (kid.Names is not { } childNames)
                        continue;
                    names.AddRange(childNames.Keys);
                    foreach (var specification in childNames.Values)
                    {
                        variants += specification.EmbeddedFile is not null ? 1 : 0;
                        variants += specification.EmbeddedFileMac is not null ? 1 : 0;
                        variants += specification.EmbeddedFileDos is not null ? 1 : 0;
                        variants += specification.EmbeddedFileUnix is not null ? 1 : 0;
                    }
                }
            }
            names.Sort(StringComparer.Ordinal);
            Observe(
                "attachment",
                "upstream-fixture",
                kids,
                names.Count,
                string.Join(",", names),
                variants);
        }

        using (var document = new PDDocument())
        {
            var bytes = Encoding.UTF8.GetBytes("attachment-data");
            var embedded =
                new PDEmbeddedFile(document, new MemoryStream(bytes));
            embedded.Subtype = "text/plain";
            embedded.Size = bytes.Length;
            embedded.CheckSum = "checksum";
            var specification = new PDComplexFileSpecification();
            specification.File = "data.txt";
            specification.FileUnicode = "δ-data.txt";
            specification.FileDescription = "Data";
            specification.IsVolatile = true;
            specification.EmbeddedFile = embedded;
            specification.EmbeddedFileUnicode = embedded;
            Observe(
                "attachment",
                "mutation",
                specification.Filename,
                specification.File,
                specification.FileUnicode,
                specification.FileDescription,
                specification.IsVolatile,
                specification.EmbeddedFile.Subtype,
                specification.EmbeddedFile.Size,
                specification.EmbeddedFile.CheckSum,
                Encoding.UTF8.GetString(
                    ToUnsigned(specification.EmbeddedFile.ToByteArray())));
        }
    }

    private static void ObserveCrossRuntimeReopen(string path)
    {
        using var document = Loader.LoadPDF(new FileInfo(path));
        var catalog = document.DocumentCatalog;
        var form = catalog.AcroForm;
        var openAction = (PDActionJavaScript)catalog.OpenAction;
        var names = catalog.Names;
        var destination = names.Dests.GetValue("chapter.two");
        var namedScript = names.JavaScript.GetValue("print.silent");
        var specification =
            names.EmbeddedFiles.GetValue("contract.txt");
        var outline = catalog.DocumentOutline;
        var chapter = outline.FirstChild;
        var thread = catalog.Threads[0];
        var firstBead = thread.FirstBead;
        var annotations = document.GetPage(0).Annotations;
        var subtypes = new SortedDictionary<string, int>(StringComparer.Ordinal);
        foreach (var annotation in annotations)
        {
            var subtype = annotation.Subtype;
            subtypes[subtype] = subtypes.GetValueOrDefault(subtype) + 1;
        }
        var formAppearances = 0;
        foreach (var field in form.FieldTree)
        {
            formAppearances += field.Widgets.Count(
                widget => widget.GetNormalAppearanceStream() is not null);
        }

        Observe(
            "representative-reopen",
            "cross-runtime-model",
            document.NumberOfPages,
            document.DocumentInformation.Title,
            form.Fields.Count,
            form.GetField("customer-name").ValueAsString,
            form.GetField("customer-plan").ValueAsString,
            formAppearances,
            JoinFields(form.CalcOrder),
            JoinCounts(subtypes),
            chapter.Title,
            chapter.IsBold,
            chapter.IsItalic,
            document.Pages.IndexOf(chapter.FindDestinationPage(document)),
            destination.RetrievePageNumber(),
            Join(catalog.PageLabels.GetLabelsByPageIndices()),
            thread.ThreadInfo.Title,
            firstBead.NextBead is not null,
            firstBead.NextBead!.PreviousBead is not null,
            specification.FileUnicode,
            specification.EmbeddedFile.Size,
            Encoding.UTF8.GetString(
                    ToUnsigned(specification.EmbeddedFile.ToByteArray()))
                .Trim());
        var link = (PDAnnotationLink)annotations.First(
            annotation => annotation is PDAnnotationLink);
        Observe(
            "javascript",
            "stored-without-execution",
            openAction.Action,
            names.JavaScript.Names.Count,
            namedScript.Action,
            ((PDActionJavaScript)((PDActionURI)link.Action).Next[0])
                .Action);
        var square = (PDAnnotationSquare)annotations.First(
            annotation => annotation is PDAnnotationSquare);
        Observe(
            "annotation-appearance",
            "serialization-reopen",
            square.GetNormalAppearanceStream() is not null,
            square.GetNormalAppearanceStream().BBox.Width,
            square.GetNormalAppearanceStream().BBox.Height,
            square.BorderEffect.Style,
            square.BorderEffect.Intensity,
            Join(square.RectDifferences));
        Observe(
            "thread",
            "serialization-reopen",
            catalog.Threads.Count,
            thread.ThreadInfo.Title,
            document.Pages.IndexOf(firstBead.Page),
            document.Pages.IndexOf(firstBead.NextBead.Page),
            firstBead.Rectangle.Width,
            firstBead.NextBead.Rectangle.Height);
        Observe(
            "named-destination",
            "serialization-reopen",
            names.Dests.Names.Count,
            names.Dests.LowerLimit,
            names.Dests.UpperLimit,
            destination.RetrievePageNumber());
    }

    private static void CollectOutlineTitles(
        PDOutlineItem? item,
        ICollection<string> titles)
    {
        for (var current = item; current is not null; current = current.NextSibling)
        {
            titles.Add(current.Title);
            if (current.FirstChild is { } child)
                CollectOutlineTitles(child, titles);
        }
    }

    private static int CountContentStreams(PDPage page) => page.GetContentStreams().Count;

    private static DateTimeOffset FixedCalendar() =>
        new(2020, 5, 4, 3, 2, 1, TimeSpan.FromHours(-7));

    private static string Fixture(string relative) =>
        Path.Combine(fixtures, relative.Replace('/', Path.DirectorySeparatorChar));

    private static string JoinFields(IList<PDField> fields) =>
        string.Join(",", fields.Select(field => field.FullyQualifiedName));

    private static string JoinCounts(IEnumerable<KeyValuePair<string, int>> counts) =>
        string.Join(",", counts.Select(entry => $"{entry.Key}={entry.Value}"));

    private static string Join(IEnumerable<string> values) =>
        string.Join(",", values.Select(Render));

    private static string Join(IEnumerable<float> values) =>
        string.Join(",", values.Select(value => Render(value)));

    private static string RenderIntegerSet(IEnumerable<int> values) =>
        "[" + string.Join(", ", values) + "]";

    private static string FailureCategory(Action action)
    {
        try
        {
            action();
            return "none";
        }
        catch (ArgumentException)
        {
            return "argument";
        }
        catch (NotSupportedException)
        {
            return "unsupported";
        }
        catch (IOException)
        {
            return "io";
        }
        catch (NullReferenceException)
        {
            return "null";
        }
        catch
        {
            return "other";
        }
    }

    private static byte[] ToUnsigned(byte[] bytes)
    {
        var unsigned = new byte[bytes.Length];
        Buffer.BlockCopy(bytes, 0, unsigned, 0, bytes.Length);
        return unsigned;
    }

    private static void Observe(string family, string id, params object?[] values)
    {
        var rendered = string.Join("|", values.Select(Render));
        Observations.Add($"{family}\t{id}\t{rendered}");
    }

    private static string Render(object? value) =>
        value switch
        {
            null => "null",
            bool boolean => boolean ? "true" : "false",
            float number => number.ToString("0.0####", CultureInfo.InvariantCulture),
            double number => number.ToString("0.0####", CultureInfo.InvariantCulture),
            IFormattable formattable =>
                formattable.ToString(null, CultureInfo.InvariantCulture)
                    .Replace('\t', ' ')
                    .Replace('\n', ' '),
            _ => value.ToString()!.Replace('\t', ' ').Replace('\n', ' ')
        };
}
