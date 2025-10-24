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
    /// Representa un conjunto de expedientes para importarlas
    /// </summary>
    [Serializable]
    [XmlRoot("xml")]
    public class XmlCaseFoldersSerializer
    {
        [XmlArray("entities")]
        [XmlArrayItem("casefolder")]
        public List<XmlCaseFolderSerializer> CaseFolders { get; set; }
    }

    [Serializable]
    public class XmlCaseFolderSerializer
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
        /// Gets or sets DateCreated
        /// </summary>
        [XmlElement("DateCreated", IsNullable = true)]
        public string DateCreated { get; set; }

        /// <summary>
        /// Gets or sets CaseFolderType.
        /// </summary>
        [XmlElement("EntityType")]
        public string CaseFolderType { get; set; }

        /// <summary>
        /// Gets or sets ParentFolder.
        /// </summary>
        [XmlElement("Folder")]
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
        /// Gets or sets Language.
        /// </summary>
        [XmlElement("Language")]
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets WorkflowState.
        /// </summary>
        [XmlElement("WorkflowState")]
        public string WorkflowState { get; set; }

        /// <summary>
        /// Get transition to execute
        /// </summary>
        [XmlElement("ApplyTransitions", IsNullable = true)]
        public string ApplyTransitions { get; set; }
        /// <summary>
        /// Direct transition to execute
        /// </summary>
        [XmlElement("ApplyTransitionsDirect", IsNullable = true)]
        public string ApplyTransitionsDirect { get; set; }
        /// <summary>
        /// Get Codes for Relation's
        /// </summary>
        [XmlElement("Relations", IsNullable = true)]
        public string RelationsCode { get; set; }


        /// <summary>
        /// Gets or sets NoInheritPermissions.
        /// </summary>
        [XmlElement("NoInheritPermissions", IsNullable = true)]
        public string NoInheritPermissions { get; set; }

        /// <summary>
        /// Gets or sets IsClosed.
        /// </summary>
        [XmlElement("IsClosed", IsNullable = true)]
        public string IsClosed { get; set; }

        /// <summary>
        /// Gets or sets CommentsIsClosed.
        /// </summary>
        [XmlElement("CommentsIsClosed", IsNullable = true)]
        public string CommentsIsClosed { get; set; }

        /// <summary>
        /// Gets or sets TrdVersion.
        /// </summary>
        [XmlElement("TrdVersion", IsNullable = true)]
        public string TrdVersion { get; set; }

        /// <summary>
        /// Gets or sets TrdEntityType.
        /// </summary>
        [XmlElement("TrdEntityType", IsNullable = true)]
        public string TrdEntityType { get; set; }

        /// <summary>
        /// Obtiene un expediente a partir de las propiedades de la serialización
        /// </summary>
        /// <returns>A Casefolder</returns>        
        public CaseFolder GetCaseFolder()
        {
            return new CaseFolder
            {                
                Code = this.Code,
                Description = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Description),
                Title = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Name ?? string.Empty),
                Author = this.Author,                
                Keywords = new List<Keyword>(),
                WorkflowState = this.WorkflowState,
                WorkflowStateDate = DateTime.Now.ToUniversalTime(),
                DateCreated = !string.IsNullOrEmpty(this.DateCreated) ? DateTime.Parse(this.DateCreated) : DateTime.Now.ToUniversalTime()
            };
        }
    }    
}
