namespace Adapting.Document.FilterTags
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Exceptions;
    using Core.Creators;
    using Core.Web.Attributes;
    using Core.Web.Binding;
    using Core.Web.Tags;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Network.Helpers.Parsers;
    using Services;

    [FilterTag(typeof(CaseFolder))]
    public class CaseFolderFilterTag : IFilterTag
    {
        public CaseFolderType CaseFolderType { get; set; }

        public void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            this.CaseFolderType = helper.BindEntityByGuid("hCaseFolderTypeId", x => documentService.GetCaseFolderType(x));
        }

        public IEnumerable<object> Apply(IEnumerable<object> collection)
        {
            var filterCollection = collection as IEnumerable<CaseFolder>;

            if (filterCollection != null)
            {
               if (this.CaseFolderType != null)
                {
                    filterCollection = filterCollection.Where(x => x.EntityType == this.CaseFolderType);
                }

                return filterCollection;
            }

            return collection;
        }

        public void CreateLabel(string tempFile, string code)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var caseFolder = documentService.GetCaseFolder(code);

            if (caseFolder == null)
            {
                throw new ResourceNotFoundException(string.Format("No se ecuentra el expediente {0}", code));
            }

            var title = new StringParser().Parse(caseFolder.Title.SingleString, 40);
            
            new BarcodeCreator().CreateBarcodePdf(tempFile, caseFolder.Code, title);

            documentService.LabelCaseFolder(caseFolder);
        }

        public void CreateLabels(string tempFile,object entities)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var casefolders = entities as IEnumerable<CaseFolder>;

            if (casefolders == null)
            {
                throw new ArgumentNullException("CaseFolders");
            }

            new BarcodeCreator().CreateBarcodePdf(tempFile, casefolders);
            
            foreach (var casefolder in casefolders)
            {
                documentService.LabelCaseFolder(casefolder);
            }
        }

        public void UndoLabel(string code)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var caseFolder = documentService.GetCaseFolder(code);

            if (caseFolder == null)
            {
                throw new ResourceNotFoundException(string.Format("No se ecuentra el expediente {0}", code));
            }

            documentService.UndoLabelCaseFolder(caseFolder);
        }

        public void UndoLabels(object entities)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var casefolders = entities as IEnumerable<CaseFolder>;

            if (casefolders == null)
            {
                throw new ArgumentNullException("CaseFolders");
            }

            foreach (var casefolder in casefolders)
            {
                documentService.UndoLabelCaseFolder(casefolder);
            }
        }
    }
}
