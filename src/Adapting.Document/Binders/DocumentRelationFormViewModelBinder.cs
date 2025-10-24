namespace Adapting.Document.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Common.Util;
    using Core.Contents;
    using Services;
    using Models;
    using Domain;

    public class DocumentRelationFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }        

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (DocumentRelationFormViewModel));
        }


        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as DocumentRelationFormViewModel ?? new DocumentRelationFormViewModel();

            model.Id = helper.BindInt("id");
            model.Item = new ContentRelation();

            var documentId = helper.BindGuid("itemId");

            if (documentId != Guid.Empty)
            {
                model.Item.Source = helper.BindEntityByGuid("itemId", x => DocumentService.GetDocument(x));
            }
            else
            {
                var documentVersion = helper.BindText("version");
                var documentCode = helper.BindText("itemId");

                model.Item.Source = string.IsNullOrEmpty(documentVersion) ? DocumentService.GetActiveDocumentVersionByCode(documentCode) : DocumentService.GetDocumentByCodeAndVersion(documentCode, documentVersion);
            }

            model.Targets = new List<Document>();

            var targetIds = helper.BindText("targetDocument");
            if (!string.IsNullOrEmpty(targetIds))
            {
                targetIds = targetIds.TrimEnd(',');
                foreach (var targetId in targetIds.Split(','))
                {
                    if (targetId.IsGuid())
                    {
                        model.Targets.Add(DocumentService.GetDocument(new Guid(targetId)));    
                    }                    
                }
            }

            model.Bidirectional = helper.BindText("bidirectional") == "true";
                       

            return model;

        }

    }
}
