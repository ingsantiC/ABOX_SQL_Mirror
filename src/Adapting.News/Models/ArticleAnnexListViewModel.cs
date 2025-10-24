namespace Adapting.News.Models
{
    using Core.Contents;
    using Core.Web.Models;
    using Core.Workflow;
    using Domain;

    public class ArticleAnnexListViewModel : ListViewModel<Annex>
    {
        public Article Article { get; set; }

        /// <summary>
        /// Indica si el usuario actual puede editar la noticia
        /// </summary>
        public bool CanEditArticle { get; set; }

        public TransitionInfo TransitionInfo { get; set; }
    }
}
