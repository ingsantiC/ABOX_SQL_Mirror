namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Core.Tasks;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Models.Tasks;
    using Models;
    using Common.Exceptions;
    using Core.Web.ActionResults;
    using Core.Web.Settings;

    [Area("Network")]
    [ManagesEntity("Task")]
    public class TaskCategoriesController : CommonController<TaskCategory, Guid, TaskCategoriesListViewModel,  TaskCategoriesFormViewModel>
    {
        public ITaskService TaskService { get; set; }

        public TaskCategoriesController(ITaskService taskService)
        {
            this.TaskService = taskService;
        }

        protected override void OnList(TaskCategoriesListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);

            model.Items = TaskService.FindAllCategories();
        }

        protected override IViewFilter<TaskCategory> BindFilter()
        {
            var filter = new TaskCategoryFilter();

            this.UpdateModel(filter);

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

       
        [RequiresPermission("View")]
        protected override ActionResult GetListResult(TaskCategoriesListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "DateCreated", "DateModified" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                return new XmlResult<TaskCategory>(model.Items);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")}
                                         };

                return new PdfResult(model.Items, "Listado de categorías", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Core, TaskCategories"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        protected override IList<RelatedAction> GetListRightTabs(TaskCategoriesListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(TaskCategoriesListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override TaskCategory LoadItem(TaskCategoriesFormViewModel model)
        {
            return TaskService.GetCategory(model.Id);
        }

        protected override bool OnMultipleDelete(TaskCategoriesListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    TaskService.DeleteCategory(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }

        
        protected override void LoadFormModelData(TaskCategoriesFormViewModel model)
        {
            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }

        protected override void OnNew(TaskCategoriesFormViewModel model)
        {
            model.Item.Code = TaskService.GenerateTaskCategoryCode();
        }

        protected override void OnEdit(TaskCategoriesFormViewModel model)
        {
        }

        protected override void OnSave(TaskCategoriesFormViewModel model, TaskCategory item)
        {
            TaskService.SaveCategory(item);
        }

        protected override void OnDelete(TaskCategoriesFormViewModel model, TaskCategory item)
        {
            TaskService.DeleteCategory(item);
        }

        protected override void OnShow(TaskCategoriesFormViewModel model)
        {
        }

        protected override IList<ListAction> GetFormActions(TaskCategoriesFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Task_Edit", "Task_Supervise", "Task_SuperviseMyRoles" }))
            {

                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));

            }

            return actions;
        }

        protected override ListAction GetCancelAction(TaskCategoriesFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(TaskCategoriesFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(TaskCategoriesFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(TaskCategoriesFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        [RequiresPermission("View")]
        public ActionResult ShowPopupCategories(TaskCategoryPopupViewModel model, ListInfo listInfo)
        {
            model.All = TaskService.FindAllCategories();

            model.Selected = new List<TaskCategory>();

            model.ListInfo = listInfo;

            model.Filter = BindFilter();

            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        model.All = model.Filter.Apply(model.All).ToList();
                    }
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }

            foreach (var categoryId in model.SelectedIds.Split(','))
            {
                foreach (var category in model.All)
                {
                    if (categoryId == category.Id.ToString())
                    {
                        model.Selected.Add(category);
                        break;
                    }
                }
            }

            return View("PopupTaskCategories", model);
        }

        protected override PageInfo GetPageInfo(TaskCategoriesFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("News, Category"), this.Resource("Core, New")) : this.Resource("News, Category") + "," + model.Item.Name.SingleString,
            };
        }

        /// <summary>
        /// Comprueba si el código existe en la BD y no es el de la entidad q se esta editando
        /// </summary>
        /// <param name="code">Código a comprobar</param>
        /// <param name="oldCode">Código de la entidad que se esta editando</param>
        /// <returns>Resultado de la acción.</returns>
        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, string oldCode)
        {
            // Si la entidad editada ya tenía ese código, no hay problema.
            if (!string.IsNullOrEmpty(oldCode))
            {
                if (code == oldCode)
                {
                    return Json(true);
                }
            }

            var category = TaskService.FindAllCategories().Where(x => x.Code == code);

            return Json(!category.Any());
        }
    }
}
