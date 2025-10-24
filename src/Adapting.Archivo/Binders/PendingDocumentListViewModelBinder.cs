using System;
using System.Web;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Models;

namespace Adapting.Archivo.Binders
{
    public class PendingDocumentListViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            HttpRequestBase request = controllerContext.HttpContext.Request;
            var model = bindingContext.Model as PendingDocumentListViewModel ?? new PendingDocumentListViewModel();
           
            // Si exite un filtro en sesión, lo precargamos

            model.DocumentPageInfo = new ListInfo();

            //Paginador de documentos
            int documentpage;

            model.DocumentPageInfo.Page = int.TryParse(request.QueryString["documentpage"], out documentpage)
                                               ? documentpage
                                               : 1;

            int documentpageSize;


            model.DocumentPageInfo.PageSize = int.TryParse(request.QueryString["documentpageSize"], out documentpageSize)
                                                  ? documentpageSize
                                                  : Core.Web.Settings.GlobalSettings.Current.PageSize;
         

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(PendingDocumentListViewModel));
        }
    }
}
