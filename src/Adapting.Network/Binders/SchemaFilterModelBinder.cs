namespace Adapting.Network.Binders
{
    using System;
    using System.Globalization;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models.Contents;

    public class SchemaFilterModelBinder : IFilteredModelBinder
    {
        public ICustomFieldService customFieldService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(SchemaFilter).Name;

            var filter = bindingContext.Model as SchemaFilter ?? new SchemaFilter();

            // Si exite un filtro en sesión, lo precargamos
            var request = controllerContext.HttpContext.Request;

            if (session.HasValue(sessionFilterName))
            {
                var sessionFilter = session.GetValue<SchemaFilter>(sessionFilterName);

                var entityNameSession = sessionFilter.EntityName;
                var currentEntityName = helper.BindText("entity");

                if (entityNameSession == currentEntityName)
                {
                    if (request.Form.AllKeys.Length == 0 && request.QueryString.AllKeys.Length == 1)
                    {
                        filter.FilterString = sessionFilter.FilterString;
                        filter.EntityType = sessionFilter.EntityType;
                        if (filter.EntityType!=null)
                        {
                            bindingContext.ModelState.SetModelValue("type", new ValueProviderResult(filter.EntityType.Id.ToString(), filter.EntityType.Id.ToString(),CultureInfo.InvariantCulture));
                        }
                        filter.EntityName = sessionFilter.EntityName;
                        filter.SortableList = sessionFilter.SortableList;

                        return filter;
                    }
                }
            }
            filter.FilterString = helper.BindText("filterString");
            filter.EntityType = helper.BindEntityByGuid("type", x => customFieldService.GetEntityType(x));
            filter.EntityName = helper.BindText("entity");
            filter.SortableList = helper.BindBool("sortable");

            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(SchemaFilter));
        }
    }
}
