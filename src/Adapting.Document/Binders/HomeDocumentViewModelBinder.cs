namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Core.Web.Models;
    using Models;

    public class HomeDocumentViewModelBinder : IFilteredModelBinder
    {
        private const int HomePageSize = 10;

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as HomeDocumentViewModel ?? new HomeDocumentViewModel();

            var selected = helper.BindInt("selected");

            model.Selected = (MySpaceSelector)selected;

            var selectedTask = helper.BindInt("selectedTask");

            model.SelectedTask = (MySpaceTaskSelector)selectedTask;

            model.TaskCreateListInfo = new ListInfo
            {
                Page = helper.BindInt("taskcreatepage") == 0 ? 1 : helper.BindInt("taskcreatepage"),
                PageSize = HomePageSize
            };

            model.TaskPendingListInfo = new ListInfo
            {
                Page = helper.BindInt("taskpendingpage") == 0 ? 1 : helper.BindInt("taskpendingpage"),
                PageSize = HomePageSize
            };

            model.TaskSuperviseListInfo = new ListInfo
            {
                Page = helper.BindInt("taskSupervicepage") == 0 ? 1 : helper.BindInt("taskSupervicepage"),
                PageSize = HomePageSize
            };

            model.DocumentsListInfo = new ListInfo
                                          {
                                              Page = helper.BindInt("documentpage") == 0 ? 1 : helper.BindInt("documentpage"),
                                              PageSize = HomePageSize
                                          };
            var request = controllerContext.HttpContext.Request;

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

            model.CaseFoldersListInfo = new ListInfo
                                            {
                                                Page = helper.BindInt("folderpage") == 0 ? 1 : helper.BindInt("folderpage"),
                                                PageSize = HomePageSize
                                            };


            model.InnovationsListInfo = new ListInfo
                                            {
                                                Page = helper.BindInt("innovationspage") == 0 ? 1 : helper.BindInt("innovationspage"),
                                                PageSize = HomePageSize
                                            };

            model.SearchListInfo = new ListInfo
            {
                Page = helper.BindInt("searchpage") == 0 ? 1 : helper.BindInt("searchpage"),
                PageSize = HomePageSize
            };


            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(HomeDocumentViewModel));
        }
    }
}
