// Mechanically translated from: org/apache/pdfbox/preflight/font/Type3FontValidator.java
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
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.PdModel.Font;
using DripSharp.PdfCarton.PdModel.Font.Encodings;
using DripSharp.PdfCarton.Preflight.Content;
using DripSharp.PdfCarton.Preflight.Font.Container;
using DripSharp.PdfCarton.Preflight.Font.Util;
using DripSharp.PdfCarton.Preflight.Utils;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Preflight.Font;

public class Type3FontValidator : FontValidator<Type3Container> {
    protected internal readonly PDType3Font Font = null;

    protected internal readonly COSDictionary FontDictionary = null;

    public Type3FontValidator(PreflightContext context, PDType3Font font)
        : base(context, font.COSObject, new Type3Container(font)) {
        this.FontDictionary = font.COSObject;
        this.Font = font;
    }

    public override void Validate() {
        CheckMandatoryField();
        CheckFontBBox();
        CheckFontMatrix();
        CheckEncoding();
        CheckResources();
        CheckCharProcsAndMetrics();
        CheckToUnicode();
    }

    protected internal virtual void CheckMandatoryField() {
        var areFieldsPResent = this.FontDictionary.ContainsKey(COSName.FontBbox);
        areFieldsPResent &= this.FontDictionary.ContainsKey(COSName.FontMatrix);
        areFieldsPResent &= this.FontDictionary.ContainsKey(COSName.CharProcs);
        areFieldsPResent &= this.FontDictionary.ContainsKey(COSName.Encoding);
        areFieldsPResent &= this.FontDictionary.ContainsKey(COSName.FirstChar);
        areFieldsPResent &= this.FontDictionary.ContainsKey(COSName.LastChar);
        areFieldsPResent &= this.FontDictionary.ContainsKey(COSName.Widths);
        if (!areFieldsPResent) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsDictionaryInvalid,
                    $"{this.Font.Name}: Some required fields are missing from the Font dictionary."
                )
            );
        }
    }

    void CheckFontBBox() {
        var fontBBox = this.FontDictionary.GetDictionaryObject(COSName.FontBbox);
        if (fontBBox is not COSArray) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsDictionaryInvalid,
                    $"{this.Font.Name}: The FontBBox element isn't an array"
                )
            );
            return;
        }
        var bbox = (COSArray)fontBBox;
        if (bbox.Count != 4) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsDictionaryInvalid,
                    $"{this.Font.Name}: The FontBBox element is invalid"
                )
            );
            return;
        }
        for (int i = 0; i < 4; i++) {
            var elt = bbox.Get(i);
            if (!(elt is COSFloat || elt is COSInteger)) {
                this.fontContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsDictionaryInvalid,
                        $"{this.Font.Name}: An element of FontBBox isn't a number"
                    )
                );
                return;
            }
        }
    }

    void CheckFontMatrix() {
        var fontMatrix = this.FontDictionary.GetDictionaryObject(COSName.FontMatrix);
        if (fontMatrix is not COSArray) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsDictionaryInvalid,
                    $"{this.Font.Name}: The FontMatrix element isn't an array"
                )
            );
            return;
        }
        var matrix = (COSArray)fontMatrix;
        if (matrix.Count != 6) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsDictionaryInvalid,
                    $"{this.Font.Name}: The FontMatrix element is invalid"
                )
            );
            return;
        }
        for (int i = 0; i < 6; i++) {
            var elt = matrix.Get(i);
            if (!(elt is COSFloat || elt is COSInteger)) {
                this.fontContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsDictionaryInvalid,
                        $"{this.Font.Name}: An element of FontMatrix isn't a number"
                    )
                );
                return;
            }
        }
    }

    protected internal override void CheckEncoding() {
        var fontEncoding = this.FontDictionary.GetDictionaryObject(COSName.Encoding);
        if (fontEncoding is COSName) {
            CheckEncodingAsString(((COSName)fontEncoding).Value);
        } else {
            if (fontEncoding is COSDictionary) {
                CheckEncodingAsDictionary(this.FontDictionary);
            } else {
                this.fontContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsType3Damaged,
                        $"{this.Font.Name}: The Encoding entry doesn't have the right type"
                    )
                );
            }
        }
    }

    void CheckEncodingAsString(string enc) {
        var encodingInstance = Encoding.GetInstance(COSName.GetPDFName(enc));
        if (encodingInstance == null) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsType3Damaged,
                    $"The encoding '{enc}' doesn't exist"
                )
            );
        }
    }

    void CheckEncodingAsDictionary(COSDictionary encodingDictionary) {
        if (encodingDictionary.ContainsKey(COSName.BaseEncoding)) {
            CheckEncodingAsString(encodingDictionary.GetString(COSName.BaseEncoding));
        }
        var diff = encodingDictionary.GetDictionaryObject(COSName.Differences);
        if (diff != null) {
            if (diff is not COSArray) {
                this.fontContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsType3Damaged,
                        "The differences element of the encoding dictionary isn't an array"
                    )
                );
                return;
            }
            var diffArray = (COSArray)diff;
            for (int i = 0; i < diffArray.Count; ++i) {
                var item = diffArray.Get(i);
                if (!(item is COSInteger || item is COSName)) {
                    this.fontContainer.Push(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorFontsType3Damaged,
                            "Differences Array should contain COSInt or COSName, no other type"
                        )
                    );
                    return;
                }
            }
        }
    }

    void CheckCharProcsAndMetrics() {
        var widths = JavaCompat.CastList<float?>(GetWidths(this.Font));
        if (widths == null || widths.Count == 0) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsDictionaryInvalid,
                    $"{this.Font.Name}: The Widths array is unreachable"
                )
            );
            return;
        }
        var charProcs = this.FontDictionary.GetCOSDictionary(COSName.CharProcs);
        if (charProcs == null) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsDictionaryInvalid,
                    $"{this.Font.Name}: The CharProcs element isn't a dictionary"
                )
            );
            return;
        }
        var fc = this.Font.COSObject.GetInt(COSName.FirstChar, -1);
        var lc = this.Font.COSObject.GetInt(COSName.LastChar, -1);
        var expectedLength = lc - fc + 1;
        if (widths.Count != expectedLength) {
            this.fontContainer.Push(
                new ValidationResult.ValidationError(
                    PreflightConstants.ErrorFontsDictionaryInvalid,
                    $"{this.Font.Name}: The length of Widths array is invalid. Expected : \"{expectedLength}\" Current : \"{widths.Count}\""
                )
            );
            return;
        }
        for (int i = 0; i < expectedLength; i++) {
            var code = fc + i;
            var width = JavaCompat.UnboxObject<float>(widths[i]);
            var charProc = GetCharProc(code);
            if (charProc != null) {
                try {
                    var fontProgramWidth = GetWidthFromCharProc(charProc);
                    if (Math.Abs(width - fontProgramWidth) < 0.001F) {
                        this.fontContainer.MarkAsValid(code);
                    } else {
                        var glyphEx = new GlyphException(
                            PreflightConstants.ErrorFontsMetrics,
                            code,
                            $"{this.Font.Name}: The character with CID {code} should have a width equals to {JavaCompat.StringValueOf(width)}, but has {JavaCompat.StringValueOf(fontProgramWidth)}"
                        );
                        this.fontContainer.MarkAsInvalid(code, glyphEx);
                    }
                } catch (ContentStreamException e) {
                    this.Context.AddValidationError(
                        new ValidationResult.ValidationError(e.ErrorCode, e.Message, e)
                    );
                    return;
                } catch (PageLimitException e) {
                    // Other pages do not validate this font again. It is not known to be damaged.
                    this.fontContainer.Push(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorUnknownError,
                            $"{this.Font.Name}: {e.Message}",
                            e
                        )
                    );
                    throw;
                } catch (IOException e) {
                    this.fontContainer.Push(
                        new ValidationResult.ValidationError(
                            PreflightConstants.ErrorFontsType3Damaged,
                            $"{this.Font.Name}: The CharProcs references an element which can't be read",
                            e
                        )
                    );
                    return;
                }
            }
        }
    }

    public virtual IList<float?> GetWidths(PDFont font) {
        var array = (COSArray)font.COSObject.GetDictionaryObject(COSName.Widths);
        if (array != null) {
            return JavaCompat.CastList<float?>(array.ToCOSNumberFloatList());
        }
        return JavaCompat.CastList<float?>(Array.Empty<float>());
    }

    PDType3CharProc GetCharProc(int code) {
        var charProc = this.Font.GetCharProc(code);
        if (charProc == null) {
            var glyphEx = new GlyphException(
                PreflightConstants.ErrorFontsMetrics,
                code,
                $"{this.Font.Name}: The CharProcs \"{this.Font.Encoding.GetName(code)}\" doesn't exist"
            );
            this.fontContainer.MarkAsInvalid(code, glyphEx);
        }
        return charProc;
    }

    float GetWidthFromCharProc(PDType3CharProc charProc) {
        // Many character codes can have the same glyph.
        return base.Context.Memory.ValidateGlyph(charProc, () => ReadWidth(charProc));
    }

    float ReadWidth(PDType3CharProc charProc) {
        var vPath = base.Context.ValidationPath;
        var parser = new PreflightType3Stream(
            base.Context,
            vPath.GetClosestPathElement<PDPage>(typeof(PDPage)),
            charProc
        );
        parser.ShowType3Character(charProc);
        return parser.Width;
    }

    void CheckResources() {
        var resources = this.FontDictionary.GetDictionaryObject(COSName.Resources);
        if (resources != null) {
            if (resources is not COSDictionary) {
                this.fontContainer.Push(
                    new ValidationResult.ValidationError(
                        PreflightConstants.ErrorFontsDictionaryInvalid,
                        $"{this.Font.Name}: The Resources element isn't a dictionary"
                    )
                );
                return;
            }
            var dictionary = (COSDictionary)resources;
            ContextHelper.ValidateElement(
                base.Context,
                new PDResources(dictionary),
                PreflightConfiguration.ResourcesProcess
            );
            var dicFonts = dictionary.GetCOSDictionary(COSName.Font);
            if (dicFonts != null) {
                var keyList = dicFonts.KeySet();
                bool leftOut = false;
                foreach (var key in keyList) {
                    var xObjFont = dicFonts.GetCOSDictionary(key);
                    try {
                        var aFont = PDFontFactory.CreateFont(xObjFont);
                        var aContainer = this.Context.GetFontContainer(aFont.COSObject);
                        if (!aContainer.IsValid
                            && ++this.Context.InvalidFontsInType3Fonts
                                >= this.Context.Config.MaxErrors
                        ) {
                            // Fonts keep their errors apart from the others, so they share a limit.
                            if (!leftOut) {
                                leftOut = true;
                                this.fontContainer.Push(
                                    new ValidationResult.ValidationError(
                                        PreflightConstants.ErrorFontsType3Damaged,
                                        $"{this.Font.Name}: The Resources dictionary of type 3 font contains invalid fonts, the file has {this.Context.Config.MaxErrors} or more"
                                    )
                                );
                            }
                        } else if (!aContainer.IsValid) {
                            this.fontContainer.Push(
                                new ValidationResult.ValidationError(
                                    PreflightConstants.ErrorFontsType3Damaged,
                                    $"{this.Font.Name}: The Resources dictionary of type 3 font contains invalid font"
                                )
                            );
                        }
                    } catch (IOException e) {
                        base.Context.AddValidationError(
                            new ValidationResult.ValidationError(
                                PreflightConstants.ErrorFontsDamaged,
                                $"{this.Font.Name}: Unable to valid the Type3 : {e.Message}",
                                e
                            )
                        );
                    }
                }
            }
        }
    }
}
