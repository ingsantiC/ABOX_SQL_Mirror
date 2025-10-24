namespace Adapting.Core.Template
{
    using System.Collections.Generic;

    public enum TemplateEntity
    {
        SelectTemplateEntity,
        Mailing,
        WebPage,
        Article,
        DownloadFileContent,
        Event,
        Notify,
        Form,
        Contact,
        Document,
        Folder,
        CaseFolder,
        RequestForm
    }
    
    public enum TemplateType
    {
       SelectTemplateType,
       Content,
       List,
       MailingSummary,
       ListSummary
    }

    public static class TemplateTypeExtensions
    {
        private static readonly IList<TemplateEntity> Templates = new List<TemplateEntity> { TemplateEntity.Notify, TemplateEntity.WebPage };

        public static bool HasDefault(this TemplateEntity template)
        {
            return Templates.Contains(template);
        }
    }
}
