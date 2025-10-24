namespace Adapting.News.Domain
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.Serialization;
    using Common;
    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Lucene;
    using Common.Util;
    using Common.Validation;
    using Core.Contents;
    using Core.Interfaces;
    using Core.Metadata;
    using Core.Search.Lucene;
    using NHibernate.Search.Attributes;
    using System.Linq;


    [Indexed(Index = "Article")]
    [RegistryEntityAttribute(IsSearchable = true, IsExportable = true)]
    [DataContract(Name = "Article", Namespace = "Adapting.News.Domain")]
    public class Article : StaticContent, IAuditable, IWorkflableContent, IHasAnnexes, IHasSeoEntity, IHasFriendlyUrl
    {
        public static string RootCode = "rootArticle";
        
        private CultureString title;
        
        public override string Reference
        {
            get { return Name.Sanitize(); }
        }

        [DomainSignature]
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

        /// <summary>
        /// Obtiene o establece una breve descripción de la noticia de la noticia
        /// </summary>
        [DomainSignature]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(CultureStringBridge))]
        public virtual CultureString Summary { get; set; }

        /// <summary>
        /// Obtiene o establece el contenido de la noticia
        /// </summary>
        [DomainSignature]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(CultureStringBridge))]
        public virtual CultureString Body { get; set; }

        /// <summary>
        /// Obtiene o establece la fecha de publicación de la noticia
        /// </summary>
        [ValidDate]
        public virtual DateTime? PublishDate { get; set; }

        /// <summary>
        /// Obtiene o establece la fecha de modificación del la noticia
        /// </summary>
        public virtual DateTime? ExpirationDate { get; set; }

        /// <summary>
        /// Gets or sets a image that represents the article. Default image: article.gif (Content/Images)
        /// Common path images: Data/News/ArticleImages
        /// </summary>
        public virtual File Image { get; set; }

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

        /// <summary>
        /// Obtiene o establece el tipo de la noticia, de él dependen los campos variables
        /// </summary>
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(EntityTypeBridge))]
        public virtual EntityTypeBase EntityType { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string WorkflowState { get; set; }

        public virtual DateTime WorkflowStateDate { get; set; }

        /// <summary>
        /// Obtiene el nombre del workflow asociado a este artículo (puede venir heredado)
        /// </summary>
        public virtual string WorkflowName
        {
            get
            {
                var workflow = this.EntityType.AssociatedWorkflow;

                return workflow != null ? workflow.Name.SingleString : string.Empty;
            }
        } 

        ///// <summary>
        ///// Obtiene o establece los eventos relacionados con la noticia.
        ///// </summary>
        public virtual IList<Event> Events { get; set; }


        public virtual IList<Annex> Annexes
        {
            get
            {
                return (from content in this.GetContents<File>() let annex = content as Annex where annex != null select content as Annex).ToList();
            }
        }


        /// <summary>
        /// Gets or sets the reason. Este es el motivo por el cual se realiza el cambio.
        /// </summary>
        /// <value>The reason of the change.</value>
        public virtual string Reason { get; set; }

        /// <summary>
        /// Indica que tan solo será accesible desde administración
        /// </summary>
        public virtual bool IsArchived { get; set; }

        public virtual CultureString FriendlyUrl { get; set; }

        /// <summary>
        /// Determina si el contenido tiene una ruta amigable relacionada.
        /// </summary>
        public virtual bool HasFriendlyUrl { get; set; }
    }
}
