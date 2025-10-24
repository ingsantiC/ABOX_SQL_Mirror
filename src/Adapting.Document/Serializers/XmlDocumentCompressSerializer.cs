using System;

namespace Adapting.Document.Serializers
{
    using System.Diagnostics.CodeAnalysis;
    using System.Threading;
    using System.Xml.Serialization;
    using Common.Culture;
    using Common.Serializers;
    using Domain;
    using System.Collections.Generic;

    [Serializable]
    public class XmlDocumentCompressSerializer
    {
        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("LevelRisk")]
        public string LevelRisk { get; set; }

        [XmlElement("NewCode")]
        public string NewCode { get; set; }

        [XmlElement("Mode")]
        public string Mode { get; set; }

        [XmlElement("Class")]
        public string Class { get; set; }

        [XmlElement("Title")]
        public string Title { get; set; }

        [XmlElement("DateCreated", IsNullable = true)]
        public string DateCreated { get; set; }

        [XmlElement("Author", IsNullable = true)]
        public string Author { get; set; }

        [XmlElement("Description", IsNullable = true)]
        public string Description { get; set; }

        [XmlElement("versionLabel")]
        public string VersionLabel { get; set; }

        [XmlElement("workflowState")]
        public string WorkflowState { get; set; }

        [XmlElement("workflowStateDate")]
        public string WorkflowStateDate { get; set; }

        [XmlElement("recordDateCreated")]
        public string RecordDateCreated { get; set; }

        [XmlElement("recordLastDateVerified")]
        public string RecordLastDateVerified { get; set; }

        [XmlElement("EntityType")]
        public string DocumentType { get; set; }

        [XmlElement("Folder")]
        public string Folder { get; set; }

        [XmlElement("CaseFolderElementCode", IsNullable = true)]
        public string CaseFolderElementCode { get; set; }

        [XmlElement("Language")]
        public string Language { get; set; }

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

        /// <summary>
        /// Get Codes for Relation's
        /// </summary>
        [XmlElement("Relations", IsNullable = true)]
        public string RelationsCode { get; set; }

        /// <summary>
        /// Get transition to execute
        /// </summary>
        [XmlElement("ApplyTransitions", IsNullable = true)]
        public string ApplyTransitions { get; set; }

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

            return new Document
            {
                Code = this.Code,
                Mode = mode,
                Author = this.Author,
                Title = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Title ?? string.Empty),
                Description = new CultureString(Thread.CurrentThread.CurrentCulture.Name, this.Description),
                WorkflowState = this.WorkflowState,
                WorkflowStateDate = DateTime.Now.ToUniversalTime(),
                Keywords = new List<Keyword>(),
                DateCreated = !string.IsNullOrEmpty(this.DateCreated) ? DateTime.Parse(this.DateCreated) : DateTime.Now.ToUniversalTime()
            };
        }
    }
}
