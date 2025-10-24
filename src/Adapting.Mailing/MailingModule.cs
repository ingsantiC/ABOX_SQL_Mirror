namespace Adapting.Mailing
{
    using Core.Application;
    using Adapting.Common.Attributes;

    [Module("Mailing")]
    public class MailingModule : Module
    {
        public static string ModuleName = "Mailing";
        public static string MailingTemplateRepository = "MailingTemplates";
        public static string MailingRepository = "Mailings";

        public override void Init()
        {

        }
    }
}
