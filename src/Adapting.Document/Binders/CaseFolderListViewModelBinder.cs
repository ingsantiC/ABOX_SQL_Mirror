using Adapting.Core.Web.Models;

namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Web.Settings;
    using Core.Web.Binding;
    using Models;
    using Services;

    public class CaseFolderListViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as CaseFolderListViewModel ?? new CaseFolderListViewModel();

            model.Items = helper.BindGuidList("Ids_Check", x => DocumentService.GetCaseFolder(x));
            var urlReport = controllerContext.HttpContext.Request.Url.ToString();

            model.Format = helper.BindText("format");

            if(model.ListInfo != null)
            {
                model.ListInfo.Format = model.Format;

                if (!string.IsNullOrEmpty(model.ListInfo.Format))
                {
                    string caseFolderPage = controllerContext.HttpContext.Request.Form["casefolderpage"];
                    string caseFolderPageSize = controllerContext.HttpContext.Request.Form["casefolderpagesize"];

                    if (!string.IsNullOrEmpty(caseFolderPage) && !string.IsNullOrEmpty(caseFolderPageSize))
                    {
                        model.ListInfo.Page = int.TryParse(caseFolderPage, out int valueCaseFolderPage) ? valueCaseFolderPage : 1;
                        model.ListInfo.PageSize = int.TryParse(caseFolderPageSize, out int valueCaseFolderPageSize) ? valueCaseFolderPageSize : GlobalSettings.Current.PageSize;
                    }
                }
            }


            model.ExternalGuids = helper.BindRawGuidList("externalIds");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CaseFolderListViewModel));
        }
    }
}
