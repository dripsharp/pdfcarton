// Mechanically translated from: org/apache/pdfbox/preflight/process/BookmarkValidationProcess.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DripSharp.PdfCarton.Cos;
using DripSharp.PdfCarton.PdModel.Interactive.DocumentNavigation.Outline;
using DripSharp.PdfCarton.Preflight.Utils;

namespace DripSharp.PdfCarton.Preflight.Process;

public class BookmarkValidationProcess : AbstractProcess {
    // The level on which each item was first met. Items can be shared by any number of levels, so
    // validating them again each time could take exponential time.
    readonly Dictionary<COSDictionary, OutlineLevel> levelOfItem =
        new Dictionary<COSDictionary, OutlineLevel>();

    // The number of levels that are being validated now.
    int depth;

    /// <summary>What is known of the items that follow each other on a level.</summary>
    sealed class OutlineLevel {
        /// <summary>False while the items or their descendants are being validated.</summary>
        internal bool IsFinished { get; set; }

        internal bool IsValid { get; set; } = true;

        /// <summary>False if the items do not end, or were not followed to the end.</summary>
        internal bool HasEnd { get; set; }

        internal COSObject LastObject { get; set; }

        internal COSObject NextOfLast { get; set; }

        internal void EndLike(OutlineLevel other) {
            IsValid &= other.IsValid;
            HasEnd = other.HasEnd;
            LastObject = other.LastObject;
            NextOfLast = other.NextOfLast;
        }
    }

