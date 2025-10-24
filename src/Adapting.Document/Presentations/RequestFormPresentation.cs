using System.Text.RegularExpressions;
using System.Web.UI;
using Adapting.Common.Messaging.Impl;
using Adapting.Common.Util;
using Adapting.Core.Web.Settings;

namespace Adapting.Document.Presentations
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Text;
    using System.Threading;
    using System.Web.Mvc;
    using Common.Culture;
    using Common.Exceptions;
    using Common.Messaging;
    using Core.Contents;
    using Core.Interfaces;
    using Core.Portal;
    using Core.Template;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Presentation;
    using Domain;
    using Services;
    using Network;
    using Network.Presentations;
    using Microsoft.Practices.ServiceLocation;
    using System.IO;

    public class RequestFormPresentation : IContentPresentation
    {
        private static IRequestFormService requestFormService;
        private static IRepositoryService repositoryService;
        private static FileRepository mailNotificationRepository;

        public static IRequestFormService RequestFormService
        {
            get { return requestFormService ?? (requestFormService = ServiceLocator.Current.GetInstance<IRequestFormService>()); }
            set { requestFormService = value; }
        }

        private static IRepositoryService RepositoryService
        {
            get{return repositoryService ??(repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>());}
        }

        private static FileRepository MailTemplateRepository
        {
            get
            {
                return mailNotificationRepository ??
                       (mailNotificationRepository = RepositoryService.GetRepository(NetworkModule.TemplateRepository));
            }
        }

        public MvcHtmlString GetListPresentation(Controller controller, object model)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString GetPresentation(Controller controller, StaticContent content, string appUrl, Template template, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString GetPresentation(Controller controller, StaticContent content, string appUrl, Template template)
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString GetPresentation(Controller controller, string id, string appUrl, Template template)
        {

            if (string.IsNullOrEmpty(id))
            {
                return GetPresentationSearch(template, controller);
            }

            Guid guid;
            if (!Guid.TryParse(id, out guid))
            {
                throw new ArgumentNullException("object");
            }

            var requestForm = RequestFormService.GetRequestForm(guid);

            if (requestForm == null)
            {
                throw new ArgumentOutOfRangeException("object", controller.Resource("Messages, ObjectNotRequestForm"));
            }

            if (template == null)
            {
                throw new TemplateNotFoundException();
            }

            var language = Thread.CurrentThread.CurrentUICulture.Name;
            var templateFile = template.TemplateFiles.FirstOrDefault(x => x.Language == language);

            if (templateFile != null)
            {
                var templatePath = Path.Combine(MailTemplateRepository.RootPath, templateFile.Path);

                var templateRepository = repositoryService.GetRepository(NetworkModule.TemplateRepository);
                
                if (templateRepository != null)
                {
                    var values = new List<TemplateFieldValue>();
                    values.AddRange(RequestFormKeywords(controller, appUrl, requestForm, templatePath));
                    var requestFormRendered = HtmlTemplateEngine.ApplyTemplate(templatePath, values);

                    return new MvcHtmlString(requestFormRendered.ReplaceRenderedKeywords());
                }
            }

            return new MvcHtmlString(string.Format("{0}<br/>", string.Empty));
        }

        private static MvcHtmlString GetPresentationSearch(Template template, Controller controller)
        {
            if (template == null)
            {
                throw new TemplateNotFoundException();
            }

            var language = Thread.CurrentThread.CurrentUICulture.Name;
            var templateFile = template.TemplateFiles.FirstOrDefault(x => x.Language == language);

            if (templateFile != null)
            {
                var templatePath = Path.Combine(MailTemplateRepository.RootPath, templateFile.Path);

                var templateRepository = repositoryService.GetRepository(NetworkModule.TemplateRepository);

                if (templateRepository != null)
                {
                    var values = new List<TemplateFieldValue>();
                    values.AddRange(SearchFieldKeywords(controller, templatePath));
                    var searchRendered = HtmlTemplateEngine.ApplyTemplate(templatePath, values);

                    return new MvcHtmlString(searchRendered.ReplaceRenderedKeywords());
                }
            }
            return new MvcHtmlString(string.Format("{0}<br/>", string.Empty));
        }

        private static string CreateTextFieldSearch(string field, int index)
        {
            var split = field.Split('$');
            var code = split[1];
            var type = split[2].Substring(0, split[2].Length - 1);
            return string.Format("<input type=\"hidden\" id=\"sfType{0}\" name=\"sfType{0}\" value=\"{2}\"/><input type=\"hidden\" id=\"sfField{0}\" name=\"sfField{0}\" value=\"{1}\"/><input type=\"text\" id=\"svField{0}\" name=\"svField{0}\"/>", index, code, type);
        }

        private static List<TemplateFieldValue> SearchFieldKeywords(Controller controller, string templatePath)
        {
            var values = new List<TemplateFieldValue>();

            var fields = GetListKeywordField(templatePath);
            var index = 0;
            foreach (var field in fields)
            {
                index++;
                values.Add(new TemplateFieldValue(TemplateFieldType.Text, field, CreateTextFieldSearch(field,index)));
            }

            values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("{0}", RequestFormPresentationKeyword.ActionButton), string.Format("<button name=\"actionButton\" type=\"submit\" >{0}</button>", controller.Resource("Document,SearchRequestForm"))));

            return values;
        }

        //sacar valores de la plantilla
        private static List<string> GetListKeywordField(string tamplatePath)
        {
            var result = new List<string>();
            string templateText;
            try
            {
                using (var streamReader = new StreamReader(tamplatePath, Encoding.Default))
                {
                    templateText = streamReader.ReadToEnd();
                }
            }
            catch (FileNotFoundException)
            {
                // Si no se ha encontrado la plantilla
                return result;
            }

            const string pattern = @"#FieldSearch\$.*#";
            Regex rgx = new Regex(pattern,RegexOptions.IgnoreCase);
            //aqui obtenemos todos los fields
            foreach (Match match in rgx.Matches(templateText))
            {
                result.Add(match.Value);   
            }

            return result;
        }

        private static List<TemplateFieldValue> RequestFormKeywords(Controller controller, string appUrl, RequestForm requestForm, string templatePath)
        {
            var values = new List<TemplateFieldValue>();

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}", RequestFormPresentationKeyword.Field_Name), templatePath))
            {
                foreach (var field in requestForm.Fields)
                {
                    if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}${1}#", RequestFormPresentationKeyword.Field_Name, field.Id), templatePath))
                    {
                        values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}${1}#", RequestFormPresentationKeyword.Field_Name, field.Id ), field.Name));
                    }
                }
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}", RequestFormPresentationKeyword.Html), templatePath))
            {
                foreach (var field in requestForm.Fields)
                {
                    if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("#{0}${1}#", RequestFormPresentationKeyword.Html, field.Id), templatePath))
                    {
                        values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("#{0}${1}#", RequestFormPresentationKeyword.Html, field.Id), string.Format("<div id='RenderField_{0}'></div>", field.Id)));
                    }
                }
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("{0}", RequestFormPresentationKeyword.EntityTypeList), templatePath))
            {
                values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("{0}", RequestFormPresentationKeyword.EntityTypeList), CreateEntityTypeList(requestForm)));
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("{0}", RequestFormPresentationKeyword.ActionButton), templatePath))
            {
                values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("{0}", RequestFormPresentationKeyword.ActionButton), CreateButtonAction(controller)));
            }

            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("{0}", RequestFormPresentationKeyword.UploadFile), templatePath))
            {
                var sb = new StringBuilder();

                var uploadFileForm = new UploadFileFormViewModel
                {
                    MaxFileSize = GlobalSettings.Current.MaxFileSize,
                    SupportedExtensions =
                        DocumentSettings.Current.SupportedDocumentExtensions.Select(x => "." + x).ToString(","),
                    MaxFiles = 99,
                    CanDelete = true
                };

                var helper = GetNewHtmlHelper(controller.ControllerContext,uploadFileForm);

                sb.Append(helper.RenderPartialToString("Document", "DragAndDropUploader", uploadFileForm));
                values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("{0}", RequestFormPresentationKeyword.UploadFile), sb.ToString()));
            }
            
            if (PresentationExtensions.IsContentPresententationKeywordInTemplate(string.Format("{0}", RequestFormPresentationKeyword.Captcha), templatePath))
            {
                values.Add(new TemplateFieldValue(TemplateFieldType.Text, string.Format("{0}", RequestFormPresentationKeyword.Captcha), CreateCaptcha()));
            }

            return values;
        }

        private static HtmlHelper GetNewHtmlHelper<T>(ControllerContext controllerContext,T model)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(model), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }


        private static string CreateCaptcha()
        {
            var sb = new StringBuilder();

            sb.Append(string.Format("<span style=\"color:#DD0000\">Resuelva la operación >></span><span id=\"txtCaptchaDiv\" style=\"color:#008000\"></span>"+
                                    "<input type=\"hidden\" id=\"resultCaptcha\" />"+
                                    "<input type=\"text\" name=\"captchaInput\" id=\"captchaInput\" size=\"15\" />"));

            return sb.ToString();
        }

        private static string CreateButtonAction(Controller controller)
        {
            var sb = new StringBuilder();

            sb.Append(string.Format("<button name=\"actionButton\" type=\"button\" onclick=\"javaScript:ValidateForm();\">{0}</button>",controller.Resource("Document,CreateRequestForm")));

            return sb.ToString();
        }

        private static string CreateEntityTypeList(RequestForm requestForm)
        {
            var sb = new StringBuilder();

            sb.Append(string.Format("<select id =\"EntityType\" name=\"EntityType\">"));
            foreach (var docType in requestForm.DocTypes.OrderByDescending(x=> x.Name).ThenBy(x=> x.Name))
            {
                sb.Append(string.Format("<option value=\"{0}\">{1}</option>", docType.Id.ToString(), docType.Name.SingleString));
            }
            sb.Append(string.Format("</select>"));
            return sb.ToString();
        }

        public MvcHtmlString FilterPresentation<T, TListModel>(HtmlHelper helper, TListModel model) where T : StaticContent where TListModel : RenderListViewModel<T>
        {
            throw new NotImplementedException();
        }

        public MvcHtmlString ListPresentation(ICollection<object> items, Controller controller, string baseUrl, IPrincipal user)
        {
            throw new NotImplementedException();
        }

        public bool IsMatch(StaticContent content)
        {
            return false;
        }

        public bool IsMatch(string nameEntity)
        {
            return nameEntity.ToLower() == "requestformpresentation";
        }

        public IList<FriendlyRoute> CreateFriendlyRoute<T>(T entity, IDictionary<string, string> routes, bool list, string routevalues) where T : StaticContent
        {
            throw new NotImplementedException();
        }

        public CultureString GetFriendyRoutesAsCultureString<T>(T entity) where T : StaticContent, IHasFriendlyUrl
        {
            throw new NotImplementedException();
        }

        public enum RequestFormPresentationKeyword
        {
            Field_Name,
            Html,
            EntityTypeList,
            ActionButton,
            UploadFile,
            Captcha,
            FieldSearch
        }
    }
}
