using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Adapting.Document.Serializers
{
    [Serializable]
    [XmlRoot(ElementName = "foliation")]
    public class XmlFoliationSerializer
    {
        [XmlElement("content")]
        public List<Content> Contents { get; set; }
    }
    [Serializable]
    public class Content 
    {
        [XmlElement("Order")]
        public string Order { get; set; }

        [XmlElement("CasefolderId")]
        public string CasefolderId { get; set; }

        [XmlElement("CasefolderCode")]
        public string CasefolderCode { get; set; }

        [XmlElement("DateClassification")]
        public string DateClassification { get; set; }

        [XmlElement("Reference")]
        public string Reference { get; set; }

        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("DateCreated")]
        public string DateCreated { get; set; }

        [XmlElement("EntityTypeName")]
        public string EntityTypeName { get; set; }

        [XmlElement("EntityType")]
        public string EntityType { get; set; }

        [XmlElement("ContentId")]
        public string ContentId { get; set; }

        [XmlElement("Mark")]
        public string Mark { get; set; }

        [XmlElement("Function")]
        public string Function { get; set; }

        [XmlElement("PagesAuto")]
        public string PagesAuto { get; set; }

        [XmlElement("NumFolios")]
        public string NumFolios { get; set; }

        [XmlElement("StartPage")]
        public string StartPage { get; set; }

        [XmlElement("EndPage")]
        public string EndPage { get; set; }

        [XmlElement("Format")]
        public string Format { get; set; }

        [XmlElement("FileSize")]
        public string FileSize { get; set; }

        [XmlElement("Source")]
        public string Source { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("OfficialDate")]
        public string OfficialDate { get; set; }

        [XmlElement("RecordDateCreated")]
        public string RecordDateCreated { get; set; }

        [XmlElement("VersionLabel")]
        public string VersionLabel { get; set; }
    }
}
