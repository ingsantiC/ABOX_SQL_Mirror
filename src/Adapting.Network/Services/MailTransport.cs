using System.Configuration;
using System.Linq;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace Adapting.Network.Services
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Net;
    using System.Net.Mail;
    using System.Net.Mime;
    using System.Security.Authentication;
    using System.Text;
    using System.Web.Mail;
    using Common.Messaging;
    using Common.Util;
    using Core.Application;
    using Core.Messaging;
    using Domain.Messaging;
    using Helpers;
    using Microsoft.Practices.ServiceLocation;
    using MailAddress = System.Net.Mail.MailAddress;
    using MailMessage = System.Net.Mail.MailMessage;

    [Export(typeof(IMessageTransport))]
    public class MailTransport : IMessageTransport
    {
        private const string TransportName = "Mail";

        private bool isInitialized = false;
        private IConfigurationService configurationService;

        public string Host { get; private set; }
        public bool IsAuthenticated { get; private set; }
        public string Username { get; private set; }
        public string Password { get; private set; }
        public bool EnbleSsl { get; private set; }
        public int Port { get; private set; }

        public MailTransport()
        {
        }

        public MailTransport(IConfigurationService configurationService)
        {
            this.configurationService = configurationService;

            Initialize();
        }

        public string Name
        {
            get { return TransportName; }
        }

        public TransportSendResult Send(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData)
        {
            return Send(sender, recipient, messageData, string.Empty,null);
        }
        public TransportSendResult Send(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, IDictionary<string, List<string>> Emails)
        {
            return Send(sender, recipient, messageData, string.Empty,Emails);
        }
        public TransportSendResult Send(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, string fileCode, IDictionary<string, List<string>> Emails)
        {
            return SendMailOut(sender, recipient, messageData, fileCode, Emails);
        }
        public TransportSendResult SendMailOut(ISingleAddress sender, ISingleAddress recipient, IMessageData messageData, string fileCode, IDictionary<string, List<string>> Emails, bool isMailOut = false)
        {

            if(isMailOut)
            {
                this.InitializeMailOut();
            }
            else
            {
                this.Initialize();
            }
            

            MailAddress s;
            MailAddress r;

            if (string.IsNullOrEmpty(sender.Address))
            {
                return new TransportSendResult(this.Name, sender.Address, recipient.Address, "Missing sender address.");
            }

            if (string.IsNullOrEmpty(recipient.Address))
            {
                return new TransportSendResult(this.Name, sender.Address, recipient.Address, "Missing recipient address.");
            }

            try
            {
                s = new MailAddress(sender.Address, sender.Name);
            }
            catch (FormatException)
            {
                return new TransportSendResult(this.Name, sender.Address, recipient.Address, "Malformed sender address.");
            }

            try
            {
                r = new MailAddress(recipient.Address, recipient.Name);
            }
            catch (FormatException)
            {
                return new TransportSendResult(this.Name, sender.Address, recipient.Address, "Malformed recipient address.");
            }

            MailMessage m = null;
            if (Emails!=null && Emails.Any())
            {
                m = new MailMessage(s, r);
                foreach(var item in Emails.Keys)
                {
                    switch (item)
                    {
                        case "TO":
                            foreach(var items in Emails[item])
                            {
                                if (!m.To.Contains(new MailAddress(items)))
                                {
                                    m.To.Add(items);
                                }
                            }
                            break;
                        case "CC":
                            foreach (var items in Emails[item])
                            {
                                if (!m.CC.Contains(new MailAddress(items)))
                                {
                                    m.CC.Add(items);
                                }
                            }
                            break;
                        case "CCO":
                            foreach (var items in Emails[item])
                            {
                                if (!m.Bcc.Contains(new MailAddress(items)))
                                {
                                    m.Bcc.Add(items);
                                }
                            }
                            break;
                    }
                }
            }
            else
            {
                m = new MailMessage(s, r);
            }
            m.Subject = messageData.Subject;
            m.Body = messageData.Body;
            m.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure | DeliveryNotificationOptions.Delay;

            var data = messageData as MailMessageData;

            m.IsBodyHtml = (data == null) || data.IsHtml();

            var client = new SmtpClient(this.Host, this.Port);

            if (this.IsAuthenticated)
            {
                client.Credentials = new NetworkCredential(this.Username, this.Password);
            }

            if (this.EnbleSsl)
            {
                client.EnableSsl = true;
            }

            var result = new TransportSendResult(this.Name, s.Address, r.Address);

            if (typeof(IHasAttachments).IsAssignableFrom(messageData.GetType()))
            {
                var attachmentMessage = messageData as IHasAttachments;

                if (attachmentMessage != null)
                {
                    foreach (var attachment in attachmentMessage.Attachments)
                    {
                        try
                        {
                            System.Net.Mail.Attachment attachFile = null;
                            if (attachment.Extension != null  && attachment.Extension.ToLower() == "ics")
                            {
                                attachFile = new System.Net.Mail.Attachment(attachment.Path);
                                attachFile.Name = attachment.Name + "." + attachment.Extension;
                            }
                            else
                            {
                                attachFile = AttachmentHelper.CreateAttachment(attachment.Path, attachment.Name, TransferEncoding.Base64, fileCode);
                            }
                             
                            m.Attachments.Add(attachFile); 
                        }
                        catch (Exception ex)
                        {
                            return new TransportSendResult(this.Name, sender.Address, recipient.Address, string.Format("Cannot attach file. Execepion : {0}", ex.Message));
                        }
                    }
                }
            }
            var appSettings = ConfigurationManager.AppSettings;
            if (appSettings.HasKeys())
            {
                string[] smtpCertificateEmail = appSettings.GetValues("smtpCertificateEmail");

                if (smtpCertificateEmail != null)
                {
                    var config = smtpCertificateEmail[0];
                    if (!string.IsNullOrEmpty(config))
                    {
                        if (config.ToLower() == "true")
                        {
                            ServicePointManager.ServerCertificateValidationCallback = delegate(object sen, X509Certificate certificate, X509Chain chain, SslPolicyErrors errors) { return true; };
                        }
                    }

                }
            }
            
            
            try
            {
                client.Send(m);
            }
            catch (SmtpFailedRecipientsException ex)
            {
                result.IsSuccess = false;
                result.Error = "Recipient Error: " + ex.StatusCode;
            }
            catch (SmtpException ex)
            {
                result.IsSuccess = false;
                result.Error = "Error: " + ex.StatusCode;
            }
            catch(AuthenticationException ex)
            {
                result.IsSuccess = false;
                result.Error = string.Format("Authentication Error : {0} ", ex.Message);
            }

            return result;
        }

        public void ResetConfiguration()
        {
            this.isInitialized = false;

            Initialize();

        }

        private void Initialize()
        {
            if (!this.isInitialized)
            {
                if (this.configurationService == null)
                {
                    this.configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
                }

                this.Host = this.configurationService.GetStringValue("MailService", "Server");
                this.IsAuthenticated = this.configurationService.GetBoolValue("MailService", "IsAuthenticated");
                this.Username = this.configurationService.GetStringValue("MailService", "Username");
                this.Password = this.configurationService.GetStringValue("MailService", "Password");
                this.EnbleSsl = this.configurationService.GetBoolValue("MailService", "IsEnableSsl");
                this.Port = this.configurationService.GetIntValue("MailService", "Port");
            }

            this.isInitialized = true;
        }

        /// <summary>
        /// Inicializa los valores con la configuracion de MailOutService.
        /// </summary>
        private void InitializeMailOut()
        {
            if (this.configurationService == null)
            {
                this.configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
            }

            this.Host = this.configurationService.GetStringValue("MailOutService", "Server");
            this.IsAuthenticated = this.configurationService.GetBoolValue("MailOutService", "IsAuthenticated");
            this.Username = this.configurationService.GetStringValue("MailOutService", "Username");
            this.Password = this.configurationService.GetStringValue("MailOutService", "Password");
            this.EnbleSsl = this.configurationService.GetBoolValue("MailOutService", "IsEnableSsl");
            this.Port = this.configurationService.GetIntValue("MailOutService", "Port");
            
            this.isInitialized = true;
        }
    }
}
