// SPDX-FileCopyrightText: Apache PDFBox contributors
// SPDX-License-Identifier: Apache-2.0

#nullable disable
using DripSharp.PdfCarton.PdModel;
using DripSharp.PdfCarton.Preflight.Exceptions;
using DripSharp.PdfCarton.Tests;
using DripSharp.PdfCarton.Xmp;
using DripSharp.PdfCarton.Xmp.Schema;
using DripSharp.Runtime;
using DripSharp.Testing;
using Xunit;

namespace DripSharp.PdfCarton.Preflight.Metadata;

public class TestSynchronizedMetadataValidation : System.IDisposable {
    protected internal PDDocument Doc = null;

    protected internal PDDocumentInformation Dico = null;

    protected internal XMPMetadata Metadata = null;

    protected internal string Title = null;

    protected internal string Author = null;

    protected internal string Subject = null;

    protected internal string Keywords = null;

    protected internal string Creator = null;

    protected internal string Producer = null;

    protected internal DateTimeOffset? CreationDate = null;

    protected internal DateTimeOffset? ModifyDate = null;

    protected internal static SynchronizedMetaDataValidation Sync = null;

    protected internal IList<ValidationResult.ValidationError> Ve = null;

    public TestSynchronizedMetadataValidation() {
        InitNewDocumentInformation();
    }

    public void Dispose() {
        CheckErrors();
    }

    internal static void InitSynchronizedMetadataValidation() {
        Sync = new SynchronizedMetaDataValidation();
    }

    internal virtual void InitNewDocumentInformation() {
        this.Doc = new PDDocument();
        this.Dico = this.Doc.DocumentInformation;
        this.Metadata = XMPMetadata.CreateXMPMetadata();
    }

    [Fact]
    public void TestNullDocument() {
        JavaAssertions.Throws<ValidationException>(
            () => {
                Sync.ValidateMetadataSynchronization((PDDocument)null, this.Metadata);
            },
            null
        );
    }

    [Fact]
    public void TestNullMetaData() {
        JavaAssertions.Throws<ValidationException>(
            () => {
                Sync.ValidateMetadataSynchronization(this.Doc, (XMPMetadata)null);
            },
            null
        );
    }

    [Fact]
    public void TestDocumentWithoutInformation() {
        try {
            this.Ve = Sync.ValidateMetadataSynchronization(this.Doc, this.Metadata);
            JavaAssertions.Equal(0, this.Ve.Count, null);
        } catch (ValidationException e) {
            throw new Exception(Support.TestPath("preflight", e.Message));
        }
    }

    [Fact]
    public void TestEmptyXMP() {
        InitValues();
        this.Dico.Title = Support.TestPath("preflight", this.Title);
        this.Dico.Author = Support.TestPath("preflight", this.Author);
        this.Dico.Subject = Support.TestPath("preflight", this.Subject);
        this.Dico.Keywords = Support.TestPath("preflight", this.Keywords);
        this.Dico.Creator = Support.TestPath("preflight", this.Creator);
        this.Dico.Producer = Support.TestPath("preflight", this.Producer);
        this.Dico.CreationDate = this.CreationDate;
        this.Dico.ModificationDate = this.ModifyDate;
        try {
            this.Ve = Sync.ValidateMetadataSynchronization(this.Doc, this.Metadata);
            foreach (var valid in this.Ve) {
                JavaAssertions.Equal(
                    PreflightConstants.ErrorMetadataMismatch,
                    valid.ErrorCode,
                    null
                );
            }
        } catch (ValidationException e) {
            throw new Exception(Support.TestPath("preflight", e.Message));
        }
    }

    [Fact]
    public void TestEmptyXMPSchemas() {
        InitValues();
        this.Metadata.CreateAndAddDublinCoreSchema();
        this.Metadata.CreateAndAddAdobePDFSchema();
        this.Metadata.CreateAndAddXMPBasicSchema();
        this.Dico.Title = Support.TestPath("preflight", this.Title);
        this.Dico.Author = Support.TestPath("preflight", this.Author);
        this.Dico.Subject = Support.TestPath("preflight", this.Subject);
        this.Dico.Keywords = Support.TestPath("preflight", this.Keywords);
        this.Dico.Creator = Support.TestPath("preflight", this.Creator);
        this.Dico.Producer = Support.TestPath("preflight", this.Producer);
        this.Dico.CreationDate = this.CreationDate;
        this.Dico.ModificationDate = this.ModifyDate;
        try {
            this.Ve = Sync.ValidateMetadataSynchronization(this.Doc, this.Metadata);
            JavaAssertions.Equal(8, this.Ve.Count, null);
        } catch (ValidationException e) {
            throw new Exception(Support.TestPath("preflight", e.Message));
        }
    }

