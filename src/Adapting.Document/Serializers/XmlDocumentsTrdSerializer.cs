namespace Adapting.Document.Serializers
{

    using System.Xml.Serialization;
    using Common.Serializers;
    using System;
    using System.Collections.Generic;


    /// <summary>
    /// Representa un conjunto de documentos para importarlos
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlDocumentsTrdSerializer
    {
        [XmlArray("trdpermission")]
        [XmlArrayItem("entity")]
        public List<XmlDocumentTrdAttributeSerializer> Documents { get; set; }
    }

    [Serializable]
    public class XmlDocumentTrdAttributeSerializer
    {
        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("ValueInitial")]
        public string ValueInitial { get; set; }

        [XmlElement("RecalculatePermission")]
        public string RecalculatePermission { get; set; }

        [XmlElement("Parent")]
        public string Parent { get; set; }


        [XmlElement("EntityType")]
        public string EntityType { get; set; }


        [XmlArray("metadatas")]
        [XmlArrayItem("Metadata")]
        public List<string> Metadatas { get; set; }
    }

    
}
