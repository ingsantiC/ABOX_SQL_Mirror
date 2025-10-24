namespace Adapting.Document.Serializers
{
    using System.Diagnostics.CodeAnalysis;
    using System.Threading;
    using System.Xml.Serialization;
    using Common.Culture;
    using Common.Serializers;
    using Domain;
    using System;
    using System.Collections.Generic;

    using JetBrains.Annotations;

    /// <summary>
    /// Representa un conjunto de carpetas para importarlas
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlFoldersSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("folder")]
        public List<XmlFolderSerializer> Folders { get; set; }
    }

    [Serializable]
    public class XmlFolderSerializer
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
        /// Gets or sets Author.
        /// </summary>
        [XmlElement("Author")]
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets Description.
        /// </summary>
        [XmlElement("Description", IsNullable = true)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets FolderType.
        /// </summary>
        [XmlElement("EntityType")]
        public string FolderType { get; set; }

        /// <summary>
        /// Gets or sets ParentFolder.
        /// </summary>
        [XmlElement("Parent")]
        public string ParentFolder { get; set; }

        /// <summary>
        /// Gets or sets KeyWords.
        /// </summary>
        [XmlElement("Keywords")]
        public string KeyWords { get; set; }

        /// <summary>
        /// Gets or sets MetaTitle.
        /// </summary>
        [XmlElement("MetaTitle")]
        public string MetaTitle { get; set; }

        /// <summary>
        /// Gets or sets MetaDescription.
        /// </summary>
        [XmlElement("MetaDescription")]
        public string MetaDescription { get; set; }

        /// <summary>
        /// Gets or sets MetaKeyWords.
        /// </summary>
        [XmlElement("MetaKeyWords")]
        public string MetaKeyWords { get; set; }

        /// <summary>
        /// Gets or sets Metadata.
        /// </summary>
        [XmlElement("Metadata")]
        public XmlMetadataSerializer Metadata { get; set; }

        /// <summary>
        /// Gets or sets NoInheritPermissions.
        /// </summary>
        [XmlElement("InheritPermissions", IsNullable = true)]
        public string InheritPermissions { get; set; }

        /// <summary>
        /// Gets or sets IsArchived.
        /// </summary>
        [XmlElement("IsArchived", IsNullable = true)]
        public string IsArchived { get; set; }

        /// <summary>
        /// Gets or sets TrdVersion.
        /// </summary>
        [XmlElement("TrdVersion", IsNullable = true)]
        public string TrdVersion { get; set; }



        /// <summary>
        /// Obtiene una carpeta a partir de las propiedades de la serialización
        /// </summary>
        /// <returns>A folder</returns>        
        public Folder GetFolder()
        {
            return new Folder
            {
                Code = this.Code,
                Description = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Description),
                Title = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Name),
                Author = this.Author,
                Keywords = new List<Keyword>()
            };
        }
    }    
}
