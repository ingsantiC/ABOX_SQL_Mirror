using Adapting.Core.Web.Models.Search;
using Adapting.Network.Services;

namespace Adapting.Network.Controllers
{
    using Core.Search;
    using Models.Search;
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
    [ManagesEntity("SavedSearch")]
    public class SavedSearchCategoriesController : CommonController<SavedSearchCategory, Guid, SavedSearchCategoriesListViewModel,  SavedSearchCategoriesFormViewModel>
    {
        public ISearchService SearchService { get; set; }

        public SavedSearchCategoriesController(ISearchService searchService)
        {
            SearchService = searchService;
        }

        protected override void OnList(SavedSearchCategoriesListViewModel model)
        {
            model.CanCreateCategory = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Category_New" });

            model.ListInfo.SetDefaults("Name", false);

            model.Items = SearchService.FindAllSavedSearchCategories();
        }

        protected override IViewFilter<SavedSearchCategory> BindFilter()
        {
            var filter = new SavedSearchCategoryFilter();

            UpdateModel(filter);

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
        protected override ActionResult GetListResult(SavedSearchCategoriesListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "DateCreated", "DateModified" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                return new XmlResult<SavedSearchCategory>(model.Items);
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

        protected override IList<RelatedAction> GetListRightTabs(SavedSearchCategoriesListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(SavedSearchCategoriesListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override SavedSearchCategory LoadItem(SavedSearchCategoriesFormViewModel model)
        {
            return SearchService.GetSavedSearchCategory(model.Id);
        }

        protected override bool OnMultipleDelete(SavedSearchCategoriesListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    SearchService.DeleteSavedSearchCategory(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }


        protected override void LoadFormModelData(SavedSearchCategoriesFormViewModel model)
        {
            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }

        protected override void OnNew(SavedSearchCategoriesFormViewModel model)
        {
            ///model.Item.Code = SearchService.GenerateTaskCategoryCode();
        }

        protected override void OnEdit(SavedSearchCategoriesFormViewModel model)
        {
        }

        protected override void OnSave(SavedSearchCategoriesFormViewModel model, SavedSearchCategory item)
        {
            SearchService.SavedSearchCategory(item);
        }

        protected override void OnDelete(SavedSearchCategoriesFormViewModel model, SavedSearchCategory item)
        {
            SearchService.DeleteSavedSearchCategory(item);
        }

        protected override void OnShow(SavedSearchCategoriesFormViewModel model)
        {
        }

        protected override IList<ListAction> GetFormActions(SavedSearchCategoriesFormViewModel model)
        {
            var actions = new List<ListAction>();

                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
           
            return actions;
        }

        protected override ListAction GetCancelAction(SavedSearchCategoriesFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(SavedSearchCategoriesFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(SavedSearchCategoriesFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(SavedSearchCategoriesFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override PageInfo GetPageInfo(SavedSearchCategoriesFormViewModel model)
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

            var category = SearchService.FindAllSavedSearchCategories().Where(x => x.Code == code);

            return Json(!category.Any());
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var savedSearchCategories = new List<SavedSearchCategory>();
            savedSearchCategories.BindCheckBoxList("Ids_Check", ValueProvider, x => SearchService.GetSavedSearchCategory(x), this);

            bool error = false;
            string msgError = string.Empty;

            foreach (SavedSearchCategory cat in savedSearchCategories)
            {
                try
                {
                    SearchService.DeleteSavedSearchCategory(cat);
                }
                catch (OperationNotPossibleException ex)
                {
                    msgError += ex.Message + "<br />";
                    error = true;
                }
            }

            if (error)
            {
                TempData[MessageType.Error] = msgError;
            }
            else
            {
                TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToRoute("SavedSearchCategories/List");
        }
    }
}
