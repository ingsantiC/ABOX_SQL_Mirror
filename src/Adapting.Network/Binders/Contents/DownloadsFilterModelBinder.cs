namespace Adapting.Network.Binders.Contents
{
    using System;
    using System.Globalization;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models.Contents;

    public class DownloadsFilterModelBinder : IFilteredModelBinder
    {
        public ICategoryService CategoryService { get; set; }

        public ISiteService SiteService { get; set; }

        /// <summary>
        /// Enlaza el modelo a un valor utilizando el contexto del controlador y el contexto de enlace especificados.
        /// </summary>
        /// <returns>
        /// Valor enlazado.
        /// </returns>
        /// <param name="controllerContext">Contexto del controlador.</param><param name="bindingContext">Contexto de enlace.</param>
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as DownloadsFilter ?? new DownloadsFilter();
        
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(DownloadsFilter).Name;

            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                // Aplico el filtro almacenado en la de sesión            
                var sessionFilter = session.GetValue<DownloadsFilter>(sessionFilterName);

                model.FilterString = sessionFilter.FilterString;

                if (sessionFilter.Category !=null)
                {
                    model.Category = CategoryService.GetCategory(sessionFilter.Category.Id);
                }
                
                if (model.Category!=null)
                {
                    bindingContext.ModelState.SetModelValue("category",
                                                            new ValueProviderResult(model.Category.Id,
                                                                                    model.Category.Id.ToString(),
                                                                                    CultureInfo.InvariantCulture));
                }

                return model;
            }


            model.FilterString = helper.BindText("filterString");

            model.Category = helper.BindEntityByGuid("category", x => CategoryService.GetCategory(x));
            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, model);

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(DownloadsFilter));
        }
    }
}
