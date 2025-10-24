namespace Adapting.Document.Binders
{
    using System;
    using System.Web;
    using Core.Web.Binding;
    using System.Web.Mvc;
    using Common.Util;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Domain;
    using Services;
    using Models;
    using System.Linq;

    public class BrowserViewModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }
        public IFolderService FolderService { get; set; }

        public IGlobalSettings GlobalSettings { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(BrowserViewModel));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var request = controllerContext.HttpContext.Request;
            var helper = new ModelBindingHelper(bindingContext);
            var model = bindingContext.Model as BrowserViewModel ?? new BrowserViewModel();

            model.Id = helper.BindGuid("id");

            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id");
            }

            var rootFolders = this.FolderService.FindAllowedRootFolders(HttpContext.Current.User, "View").ToList();

            model.RootFolders = rootFolders;


            if (model.Id != Guid.Empty)
            {
                model.Item = this.DocumentService.GetFolder(model.Id);
            }
            else
            {
                if (!string.IsNullOrEmpty(model.Code) && !model.Code.IsGuid())
                {
                    model.Item = DocumentService.GetFolder(model.Code);
                    if (model.Item != null)
                    {
                        model.Id = model.Item.Id;
                    }
                }
            }

            if (model.Item == null)
            {
                model.Item = this.DocumentService.GetFolder(Folder.RootCode);
            }

            model.Prefix = helper.BindText("prefix");

            model.PopupName = helper.BindText("popupName") ?? model.Prefix;

            model.SelectedFolder = helper.BindEntityByGuid("selectedFolder", x => DocumentService.GetCaseFolder(x));

            model.SelectedDocument = helper.BindEntityByGuid("selectedDocument", x => DocumentService.GetDocument(x));

            model.ExceptionFolder = helper.BindEntityByGuid("exceptionFolder", x => DocumentService.GetFolder(x));

            model.SubFoldersListInfo = new ListInfo();

            model.SubFoldersListInfo.Page = int.TryParse(request.QueryString["folderpage"], out int subfolderpage)
                                                ? subfolderpage
                                                : 1;

            model.SubFoldersListInfo.PageSize = int.TryParse(request.QueryString["folderpageSize"],
                                                             out int subfolderpageSize)
                                                    ? subfolderpageSize
                                                    : Core.Web.Settings.GlobalSettings.Current.FoldersPageSize;

            model.DocumentsListInfo = new ListInfo();


            string folderorderBy = request.QueryString["folderorderBy"];

            if (!string.IsNullOrEmpty(folderorderBy))
            {
                var order = folderorderBy.Split(',');

                model.SubFoldersListInfo.SortColumn = order[0];
                model.SubFoldersListInfo.SortAscending = bool.Parse(order[1]);
            }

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

            model.PopupMultiDocumentResult = helper.BindBool("popupMultiResult");
            model.PopupDocumentResult = helper.BindBool("popupResult");
            model.AllowOnlyFolders = helper.BindBool("allowOnlyFolders");//verificar si se está utilizando
            model.AllowSelectOnlyCaseFolders = helper.BindBool("allowSelectOnlyCaseFolders");
            model.PreventSelectClosedFolders = helper.BindBool("preventSelectClosedFolders");
            model.PopupMultiCaseFolderResult = helper.BindBool("popupCaseFolderMultiResult");
            model.SimpleCaseFolderResult = helper.BindBool("simpleCaseFolderResult");
            model.PopupHolderSelector = helper.BindBool("popupHolderSelector");
            var caseFolderTypeId = helper.BindGuid("CaseFolderType");
            if (caseFolderTypeId != Guid.Empty)
            {
                model.caseFolderTypeFilter = DocumentService.GetCaseFolderType(caseFolderTypeId);
            }
            
            model.RelationsPopup = helper.BindBool("relationsPopup");            

            return model;
        }
    }
}