    [Fact]
    public void TestNullArrayValue() {
        var dc = this.Metadata.CreateAndAddDublinCoreSchema();
        this.Dico.Author = "dicoAuthor";
        JavaAssertions.Throws<ArgumentException>(
            () => {
                dc.AddCreator((string)null);
            },
            null
        );
        this.Dico.Subject = "dicoSubj";
        JavaAssertions.Throws<ArgumentException>(
            () => {
                dc.AddSubject((string)null);
            },
            null
        );
        try {
            this.Ve = Sync.ValidateMetadataSynchronization(this.Doc, this.Metadata);
            JavaAssertions.Equal(2, this.Ve.Count, null);
        } catch (ValidationException e) {
            throw new Exception(Support.TestPath("preflight", e.Message));
        }
    }

    [Fact]
    public void TestBadSizeOfArrays() {
        var dc = this.Metadata.CreateAndAddDublinCoreSchema();
        var pdf = this.Metadata.CreateAndAddAdobePDFSchema();
        var xmp = this.Metadata.CreateAndAddXMPBasicSchema();
        this.Dico.Title = "dicoTitle";
        dc.SetTitle("x-default", "XMPTitle");
        this.Dico.Author = "dicoAuthor";
        dc.AddCreator("XMPAuthor");
        dc.AddCreator("2ndCreator");
        this.Dico.Subject = "dicoSubj";
        dc.AddSubject("XMPSubj");
        dc.AddSubject("2ndSubj");
        this.Dico.Keywords = "DicoKeywords";
        pdf.Keywords = "XMPkeywords";
        this.Dico.Creator = "DicoCreator";
        xmp.CreatorTool = "XMPCreator";
        this.Dico.Producer = "DicoProducer";
        pdf.Producer = "XMPProducer";
        this.Dico.CreationDate = DateTimeOffset.Now;
        DateTimeOffset? XMPCreate = Support.GregorianCalendar(2008, 11, 5);
        xmp.CreateDate = XMPCreate;
        this.Dico.ModificationDate = DateTimeOffset.Now;
        DateTimeOffset? XMPModify = Support.GregorianCalendar(2009, 10, 15);
        xmp.ModifyDate = XMPModify;
        try {
            this.Ve = Sync.ValidateMetadataSynchronization(this.Doc, this.Metadata);
            JavaAssertions.Equal(8, this.Ve.Count, null);
        } catch (ValidationException e) {
            throw new Exception(Support.TestPath("preflight", e.Message));
        }
    }

    [Fact]
    public void TestAllInfoUnsynchronized() {
        var dc = this.Metadata.CreateAndAddDublinCoreSchema();
        var pdf = this.Metadata.CreateAndAddAdobePDFSchema();
        var xmp = this.Metadata.CreateAndAddXMPBasicSchema();
        this.Dico.Title = "dicoTitle";
        dc.SetTitle("x-default", "XMPTitle");
        this.Dico.Author = "dicoAuthor";
        dc.AddCreator("XMPAuthor");
        this.Dico.Subject = "dicoSubj";
        dc.AddSubject("XMPSubj");
        this.Dico.Keywords = "DicoKeywords";
        pdf.Keywords = "XMPkeywords";
        this.Dico.Creator = "DicoCreator";
        xmp.CreatorTool = "XMPCreator";
        this.Dico.Producer = "DicoProducer";
        pdf.Producer = "XMPProducer";
        this.Dico.CreationDate = DateTimeOffset.Now;
        DateTimeOffset? XMPCreate = Support.GregorianCalendar(2008, 11, 5);
        xmp.CreateDate = XMPCreate;
        this.Dico.ModificationDate = DateTimeOffset.Now;
        DateTimeOffset? XMPModify = Support.GregorianCalendar(2009, 10, 15);
        xmp.ModifyDate = XMPModify;
        try {
            this.Ve = Sync.ValidateMetadataSynchronization(this.Doc, this.Metadata);
            JavaAssertions.Equal(8, this.Ve.Count, null);
        } catch (ValidationException e) {
            throw new Exception(Support.TestPath("preflight", e.Message));
        }
    }

