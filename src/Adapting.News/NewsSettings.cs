namespace Adapting.News
{
    using Core.Application;
    using Microsoft.Practices.ServiceLocation;

    public class NewsSettings : INewsSettings
    {
        private const string Section = "cms";
        
        private IConfigurationService configurationService;
        
        public static INewsSettings Current
        {
            get
            {
                return ServiceLocator.Current.GetInstance<INewsSettings>();
            }
        }
        
        public string[] SupportedNewsExtensions { get; set; }
        public bool HasArticleWorkflow { get; set; }
        public bool HasArticleTypes { get; set; }
        public bool HasArticleRelations { get; set; }
        public string ArticleTypesCodeGenerator { get; set; }
        public string ArticleCodeGenerator { get; set; }
        public string EventCodeGenerator { get; set; }
        public string CategoryCodeGenerator { get; set; }
        
        public bool HasWebPageTypes { get; set; }
        public bool HasWebPageWorkflow { get; set; }
        public bool HasWebPageRelations { get; set; }

        public string WebPageTypesCodeGenerator { get; set; }
        public string WebPagesCodeGenerator { get; set; }
        
        public string WebPagesCategoryCodeGenerator { get; set; }
        
        

        public NewsSettings(IConfigurationService configurationService)
        {
            this.configurationService = configurationService;

            this.UpdateSettings();
        }

        public void UpdateSettings()
        {
            this.SupportedNewsExtensions = this.configurationService.GetStringValue(Section, "SupportedNewsExtensions").Split(',');

            this.HasArticleTypes = configurationService.GetBoolValue(Section, "HasArticleTypes");
            this.HasArticleWorkflow = configurationService.GetBoolValue(Section, "HasArticleWorkflow");
            this.HasArticleRelations = configurationService.GetBoolValue(Section, "HasArticleRelations");
            
            this.ArticleTypesCodeGenerator = this.configurationService.GetStringValue(Section,"ArticleTypesCodeGenerator");
            this.ArticleCodeGenerator = this.configurationService.GetStringValue(Section, "ArticleCodeGenerator");
            this.EventCodeGenerator = this.configurationService.GetStringValue(Section, "EventCodeGenerator");
            this.CategoryCodeGenerator = this.configurationService.GetStringValue(Section, "CategoryCodeGenerator");
            this.WebPageTypesCodeGenerator = this.configurationService.GetStringValue(Section, "WebPageTypesCodeGenerator");
            this.WebPagesCodeGenerator = this.configurationService.GetStringValue(Section, "WebPagesCodeGenerator");
            this.WebPagesCategoryCodeGenerator = this.configurationService.GetStringValue(Section, "WebPagesCategoryCodeGenerator");

            this.HasWebPageTypes = configurationService.GetBoolValue(Section, "HasWebPageTypes");
            this.HasWebPageWorkflow = configurationService.GetBoolValue(Section, "HasWebPageWorkflow");
            this.HasWebPageRelations = configurationService.GetBoolValue(Section, "HasWebPageRelations");
        }
    }
}