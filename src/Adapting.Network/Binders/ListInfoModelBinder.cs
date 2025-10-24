namespace Adapting.Network.Web.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Web.Binding;
    using Adapting.Core.Web.Models;
    using Adapting.Core.Web.Settings;

    public class ListInfoModelBinder : IFilteredModelBinder
    {        
        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ListInfo));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var request = controllerContext.HttpContext.Request;

            var listInfo = new ListInfo();

            int page;

            int.TryParse(request.QueryString["page"], out page);

            listInfo.Page = page == 0 ? 1 : page;

            int pageSize;

            int.TryParse(request.QueryString["pageSize"], out pageSize);

            listInfo.PageSize = pageSize == 0 ? GlobalSettings.Current.PageSize : pageSize;

            string orderBy = request.QueryString["orderBy"];

            if (!string.IsNullOrEmpty(orderBy))
            {
                var order = orderBy.Split(',');

                listInfo.SortColumn = order[0];
                listInfo.SortAscending = bool.Parse(order[1]);
            }

            string format = request.QueryString["format"];

            listInfo.Format = string.IsNullOrEmpty(format) ? string.Empty : format;

            return listInfo;
        }
    }
}
