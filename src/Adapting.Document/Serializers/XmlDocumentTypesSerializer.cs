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
    public class XmlDocumentTypesSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("documenttype")]
        public List<XmlDocumentTypeSerializer> DocumentTypes { get; set; }
    }

    [Serializable]
    public class XmlDocumentTypeSerializer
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
        /// Gets or sets ParentDocumentType.
        /// </summary>
        [XmlElement("Parent", IsNullable = true)]
        public string ParentDocumentType { get; set; }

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
        /// Gets or sets Versionable.
        /// </summary>
        [XmlElement("Versionable", IsNullable = true)]
        public string IsVersionable { get; set; }

        /// <summary>
        /// Gets or sets Record.
        /// </summary>
        [XmlElement("Record", IsNullable = true)]
        public string IsRecord { get; set; }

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
        /// Gets or sets FormTemplates.
        /// </summary>
        [XmlElement("FormTemplates", IsNullable = true)]
        public string FormTemplates { get; set; }

        /// <summary>
        /// Gets or sets NoInheritTemplate.
        /// </summary>
        [XmlElement("NoInheritTemplate", IsNullable = true)]
        public string IsNoInheritTemplate { get; set; }

        /// <summary>
        /// Gets or sets Image.
        /// </summary>
        [XmlElement("Image", IsNullable = true)]
        public string Image { get; set; }

        /// <summary>
        /// Gets or sets OnlyForms.
        /// </summary>
        [XmlElement("OnlyForms", IsNullable = true)]
        public string OnlyForms { get; set; }

        /// <summary>
        /// Gets or sets Class.
        /// </summary>
        [XmlElement("Class", IsNullable = true)]
        public string Class { get; set; }

        /// <summary>
        /// Gets or sets TrdVersion.
        /// </summary>
        [XmlElement("TrdVersion", IsNullable = true)]
        public string TrdVersion { get; set; }


        /// <summary>
        /// Obtiene el tipo de documento a partir de las propiedades de la serialización
        /// </summary>
        /// <returns>A folder</returns>        
        public DocumentType GetDocumentType()
        {
            return new DocumentType
            {
                Code = this.Code,
                Description = this.Description,
                Name = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Name)
            };
        }
    }
}