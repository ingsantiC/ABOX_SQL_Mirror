using System;
using System.Xml.Serialization;

namespace Adapting.Document.Serializers
{
    [Serializable]
    [XmlRoot("root")]
    public class XmlTRDRootSerializer
    {
        [XmlElement("entities")]
        public XmlTRDEntitiesSerializer Entities { get; set; }
    }
}
