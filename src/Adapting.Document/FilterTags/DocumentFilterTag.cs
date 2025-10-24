namespace Adapting.Document.FilterTags
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Exceptions;
    using Core.Creators;
    using Core.Metadata;
    using Core.Web.Attributes;
    using Core.Web.Binding;
    using Core.Web.Tags;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Network.Helpers.Parsers;
    using Services;

    [FilterTag(typeof(Document))]
    public class DocumentFilterTag : IFilterTag
    {
        public DocumentRegistryMode Mode { get; set; }
        public DocumentType DocumentType { get; set; }

        public EntityTypeBase GetEntityType()
        {
            return this.DocumentType;
        }

        public void BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            this.DocumentType = helper.BindEntityByGuidOrString("hDocumentTypeId", x => documentService.GetDocumentType(x), x => documentService.GetDocumentType(x));

            try
            {
                this.Mode = (DocumentRegistryMode)Enum.Parse(typeof(DocumentRegistryMode), helper.BindText("mode"));
            }
            catch (Exception)
            {
                this.Mode = DocumentRegistryMode.Normal;
            }
        }

        public IEnumerable<object> Apply(IEnumerable<object> collection)
        {
            var filterCollection = collection as IEnumerable<Document>;

            if (filterCollection != null)
            {
                filterCollection = filterCollection.Where(x => x.Mode == this.Mode);

                if (this.DocumentType != null)
                {
                    filterCollection = filterCollection.Where(x => x.EntityType == this.DocumentType);
                }

                return filterCollection;
            }

            return collection;
        }

        public void CreateLabel(string tempFile, string code)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var document = documentService.GetDocument(code);

            if (document == null)
            {
                throw new ResourceNotFoundException(string.Format("No se ecuentra el documento {0}", code));
            }

            var title = new StringParser().Parse(document.Title.SingleString, 40);

            new BarcodeCreator().CreateBarcodePdf(tempFile, document.Code, title);

            documentService.LabelDocument(document);
        }

        public void CreateLabels(string tempFile, object entities)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var documents = entities as IEnumerable<Document>;

            if (documents == null)
            {
                throw new ArgumentNullException("documents");
            }

            new BarcodeCreator().CreateBarcodePdf(tempFile, documents);

            foreach (var document in documents)
            {
                documentService.LabelDocument(document);
            }

        }

        public void UndoLabel(string code)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var document = documentService.GetDocument(code);

            if (document == null)
            {
                throw new ResourceNotFoundException(string.Format("No se ecuentra el documento {0}", code));
            }

            documentService.UndoLabelDocument(document);
        }

        public void UndoLabels(object entities)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var documents = entities as IEnumerable<Document>;

            if (documents == null)
            {
                throw new ArgumentNullException("documents");
            }
            
            foreach (var document in documents)
            {
                documentService.UndoLabelDocument(document);
            }
        }
    }
}
