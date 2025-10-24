using Adapting.Common.Util;

namespace Adapting.AboxReport.Controllers
{
    using Domain;
    using Models;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Common.Exceptions;
    using Core.Web.ActionResults;
    using Core.Web.Settings;
    using Services;

    [Area("Network")]
    [ManagesEntity("AboxReportCategory")]
    public class AboxReportCategoriesController : CommonController<AboxReportCategory, Guid, AboxReportCategoriesListViewModel,  AboxReportCategoriesFormViewModel>
    {
        public IAboxReportsService AboxReportService { get; set; }

        public AboxReportCategoriesController(IAboxReportsService aboxReportService)
        {
            AboxReportService = aboxReportService;
        }

        protected override void OnList(AboxReportCategoriesListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);

            model.Items = AboxReportService.FindAllAboxReportCategories();
        }

        protected override IViewFilter<AboxReportCategory> BindFilter()
        {
            var filter = new AboxReportCategoryFilter();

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
        protected override ActionResult GetListResult(AboxReportCategoriesListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "DateCreated", "DateModified" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                return new XmlResult<AboxReportCategory>(model.Items);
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

        protected override IList<RelatedAction> GetListRightTabs(AboxReportCategoriesListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(AboxReportCategoriesListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override AboxReportCategory LoadItem(AboxReportCategoriesFormViewModel model)
        {
            return AboxReportService.GetAboxReportCategory(model.Id);
        }

        protected override bool OnMultipleDelete(AboxReportCategoriesListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    AboxReportService.DeleteAboxReportCategory(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }


        protected override void LoadFormModelData(AboxReportCategoriesFormViewModel model)
        {
            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }

        protected override void OnNew(AboxReportCategoriesFormViewModel model)
        {
            ///model.Item.Code = SearchService.GenerateTaskCategoryCode();
        }

        protected override void OnEdit(AboxReportCategoriesFormViewModel model)
        {
        }

        protected override void OnSave(AboxReportCategoriesFormViewModel model, AboxReportCategory item)
        {
            AboxReportService.SaveAboxReportCategory(item);
        }

        protected override void OnDelete(AboxReportCategoriesFormViewModel model, AboxReportCategory item)
        {
            AboxReportService.DeleteAboxReportCategory(item);
        }

        protected override void OnShow(AboxReportCategoriesFormViewModel model)
        {
        }

        protected override IList<ListAction> GetFormActions(AboxReportCategoriesFormViewModel model)
        {
            var actions = new List<ListAction>();
            actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
            actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
            return actions;
        }

        protected override ListAction GetCancelAction(AboxReportCategoriesFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(AboxReportCategoriesFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(AboxReportCategoriesFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(AboxReportCategoriesFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override PageInfo GetPageInfo(AboxReportCategoriesFormViewModel model)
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

            var category = AboxReportService.FindAllAboxReportCategories().Where(x => x.Code == code);

            return Json(!category.Any());
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var aboxReportCategories = new List<AboxReportCategory>();

            aboxReportCategories.BindCheckBoxList("Ids_Check", ValueProvider, x => AboxReportService.GetAboxReportCategory(x), this);

            bool error = false;
            string msgError = string.Empty;

            foreach (AboxReportCategory cat in aboxReportCategories)
            {
                try
                {
                    AboxReportService.DeleteAboxReportCategory(cat);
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

            return RedirectToRoute("AboxReportCategories/List");
        }
    }
}
