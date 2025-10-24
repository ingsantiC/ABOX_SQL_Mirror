namespace Adapting.News.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Contents;
    using Core.Web.Binding;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Models;
    using Services;

    public class ArticleAnnexFormViewModelBinder : IFilteredModelBinder
    {
        public INewsService NewsService { get; set; }
        public IContentService ContentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ArticleAnnexFormViewModel ?? new ArticleAnnexFormViewModel();

            model.Item = new Annex();

            model.Id = helper.BindGuid("id");            
       
            model.Article = helper.BindEntityByGuidOrString("itemId", x => NewsService.GetArticle(x),x => NewsService.GetArticle(x));

            model.ArticleCode = model.Article.Code;

            model.UploadFileForm = new UploadFileFormViewModel();

            model.UploadFileForm.FileTempId = helper.BindGuid("fileTempId");

            if (model.UploadFileForm.FileTempId != Guid.Empty)
            {
                model.UploadFileForm.File = ContentService.GetFile(model.UploadFileForm.FileTempId);
                model.UploadFileForm.FileName = helper.BindText("fileName");

                model.Item.Path = model.Article.Id + "_" + model.UploadFileForm.File.Path;
            }

            // Recoge el archivo
            try
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["mainFile"];

                if (file != null && file.ContentLength > 0)
                {
                    model.Item = file.ToFile(model.Article.Code) as Annex;
                    model.PostedFile = file;
                    if (model.Item != null)
                    {
                        model.Item.Path = model.Article.Id + "_" + System.IO.Path.GetFileName(file.FileName);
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

            model.Item.Code = model.Article.Code + "_" + DateTime.Now.Ticks;

            if (model.Item.Code.Length > 60)
            {
                model.Item.Code = model.Item.Code.Shorten(60).Sanitize();
            }

            model.Item.RepositoryName = NewsModule.NewsRepository;

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ArticleAnnexFormViewModel));
        }
    }
}
