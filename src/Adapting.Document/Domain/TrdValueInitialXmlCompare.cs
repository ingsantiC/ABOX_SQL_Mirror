using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.Domain
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

   
    [XmlRoot("trd")]
    public class TrdValueInitial
    {
        [XmlElement("casefolder")]
        public CaseFolderValueInitial CaseFolder { get; set; }

        [XmlElement("document")]
        public DocumentValueInitial Document { get; set; }

        [XmlElement("folder")]
        public FolderValueInitial Folder { get; set; }

        [XmlElement("service")]
        public ServiceValueInitial Service { get; set; }
    }

    public class CaseFolderValueInitial
    {
        [XmlElement("metadata")]
        public List<MetadataValueInitial> MetadataList { get; set; }
    }

    public class DocumentValueInitial
    {
        [XmlElement("metadata")]
        public List<MetadataValueInitial> MetadataList { get; set; }
    }

    public class FolderValueInitial
    {
        [XmlElement("metadata")]
        public List<MetadataValueInitial> MetadataList { get; set; }
    }

    public class ServiceValueInitial
    {
        [XmlElement("metadata")]
        public List<MetadataValueInitial> MetadataList { get; set; }
    }

    public class MetadataValueInitial
    {
        [XmlAttribute("code")]
        public string Code { get; set; }

        [XmlAttribute("type")]
        public string Type { get; set; }

        [XmlElement("type")]
        public List<TypeCodeValueInitial> TypeCodes { get; set; }

        [XmlElement("folder")]
        public List<FolderCodeValueInitial> FolderCodes { get; set; }

        [XmlElement("lastDefaultValue")]
        public string LastDefaultValue { get; set; }
    }

    public class TypeCodeValueInitial
    {
        [XmlAttribute("code")]
        public string Code { get; set; }

        [XmlText]
        public string Value { get; set; }
    }

    public class FolderCodeValueInitial
    {
        [XmlAttribute("code")]
        public string Code { get; set; }

        [XmlText]
        public string Value { get; set; }
    }
}
