// Mechanically translated from: org/apache/pdfbox/pdmodel/fixup/processor/AcroFormOrphanWidgetsProcessor.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Interactive.Annotations;
using DripSharp.PdfCarton.PdModel.Interactive.Form;
using DripSharp.Runtime;
using Microsoft.Extensions.Logging;

namespace DripSharp.PdfCarton.PdModel.Fixup.Processor;

public class AcroFormOrphanWidgetsProcessor : AbstractProcessor {
    static readonly ILogger LOG = PdfCartonLogger.For(typeof(AcroFormOrphanWidgetsProcessor));

    public AcroFormOrphanWidgetsProcessor(PDDocument document) : base(document) { }

    public override void Process() {
        var acroForm = base.Document.DocumentCatalog.GetAcroForm((IPDDocumentFixup)null);
        if (acroForm != null) {
            ResolveFieldsFromWidgets(acroForm);
        }
    }

    void ResolveFieldsFromWidgets(PDAcroForm acroForm) {
        LOG.LogDebug("rebuilding fields from widgets");
        var resources = acroForm.DefaultResources;
        if (resources == null) {
            LOG.LogDebug("AcroForm default resources is null");
            return;
        }
        IList<PDField> fields = new List<PDField>();
        IDictionary<string, PDField> nonTerminalFieldsMap =
            JavaCompat.NewJavaDictionary<string, PDField>();
        var seen = new HashSet<COSDictionary>();
        var namedKids = new NamedKids();
        foreach (var page in base.Document.Pages) {
            try {
                HandleAnnotations(
                    acroForm,
                    resources,
                    fields,
                    page.Annotations,
                    nonTerminalFieldsMap,
                    seen,
                    namedKids
                );
            } catch (IOException ioe) when (ExceptionFilters.CanHandle(ioe)) {
                LOG.LogDebug("couldn't read annotations for page {Message}", ioe.Message);
            }
        }
        var previousFields = acroForm.COSObject.GetItem(COSName.Fields);
        acroForm.Fields = fields;
        try {
            foreach (var field in acroForm.FieldTree) {
                if (field is PDVariableText) {
                    EnsureFontResources(resources, (PDVariableText)field);
                }
            }
        } catch (PageLimitException) {
            // The next call tries again, but not if the form has fields.
            acroForm.COSObject.SetItem(COSName.Fields, previousFields);
            throw;
        }
    }

    void HandleAnnotations(
        PDAcroForm acroForm,
        PDResources acroFormResources,
        IList<PDField> fields,
        IList<PDAnnotation> annotations,
        IDictionary<string, PDField> nonTerminalFieldsMap,
        ISet<COSDictionary> seen,
        NamedKids namedKids
    ) {
        foreach (var annot in annotations) {
            if (annot is PDAnnotationWidget) {
                AddFontFromWidget(acroFormResources, annot);
                var parent = annot.COSObject.GetCOSDictionary(COSName.Parent);
                if (parent != null) {
                    var resolvedField = ResolveNonRootField(
                        acroForm,
                        parent,
                        nonTerminalFieldsMap,
                        seen,
                        namedKids
                    );
                    if (resolvedField != null) {
                        fields.Add(resolvedField);
                    }
                } else {
                    var field = PDFieldFactory.CreateField(
                        acroForm,
                        annot.COSObject,
                        (PDNonTerminalField)null,
                        namedKids
                    );
                    if (field != null) {
                        fields.Add(field);
                    }
                }
            }
        }
    }

