namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Banners;
    using Core.Web.Binding;
    using Models;

    public class BannerFilesListViewModelBinder : IFilteredModelBinder
    {
        public IBannerService BannerService { get; set; }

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

            var model = bindingContext.Model as BannerFileListViewModel ?? new BannerFileListViewModel();

            model.Banner = helper.BindEntityByGuid("banner", x => this.BannerService.GetBanner(x));

            model.Items = helper.BindGuidList("ids_check", x => this.BannerService.GetBannerFile(x));

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(BannerFileListViewModel));
        }
    }
}
