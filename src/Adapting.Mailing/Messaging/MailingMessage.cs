namespace Adapting.Mailing.Messaging
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Web;
    using Common.Exceptions;
    using Common.Messaging;
    using Core.Contents;
    using Core.Events;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Domain;
    using Network;

    public class MailingMessage : IMessageData
    {

        private static ITemplateEngine engine;
        private readonly string subject;
        private readonly string customBody;
        private readonly string body;
        private static IRepositoryService repositoryService;
        private IDictionary<int, TemplateFieldValue> values;
     
        private ITemplateEngine Engine
        {
            get
            {
                if (engine == null)
                {
                    engine = TemplateEngineFactory.GetTemplateEngine("Html");
                }
                return engine;
            }
        }

        protected IRepositoryService RepositoryService
        {
            get
            {
                if (repositoryService == null)
                {
                    repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
                }
                return repositoryService;
            }
        }

        public MailingMessage(Mailing mailing, string  baseUrl, string cancelSuscriptionLink, string mailingLink, IEnumerable<KeyValuePair<string, string>> areasHtml)
        {
            this.subject = mailing.Subject;
            this.customBody = mailing.Body;

            var mailingTemplateRepository = this.RepositoryService.GetRepository(NetworkModule.TemplateRepository);

            var maililigRepository = this.RepositoryService.GetRepository(MailingModule.MailingRepository);

            var mailName = string.Format("Mailing{0}.html", mailing.Id);


            this.values = new Dictionary<int, TemplateFieldValue>();

            this.values.Add(1, new TemplateFieldValue(TemplateFieldType.Text, "MainDescription", HttpUtility.HtmlDecode(this.customBody)));
            this.values.Add(2, new TemplateFieldValue(TemplateFieldType.Text, "SendDate", mailing.SendDate.HasValue ? mailing.SendDate.Value.ToLocalTime().ToShortDateString() : DateTime.Now.ToLocalTime().ToShortDateString()));
            this.values.Add(3, new TemplateFieldValue(TemplateFieldType.Text, "ClientName", GlobalSettings.Current.Client));
            this.values.Add(4, new TemplateFieldValue(TemplateFieldType.Text, "ClientMail", MailSettings.Current.MailingMail));

            if (baseUrl.EndsWith("/"))
            {
                baseUrl = baseUrl.Remove(baseUrl.Length - 1);
            }

            this.values.Add(5, new TemplateFieldValue(TemplateFieldType.Text, "MailingLink", string.Format("{0}{1}", baseUrl, mailingLink)));
            this.values.Add(6, new TemplateFieldValue(TemplateFieldType.Text, "CancelSubscriptionLink", string.Format("{0}{1}", baseUrl, cancelSuscriptionLink)));
            this.values.Add(7, new TemplateFieldValue(TemplateFieldType.Text, "ClientAddress", GlobalSettings.Current.Address));
            this.values.Add(8, new TemplateFieldValue(TemplateFieldType.Text, "PhoneNumber", GlobalSettings.Current.PhoneNumber));
            this.values.Add(9, new TemplateFieldValue(TemplateFieldType.Text, "Url", baseUrl));
            this.values.Add(10, new TemplateFieldValue(TemplateFieldType.Text, "Subject", mailing.Subject));
            
                           
            if (areasHtml != null)
            {
                var valuesIndex = 11;

                foreach (var contentHtml in areasHtml)
                {
                    this.values.Add(valuesIndex, new TemplateFieldValue(TemplateFieldType.Text, contentHtml.Key, contentHtml.Value));
                    valuesIndex++;
                }
            }

            if (mailing.Template != null)
            {
                var templatePath = string.Empty;

                var templateFile =
                    mailing.Template.TemplateFiles.Where(x => x.Language == mailing.Language).FirstOrDefault();

                if (templateFile != null)
                {
                    templatePath = Path.Combine(mailingTemplateRepository.RootPath, templateFile.Path);
                }

                //Si en el idioma de la aplicación, no existe la plantilla, cogemos la plantilla del idioma por defecto de la aplicación, que es la obligatoria.
                var defaultCulture = GlobalSettings.Current.AvailableCultures[0];

                var defaultTemplateFile =
                    mailing.Template.TemplateFiles.Where(x => x.Language == defaultCulture).FirstOrDefault();

                if (defaultTemplateFile != null)
                {
                    templatePath = Path.Combine(mailingTemplateRepository.RootPath, defaultTemplateFile.Path);
                }

                if (!string.IsNullOrEmpty(templatePath))
                {
                    var vals = values.Select(value => value.Value).ToList();

                    var e = new PresentationEventArgs { Content = mailing, TemplateFieldValues = vals, AppUrl = baseUrl };

                    OnBeforeRenderMailingMessage(mailing, e);

                    if (e.Cancel)
                    {
                        throw new OperationNotPossibleException(e.Message);
                    }

                    Engine.ApplyTemplate(templatePath,  Path.Combine(maililigRepository.RootPath, mailName), vals);

                    var mailingFile = maililigRepository.GetContent(mailName);

                    var sr = new StreamReader(mailingFile, Encoding.UTF8);

                    var content = sr.ReadToEnd();
                    sr.Close();

                    this.body = content;
                }
            }
        }

        public string Subject
        {
            get { return subject; }
        }

        public string Body
        {
            get { return body; }
        }


        public static void SetTemplateEngine(ITemplateEngine templateEngine)
        {
            engine = templateEngine;
        }


        /// <summary>
        /// Evento que se ejecuta antes de crear el mensaje del mailing. 
        /// <remarks>Ojo con el código que se suscribe a ese evento ya que se va ejecutar tantas veces como mails se envíen.</remarks>
        /// </summary>
        public static event EventHandler<PresentationEventArgs> BeforeRenderMailingMessage;

        public void OnBeforeRenderMailingMessage(Mailing mailing, PresentationEventArgs e)
        {
            if (BeforeRenderMailingMessage != null)
            {
                BeforeRenderMailingMessage(mailing, e);
            }
        }
    }
}
