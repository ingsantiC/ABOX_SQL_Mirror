namespace Adapting.News.Models
{
    using Domain;
    using Network.Models.Dialogs;

    public class ArticlePopupViewModel : DialogViewModel<Article>
    {
        public string SelectedIds { get; set; }

        public Article CurrentArticle { get; set; }
    }
}
