using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Adapting.Core.Serializers
{
    /// <summary>
    /// Representa un conjunto de File para importarlos
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlFilesSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("file")]
        public List<XmlFileSerializer> File { get; set; }
    }

    /// <summary>
    /// Representa las propiedades básicas del File para importaciones
    /// </summary>
    [Serializable]
    public class XmlFileSerializer
    {
        [XmlElement("Id")]
        public Guid Id { get; set; }

        [XmlElement("Name")]
        public string Name { get; set; }

        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("Description")]
        public string Description { get; set; }

        [XmlElement("MimeType")]
        public string MimeType { get; set; }

        [XmlElement("RepositoryName")]
        public string RepositoryName { get; set; }

        [XmlElement("Size")]
        public string Size { get; set; }

        [XmlElement("Path")]
        public string Path { get; set; }
    }
}