    void AddFontFromWidget(PDResources acroFormResources, PDAnnotation annotation) {
        var normalAppearanceStream = annotation.GetNormalAppearanceStream();
        if (normalAppearanceStream == null) {
            return;
        }
        var widgetResources = normalAppearanceStream.Resources;
        if (widgetResources == null) {
            return;
        }
        JavaCompat.ForEach(
            widgetResources.FontNames,
            (fontName) => {
                if (!fontName.Value.StartsWith("+", StringComparison.Ordinal)) {
                    try {
                        if (acroFormResources.GetFont(fontName) == null) {
                            acroFormResources.Put(fontName, widgetResources.GetFont(fontName));
                            if (LOG.IsEnabled(LogLevel.Debug)) {
                                LOG.LogDebug(
                                    "added font resource to AcroForm from widget for font name {FontNameValue}",
                                    fontName.Value
                                );
                            }
                        }
                    } catch (IOException e) when (ExceptionFilters.CanHandle(e)) {
                        LOG.LogDebug(
                            "unable to add font to AcroForm for font name {FontNameValue}",
                            fontName.Value
                        );
                    }
                } else {
                    if (LOG.IsEnabled(LogLevel.Debug)) {
                        LOG.LogDebug(
                            "font resource for widget was a subsetted font - ignored: {FontNameValue}",
                            fontName.Value
                        );
                    }
                }
            }
        );
    }

    PDField ResolveNonRootField(
        PDAcroForm acroForm,
        COSDictionary parent,
        IDictionary<string, PDField> nonTerminalFieldsMap,
        ISet<COSDictionary> seen,
        NamedKids namedKids
    ) {
        // The set is shared by all widgets. A parent that is in it leads either back to itself, so
        // it has no root, or to a root that an earlier widget has already resolved.
        if (!seen.Add(parent)) {
            return null;
        }
        while (parent.ContainsKey(COSName.Parent)) {
            parent = parent.GetCOSDictionary(COSName.Parent);
            if (parent == null || !seen.Add(parent)) {
                return null;
            }
        }
        if (JavaCompat.MapGet(nonTerminalFieldsMap, parent.GetString(COSName.T)) == null) {
            var field =
                PDFieldFactory.CreateField(acroForm, parent, (PDNonTerminalField)null, namedKids);
            if (field != null) {
                nonTerminalFieldsMap[field.FullyQualifiedName] = field;
            }
            return field;
        }
        return null;
    }

    void EnsureFontResources(PDResources defaultResources, PDVariableText field) {
        var daString = field.DefaultAppearance;
        if (daString.StartsWith("/", StringComparison.Ordinal) && daString.Length > 1) {
            var fontName = COSName.GetPDFName(
                daString.Substring(1, daString.IndexOf(" ", StringComparison.Ordinal) - 1)
            );
            try {
                if (defaultResources.GetFont(fontName) == null) {
                    if (LOG.IsEnabled(LogLevel.Debug)) {
                        LOG.LogDebug(
                            "trying to add missing font resource for field {FullyQualifiedName}",
                            field.FullyQualifiedName
                        );
                    }
                    var mapper = FontMappers.Instance;
                    var fontMapping =
                        mapper.GetTrueTypeFont(fontName.Value, (PDFontDescriptor)null);
                    if (fontMapping != null) {
                        var pdFont = PDType0Font.Load(base.Document, fontMapping.Font, false);
                        if (LOG.IsEnabled(LogLevel.Debug)) {
                            LOG.LogDebug(
                                "looked up font for {FontNameValue} - found {FontName}",
                                fontName.Value,
                                fontMapping.Font.Name
                            );
                        }
                        defaultResources.Put(fontName, pdFont);
                    } else {
                        if (LOG.IsEnabled(LogLevel.Debug)) {
                            LOG.LogDebug(
                                "no suitable font found for field {FullyQualifiedName} for font name {FontNameValue}",
                                field.FullyQualifiedName,
                                fontName.Value
                            );
                        }
                    }
                }
            } catch (IOException ioe) when (ExceptionFilters.CanHandle(ioe)) {
                LOG.LogDebug(
                    "unable to handle font resources for field {FullyQualifiedName}: {Message}",
                    field.FullyQualifiedName,
                    ioe.Message
                );
            }
        }
    }
}
