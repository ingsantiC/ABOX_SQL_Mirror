namespace Adapting.Document.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Binding;
    using Adapting.Document.Domain;
    using Adapting.Document.Models;
    using Adapting.Document.Services;
    using Core.Web.Settings;

    public class CaseFolderNotifyFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }
        
        public IUserService UserService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as CaseFolderNotifyFormViewModel ?? new CaseFolderNotifyFormViewModel();

            model.Id = helper.BindGuid("Id");

            if (model.Id != Guid.Empty)
            {
                model.Item = DocumentService.GetCaseFolder(model.Id);
            }
            else
            {
                model.CaseFolderCode = helper.BindText("id");

                model.Item = DocumentService.GetCaseFolder(model.CaseFolderCode);
            }

            model.CaseFoldersToNotify = model.Item != null
                ? new List<CaseFolder>() { model.Item }
                : helper.BindGuidList("ids_check", x => this.DocumentService.GetCaseFolder(x));

            model.NotifyType = NotificationType.Notify;

             model.Url = GlobalSettings.Current.SiteUrlForJobs;

             if (string.IsNullOrEmpty(model.Url))
             {
                 var baseUrl = controllerContext.HttpContext.Request.Url.Authority;
                 var scheme = controllerContext.HttpContext.Request.Url.Scheme;
                 var url = helper.BindText("url");
                 model.Url = string.Format("{0}://{1}{2}", scheme, baseUrl, url);
             }

            model.CustomMessage = HttpUtility.HtmlDecode(helper.BindText("customMessage"));
            model.Subject = helper.BindText("subject");

            model.Recipients = helper.BindGuidList("hUsers", x => UserService.GetUser(x));

            var extraRecipients = helper.BindText("extraRecipients").Split('\n');
            model.ExtraRecipients = new List<string>();
            foreach (var extra in extraRecipients)
            {
                if (!string.IsNullOrEmpty(extra))
                {
                    model.ExtraRecipients.Add(extra);
                }
            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CaseFolderNotifyFormViewModel));
        }
    }
}
