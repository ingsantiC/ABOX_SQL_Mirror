namespace Adapting.Document.Forms.Actions
{
    using System.ComponentModel.Composition;
    using System.IO;
    using System.Web.Mvc;
    using Common.BaseResults;
    using Common.Messaging;
    using Common.Util;
    using Core.Contents;
    using Core.Forms;
    using Core.Forms.Actions;
    using Core.Template;
    using Core.Web.Helpers;
    using Core.Web.Settings;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Network;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Services;

    /// <summary>
    /// Crea un documento a partir de los valores introducidos en un formulario, a partir de una plantilla
    /// y de un tipo específico, y en una carpeta
    /// </summary>
    [Export(typeof(IFormAction))]
    public class CreateDocumentAction : IFormAction
    {
        public BaseResult Execute(FormActionContextBase context, IList<FormActionParam> actionParams)
        {
            var defaultLanguage = GlobalSettings.Current.AvailableCultures[0];

            var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();


            var templateCode= string.Empty;
            var folderCode = string.Empty;
            var documentTypeCode = string.Empty;
            var guid = Guid.NewGuid();


            foreach (var formActionParam in actionParams)
            {
                switch (formActionParam.Name)
                {
                    case "templateCode":
                        templateCode = formActionParam.Value;
                        break;
                    case "folderCode":
                        folderCode = formActionParam.Value;
                        break;
                    case "documentTypeCode":
                        documentTypeCode = formActionParam.Value;
                        break;
                }
            }

            var template = templateService.GetTemplate(templateCode);

            var templateFile = template.TemplateFiles.Where(x => x.Language == defaultLanguage).FirstOrDefault();

            if (templateFile != null)
            {
                var templateType = Path.GetExtension(templateFile.Path);

                var engine = TemplateEngineFactory.GetTemplateEngine(templateType);

                var documentName = string.Format("{0}{1}",
                                                 repositoryService.GetRepository(FileRepository.TempRepository).RootPath,
                                                 guid);
                var templateName = string.Format("{0}{1}",
                                                 repositoryService.GetRepository(NetworkModule.TemplateRepository).
                                                     RootPath,
                                                 templateFile.Path);

                var documentPath = documentName + templateType;

                var values = new List<TemplateFieldValue>();

                foreach (var formField in context.Form.FormFields)
                {
                    if (formField.Type==TemplateFieldType.Image)
                    {
                        switch (Path.GetExtension(templateFile.Path))
                        {
                            case ".docx":
                                context.FormFieldValues[formField] =
                                    repositoryService.GetRepository(NetworkModule.FormPhotosRepository).RootPath +
                                    context.FormFieldValues[formField];
                                break;
                            case ".html":
                                context.FormFieldValues[formField] = string.Format("{1}/Data/FormPhotos/{0}", context.FormFieldValues[formField], BaseUrlHelper.GetBaseUrl(context.HttpContext));
                                break;
                        }
                    }

                    values.Add(new TemplateFieldValue(formField.Type, formField.Code, context.FormFieldValues[formField]));
                }

                
                engine.ApplyTemplate(templateName, documentPath, values);

                //Creamos el FileContent con el documento
                var file = new Core.Contents.File
                               {
                                   MimeType = MimeHelper.MimeType(documentPath),
                                   Code = guid.ToString(),
                                   Path = Path.GetFileName(documentPath),
                                   Name = Path.GetFileName(documentPath).Shorten(250),
                                   RepositoryName = FileRepository.TempRepository
                               };

                contentService.SaveFile(file);

                var myFile = repositoryService.GetRepository(FileRepository.TempRepository).GetContent(documentPath);

                file.Size = myFile.Length;

                myFile.Close();

                contentService.SaveFile(file);

                var documentType = documentService.GetDocumentType(documentTypeCode) ??
                                   documentService.GetDocumentType(DocumentType.RootCode);

                var folder = documentService.GetFolder(folderCode) ??
                                   documentService.GetFolder(Folder.RootCode);

                return new BaseResult(true, string.Empty, string.Format("{0}/Document/Documents/New_Step1?type={3}&itemId={2}&documentName={1}&formNew=true&hdocumentTypeId={4}&folder={5}", BaseUrlHelper.GetBaseUrl(context.HttpContext), guid, file.Id, templateType,documentType==null?Guid.Empty:documentType.Id, folder == null?Guid.Empty:folder.Id));
                    
            }

            return new BaseResult(false);
        }

        public BaseResult Validate(FormAction formAction)
        {
            throw new NotImplementedException();
        }

        public string GetDescription()
        {
            return "Crea un documento con los datos introducidos  en el formulario, a partir de una plantilla";
        }
    }
}
