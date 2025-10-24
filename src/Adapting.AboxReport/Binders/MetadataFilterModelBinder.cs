namespace Adapting.AboxReport.Binders
{
    using System;
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models;

    public class MetadataFilterModelBinder : IFilteredModelBinder
    {
        #region IFilteredModelBinder Members

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();
            string sessionFilterName = typeof (MetadataFilter).Name;
            var filter = bindingContext.Model as MetadataFilter;

            if (filter == null)
            {
                filter = new MetadataFilter();
            }

            HttpRequestBase request = controllerContext.HttpContext.Request;

            if (request.Form.AllKeys.Length == 0 && request.QueryString.AllKeys.Length == 0 &&
                session.HasValue(sessionFilterName))
            {
                // Aplico el filtro almacenado en la de sesión          
                var sessionFilter = session.GetValue<MetadataFilter>(sessionFilterName);

                filter.SchemaId = sessionFilter.SchemaId;

                return filter;
            }

            filter.SchemaId = helper.BindText("schemaId");
            filter.PageSize = helper.BindInt("pageSize");

            session.SetValue(sessionFilterName, filter);
            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (MetadataFilter));
        }

        #endregion
    }
}