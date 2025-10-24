using System;

namespace Adapting.Document.Serializers
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [Serializable]
    [XmlRoot("xml")]
    public class XmlDocumentsCompressSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("document")]
        public List<XmlDocumentCompressSerializer> Documents { get; set; }
    }

    [Serializable]
    [XmlRoot("xml")]
    public class XmlCodeDocumentsSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("codeDocument")]
        public List<string> CodeDocuments { get; set; }
    }
}
