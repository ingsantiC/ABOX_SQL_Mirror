namespace Adapting.Document.Binders
{
    using System;
    using System.Linq;
    using System.Web.Mvc;
    using Adapting.Core.Web.Binding;
    using Common.Util;
    using Core.Metadata;
    using Core.Web.Controllers;
    using Core.Web.Helpers;
    using Core.Workflow;
    using Domain;
    using Models;
    using Services;

    public class CaseFolderFormViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public IWorkflowService WorkflowService { get; set; }

        public ICustomFieldService CustomFieldService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as CaseFolderFormViewModel ?? new CaseFolderFormViewModel();

            model.Item = new CaseFolder();

            model.Id = helper.BindGuid("id");

            var idItem = helper.BindGuid("idExport");

            if (idItem != Guid.Empty)
            {
                model.Id = idItem;
            }

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            var ticks = helper.BindText("lastUpdate");

            if (!string.IsNullOrEmpty(ticks))
            {
                model.LastUpdate = new DateTime(long.Parse(ticks));
            }

            model.Item.Title = helper.BindCultureString("title");

            model.Item.Code = helper.BindText("code").SanitizeUrlParam();

            model.GeneratedCode = helper.BindText("generatedCode");

            model.Item.Author = helper.BindText("author");

            model.Item.Description = helper.BindCultureString("description");

            model.ResetEntityTypeTargetLevel = helper.BindInt("resetEntityTypeTargetLevel");

            model.RootEntityTypeLevel = helper.BindInt("rootEntityTypeLevel");

            model.Item.EntityType = helper.BindEntityByGuid("caseFolderType", x => DocumentService.GetCaseFolderType(x)) ??
                                    helper.BindEntityByGuidOrString("hCaseFolderTypeId", x => DocumentService.GetCaseFolderType(x), x => DocumentService.GetCaseFolderType(x));

            if (model.Item.EntityType != null)
            {
                CustomFieldHelper.BindCustomFields(model.Item, (CommonController)controllerContext.Controller, model.Files, CustomFieldService);
            }

            model.Item.Keywords = helper.BindGuidList("keywords", x => DocumentService.GetKeyword(x));

            model.Item.WorkflowState = helper.BindText("state");

            if (string.IsNullOrEmpty(model.Item.WorkflowState))
            {
                var initialState = WorkflowService.GetAllPossibleInitialStates(model.Item).FirstOrDefault();
                if (initialState != null)
                {
                    model.Item.WorkflowState = initialState.StateName;
                }
            }

            var folderId = helper.BindGuid("hFolderId");
            var folderCode = string.Empty;

            if (folderId == Guid.Empty)
            {
                folderCode = (helper.BindText("hFolderId") == "undefined" || helper.BindText("hFolderId") == Guid.Empty.ToString()) ? string.Empty : helper.BindText("hFolderId");
            }

            if (folderId == Guid.Empty && string.IsNullOrEmpty(folderCode))
            {
                if (model.Item.EntityType != null)
                {
                    var caseFolderType = model.Item.EntityType as CaseFolderType;

                    if (caseFolderType.DefaultFolder != null)
                    {
                        model.Item.Folder = caseFolderType.DefaultFolder;
                    }
                }
            }
            else
            {
                model.Item.Folder = !string.IsNullOrEmpty(folderCode)
                                            ? DocumentService.GetFolder(folderCode)
                                            : DocumentService.GetFolder(folderId);
            }

            model.FilterByHolder = helper.BindText("holder");

            model.CurrentParentFolder = helper.BindEntityByGuid("currentParentFolder", x => DocumentService.GetFolder(x));     
            
            model.SaveAndContinue = helper.BindBool("hSaveAndContinue");
            model.IsCodeEditable = helper.BindBool("IsCodeEditable");
            
            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");
            model.IsQuickNew = helper.BindBool("quickNew");

            model.ShowMenuFilterType = helper.BindText("ShowMenuFilterType");

            model.GoUrl = helper.BindText("GoUrl");
            model.ImageTempId = helper.BindText("fileTempId");
            model.DocumentToMoveId = helper.BindText("hDocumentToMoveId");

            model.CreateZipFromDate = helper.BindNullableDateTime("CreateZipFromDate");
            model.CreateZipToDate = helper.BindNullableDateTime("CreateZipToDate");


            model.ExportToXmlFromDate = helper.BindNullableDateTime("ExportToXmlFromDate");
            model.ExportToXmlToDate = helper.BindNullableDateTime("ExportToXmlToDate");

            bool.TryParse(helper.BindText("DownloadWithAnnexes"), out var DownloadWithAnnexesPopUp);
            model.DownloadWithAnnexesPopUp = DownloadWithAnnexesPopUp;

            if (string.IsNullOrEmpty(model.ActionToRedirect)) model.ActionToRedirect = model.GoUrl;
            
            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CaseFolderFormViewModel));
        }
    }
}
