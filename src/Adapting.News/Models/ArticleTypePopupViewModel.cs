namespace Adapting.News.Models
{
    using Domain;
    using Network.Models.Dialogs;

    public class ArticleTypePopupViewModel : DialogViewModel<ArticleType>
    {
        public string SelectedIds { get; set; }
    }
}
