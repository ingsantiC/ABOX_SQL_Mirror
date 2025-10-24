namespace Adapting.CustomAmerica.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Adapting.Document.Services;
    using Adapting.Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Document.Domain.Compress;

    public class DocumentInactiveSearchModelBinder : IFilteredModelBinder
    {
        private ICompressService _CompressService;

        private ICompressService CompressService
        {
            get { return _CompressService ?? (_CompressService = ServiceLocator.Current.GetInstance<ICompressService>()); }
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var model = bindingContext.Model as DocumentInactiveSearchModel ?? new DocumentInactiveSearchModel();
            var helper = new ModelBindingHelper(bindingContext);


            ValueProviderResult hDocumentsType = bindingContext.ValueProvider.GetValue("hDocumentsTypeCompressed");
            model.DocumentTypeValue = hDocumentsType?.AttemptedValue;
            if (!string.IsNullOrEmpty(model.DocumentTypeValue))
            {
                DocumentTypeCompressed documentTypeCompressed = CompressService.GetDocumentTypeCompressed(model.DocumentTypeValue);
                model.DocumentType = documentTypeCompressed != null ? documentTypeCompressed : null;

            }

            var pageSize = bindingContext.ValueProvider.GetValue("pageSize"); 
            model.NumbersPagination = pageSize != null ? pageSize.AttemptedValue : "";

            model.MinimumCreationDate = helper.BindNullableDateTime("minimumCreationDate");
            model.MaximumCreationDate = helper.BindNullableDateTime("maximumCreationDate");
            var request = controllerContext.HttpContext.Request;
            model.DocumentsListInfo = new ListInfo();
            int documentpage;
            model.DocumentsListInfo.Page = int.TryParse(request.QueryString["page"], out documentpage)
                                               ? documentpage
                                               : 1;

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(DocumentInactiveSearchModel));
        }
    }
}
