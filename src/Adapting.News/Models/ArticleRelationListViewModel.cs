namespace Adapting.News.Models
{
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Web.Models;
    using Domain;
    using Helpers;

    public class ArticleRelationListViewModel: ListViewModel<ContentRelation>
    {
        public Article Item { get; set; }

        public IList<Article> RelatedArticles { get; set; }
        public IList<ArticleRelationGridItem> GridItems { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la transición que ha intentado ejecutar el documento
        /// </summary>
        public string Transition { get; set; }
    }
}
