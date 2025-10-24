namespace Adapting.Document.Services.CodeGenerators.DocumentGenerators.XmlSerialization
{
    using System;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    [Serializable]
    public class XmlCodeGeneratorRule
    {
        /// <summary>
        /// Nombre de la regla, existen 5 tipos: constant, dateTime, incrementalNumber, mode y documentType
        /// </summary>
        [XmlAttribute("name")]
        public string Name { get; set; }

        [XmlText]
        public string Value { get; set; }

        [XmlArray("documentTypes")]
        [XmlArrayItem("documentType")]
        public List<DocumentTypeNode> DocumentTypes { get; set; }

        [XmlElement("inputMode")]
        public string InputMode { get; set; }

        [XmlElement("outputMode")]
        public string OutputMode { get; set; }

        [XmlElement("normalMode")]
        public string NormalMode { get; set; }

        public XmlCodeGeneratorRule()
        {
            DocumentTypes = new List<DocumentTypeNode>();
        }
    }
}

