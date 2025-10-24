using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml.Serialization;
using Adapting.Document.Domain;
using Adapting.Common.Culture;

namespace Adapting.Document.Serializers
{
    /// <summary>
    /// Representa un conjunto de tipos documentales para importar
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlCaseFolderElementsSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("casefolderelement")]
        public List<XmlCaseFolderElementSerializer> CaseFolderElements { get; set; }
    }

    [Serializable]
    public class XmlCaseFolderElementSerializer
    {
        /// <summary>
        /// Gets or sets Code.
        /// </summary>
        [XmlElement("Code")]
        public string Code { get; set; }

        /// <summary>
        /// Sets Code.
        /// </summary>
        [XmlElement("NewCode")]
        public string NewCode { get; set; }

        /// <summary>
        /// Gets or sets Name.
        /// </summary>
        [XmlElement("Name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets Description.
        /// </summary>
        [XmlElement("Description", IsNullable = true)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets Mandatory.
        /// </summary>
        [XmlElement("Mandatory", IsNullable = true)]
        public string Mandatory { get; set; }

        /// <summary>
        /// Gets or sets Position.
        /// </summary>
        [XmlElement("Position", IsNullable = true)]
        public string Position { get; set; }

        /// <summary>
        /// Gets or sets Cardinality.
        /// </summary>
        [XmlElement("Cardinality", IsNullable = true)]
        public string Cardinality { get; set; }

        /// <summary>
        /// Gets or sets Prerequisite.
        /// </summary>
        [XmlElement("Prerequisite", IsNullable = true)]
        public string Prerequisite { get; set; }

        /// <summary>
        /// Gets or sets DocumentType.
        /// </summary>
        [XmlElement("DocumentType")]
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets or sets CaseFolderType.
        /// </summary>
        [XmlElement("CaseFolderType")]
        public string CaseFolderType { get; set; }
        /// <summary>
        /// Gets or sets HideRoles.
        /// </summary>
        [XmlElement("HideRoles")]
        public string HideRoles { get; set; }

        /// <summary>
        /// Obtiene el hueco a partir de las propiedades de la serialización
        /// </summary>
        /// <returns>A CaseFolderElement</returns>        
        public CaseFolderElement GetCaseFolderElement()
        {
            return new CaseFolderElement
            {
                Code = this.Code,
                Description = this.Description,
                Name = this.Name
            };
        }
    }
}