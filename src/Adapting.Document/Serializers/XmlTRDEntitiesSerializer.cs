using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Adapting.Document.Serializers
{
    [Serializable]
    [XmlRoot("entities")]
    public class XmlTRDEntitiesSerializer
    {
        [XmlElement("entity")]
        public List<XmlTRDEntitySerializer> Value { get; set; }

        [XmlAttribute("separator")]
        public string Separator { get; set; }
    }
}
