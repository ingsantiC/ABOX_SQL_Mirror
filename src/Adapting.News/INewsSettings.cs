namespace Adapting.News
{
    using Core.Web.Settings;

    public interface INewsSettings : ISettings
    {
        string[] SupportedNewsExtensions { get; set; }

        bool HasArticleWorkflow { get; set; }
        bool HasArticleRelations { get; set; }
        bool HasArticleTypes { get; set; }
        string ArticleTypesCodeGenerator { get; set; }
        string ArticleCodeGenerator { get; set; }
        string EventCodeGenerator { get; set; }
        string CategoryCodeGenerator { get; set; }
        string WebPagesCategoryCodeGenerator { get; set; }

        bool HasWebPageTypes { get; set; }
        bool HasWebPageWorkflow { get; set; }
        bool HasWebPageRelations { get; set; }
        
        string WebPageTypesCodeGenerator { get; set; }
        string WebPagesCodeGenerator { get; set; }
    }
}
