namespace Adapting.Document.Binders
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Adapting.Document.Models;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Helpers;
    using Services;
    using System.Linq;

    public class CaseFolderBrowserModelBinder : IFilteredModelBinder
    {
        public IFolderService FolderService { get; set; }
        public IDocumentService DocumentService { get; set; }
        public IGlobalSettings GlobalSettings { get; set; }

        public bool IsMatch(System.Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (CaseFolderBrowserViewModel));
        }


        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var request = controllerContext.HttpContext.Request;
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as CaseFolderBrowserViewModel ?? new CaseFolderBrowserViewModel();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id");
            }

            if (!string.IsNullOrEmpty(model.Code))
            {
                model.Item = this.DocumentService.GetCaseFolder(model.Code);
            }
            else
            {
                model.Item = this.DocumentService.GetCaseFolder(model.Id);
            }

            model.Prefix = helper.BindText("prefix");

            model.RootFolders =this.FolderService.FindAllowedRootFolders(HttpContext.Current.User, "View").ToList();

            model.SubFoldersListInfo = new ListInfo();

            int subfolderpage;

            model.SubFoldersListInfo.Page = int.TryParse(request.QueryString["folderpage"], out subfolderpage)
                                                ? subfolderpage
                                                : 1;

            int subfolderpageSize;
            model.SubFoldersListInfo.PageSize = int.TryParse(request.QueryString["folderpageSize"],
                                                             out subfolderpageSize)
                                                    ? subfolderpageSize
                                                    : GlobalSettings.PageSize;

            model.DocumentsListInfo = new ListInfo();


            string folderorderBy = request.QueryString["folderorderBy"];

            if (!string.IsNullOrEmpty(folderorderBy))
            {
                var order = folderorderBy.Split(',');

                model.SubFoldersListInfo.SortColumn = order[0];
                model.SubFoldersListInfo.SortAscending = bool.Parse(order[1]);
            }


            model.DocumentsListInfo = new ListInfo();

            int documentpage;

            model.DocumentsListInfo.Page = int.TryParse(request.QueryString["documentpage"], out documentpage)
                                               ? documentpage
                                               : 1;

            int documentpageSize;

            model.DocumentsListInfo.PageSize = int.TryParse(request.QueryString["documentpageSize"],
                                                            out documentpageSize)
                                                   ? documentpageSize
                                                   : Core.Web.Settings.GlobalSettings.Current.PageSize;


            string documentorderBy = request.QueryString["documentorderBy"];

            if (!string.IsNullOrEmpty(documentorderBy))
            {
                var order = documentorderBy.Split(',');

                model.DocumentsListInfo.SortColumn = order[0];
                model.DocumentsListInfo.SortAscending = bool.Parse(order[1]);
            }
            else
            {
                model.DocumentsListInfo.SortColumn = "DateModified";
                model.DocumentsListInfo.SortAscending = true;
            }

            model.ExpectedDocsListInfo = new ListInfo();

            int expecteddocumentpage;

            model.ExpectedDocsListInfo.Page = int.TryParse(request.QueryString["expectedDocumentspage"], out expecteddocumentpage)
                                               ? expecteddocumentpage
                                               : 1;

            int expecteddocumentpageSize;

            model.ExpectedDocsListInfo.PageSize = int.TryParse(request.QueryString["expectedDocumentspageSize"],
                                                            out expecteddocumentpageSize)
                                                   ? expecteddocumentpageSize
                                                   : Core.Web.Settings.GlobalSettings.Current.PageSize;


            string expecteddocumentorderBy = request.QueryString["expectedDocumentsorderBy"];

            if (!string.IsNullOrEmpty(expecteddocumentorderBy))
            {
                var order = expecteddocumentorderBy.Split(',');

                model.ExpectedDocsListInfo.SortColumn = order[0];
                model.ExpectedDocsListInfo.SortAscending = bool.Parse(order[1]);
            }
            else
            {
                model.ExpectedDocsListInfo.SortColumn = "DateModified";
                model.ExpectedDocsListInfo.SortAscending = true;
            }

            model.PopupMultiDocumentResult = helper.BindBool("popupMultiResult");
            model.PopupMultiCaseFolderResult = helper.BindBool("popupMultiCaseFolderResult");
            model.RelationsPopup = helper.BindBool("relationsPopup");
            model.SelectedDocument = helper.BindEntityByGuid("selectedDocument", x => DocumentService.GetDocument(x));
            model.PopupHolderSelector = helper.BindBool("popupHolderSelector");

            return model;

        }


    }
}
