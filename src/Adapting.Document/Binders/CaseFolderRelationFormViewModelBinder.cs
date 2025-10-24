namespace Adapting.Document.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Contents;
    using Core.Web.Binding;
    using Domain;
    using Models;
    using Services;

    public class CaseFolderRelationFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as CaseFolderRelationFormViewModel ?? new CaseFolderRelationFormViewModel();

            model.Id = helper.BindInt("id");
            model.Item = new ContentRelation();

            model.Item.Source = helper.BindEntityByGuidOrString("caseFolderId", x => DocumentService.GetCaseFolder(x), x=> DocumentService.GetCaseFolder(x));

            model.Targets = new List<CaseFolder>();

            var targetIds = helper.BindText("targetCaseFolder");
            if (!string.IsNullOrEmpty(targetIds))
            {
                targetIds = targetIds.TrimEnd(',');
                foreach (var targetId in targetIds.Split(','))
                {
                    if (targetId.IsGuid())
                    {
                        model.Targets.Add(DocumentService.GetCaseFolder(new Guid(targetId)));
                    }
                }
            }

            model.Bidirectional = helper.BindText("bidirectional") == "true" ? true : false;

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CaseFolderRelationFormViewModel));
        }
    }
}
