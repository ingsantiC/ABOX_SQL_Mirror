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
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Document.Services;

    [Serializable]
    public class XmlDocumentSerializer
    {
        [XmlElement("Code")]
        public string Code { get; set; }

        /// <summary>
        /// Sets Code.
        /// </summary>
        [XmlElement("NewCode")]
        public string NewCode { get; set; }

        [XmlElement("Mode")]
        public string Mode { get; set; }

        [XmlElement("Title")]
        public string Title { get; set; }

        [XmlElement("DateCreated", IsNullable = true)]
        public string DateCreated { get; set; }

        [XmlElement("Author", IsNullable = true)]
        public string Author { get; set; }

        [XmlElement("Description", IsNullable = true)]
        public string Description { get; set; }

        [XmlElement("EntityType")]
        public string DocumentType { get; set; }

        [XmlElement("VersionCode")]
        public string VersionCode { get; set; }

        [XmlElement("Folder")]
        public string Folder { get; set; }

        [XmlElement("CaseFolderElementCode", IsNullable = true)]
        public string CaseFolderElementCode { get; set; }

        [XmlElement("Language")]
        public string Language { get; set; }

        [XmlElement("WorkflowState")]
        public string WorkflowState { get; set; }

        [XmlElement("MainFile")]
        public string MainFile { get; set; }

        [XmlElement("AnnexFile")]
        public string AnnexFile { get; set; }

        [XmlElement("Keywords")]
        public string KeyWords { get; set; }

        [XmlElement("IsRecord")]
        public string IsRecord { get; set; }

        [XmlElement("Metadata")]
        public XmlMetadataSerializer Metadata { get; set; }
        [XmlElement("InfoFields")]
        public XmlInfoFieldsSerializer InfoFields { get; set; }

        [XmlElement("Actions")]
        public XmlActionsSerializer Actions { get; set; }

        /// <summary>
        /// Get Codes for Relation's
        /// </summary>
        [XmlElement("Relations", IsNullable = true)]
        public string RelationsCode { get; set; }

        /// <summary>
        /// Get Code for Type Relation
        /// </summary>
        [XmlElement("TypeRelation", IsNullable = true)]
        public string TypeRelation { get; set; }

        /// <summary>
        /// Get transition to execute
        /// </summary>
        [XmlElement("ApplyTransitions", IsNullable = true)]
        public string ApplyTransitions { get; set; }
        /// <summary>
        /// apply Direct transition to execute
        /// </summary>
        [XmlElement("ApplyTransitionsDirect", IsNullable = true)]
        public string ApplyTransitionsDirect { get; set; }
        /// <summary>
		/// Gets or sets OfficialDate.
        /// </summary>
        [XmlElement("OfficialDate", IsNullable = true)]
        public string OfficialDate { get; set; }

        /// <summary>
        /// Gets or sets Class.
        /// </summary>
        [XmlElement("Class", IsNullable = true)]
        public string Class { get; set; }

        /// <summary>
        /// Gets or sets ExternalCaseFolderCodeForReference.
        /// </summary>
        [XmlElement("ExternalCaseFolderCodeForReference", IsNullable = true)]
        public string ExternalCaseFolderCodeForReference { get; set; }

        /// <summary>
        /// Gets or sets AnnexDateCreated.
        /// </summary>
        [XmlElement("AnnexDateCreated", IsNullable = true)]
        public string AnnexDateCreated { get; set; }

        /// <summary>
        /// Gets or sets AnnexDescription.
        /// </summary>
        [XmlElement("AnnexDescription", IsNullable = true)]
        public string AnnexDescription { get; set; }
        /// <summary>
        /// Gets or sets AnnexAutor.
        /// </summary>
        [XmlElement("AnnexAutor", IsNullable = true)]
        public string AnnexAutor { get; set; }

        /// <summary>
        /// Gets or sets TrdEntityType.
        /// </summary>
        [XmlElement("TrdEntityType", IsNullable = true)]
        public string TrdEntityType { get; set; }


        /// <summary>
        /// Gets or sets TrdVersion.
        /// </summary>
        [XmlElement("TrdVersion", IsNullable = true)]
        public string TrdVersion { get; set; }
        /// <summary>							  			 
        /// Obtiene un usuario a partir de las propiedades de la serialización
        /// </summary>
        /// <returns></returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public Document GetDocument()
        {
            DocumentRegistryMode mode;
            try
            {
                mode = (DocumentRegistryMode)Enum.Parse(typeof(DocumentRegistryMode), this.Mode);
            }
            catch (Exception)
            {
                mode = DocumentRegistryMode.Normal;
            }

            var DocumentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var docClass = DocumentService.GetClass(this.Class);

            return new Document
            {
                Code = this.Code,
                Mode = mode,
                Author = this.Author,
                Title = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Title ?? string.Empty),
                Description = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Description),
                WorkflowState = string.Empty,//this.WorkflowState,
                WorkflowStateDate = DateTime.Now.ToUniversalTime(),
                Keywords = new List<Keyword>(),
                DateCreated = !string.IsNullOrEmpty(this.DateCreated) ? DateTime.Parse(this.DateCreated) : DateTime.Now.ToUniversalTime(),
                OfficialDate = !string.IsNullOrEmpty(this.OfficialDate) ? DateTime.Parse(this.OfficialDate) : DateTime.Now.ToUniversalTime(),
                Class = docClass != null ? docClass : null
            };
        }
        public Dictionary<string,string> clone()
        {
            var clone = new Dictionary<string, string>();
            clone.Add("Author", this.Author);
            clone.Add("DateCreated", this.DateCreated);
            clone.Add("Description", this.Description);
            clone.Add("Title", this.Title);
            clone.Add("EntityType", this.DocumentType);
            clone.Add("Folder", this.Folder);
            clone.Add("IsRecord", this.IsRecord);
            clone.Add("Language", this.Language);
            clone.Add("WorkflowState", string.Empty);
            clone.Add("Mode", this.Mode);
            clone.Add("VersionCode", this.VersionCode);
            clone.Add("ApplyTransitions", this.ApplyTransitions);
            clone.Add("Relations", this.RelationsCode);
            clone.Add("OfficialDate", this.OfficialDate);
            clone.Add("Class", this.Class);


            return clone;
        }
    }    
}
