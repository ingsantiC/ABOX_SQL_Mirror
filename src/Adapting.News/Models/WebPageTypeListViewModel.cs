namespace Adapting.News.Models
{
    using System.Collections.Generic;
    using Adapting.Core.Web.Models;
    using Adapting.News.Domain;

    public class WebPageTypeListViewModel : ListViewModel<WebPageType>
    {
        public IList<WebPageType> RootParents { get; internal set; }

        /// <summary>
        /// Otinie/establece un valor que indica si es posible crear un tipo de pagina web.
        /// </summary>
        /// <value>
        /// 	<c>true</c> si es posible crear un tipo de pagina web; de lo contrario, <c>false</c>.
        /// </value>
        public bool CanNewWebPageType { get; set; }
    }
}