    [Fact]
    public void TestAllInfoSynchronized() {
        InitValues();
        var dc = this.Metadata.CreateAndAddDublinCoreSchema();
        var xmp = this.Metadata.CreateAndAddXMPBasicSchema();
        var pdf = this.Metadata.CreateAndAddAdobePDFSchema();
        this.Dico.Title = Support.TestPath("preflight", this.Title);
        dc.SetTitle("x-default", Support.TestPath("preflight", this.Title));
        this.Dico.Author = Support.TestPath("preflight", this.Author);
        dc.AddCreator(Support.TestPath("preflight", this.Author));
        this.Dico.Subject = Support.TestPath("preflight", this.Subject);
        dc.AddDescription("x-default", Support.TestPath("preflight", this.Subject));
        this.Dico.Keywords = Support.TestPath("preflight", this.Keywords);
        pdf.Keywords = Support.TestPath("preflight", this.Keywords);
        this.Dico.Creator = Support.TestPath("preflight", this.Creator);
        xmp.CreatorTool = Support.TestPath("preflight", this.Creator);
        this.Dico.Producer = Support.TestPath("preflight", this.Producer);
        pdf.Producer = Support.TestPath("preflight", this.Producer);
        this.Dico.CreationDate = this.CreationDate;
        xmp.CreateDate = this.CreationDate;
        this.Dico.ModificationDate = this.ModifyDate;
        xmp.ModifyDate = this.ModifyDate;
        try {
            this.Ve = Sync.ValidateMetadataSynchronization(this.Doc, this.Metadata);
            JavaAssertions.Equal(0, this.Ve.Count, null);
        } catch (ValidationException e) {
            throw new Exception(Support.TestPath("preflight", e.Message));
        }
    }

    [Fact]
    public void CheckSchemaAccessException() {
        var cause = JavaCompat.NewThrowable();
        JavaAssertions.Same(
            cause,
            JavaCompat.GetCause(Sync.SchemaAccessException("test", cause)),
            null
        );
    }

    [Fact]
    public void TestBadPrefixSchemas() {
        InitValues();
        var dc = new DublinCoreSchema(this.Metadata, "dctest");
        this.Metadata.AddSchema(dc);
        var xmp = new XMPBasicSchema(this.Metadata, "xmptest");
        this.Metadata.AddSchema(xmp);
        var pdf = new AdobePDFSchema(this.Metadata, "pdftest");
        this.Metadata.AddSchema(pdf);
        this.Dico.Title = Support.TestPath("preflight", this.Title);
        dc.SetTitle("x-default", Support.TestPath("preflight", this.Title));
        this.Dico.Author = Support.TestPath("preflight", this.Author);
        dc.AddCreator(Support.TestPath("preflight", this.Author));
        this.Dico.Subject = Support.TestPath("preflight", this.Subject);
        dc.AddDescription("x-default", Support.TestPath("preflight", this.Subject));
        this.Dico.Keywords = Support.TestPath("preflight", this.Keywords);
        pdf.Keywords = Support.TestPath("preflight", this.Keywords);
        this.Dico.Creator = Support.TestPath("preflight", this.Creator);
        xmp.CreatorTool = Support.TestPath("preflight", this.Creator);
        this.Dico.Producer = Support.TestPath("preflight", this.Producer);
        pdf.Producer = Support.TestPath("preflight", this.Producer);
        this.Dico.CreationDate = this.CreationDate;
        xmp.CreateDate = this.CreationDate;
        this.Dico.ModificationDate = this.ModifyDate;
        xmp.ModifyDate = this.ModifyDate;
        try {
            this.Ve = Sync.ValidateMetadataSynchronization(this.Doc, this.Metadata);
            foreach (var valid in this.Ve) {
                JavaAssertions.Equal(
                    PreflightConstants.ErrorMetadataWrongNsPrefix,
                    valid.ErrorCode,
                    null
                );
            }
        } catch (ValidationException e) {
            throw new Exception(Support.TestPath("preflight", e.Message));
        }
    }

