namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Binding;
    using Models.Portal;

    public class SiteViewListViewModelBinder : IFilteredModelBinder
    {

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

            var model = bindingContext.Model as SiteViewListViewModel ?? new SiteViewListViewModel();

            model.Items = helper.BindIdList("Ids_Check", x => SiteService.GetSiteView(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (SiteViewListViewModel));
        }
    }
}
