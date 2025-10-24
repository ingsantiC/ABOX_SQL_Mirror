namespace Adapting.Network.Binders.Contents
{
    using System;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Web.Binding;
    using Models.Contents;

    public class DownloadsListViewModelBinder : IFilteredModelBinder
    {
        public IFileService FileService { get; set; }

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

            var model = bindingContext.Model as DownloadFileListModel ?? new DownloadFileListModel();

            model.Items = helper.BindGuidList("ids_check", x => FileService.GetDowloadFile(x));

            model.Render = helper.BindBool("render");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(DownloadFileListModel));
        }
    }
}
