namespace Adapting.Core.Web.Settings
{
    public interface IMailSettings : ISettings
    {
        string ContactMail { get; set; }
        string MailingMail { get; set; }
        string NewsletterMail { get; set; }
        string PartnerMail { get; set; }
        string SupportMail { get; set; }
        string WebmasterMail { get; set; }
        string Server { get; set; }
        string Password { get; set; }
        string UserName { get; set; }
        bool IsEnableSsl { get; set; }
        int Port { get; set; }
    }
}