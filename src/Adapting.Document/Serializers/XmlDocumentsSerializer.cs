namespace Adapting.Document.Serializers
{

    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// Representa un conjunto de documentos para importarlos
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlDocumentsSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("document")]
        public List<XmlDocumentSerializer> Documents { get; set; }
    }
}
