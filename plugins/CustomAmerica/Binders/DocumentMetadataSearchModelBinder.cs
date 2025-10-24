namespace Adapting.CustomAmerica.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using System.Web;
    using Adapting.Core.Metadata;
    using Adapting.Core.Contents;
    using Adapting.Document.Services;
    using Adapting.Core.Web.Models;
    using System.Linq;

    public class DocumentMetadataSearchModelBinder : IFilteredModelBinder
    {
        public ICustomFieldService CustomFieldService { get; set; }

        public IDocumentService DocumentService { get; set; }

        public ITrdVersionService TrdVersionService { get; set; }
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {


            var model = bindingContext.Model as DocumentMetadataSearchModel ?? new DocumentMetadataSearchModel();
            var helper = new ModelBindingHelper(bindingContext);

            var id_1 = bindingContext.ValueProvider.GetValue("id_1");
            int id_1n;
            model.Meta_1 = id_1 != null && Int32.TryParse(id_1.AttemptedValue, out id_1n) ? CustomFieldService.GetField(id_1n) : null;


            var id_2 = bindingContext.ValueProvider.GetValue("id_2");
            int id_2n;
            model.Meta_2 = id_2 != null && Int32.TryParse(id_2.AttemptedValue, out id_2n) ? CustomFieldService.GetField(id_2n) : null;

            var id_3 = bindingContext.ValueProvider.GetValue("id_3");
            int id_3n;
            model.Meta_3 = id_3 != null && Int32.TryParse(id_3.AttemptedValue, out id_3n) ? CustomFieldService.GetField(id_3n) : null;

            var id_4 = bindingContext.ValueProvider.GetValue("id_4");
            int id_4n;
            model.Meta_4 = id_4 != null && Int32.TryParse(id_4.AttemptedValue, out id_4n) ? CustomFieldService.GetField(id_4n) : null;

            var metaValue_0 = bindingContext.ValueProvider.GetValue("metaValue_0");
            model.MetaValue_0 = metaValue_0 != null ? metaValue_0.AttemptedValue : "";

            var version = helper.BindBool("versiones");
            model.version = version;

            var objeto = helper.BindText("Objeto");
            model.Objeto = objeto;

            ValueProviderResult hDocumentsType = bindingContext.ValueProvider.GetValue("hDocumentsType");
            //string id_documenttype;
            model.DocumentTypeValue = hDocumentsType?.AttemptedValue;
            //Guid.TryParse(hDocumentsType.AttemptedValue, out Guid result);
            model.DocumentType = hDocumentsType != null && !string.IsNullOrEmpty(hDocumentsType?.AttemptedValue) ? DocumentService.GetDocumentType(hDocumentsType?.AttemptedValue) : null;
            if (model.DocumentType == null)
            {
                bool hdocumenttype = Guid.TryParse(hDocumentsType?.AttemptedValue, out Guid result);
                model.DocumentType = hDocumentsType != null && hdocumenttype ? DocumentService.GetDocumentType(result) : null;

            }

            ValueProviderResult trdVersion = bindingContext.ValueProvider.GetValue("TrdVersion");
            model.TrdVersion = trdVersion != null && !string.IsNullOrEmpty(trdVersion?.AttemptedValue) ? TrdVersionService.TrdVersions.Where(x=>x.VersionLabel == trdVersion.AttemptedValue).FirstOrDefault() : null;
            if (model.TrdVersion == null)
            {
                 Guid.TryParse(trdVersion?.AttemptedValue, out Guid resultId);
                model.TrdVersion = trdVersion != null ? TrdVersionService.GetTrdVersion(resultId) : null;

            }

            model.TrdVersionValue = model.TrdVersion != null ? model.TrdVersion.Id.ToString() : string.Empty;



            if (model.Meta_1 != null && model.Meta_1?.Type.ToLower() == "contactdatabaselink")
            {
                var metaValue_1 = bindingContext.ValueProvider.GetValue("field"+ model.Meta_1.Id +"_"+ model.Meta_1.Schema.Id);
                model.MetaValue_1 = metaValue_1 != null ? metaValue_1.AttemptedValue : "";
            }
            else if (model.Meta_1 != null && model.Meta_1?.Type.ToLower() == "customorganizationdatabaselink")
            {
                var metaValue_1 = bindingContext.ValueProvider.GetValue("metaValueOrg1");
                model.MetaValue_1 = metaValue_1 != null ? metaValue_1.AttemptedValue : "";
            }
            else
            {
                var metaValue_1 = bindingContext.ValueProvider.GetValue("metaValue_1");
                model.MetaValue_1 = metaValue_1 != null ? metaValue_1.AttemptedValue : "";
            }


            if (model.Meta_2 != null && model.Meta_2?.Type.ToLower() == "contactdatabaselink")
            {
                var metaValue_2 = bindingContext.ValueProvider.GetValue("field" + model.Meta_2.Id + "_" + model.Meta_2.Schema.Id);
                model.MetaValue_2 = metaValue_2 != null ? metaValue_2.AttemptedValue : "";
            }
            else if (model.Meta_2 != null && model.Meta_2?.Type.ToLower() == "customorganizationdatabaselink")
            {
                var metaValue_2 = bindingContext.ValueProvider.GetValue("metaValueOrg2");
                model.MetaValue_2 = metaValue_2 != null ? metaValue_2.AttemptedValue : "";
            }
            else
            {
                var metaValue_2 = bindingContext.ValueProvider.GetValue("metaValue_2");
                model.MetaValue_2 = metaValue_2 != null ? metaValue_2.AttemptedValue : "";
            }

            if (model.Meta_3 != null && model.Meta_3.Type?.ToLower() == "contactdatabaselink")
            {
                var metaValue_3 = bindingContext.ValueProvider.GetValue("field" + model.Meta_3.Id + "_" + model.Meta_3.Schema.Id);
                model.MetaValue_3 = metaValue_3 != null ? metaValue_3.AttemptedValue : "";
            }
            else if (model.Meta_3 != null && model.Meta_3?.Type.ToLower() == "customorganizationdatabaselink")
            {
                var metaValue_3 = bindingContext.ValueProvider.GetValue("metaValueOrg3");
                model.MetaValue_3 = metaValue_3 != null ? metaValue_3.AttemptedValue : "";
            }
            else
            {
                var metaValue_3 = bindingContext.ValueProvider.GetValue("metaValue_3");
                model.MetaValue_3 = metaValue_3 != null ? metaValue_3.AttemptedValue : "";
            }

            if (model.Meta_4 != null && model.Meta_4?.Type.ToLower() == "contactdatabaselink")
            {
                var metaValue_4 = bindingContext.ValueProvider.GetValue("field" + model.Meta_4.Id + "_" + model.Meta_4.Schema.Id);
                model.MetaValue_4 = metaValue_4 != null ? metaValue_4.AttemptedValue : "";
            }
            else if (model.Meta_4 != null && model.Meta_4?.Type.ToLower() == "customorganizationdatabaselink")
            {
                var metaValue_4 = bindingContext.ValueProvider.GetValue("metaValueOrg4");
                model.MetaValue_4 = metaValue_4 != null ? metaValue_4.AttemptedValue : "";
            }
            else
            {
                var metaValue_4 = bindingContext.ValueProvider.GetValue("metaValue_4");
                model.MetaValue_4 = metaValue_4 != null ? metaValue_4.AttemptedValue : "";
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
            return modelType.IsAssignableFrom(typeof(DocumentMetadataSearchModel));
        }
    }
}
