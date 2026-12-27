// Mechanically translated from: org/apache/xmpbox/schema/XMPBasicJobTicketSchema.java
// Upstream repository: https://github.com/apache/pdfbox.git
// Upstream revision: 9286e47d89d6877005c9d2d0f2fd38793a62519a
// Translator: DripSharp 0.1.0
// IMPORTANT: This mechanically translated derivative has been changed from the upstream source.
// Applicable upstream notices: see NOTICE.txt.
#nullable disable
using System.Collections.Generic;
using DripSharp.PdfCarton.Xmp.Types;
using DripSharp.Runtime;

namespace DripSharp.PdfCarton.Xmp.Schema;

[StructuredType("http://ns.adobe.com/xap/1.0/bj/", "xmpBJ")]
public class XMPBasicJobTicketSchema : XMPSchema {
    [PropertyType(XmpType.Job, Cardinality.Bag)]
    public const string JobRefKey = "JobRef";

    ArrayProperty bagJobs = null;

    public XMPBasicJobTicketSchema(XMPMetadata metadata) : this(metadata, (string)null) { }

    public XMPBasicJobTicketSchema(XMPMetadata metadata, string ownPrefix)
        : base(metadata, ownPrefix) { }

    public virtual void AddJob(string id, string name, string url) {
        AddJob(id, name, url, (string)null);
    }

    public virtual void AddJob(string id, string name, string url, string fieldPrefix) {
        if (this.bagJobs != null && fieldPrefix == null) {
            var first = (JobType)this.bagJobs.AllProperties[0];
            if (first.Prefix != null) {
                fieldPrefix = first.Prefix;
            }
        }
        var job = new JobType(Metadata, fieldPrefix);
        job.Id = id;
        job.Name = name;
        job.Url = url;
        AddJob(job);
    }

    public virtual void AddJob(JobType job) {
        var prefix = GetNamespacePrefix(job.Namespace);
        if (prefix != null) {
            job.SetPrefix(prefix);
            if (this.bagJobs != null) {
                foreach (var field in this.bagJobs.AllProperties) {
                    ((JobType)field).SetPrefix(prefix);
                }
            }
        } else {
            AddNamespace(job.Namespace, job.Prefix);
        }
        if (this.bagJobs == null) {
            this.bagJobs = CreateArrayProperty(JobRefKey, Cardinality.Bag);
            AddProperty(this.bagJobs);
        }
        this.bagJobs.Container.AddProperty(job);
    }

    public virtual IList<JobType> GetJobs() {
        var tmp = GetUnqualifiedArrayList(JobRefKey);
        if (tmp != null) {
            IList<JobType> layers = new List<JobType>();
            foreach (var abstractField in tmp) {
                if (abstractField is JobType) {
                    layers.Add((JobType)abstractField);
                } else {
                    throw new BadFieldValueException(
                        $"Job expected and {JavaCompat.ClassName(((object)abstractField).GetType(),
            "DripSharp.PdfCarton.Xmp", "org.apache.xmpbox")} found."
                    );
                }
            }
            return layers;
        }
        return null;
    }
}
