using System;
using System.Web.Mvc;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Core.Web.Binding;

namespace Adapting.Archivo.Binders
{
    public class ServiceListViewModelBinder : IFilteredModelBinder
    {
        public IServiceService ServiceService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as ServiceListViewModel ?? new ServiceListViewModel();
            model.Items = helper.BindGuidList("ids_check", x => ServiceService.GetService(x));

            model.ExternalGuids = helper.BindRawGuidList("externalIds");

            if (model.ListInfo != null)
            {
                var request = controllerContext.HttpContext.Request;
                string serviceOrderBy = request.QueryString["OrderBy"];
                if (!string.IsNullOrEmpty(serviceOrderBy))
                {
                    var order = serviceOrderBy.Split(',');
                    model.ListInfo.SortColumn = order[0];
                    model.ListInfo.SortAscending = bool.Parse(order[1]);
                }
                else
                {
                    model.ListInfo.SortColumn = "DateCreated";
                    model.ListInfo.SortAscending = true;
                }


                string format = helper.BindText("format");
                model.ListInfo.Format = format;
            }

            var goUrl = helper.BindText("GoUrl");
            if (!string.IsNullOrWhiteSpace(goUrl))
                model.ActionToRedirect = System.Web.HttpUtility.UrlDecode(goUrl);

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (ServiceListViewModel));
        }
    }
}
