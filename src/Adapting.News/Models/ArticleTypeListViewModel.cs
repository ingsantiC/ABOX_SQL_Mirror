namespace Adapting.News.Models
{
    using Core.Web.Models;
    using Domain;

    public class ArticleTypeListViewModel : ListViewModel<ArticleType>
    {
        public bool CanNewArticleType { get; set; }
    }
}
