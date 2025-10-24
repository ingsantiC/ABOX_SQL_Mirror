namespace Adapting.News.Models
{
    using Adapting.Core.Contents;
    using Adapting.Core.Web.Models;
    using Adapting.News.Domain;
    using Core.Workflow;

    public class WebPageAnnexListViewModel : ListViewModel<Annex>
    {
        public WebPage WebPage { get; set; }

        /// <summary>
        /// Indica si el usuario actual puede editar la noticia
        /// </summary>
        public bool CanEditWebPage { get; set; }

        public TransitionInfo TransitionInfo { get; set; }
    }
}
