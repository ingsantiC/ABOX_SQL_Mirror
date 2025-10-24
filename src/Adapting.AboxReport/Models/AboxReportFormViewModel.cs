using System.Collections.Generic;

namespace Adapting.AboxReport.Models
{
    using System;
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Document.Domain;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Services;

    public class AboxReportFormViewModel : FormViewModel<AboxReport, Guid>
    {
        public IList<AboxReportCategory> Categories { get; set; }

        public string Entity { get; set; }
        public string Author { get; set; }

        public SelectList Entities { get; set; }
        public SelectList AboxReportTypes { get; set; }
        public SelectList SavedSearchs { get; set; }

        public SelectList GroupByFields { get; set; }

        public SelectList Order1Fields { get; set; }
        public SelectList Order2Fields { get; set; }
        public SelectList Order3Fields { get; set; }

        public SelectList Order1SortTypes { get; set; }
        public SelectList Order2SortTypes { get; set; }
        public SelectList Order3SortTypes { get; set; }

        public string SelectedEntity { get; set; }

        public string SelectedGroupByFields { get; set; }

        public string SelectedOrder1Fields { get; set; }
        public string SelectedOrder2Fields { get; set; }
        public string SelectedOrder3Fields { get; set; }

        public string SelectedOrder1SortTypes { get; set; }
        public string SelectedOrder2SortTypes { get; set; }
        public string SelectedOrder3SortTypes { get; set; }

        //Se salta el parámetro se EditSearch del reporte
        public bool GoToPreview { get; set; }

        //Indica si se borra el reporte y se recalcula
        public bool ReCalculate { get; set; }

        public HttpPostedFileBase Logo { get; set; }

        public Dictionary<int, bool> ListDayWeek { get; set; }

        public Dictionary<int, bool> ListDayMonth { get; set; }

        public Dictionary<string, string> ListTypeAnnex { get; set; }

        public override bool IsNew()
        {
            return Id == new Guid();
        }

        public override void UpdateItem(AboxReport item)
        {
            item.Code = Item.Code;
            item.Name = Item.Name;
            item.Description = Item.Description;

            item.CheckPermissions = Item.CheckPermissions;
            item.AllowSelection = Item.AllowSelection;

            item.SavedSearch = Item.SavedSearch;
            item.AboxReportType = Item.AboxReportType;
            item.RowsOrder = Item.RowsOrder;

            item.AboxReportCategory = Item.AboxReportCategory;

            item.AutomaticGenerate = Item.AutomaticGenerate;
            item.DayWeek = Item.DayWeek;
            item.DayMonth = Item.DayMonth;
            item.TypeAnnex = Item.TypeAnnex;
            item.ShowDocVersion = Item.ShowDocVersion;
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);
            var aboxReportsService = ServiceLocator.Current.GetInstance<IAboxReportsService>();

            if (string.IsNullOrEmpty(Item.Code))
            {
                controller.ModelState.AddModelError("code", controller.S("NullOrEmptyCode", "AboxReport"));
            }

            if (aboxReportsService.GetAboxReportByCodeExceptActual(Item.Code, Id) != null)
            {
                controller.ModelState.AddModelError("code", controller.S("SameCode", "AboxReport"));
            }

            if (string.IsNullOrEmpty(Item.Name))
            {
                controller.ModelState.AddModelError("name", controller.S("NullOrEmptyName", "AboxReport"));
            }

            if (Item.AboxReportType == null || string.IsNullOrEmpty(Item.AboxReportType.ToString()))
            {
                controller.ModelState.AddModelError("aboxreporttype", controller.S("NoAboxReportTypeSelected", "AboxReport"));
            }

            if (Item.SavedSearch == null || string.IsNullOrEmpty(Item.SavedSearch.ToString()))
            {
                controller.ModelState.AddModelError("savedsearch", controller.S("NoSavedSearch", "AboxReport"));
            }
        }
    }
}