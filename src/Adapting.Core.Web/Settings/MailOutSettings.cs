using Adapting.Core.Application;
using Microsoft.Practices.ServiceLocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Core.Web.Settings
{
    public class MailOutSettings
    {
        private const string MailSection = "MailOutService";

        private readonly IConfigurationService configurationService;

        public static IMailSettings Current
        {
            get
            {
                return ServiceLocator.Current.GetInstance<IMailSettings>();
            }
        }

        public MailOutSettings(IConfigurationService configurationService)
        {
            this.configurationService = configurationService;

            this.UpdateSettings();
        }


        public void UpdateSettings()
        {
            this.ContactMail = this.configurationService.GetStringValue(MailSection, "MailContact");
            this.MailingMail = this.configurationService.GetStringValue(MailSection, "MailMailing");
            this.NewsletterMail = this.configurationService.GetStringValue(MailSection, "MailNewsletter");
            this.PartnerMail = this.configurationService.GetStringValue(MailSection, "MailPartner");
            this.SupportMail = this.configurationService.GetStringValue(MailSection, "MailSupport");
            this.WebmasterMail = this.configurationService.GetStringValue(MailSection, "MailWebMaster");
            this.Password = this.configurationService.GetStringValue(MailSection, "Password");
            this.UserName = this.configurationService.GetStringValue(MailSection, "UserName");
            this.Server = this.configurationService.GetStringValue(MailSection, "Server");
            this.IsEnableSsl = this.configurationService.GetBoolValue(MailSection, "IsEnableSsl");
            this.Port = this.configurationService.GetIntValue(MailSection, "Port");
        }

        public string ContactMail { get; set; }

        public string MailingMail { get; set; }

        public string NewsletterMail { get; set; }

        public string PartnerMail { get; set; }

        public string SupportMail { get; set; }

        public string WebmasterMail { get; set; }

        public string Password { get; set; }

        public string UserName { get; set; }

        public string Server { get; set; }

        public bool IsEnableSsl { get; set; }

        public int Port { get; set; }
    }
}
