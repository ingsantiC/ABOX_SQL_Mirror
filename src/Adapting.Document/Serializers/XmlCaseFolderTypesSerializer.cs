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
    public class XmlCaseFolderTypesSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("casefoldertype")]
        public List<XmlCaseFolderTypeSerializer> CaseFolderTypes { get; set; }
    }

    [Serializable]
    public class XmlCaseFolderTypeSerializer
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
        /// Gets or sets default Folder.
        /// </summary>
        [XmlElement("DefaultFolder", IsNullable = true)]
        public string Folder { get; set; }
        /// <summary>
        /// Gets or sets TrdVersion.
        /// </summary>
        [XmlElement("TrdVersion", IsNullable = true)]
        public string TrdVersion { get; set; }
        /// <summary>
        /// Gets or sets ParentCaseFolderType.
        /// </summary>
        [XmlElement("Parent", IsNullable = true)]
        public string ParentCaseFolderType { get; set; }

        /// <summary>
        /// Gets or sets Workflow.
        /// </summary>
        [XmlElement("Workflow", IsNullable = true)]
        public string Workflow { get; set; }

        /// <summary>
        /// Gets or sets Metadata.
        /// </summary>
        [XmlElement("Schemas", IsNullable = true)]
        public string Schemas { get; set; }

        /// <summary>
        /// Gets or sets NoInheritWorkflow.
        /// </summary>
        [XmlElement("NoInheritWorkflow", IsNullable = true)]
        public string IsNoInheritWorkflow { get; set; }

        /// <summary>
        /// Gets or sets IsLocked.
        /// </summary>
        [XmlElement("IsLocked", IsNullable = true)]
        public string IsLocked { get; set; }

        /// <summary>
        /// Gets or sets IsProtected.
        /// </summary>
        [XmlElement("IsProtected", IsNullable = true)]
        public string IsProtected { get; set; }

        /// <summary>
        /// Gets or sets SmallFilledCaseFolderImage.
        /// </summary>
        [XmlElement("SmallFilledCaseFolderImage", IsNullable = true)]
        public string SmallFilledCaseFolderImage { get; set; }

        /// <summary>
        /// Gets or sets LargeFilledCaseFolderImage.
        /// </summary>
        [XmlElement("LargeFilledCaseFolderImage", IsNullable = true)]
        public string LargeFilledCaseFolderImage { get; set; }

        /// <summary>
        /// Gets or sets SmallEmptyCaseFolderImage.
        /// </summary>
        [XmlElement("SmallEmptyCaseFolderImage", IsNullable = true)]
        public string SmallEmptyCaseFolderImage { get; set; }


        /// <summary>
        /// Gets or sets LargeEmptyCaseFolderImage.
        /// </summary>
        [XmlElement("LargeEmptyCaseFolderImage", IsNullable = true)]
        public string LargeEmptyCaseFolderImage { get; set; }


        /// <summary>
        /// Obtiene el tipo de documento a partir de las propiedades de la serialización
        /// </summary>
        /// <returns>A folder</returns>        
        public CaseFolderType GetCaseFolderType()
        {
            return new CaseFolderType
            {
                Code = this.Code,
                Description = this.Description,
                Name = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Name)
            };
        }
    }   
}