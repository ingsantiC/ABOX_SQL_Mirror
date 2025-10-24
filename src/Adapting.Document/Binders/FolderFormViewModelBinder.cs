namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Controllers;
    using Adapting.Core.Web.Helpers;
    using Core.Web.Binding;
    using Common.Util;
    using Domain;
    using Models;
    using Services;

    public class FolderFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as FolderFormViewModel ?? new FolderFormViewModel();

            var ticks = helper.BindText("lastUpdate");

            if (!string.IsNullOrEmpty(ticks))
            {
                model.LastUpdate = new DateTime(long.Parse(ticks));
            }

            model.Item = new Folder();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            model.Item.Code = helper.BindText("code").SanitizeUrlParam();

            model.Item.Title = helper.BindCultureString("title");

            model.Item.Description = helper.BindCultureString("description");

            model.Item.Author = helper.BindText("author");

            model.NewMode = helper.BindBool("newMode");

            model.CopyMode = helper.BindBool("copyMode");

            model.MoveMode = helper.BindBool("moveMode");            

            model.Item.Parent = helper.BindEntityByGuid("hFolderId", x => DocumentService.GetFolder(x));

            model.CurrentParentFolder = helper.BindEntityByGuid("currentParentFolder", x => DocumentService.GetFolder(x));     

            if (model.IsNew() && model.Item.Parent == null)
            {
                model.Item.Parent = DocumentService.GetFolder(Folder.RootCode);
            }

            model.Item.EntityType = helper.BindEntityByGuid("folderType", x => DocumentService.GetFolderType(x));

            if (model.Item.EntityType != null)
            {
                CustomFieldHelper.BindCustomFields(model.Item, (CommonController)controllerContext.Controller, model.Files, CustomFieldService);
            }

            if (!string.IsNullOrEmpty(controllerContext.HttpContext.Request["selectedId"]))
            {
                model.SelectedFolder = DocumentService.GetFolder(new Guid(controllerContext.HttpContext.Request["selectedId"]));
            }

            model.Item.Keywords = helper.BindGuidList("keywords", x => DocumentService.GetKeyword(x));

            model.Item.IsProtected = helper.BindBool("isProtected");

            model.SaveAndContinue = helper.BindBool("hSaveAndContinue");

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            model.LabelName = helper.BindText("labelName");

            if (string.IsNullOrEmpty(model.LabelName))
            {
                model.LabelName = "hFolderId";
            }

            model.NewFolderCode = helper.BindText("NewFolderCode");

            model.NewDateCreated = helper.BindNullableDateTime("newDateCreated");

            model.GoUrl = helper.BindText("GoUrl");
            model.ActionToRedirect = helper.BindText("actionToRedirect");

            model.CreateZipFromDate = helper.BindNullableDateTime("CreateZipFromDate");
            model.CreateZipToDate = helper.BindNullableDateTime("CreateZipToDate");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(FolderFormViewModel));
        }
    }
}
