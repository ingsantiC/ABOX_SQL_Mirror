namespace Adapting.Network.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Network.Services;
    using Core.Banners;
    using Core.Contents;
    using Core.Web.Binding;
    using Models;

    public class BannerFileFormViewModelBinder : IFilteredModelBinder
    {
        public IFileService FileService { get; set; }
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

            var model = bindingContext.Model as BannerFileFormViewModel ?? new BannerFileFormViewModel();

            model.Banner = helper.BindEntityByGuid("banner", x => this.BannerService.GetBanner(x));
            
            model.Id = helper.BindGuid("Id");

            model.Item = new BannerFile();

            model.Item.Title = helper.BindCultureString("title");
            model.Item.Description = helper.BindCultureString("Description");
            model.Item.Link = helper.BindUrl("Link");

            model.Item.Banner = helper.BindEntityByGuid("banner", x => this.BannerService.GetBanner(x));            

            model.Item.DownloadFile = helper.BindEntityByGuid("Gallery", x => this.FileService.GetDowloadFile(x));
            model.Item.NewWindow = helper.BindBool("newWindow");

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(BannerFileFormViewModel));
        }
    }
}
