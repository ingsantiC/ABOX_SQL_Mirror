namespace Adapting.News.Models
{
    using Adapting.Network.Models.Dialogs;
    using Adapting.News.Domain;

    public class WebPagePopupViewModel: DialogViewModel<WebPage>
    {
        public string SelectedIds { get; set; }
        public WebPage WebPage { get; set; }
    }
}
