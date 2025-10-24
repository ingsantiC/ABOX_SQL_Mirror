namespace Adapting.Document.Services.CodeGenerators.DocumentGenerators.XmlSerialization
{
    using System;
    using System.Xml.Serialization;

    [Serializable]
    public class DocumentTypeNode
    {
        [XmlAttribute("code")]
        public string Code { get; set; }

        [XmlText]
        public string Value { get; set; }

        [XmlElement("initialNumber")]
        public string InitialNumber { get; set; }

        [XmlElement("numberOfDigits")]
        public string NumberOfDigits { get; set; }
    }
}