    public override void Validate(PreflightContext ctx) {
        this.levelOfItem.Clear();
        this.depth = 0;
        var catalog = ctx.Document.DocumentCatalog;
        if (catalog != null) {
            var outlineHierarchy = catalog.DocumentOutline;
            if (outlineHierarchy != null) {
                var dict = outlineHierarchy.COSObject;
                if (!CheckIndirectObjects(ctx, dict)) {
                    return;
                }
                var firstObj = ToCOSObject(dict.GetItem(COSName.First));
                var lastObj = ToCOSObject(dict.GetItem(COSName.Last));
                if (!IsCountEntryPresent(dict)
                    && (outlineHierarchy.FirstChild != null || outlineHierarchy.LastChild != null)
                ) {
                    AddValidationError(
                        ctx,
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid,
                            "Outline Hierarchy doesn't have Count entry"
                        )
                    );
                } else {
                    if (IsCountEntryPositive(dict)
                        && (outlineHierarchy.FirstChild == null
                            || outlineHierarchy.LastChild == null
                        )
                    ) {
                        AddValidationError(
                            ctx,
                            new ValidationResult.ValidationError(
                                PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid,
                                "Outline Hierarchy doesn't have First and/or Last entry(ies)"
                            )
                        );
                    } else {
                        ExploreOutlineLevel(ctx, outlineHierarchy.FirstChild, firstObj, lastObj);
                    }
                }
            }
        } else {
            ctx.AddValidationError(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxNocatalog,
                    "There is no /Catalog entry in the Document"
                )
            );
        }
    }

    bool IsCountEntryPresent(COSDictionary outline) {
        return outline.GetItem(COSName.Count) != null;
    }

    bool IsCountEntryPositive(COSDictionary outline) {
        var countBase = outline.GetDictionaryObject(COSName.Count);
        return countBase is COSInteger && ((COSInteger)countBase).IntValue > 0;
    }

    protected internal virtual bool ExploreOutlineLevel(
        PreflightContext ctx,
        PDOutlineItem inputItem,
        COSObject firstObj,
        COSObject lastObj
    ) {
        RuntimeHelpers.EnsureSufficientExecutionStack();
        if (inputItem == null) {
            return true;
        }
        bool result = true;
        if (inputItem.PreviousSibling != null) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid,
                    $"The value of /Prev of first object {firstObj} on a level is {inputItem.COSObject.GetItem(COSName.Prev)?.ShortText}, but shouldn't exist"
                )
            );
            result = false;
        }
        if (this.depth >= Nesting.Limit) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid,
                    Nesting.Message("Outline items")
                )
            );
            return false;
        }
        var level = new OutlineLevel();
        this.depth++;
        try {
            ExploreOutlineItems(ctx, inputItem, firstObj, level);
        } finally {
            this.depth--;
        }
        level.IsFinished = true;
        if (level.HasEnd && !object.Equals(level.LastObject, lastObj)) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid,
                    $"Last object on a level isn't the expected /Last: {lastObj}, but is {level.NextOfLast}"
                )
            );
            result = false;
        }
        return result && level.IsValid;
    }

    void ExploreOutlineItems(
        PreflightContext ctx,
        PDOutlineItem inputItem,
        COSObject firstObj,
        OutlineLevel level
    ) {
        var currentItem = inputItem;
        var currentObj = firstObj;
        ISet<COSObject> levelObjects = new HashSet<COSObject>();
        levelObjects.Add(firstObj);
        while (true) {
            if (this.levelOfItem.TryGetValue(currentItem.COSObject, out var known)) {
                if (known.IsFinished) {
                    // The errors from here on were reported then. Only the end can be wrong for this level.
                    level.EndLike(known);
                } else {
                    AddValidationError(
                        ctx,
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid,
                            $"Loop detected: {currentObj} is among its own descendants"
                        )
                    );
                    level.IsValid = false;
                }
                return;
            }
            this.levelOfItem[currentItem.COSObject] = level;
            var realPrevObject = currentObj;
            if (!ValidateItem(ctx, currentItem)) {
                level.IsValid = false;
            }
            var next = currentItem.COSObject.GetItem(COSName.Next);
            if (IsDirect(next)) {
                // ValidateItem has reported that the item has a direct entry.
                level.IsValid = false;
                return;
            }
            currentObj = ToCOSObject(next);
            if (levelObjects.Contains(currentObj)) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid,
                        $"Loop detected: /Next {currentObj} is already in the list"
                    )
                );
                level.IsValid = false;
                return;
            }
            if (realPrevObject == null) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid,
                        $"Outline object before {currentObj} is null"
                    )
                );
                level.IsValid = false;
                return;
            }
            levelObjects.Add(currentObj);
            currentItem = currentItem.NextSibling;
            if (currentItem == null) {
                level.HasEnd = true;
                level.LastObject = realPrevObject;
                level.NextOfLast = currentObj;
                return;
            }
            var prev = currentItem.COSObject.GetItem(COSName.Prev);
            // ValidateItem reports a direct entry when it gets to the item.
            var prevObject = IsDirect(prev) ? realPrevObject : ToCOSObject(prev);
            if (!object.Equals(realPrevObject, prevObject)) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid,
                        $"The value of /Prev at {currentObj} doesn't point to previous object {realPrevObject}, but to {prevObject}"
                    )
                );
                level.IsValid = false;
            }
        }
    }

    protected internal virtual bool ValidateItem(PreflightContext ctx, PDOutlineItem inputItem) {
        bool isValid = true;
        var dictionary = inputItem.COSObject;
        var dest = dictionary.GetItem(COSName.Dest);
        var action = dictionary.GetItem(COSName.A);
        if (!CheckIndirectObjects(ctx, dictionary)) {
            return false;
        }
        if (action != null && dest != null) {
            AddValidationError(
                ctx,
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid,
                    "Dest entry isn't permitted if the A entry is present"
                )
            );
            return false;
        } else {
            if (action != null) {
                ContextHelper.ValidateElement(
                    ctx,
                    dictionary,
                    PreflightConfiguration.ActionsProcess
                );
            } else {
                if (dest != null) {
                    ContextHelper.ValidateElement(
                        ctx,
                        dest,
                        PreflightConfiguration.DestinationProcess
                    );
                }
            }
        }
        var fChild = inputItem.FirstChild;
        if (fChild != null) {
            if (!IsCountEntryPresent(inputItem.COSObject)) {
                AddValidationError(
                    ctx,
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid,
                        "Outline item doesn't have Count entry but has at least one descendant"
                    )
                );
                isValid = false;
            } else {
                var firstObj = ToCOSObject(dictionary.GetItem(COSName.First));
                var lastObj = ToCOSObject(dictionary.GetItem(COSName.Last));
                if ((firstObj == null && lastObj != null) || (firstObj != null && lastObj == null)) {
                    AddValidationError(
                        ctx,
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid,
                            "/First and /Last are both required if there are outline entries"
                        )
                    );
                    isValid = false;
                }
                isValid = isValid && ExploreOutlineLevel(ctx, fChild, firstObj, lastObj);
            }
        }
        return isValid;
    }

    bool CheckIndirectObjects(PreflightContext ctx, COSDictionary dictionary) {
        if (!CheckIndirectObject(ctx, dictionary, COSName.Parent)) {
            return false;
        }
        if (!CheckIndirectObject(ctx, dictionary, COSName.Prev)) {
            return false;
        }
        if (!CheckIndirectObject(ctx, dictionary, COSName.Next)) {
            return false;
        }
        if (!CheckIndirectObject(ctx, dictionary, COSName.First)) {
            return false;
        }
        return CheckIndirectObject(ctx, dictionary, COSName.Last);
    }

    bool CheckIndirectObject(PreflightContext ctx, COSDictionary dictionary, COSName name) {
        var item = dictionary.GetItem(name);
        if (!IsDirect(item)) {
            return true;
        }
        AddValidationError(
            ctx,
            new ValidationResult.ValidationError(
                PreflightConstants.ErrorSyntaxTrailerOutlinesInvalid,
                $"/{name.Value} entry must be an indirect object"
            )
        );
        return false;
    }

    static bool IsDirect(COSBase item) => item is not (null or COSNull or COSObject);

    COSObject ToCOSObject(COSBase @base) {
        if (@base == null || @base is COSNull) {
            return null;
        }
        if (@base is not COSObject) {
            throw new ArgumentException(
                $"Parameter {@base.ShortText} should be null, COSNull or a COSObject"
            );
        }
        return (COSObject)@base;
    }
}
