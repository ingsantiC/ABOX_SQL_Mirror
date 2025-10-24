namespace Adapting.Document.Binders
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

    public class DocumentAnnexFormViewModelBinder : IFilteredModelBinder
    {
        public IContentService ContentService { get; set; }
        public IDocumentService DocumentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as DocumentAnnexFormViewModel ?? new DocumentAnnexFormViewModel();

            model.Item = new File();

            model.Id = helper.BindGuid("id");            
            
            var documentId = helper.BindGuid("itemId");
            model.NumberOfPages = helper.BindInt("NumberOfPages");

            if (documentId != Guid.Empty)
            {
                model.Document = DocumentService.GetDocument(documentId);                               
            }
            else
            {
                var documentVersion = helper.BindText("version");
                var documentCode = helper.BindText("itemId");

                model.Document = string.IsNullOrEmpty(documentVersion) ? DocumentService.GetActiveDocumentVersionByCode(documentCode) : DocumentService.GetDocumentByCodeAndVersion(documentCode, documentVersion);
            }

            model.DocumentCode = model.Document != null ? model.Document.Code : string.Empty;

            model.UploadFileForm = new UploadFileFormViewModel();

            var guid = helper.BindGuid("fileTempId");

            if (guid == Guid.Empty)
            {
                model.UploadFileErrorMessage = helper.BindText("FileTempId");
            }

            model.UploadFileForm.FileTempId = helper.BindGuid("fileTempId");

            if (model.UploadFileForm.FileTempId != Guid.Empty)
            {
                model.UploadFileForm.File = ContentService.GetFile(model.UploadFileForm.FileTempId);
                model.UploadFileForm.FileName = helper.BindText("fileName");

                model.Item.Path = model.Document.Id + "_" + model.UploadFileForm.File.Path;
            }

            // Recoge el archivo
            try
            {
                HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["mainFile"];

                if (file != null && file.ContentLength > 0)
                {
                    model.Item = file.ToFile(model.Document.Code);
                    model.PostedFile = file;
                    model.Item.Path = model.Document.Id + "_" + System.IO.Path.GetFileName(file.FileName);
                }
            }
            catch (KeyNotFoundException)
            {
                // No hacemos nada, no esta el fichero
            }

            //se agrega en el modelo la ruta antgua del anexo a reemplazar para poder contar
            //y restar la cantidad de paginas
            if (!string.IsNullOrEmpty(model.Item.Path) && model.Id != Guid.Empty)
            {
                var file = ContentService.GetFile(model.Id);
                if (file != null)
                {
                    model.OldFilePath = file.Path;
                    model.OldMimeType = file.MimeType;
                }
            }


            // Si no se indica un nombre alternativo, se quedará con el nombre del fichero físico
            if (!string.IsNullOrEmpty(helper.BindText("fileName")))
            {
                model.Item.Name = helper.BindText("fileName");
            }

            model.Item.Language = helper.BindText("language");

            model.Item.Description = helper.BindText("description");

            model.Item.Code = model.DocumentCode + "_" + DateTime.Now.Ticks;

            if (model.Item.Code.Length > 60)
            {
                model.Item.Code = model.Item.Code.Shorten(60).Sanitize();
            }

            model.Item.RepositoryName = DocumentModule.DocumentRepository;

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(DocumentAnnexFormViewModel));
        }
    }
}
