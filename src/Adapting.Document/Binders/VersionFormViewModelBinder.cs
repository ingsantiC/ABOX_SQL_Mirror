namespace Adapting.Document.Binders
{
    using System;    
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Core.Contents;
    using Core.Web.Models;
    using Models;
    using Services;
    using System.Collections.Generic;

    public class VersionFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }
        public IContentService ContentService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(VersionFormViewModel));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as VersionFormViewModel ?? new VersionFormViewModel();            

            model.VersionSerieId = helper.BindGuid("versionSerieId");

            model.VersionType = helper.BindText("versionType");

            switch (model.VersionType)
            {
                case "major":
                    model.MajorVersion = true;
                    break;

                case "menor":
                    model.MajorVersion = false;
                    break;

                case "manual":
                    model.MajorVersion = false;
                    model.Version = helper.BindText("versionTextBox");
                    break;

				case "anonimo":
                    model.AnonimoVersion = true;
                    break;			   
            }

            model.VersionDetail = helper.BindText("versionDetail");

            model.AlternativeFileName = helper.BindText("fileName");

            if (model.VersionSerieId != Guid.Empty)
            {
                model.LatestVersion = DocumentService.GetActiveVersion(model.VersionSerieId) ??
                                      DocumentService.GetLatestDocumentVersion(model.VersionSerieId);
            }

            model.FileTempId = helper.BindGuid("fileTempId");
            if (model.FileTempId == Guid.Empty)
            {
                model.UploadFileErrorMessage = helper.BindText("FileTempId");
            }

            model.FileTempName = helper.BindText("fileTempName");

            var filesAnnexId = helper.BindText("filesAnnexsTempId");
            if (!string.IsNullOrEmpty(filesAnnexId))
            {
                foreach (var guidAnnex in filesAnnexId.Split(','))
                {
                    Guid gout;
                    if (Guid.TryParse(guidAnnex, out gout))
                    {
                        if (model.FileTempToAnnexes == null)
                        {
                            model.FileTempToAnnexes = new List<Guid>();
                        }

                        if (!model.FileTempToAnnexes.Contains(gout))
                        {
                            model.FileTempToAnnexes.Add(gout);
                        }
                    }
                    else
                    {
                        model.UploadFileErrorMessage = guidAnnex;
                    }
                }
            }

            model.IsExistentDocument = helper.BindBool("checkSelectFromExistentDocument");

            var existentDocumentId= helper.BindGuid("existentDocumentId");

            if(existentDocumentId!=Guid.Empty)
            {
                model.ExistentDocument = DocumentService.GetDocument(existentDocumentId);
            }

            if (model.FileTempId != Guid.Empty)
            {

                var tempFile = ContentService.GetFile(model.FileTempId);

                model.UploadFileForm = new UploadFileFormViewModel
                {
                    File = tempFile,
                    FileName = model.FileTempName
                };
            }             

            return model;
        }
    }
}
