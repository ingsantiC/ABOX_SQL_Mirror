using Adapting.Core.Membership;

namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Domain;
    using Models;
    using Services;

    public class CaseFolderElementFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public IUserService UserService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as CaseFolderElementFormViewModel ?? new CaseFolderElementFormViewModel();

            model.Item = new CaseFolderElement();

            model.Id = helper.BindInt("id");

            model.Item.Name = helper.BindText("name");

            model.Item.Code = helper.BindText("code");

            model.Item.Description = helper.BindText("description");

            model.Item.Position = helper.BindInt("position");

            model.Item.Mandatory = helper.BindBool("compulsory");

            model.Item.Cardinality = helper.BindInt("cardinality");

            if (!string.IsNullOrEmpty(controllerContext.HttpContext.Request["caseFolderType"]))
            {
                model.Item.CaseFolderType = DocumentService.GetCaseFolderType(new Guid(controllerContext.HttpContext.Request["caseFolderType"]));
            }

            model.Item.DocumentType = helper.BindEntityByGuid("hDocumentTypeId", x => DocumentService.GetDocumentType(x));

            model.Item.Prerequisite = helper.BindEntityByString("prerequisite", x => DocumentService.GetCaseFolderElement(x));

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            // Bind de roles con permiso de lectura
            model.Item.HideRoles.Clear();
            string roleIds = helper.BindText("hHiddenRoles");
            if (!string.IsNullOrEmpty(roleIds))
            {
                foreach (var id in roleIds.Split(','))
                {
                    if (id != string.Empty)
                    {
                        model.Item.HideRoles.Add(UserService.GetRole(Guid.Parse(id)));
                    }
                }
            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CaseFolderElementFormViewModel));
        }
    }
}
