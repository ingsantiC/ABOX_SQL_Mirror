using System;
using System.Xml.Serialization;

namespace Adapting.Document.Serializers
{
    [Serializable]
    [XmlRoot("config")]
    public class XmlConfigOfWebserviceSignature
    {
        [XmlElement("url")]
        public string UrlSignPdf { get; set; }
        [XmlElement("visible")]
        public bool? VisibleSignature { get; set; }
        [XmlElement("stamp")]
        public bool? WithStamp { get; set; }
        [XmlElement("ltv")]
        public bool? WithLTV { get; set; }

        [XmlElement("environment")]
        public bool? Environment { get; set; }

        [XmlElement("reason")]
        public string Reason { get; set; }

        [XmlElement("location")]
        public string Location { get; set; }

        [XmlElement("userws")]
        public string Userws { get; set; }// required

        [XmlElement("passwordws")]
        public string Passwordws { get; set; }// required

        [XmlElement("identifier")]
        public string Identifier { get; set; }// required

        [XmlElement("passwordcert")]
        public string PasswordCert { get; set; }// required

        [XmlElement("usertsa")]
        public string UserTSA { get; set; }

        [XmlElement("passwordtsa")]
        public string PasswordTSA { get; set; }
    }
}
