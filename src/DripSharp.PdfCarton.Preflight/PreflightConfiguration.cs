// Mechanically translated from: org/apache/pdfbox/preflight/PreflightConfiguration.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security;
using DripSharp.PdfCarton.Preflight.Actions;
using DripSharp.PdfCarton.Preflight.Annotations;
using DripSharp.PdfCarton.Preflight.Annotations.PdfA;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Preflight.Graphic;
using DripSharp.PdfCarton.Preflight.Process;
using DripSharp.PdfCarton.Preflight.Process.Reflect;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight;

public class PreflightConfiguration {
    public const string CatalogProcess = "catalog-process";

    public const string StreamProcess = "stream-process";

    public const string TrailerProcess = "trailer-process";

    public const string XrefProcess = "xref-process";

    public const string BookmarkProcess = "bookmark-process";

    public const string AcroFormProcess = "acro-form-process";

    public const string FileSpecifProcess = "file-specification-process";

    public const string PagesTreeProcess = "pages-tree-process";

    public const string MetaDataProcess = "metadata-process";

    public const string PageProcess = "page-process";

    public const string ResourcesProcess = "resources-process";

    public const string ActionsProcess = "actions-process";

    public const string AnnotationsProcess = "annotations-process";

    public const string GraphicProcess = "graphic-process";

    public const string FontProcess = "font-process";

    public const string ExtgstateProcess = "extgstate-process";

    public const string ShadingPatternProcess = "shading-pattern-process";

    public const string TilingPatternProcess = "tiling-pattern-process";

    public const string DestinationProcess = "destination-process";

    bool errorOnMissingProcess = true;

    bool lazyValidation = false;

    readonly IDictionary<string, Type> processes = new JavaLinkedHashMap<string, Type>();

    readonly IDictionary<string, Type> innerProcesses = new JavaLinkedHashMap<string, Type>();

    AnnotationValidatorFactory annotFact = null;

    ActionManagerFactory actionFact = null;

    ColorSpaceHelperFactory colorSpaceHelperFact = null;

    int maxErrors = 10000;

    public static PreflightConfiguration CreatePdfA1BConfiguration() {
        var configuration = new PreflightConfiguration();
        configuration.ReplaceProcess(CatalogProcess, typeof(CatalogValidationProcess));
        configuration.ReplaceProcess(FileSpecifProcess, typeof(FileSpecificationValidationProcess));
        configuration.ReplaceProcess(TrailerProcess, typeof(TrailerValidationProcess));
        configuration.ReplaceProcess(XrefProcess, typeof(XRefValidationProcess));
        configuration.ReplaceProcess(AcroFormProcess, typeof(AcroFormValidationProcess));
        configuration.ReplaceProcess(BookmarkProcess, typeof(BookmarkValidationProcess));
        configuration.ReplaceProcess(PagesTreeProcess, typeof(PageTreeValidationProcess));
        configuration.ReplaceProcess(MetaDataProcess, typeof(MetadataValidationProcess));
        configuration.ReplaceProcess(StreamProcess, typeof(StreamValidationProcess));
        configuration.ReplacePageProcess(PageProcess, typeof(SinglePageValidationProcess));
        configuration.ReplacePageProcess(ExtgstateProcess, typeof(ExtGStateValidationProcess));
        configuration.ReplacePageProcess(
            ShadingPatternProcess,
            typeof(ShadingPatternValidationProcess)
        );
        configuration.ReplacePageProcess(
            GraphicProcess,
            typeof(GraphicObjectPageValidationProcess)
        );
        configuration.ReplacePageProcess(
            TilingPatternProcess,
            typeof(TilingPatternValidationProcess)
        );
        configuration.ReplacePageProcess(ResourcesProcess, typeof(ResourcesValidationProcess));
        configuration.ReplacePageProcess(FontProcess, typeof(FontValidationProcess));
        configuration.ReplacePageProcess(ActionsProcess, typeof(ActionsValidationProcess));
        configuration.ReplacePageProcess(AnnotationsProcess, typeof(AnnotationValidationProcess));
        configuration.ReplacePageProcess(DestinationProcess, typeof(DestinationValidationProcess));
        configuration.actionFact = new ActionManagerFactory();
        configuration.annotFact = new PDFAbAnnotationFactory();
        configuration.colorSpaceHelperFact = new ColorSpaceHelperFactory();
        return configuration;
    }

    public virtual ICollection<string> ProcessNames => JavaCompat.MapKeySet(this.processes);

    public virtual IValidationProcess GetInstanceOfProcess(string processName) {
        Type clazz = null;
        if (JavaCompat.MapContainsKey(this.processes, processName)) {
            clazz = JavaCompat.MapGet(this.processes, processName);
        } else {
            if (JavaCompat.MapContainsKey(this.innerProcesses, processName)) {
                clazz = JavaCompat.MapGet(this.innerProcesses, processName);
            } else {
                if (this.errorOnMissingProcess) {
                    throw new MissingValidationProcessException(processName);
                } else {
                    return new EmptyValidationProcess();
                }
            }
        }
        try {
            return JavaCompat.ConstructorInvoke<IValidationProcess>(
                JavaCompat.ClassGetDeclaredConstructor(clazz)
            );
        } catch (Exception e)
            when (e
                    is MemberAccessException
                        or MissingMethodException
                        or SecurityException
                        or ArgumentException
                        or TargetInvocationException
            ) {
            throw new ValidationException($"{processName} can't be created", e);
        }
    }

    public virtual void ReplaceProcess(string processName, Type process) {
        if (process == null) {
            RemoveProcess(processName);
        } else {
            this.processes[processName] = process;
        }
    }

    public virtual void RemoveProcess(string processName) {
        JavaCompat.MapRemove(this.processes, processName);
    }

    public virtual ICollection<string> PageValidationProcessNames =>
        JavaCompat.MapKeySet(this.innerProcesses);

    public virtual void ReplacePageProcess(string processName, Type process) {
        if (process == null) {
            RemovePageProcess(processName);
        } else {
            this.innerProcesses[processName] = process;
        }
    }

    public virtual void RemovePageProcess(string processName) {
        JavaCompat.MapRemove(this.innerProcesses, processName);
    }

    public virtual bool IsErrorOnMissingProcess {
        get => this.errorOnMissingProcess;
        set => this.errorOnMissingProcess = value;
    }

    public virtual bool IsLazyValidation {
        get => this.lazyValidation;
        set => this.lazyValidation = value;
    }

    public virtual AnnotationValidatorFactory AnnotFact {
        get => this.annotFact;
        set => this.annotFact = value;
    }

    public virtual ActionManagerFactory ActionFact {
        get => this.actionFact;
        set => this.actionFact = value;
    }

    public virtual ColorSpaceHelperFactory ColorSpaceHelperFact {
        get => this.colorSpaceHelperFact;
        set => this.colorSpaceHelperFact = value;
    }

    public virtual int MaxErrors {
        get => this.maxErrors;
        set => this.maxErrors = value;
    }
}
