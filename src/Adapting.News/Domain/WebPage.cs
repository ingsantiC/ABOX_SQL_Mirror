namespace Adapting.News.Domain
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Lucene;
    using Common.Validation;
    using Core.Contents;
    using Core.Interfaces;
    using Core.Metadata;
    using Core.Search.Lucene;
    using NHibernate.Search.Attributes;

    [Indexed(Index = "WebPage")]
    [RegistryEntityAttribute(IsSearchable = true, IsExportable = true)]
    [DataContract(Name = "WebPage", Namespace = "Adapting.News.Domain")]
    public class WebPage : StaticContent, ICloneable, IHasRelatedContents, IAuditable, IWorkflableContent, IHasAnnexes,IHasSeoEntity, IHasFriendlyUrl
    {
        /// <summary>
        /// Código con el que se identifica la página web, del que heredan todos (por temas de permisos)
        /// </summary>
        public static string RootCode = "RootWebPage";

        private CultureString title;

        public WebPage()
        {
            this.ContentRelations = new List<WebPageContentRelation>();
        }

        [NotEmptyCultureString]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(CultureStringBridge))]
        public virtual CultureString Title
        {

            get { return title; }
            set
            {
                this.title = string.IsNullOrEmpty(value.SingleString) ? value : new CultureString(value.DefaultLanguage, value.SingleString.Trim(' '));

                //Cortamos el título si es mayor de 255, como medida de protección, y la insercción en StaticContent no falle.
                this.Name = this.title.ToString().Length > 255 ? this.title.ToString().Substring(0, 255) : this.title.ToString();
            }
        }
        
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(CultureStringBridge))]
        public virtual CultureString Body { get; set; }

        /// <summary>
        /// Obtiene la categoría a la que pertenece esta Noticia
        /// </summary>
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StaticContentBridge))]
        public virtual StaticContentCategory Category
        {
            get
            {
                return Parent as StaticContentCategory;
            }
            set
            {
                Parent = value;
            }
        }

        public virtual CultureString BodyBackup { get; set; }

        public virtual IList<WebPageContentRelation> ContentRelations { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(EntityTypeBridge))]
        public virtual EntityTypeBase EntityType { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string WorkflowState { get; set; }

        public virtual DateTime WorkflowStateDate { get; set; }

        /// <summary>
        /// Obtiene el nombre del workflow asociado a esta página (puede venir heredado)
        /// </summary>
        public virtual string WorkflowName
        {
            get
            {
                var workflow = this.EntityType.AssociatedWorkflow;

                return workflow != null ? workflow.Name.SingleString : string.Empty;
            }
        } 

        public virtual bool IsArchived { get; set; }

        /// <summary>
        /// Gets or sets a image that represents the article
        /// Common path images: Data/News/WebPages/Banners
        /// </summary>
        public virtual File Banner { get; set; }
        
        public override string Reference
        {
            get { return Name; }
        }

        public virtual IList<Annex> Annexes
        {
            get
            {
                return (from content in this.GetContents<File>() let annex = content as Annex where annex != null select content as Annex).ToList();
            }
        }

        public virtual IList<StaticContent> RelatedContents
        {
            get
            {
                return (from cr in this.ContentRelations select cr.Target).ToList();

            }
        }

        
        public virtual void AddRelatedContent(WebPageContentRelation contentRelation)
        {
            if (this.ContentRelations == null)
            {
                this.ContentRelations = new List<WebPageContentRelation>();
            }


            var hasRelation = this.ContentRelations.Where(x => x.Target == contentRelation.Target).Any();

            if (!hasRelation)
            {
                contentRelation.Source = this;
                this.ContentRelations.Add(contentRelation);
            }
        }

        public virtual void RemoveRelatedContent(StaticContent content)
        {
            if (this.RelatedContents != null)
            {
                var hasContentRelation = this.ContentRelations.Where(x => x.Target == content).Any();

                if (hasContentRelation)
                {
                    var contentRelation = this.ContentRelations.Where(x => x.Target == content).FirstOrDefault();

                    this.ContentRelations.Remove(contentRelation);
                }
            }
        }

        public virtual object Clone()
        {
            var webPageClone = new WebPage
            {
                Name = this.Name,
                Title = this.Title,
                Code = this.Code,
                Body = this.Body,
                BodyBackup = this.BodyBackup
            };

            if (Parent != null)
            {
                this.Parent.AddChildren(webPageClone);
            }

            return webPageClone;
        }

        /// <summary>
        /// Gets or sets the reason. Este es el motivo por el cual se realiza el cambio.
        /// </summary>
        /// <value>The reason of the change.</value>
        public virtual string Reason {get; set;}

        /// <summary>
        /// Ruta amigable en varios idiomas.
        /// </summary>
        public virtual CultureString FriendlyUrl { get; set; }

        /// <summary>
        /// Determina si el contenido tiene una ruta amigable relacionada.
        /// </summary>
        public virtual bool HasFriendlyUrl { get; set; }
    }
}
