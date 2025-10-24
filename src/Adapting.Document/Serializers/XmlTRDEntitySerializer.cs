using System;
using System.Xml.Serialization;

namespace Adapting.Document.Serializers
{
    [Serializable]
    public class XmlTRDEntitySerializer
    {
        [XmlElement("type")]
        public string Type { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("code")]
        public string Code { get; set; }
        [XmlElement("parent")]
        public string Parent { get; set; }

        [XmlElement("AG")]
        public int? AG { get; set; }
        [XmlElement("AC")]
        public int? AC { get; set; }
        [XmlElement("F")]
        public bool? F { get; set; }
        [XmlElement("EL")]
        public bool? EL { get; set; }
        [XmlElement("CT")]
        public bool? CT { get; set; }
        [XmlElement("E")]
        public bool? E { get; set; }
        [XmlElement("S")]
        public bool? S { get; set; }
        [XmlElement("MD")]
        public bool? MD { get; set; }
        [XmlElement("PROCED")]
        public string Proced { get; set; }
    }
}
