namespace Adapting.News.Models
{
    using System.Collections.Generic;
    using Adapting.Core.Contents;
    using Adapting.Core.Web.Models;
    using Adapting.News.Domain;
    using Adapting.News.Helpers;

    public class WebPageRelationListViewModel : ListViewModel<ContentRelation>
    {
        public WebPage Item { get; set; }

        public IList<WebPage> RelatedWebPages { get; set; }
        public IList<WebPageRelationGridItem> GridItems { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la transición que ha intentado ejecutar el documento
        /// </summary>
        public string Transition { get; set; }
    }
}
