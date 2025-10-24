namespace Adapting.News.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Adapting.Core.Contents;
    using Adapting.Core.Web.Binding;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.News.Models;
    using Adapting.News.Services;
    using Common.Util;

    public class WebPageAnnexFormViewModelBinder : IFilteredModelBinder
    {
        public IWebManagerService WebManagerService { get; set; }
        public IContentService ContentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as WebPageAnnexFormViewModel ?? new WebPageAnnexFormViewModel();

            model.Item = new Annex();

            model.Id = helper.BindGuid("id");

            model.WebPage = helper.BindEntityByGuidOrString("itemId", x => WebManagerService.GetWebPage(x), x => WebManagerService.GetWebPage(x));

            model.WebPageCode = model.WebPage.Code;

            model.UploadFileForm = new UploadFileFormViewModel();

            model.UploadFileForm.FileTempId = helper.BindGuid("fileTempId");

            if (model.UploadFileForm.FileTempId != Guid.Empty)
            {
                model.UploadFileForm.File = ContentService.GetFile(model.UploadFileForm.FileTempId);
                model.UploadFileForm.FileName = helper.BindText("fileName");

                model.Item.Path = model.WebPage.Id + "_" + model.UploadFileForm.File.Path;
            }

            // Recoge el archivo
            try
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["mainFile"];

                if (file != null && file.ContentLength > 0)
                {
                    model.Item = file.ToFile(model.WebPage.Code) as Annex;
                    model.PostedFile = file;
                    if (model.Item != null)
                    {
                        model.Item.Path = model.WebPage.Id + "_" + System.IO.Path.GetFileName(file.FileName);
                    }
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

            model.Item.Code = model.WebPage + "_" + DateTime.Now.Ticks;

            if (model.Item.Code.Length > 60)
            {
                model.Item.Code = model.Item.Code.Shorten(60).Sanitize();
            }

            model.Item.RepositoryName = NewsModule.NewsRepository;

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(WebPageAnnexFormViewModel));
        }
    }
}