    [Fact]
    public void TestdoublePrefixSchemas() {
        InitValues();
        var dc = this.Metadata.CreateAndAddDublinCoreSchema();
        var dc2 = new DublinCoreSchema(this.Metadata, "dctest");
        this.Metadata.AddSchema(dc2);
        var xmp = this.Metadata.CreateAndAddXMPBasicSchema();
        var xmp2 = new XMPBasicSchema(this.Metadata, "xmptest");
        this.Metadata.AddSchema(xmp2);
        var pdf = this.Metadata.CreateAndAddAdobePDFSchema();
        var pdf2 = new AdobePDFSchema(this.Metadata, "pdftest");
        this.Metadata.AddSchema(pdf2);
        dc2.Coverage = "tmpcover";
        xmp2.CreatorTool = "tmpcreator";
        pdf2.Keywords = "tmpkeys";
        this.Dico.Title = Support.TestPath("preflight", this.Title);
        dc.SetTitle("x-default", Support.TestPath("preflight", this.Title));
        this.Dico.Author = Support.TestPath("preflight", this.Author);
        dc.AddCreator(Support.TestPath("preflight", this.Author));
        this.Dico.Subject = Support.TestPath("preflight", this.Subject);
        dc.AddDescription("x-default", Support.TestPath("preflight", this.Subject));
        this.Dico.Keywords = Support.TestPath("preflight", this.Keywords);
        pdf.Keywords = Support.TestPath("preflight", this.Keywords);
        this.Dico.Creator = Support.TestPath("preflight", this.Creator);
        xmp.CreatorTool = Support.TestPath("preflight", this.Creator);
        this.Dico.Producer = Support.TestPath("preflight", this.Producer);
        pdf.Producer = Support.TestPath("preflight", this.Producer);
        this.Dico.CreationDate = this.CreationDate;
        xmp.CreateDate = this.CreationDate;
        this.Dico.ModificationDate = this.ModifyDate;
        xmp.ModifyDate = this.ModifyDate;
        try {
            this.Ve = Sync.ValidateMetadataSynchronization(this.Doc, this.Metadata);
            JavaAssertions.True(this.Ve.Count == 0, null);
        } catch (ValidationException e) {
            throw new Exception(Support.TestPath("preflight", e.Message));
        }
    }

    [Fact]
    public void TestPDFBox4292() {
        InitValues();
        var cal1 = Util.DateConverter.ToCalendar("20180817115837+02'00'");
        var cal2 =
            Xmp.DateConverter.ToCalendar(Support.TestPath("preflight", "2018-08-17T09:58:37Z"));
        var xmp = this.Metadata.CreateAndAddXMPBasicSchema();
        this.Dico.CreationDate = cal1;
        xmp.CreateDate = cal2;
        this.Dico.ModificationDate = cal1;
        xmp.ModifyDate = cal2;
        try {
            this.Ve = Sync.ValidateMetadataSynchronization(this.Doc, this.Metadata);
            JavaAssertions.Equal(0, this.Ve.Count, null);
        } catch (ValidationException e) {
            throw new Exception(Support.TestPath("preflight", e.Message));
        }
    }

    public virtual void CheckErrors() {
        try {
            this.Doc.Dispose();
        } catch (IOException) {
            throw new Exception("Error while closing PDF Document");
        }
    }

    void InitValues() {
        this.Title = "TITLE";
        this.Author = "AUTHOR(S)";
        this.Subject = "SUBJECTS";
        this.Keywords = "KEYWORD(S)";
        this.Creator = "CREATOR";
        this.Producer = "PRODUCER";
        this.CreationDate = DateTimeOffset.Now;
        this.ModifyDate = DateTimeOffset.Now;
        this.CreationDate = JavaCompat.CalendarSet(this.CreationDate, 14, 0);
        this.ModifyDate = JavaCompat.CalendarSet(this.ModifyDate, 14, 0);
    }

    static TestSynchronizedMetadataValidation() {
        InitSynchronizedMetadataValidation();
    }
}
