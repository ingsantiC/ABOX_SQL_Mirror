namespace Adapting.News.Models
{
    using System.Collections.Generic;
    using Core.Contents;
    using Core.Web.Models;
    using Domain;

    public class ArticleListViewModel : NhListViewModel<Article>
    {
        public IList<StaticContentCategory> Categories { get; set; }

        /// <summary>
        /// Indica si el usuario actual tiene permiso para editar noticias
        /// </summary>
        public bool CanEditArticles { get; set; }

        public bool CanNewArticle { get; set; }
    }
}
