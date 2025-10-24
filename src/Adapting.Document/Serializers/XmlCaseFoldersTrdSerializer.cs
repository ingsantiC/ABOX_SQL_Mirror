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
    public class XmlCaseFoldersTrdSerializer
    {
        [XmlArray("trdpermission")]
        [XmlArrayItem("entity")]
        public List<XmlCaseFolderTrdAttributeSerializer> CaseFolders { get; set; }
    }

    [Serializable]
    public class XmlCaseFolderTrdAttributeSerializer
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
