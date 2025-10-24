namespace Adapting.Core.Web.Messaging
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Common.Messaging;
    using Common.Messaging.Impl;
    using Core.Contents;
    using Template;
    using Microsoft.Practices.ServiceLocation;
    using Settings;

    public static class MailNotificationFactory
    {
        private static ITemplateEngine engine;
        private static ITemplateService templateService;

        private static ITemplateEngine Engine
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

        public static ITemplateService TemplateService
        {
            get
            {
                if (templateService == null)
                {
                    templateService = ServiceLocator.Current.GetInstance<ITemplateService>();
                }

                return templateService;
            }
            set { templateService = value; }
        }
        

        public static string GetMailBody(IList<TemplateFieldValue> values, FileRepository repository, Template template, string language)
        {
            if (values == null)
            {
                throw new ArgumentException("Los Argumentos son nulos");
            }
            
            if (template != null)
            {
                var templateFile = template.TemplateFiles.Where(x => x.Language == language).FirstOrDefault();

                if (templateFile != null)
                {
                   var templatePath = Path.Combine(repository.RootPath, templateFile.Path);
                    
                    return HtmlTemplateEngine.ApplyTemplate(templatePath, values);
                }

                //Si en el idioma de la aplicación, no existe la plantilla, cogemos la plantilla del idioma por defecto de la aplicación, que es la obligatoria.
                var defaultCulture = GlobalSettings.Current.AvailableCultures[0];

                var defaultTemplateFile = template.TemplateFiles.Where(x => x.Language == defaultCulture).FirstOrDefault();

                if (defaultTemplateFile != null)
                {
                    var defaultTemplateFilePath = Path.Combine(repository.RootPath, defaultTemplateFile.Path);

                    return HtmlTemplateEngine.ApplyTemplate(defaultTemplateFilePath, values);
                }
            }

            return string.Empty;
        }

        public static void SetTemplateEngine(ITemplateEngine templateEngine)
        {
            engine = templateEngine;
        }
    }
}
