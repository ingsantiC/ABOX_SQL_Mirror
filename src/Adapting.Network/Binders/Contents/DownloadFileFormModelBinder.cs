namespace Adapting.Network.Binders.Contents
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Contents;
    using Core.Web.Binding;
    using Models.Contents;
    using Core.Web.Extensions;
    using Core.Web.Models;

    public class DownloadFileFormModelBinder : IFilteredModelBinder
    {
        public IContentService ContentService { get; set; }
        public ICategoryService CategoryService { get; set; }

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

            var model = bindingContext.Model as DownloadFileFormModel ?? new DownloadFileFormModel();

            model.Item = new DownloadFile();

            model.Id = helper.BindGuid("id");

            model.Item.Alt = helper.BindCultureString("alt");
            model.Item.Title = helper.BindCultureString("title");
            model.Item.FileType = helper.BindEnum<DownloadsType>("fileType");
            model.Item.Category = helper.BindEntityByGuid("parentId", x => CategoryService.GetCategory(x));

            model.UploadFileForm = new UploadFileFormViewModel();

            model.UploadFileForm.FileTempId = helper.BindGuid("fileTempId");

            var code = Guid.NewGuid();
            if (model.UploadFileForm.FileTempId != Guid.Empty)
            {
                model.UploadFileForm.File = ContentService.GetFile(model.UploadFileForm.FileTempId);
                model.UploadFileForm.FileName = helper.BindText("fileName");

                model.Item.Path = code + "_" + model.UploadFileForm.File.Path;
            }

            // Recoge el archivo
            try
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["mainFile"];

                if (file != null && file.ContentLength > 0)
                {
                    var file1 = file.ToFile(code.ToString());
                    model.Item = file1 as DownloadFile;

                    model.PostedFile = file;
                    model.Item.Path = code + "_" + System.IO.Path.GetFileName(file.FileName);
                }
            }
            catch (KeyNotFoundException)
            {
                // No hacemos nada, no esta el fichero
            }

            // Si no se indica un nombre alternativo, se quedará con el nombre del fichero físico
            if (!string.IsNullOrEmpty(helper.BindText("fileName")))
            {
                model.Item.Name = helper.BindText("fileName");
            }

            model.Item.Language = helper.BindText("language");

            model.Item.Description = helper.BindText("description");

            model.SimpleTitle = helper.BindText("simpleTitle");

            model.Item.Code = code + "_" + DateTime.Now.Ticks;

            if (model.Item.Code.Length > 60)
            {
                model.Item.Code = model.Item.Code.Shorten(60).Sanitize();
            }

            model.Item.RepositoryName = NetworkModule.DownloadsRepository;

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(DownloadFileFormModel));
        }
    }
}
