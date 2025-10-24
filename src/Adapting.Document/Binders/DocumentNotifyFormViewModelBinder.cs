namespace Adapting.Document.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;

    using Adapting.Document.Domain;
    using Adapting.Document.Services;

    using Core.Membership;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Models;

    public class DocumentNotifyFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public IUserService UserService { get; set; }

        /// <summary>
        /// Binds the model to a value.
        /// </summary>
        /// <param name="controllerContext">The controller context.</param>
        /// <param name="bindingContext">The binding context.</param>
        /// <returns>
        /// The bounded value.
        /// </returns>
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as DocumentNotifyFormViewModel ?? new DocumentNotifyFormViewModel();

            model.Id = helper.BindGuid("Id");
           
            if (model.Id != Guid.Empty)
            {
                model.Item = DocumentService.GetDocument(model.Id);
            }
            else
            {
                model.DocumentVersion = helper.BindText("version");
                model.DocumentCode = helper.BindText("id");

                model.Item = string.IsNullOrEmpty(model.DocumentVersion) 
                    ? DocumentService.GetDocument(model.DocumentCode) 
                    : DocumentService.GetDocumentByCodeAndVersion(model.DocumentCode, model.DocumentVersion);
            }

            model.DocumentsToNotify = model.Item != null 
                ? new List<Document>() { model.Item } 
                : helper.BindGuidList("ids_check", x => this.DocumentService.GetDocument(x));
           
            var notificationType = helper.BindText("type");
            model.NotifyType = (NotificationType)Enum.Parse(typeof(NotificationType), notificationType, true);

            model.Url = GlobalSettings.Current.SiteUrlForJobs;
            
            if (string.IsNullOrEmpty(model.Url))
            {
                var baseUrl = controllerContext.HttpContext.Request.Url.Authority;
                var scheme = controllerContext.HttpContext.Request.Url.Scheme;
                var url = helper.BindText("url");
                model.Url = string.Format("{0}://{1}{2}", scheme, baseUrl, url);
            }

            model.IncludeAnnexes = helper.BindBool("includeAnnexes");

            model.CustomMessage = HttpUtility.HtmlDecode(helper.BindText("customMessage"));
            model.Subject = helper.BindText("subject");

            model.Recipients = helper.BindGuidList("hUsers", x => UserService.GetUser(x));

            model.UserGroupRecipients = helper.BindGuidList("hUserGroups", x => UserService.GetUserGroup(x));

            var aux = helper.BindText("extraRecipients").Replace("&#13;","\r");
            aux = aux.Replace("&#10;", "\n");
            var extraRecipients = aux.Split('\n');
            
            model.ExtraRecipients = new List<string>();

            foreach (var extra in extraRecipients.Where(extra => !string.IsNullOrEmpty(extra)))
            {
                model.ExtraRecipients.Add(extra);
            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(DocumentNotifyFormViewModel));
        }
    }
}
