namespace Adapting.News.Models
{
    using Core.Web.Models;
    using Domain;

    public class WebPageListViewModel : ListViewModel<WebPage>
    {
        public bool CanNewWebPage { get; set; }
    }
}
