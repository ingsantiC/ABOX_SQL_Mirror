namespace Adapting.News.Domain
{
    using System.Collections.Generic;
    using Core.Metadata;

    public class ArticleType : EntityTypeBase
    {
        /// <summary>
        /// Código con el que se identifica el tipo de organización raíz, del que heredan todos
        /// </summary>
        public static string RootCode = "RootArticleType";

        /// <summary>
        /// Imagen por defecto para representar gráficamente al tipo (docType.gif)
        /// </summary>
        public static string DefaultArticleTypeImageId = "D817340A-AF9D-40F2-A72A-14C20B95507E";
        

        /// <summary>
        /// Inicializa una instancia de OrganizationType
        /// </summary>
        public ArticleType()
        {
            Entity = "Article";
            
            this.Schemas = new List<Schema>();
            this.Articles = new List<Article>();
            this.Children = new List<EntityTypeBase>();            
        }

        /// <summary>
        /// Gets the organizations for this type.
        /// </summary>
        /// <value>The organizations.</value>
        public virtual IList<Article> Articles { get; set; }               
    }
}
