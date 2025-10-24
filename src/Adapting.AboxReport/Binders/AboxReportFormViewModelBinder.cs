namespace Adapting.AboxReport.Binders
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Document.Services;
    using Domain;
    using Models;
    using Network.Services;
    using Services;

    public class AboxReportFormViewModelBinder : IFilteredModelBinder
    {
        public ISearchService SearchService { get; set; }
        public IAboxReportsService AboxReportsService { get; set; }
        public IDocumentService DocumentService { get; set; }

        #region IFilteredModelBinder Members

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            AboxReportFormViewModel model = bindingContext.Model as AboxReportFormViewModel ?? new AboxReportFormViewModel();

            model.Item = new AboxReport();

            model.Id = helper.BindGuid("Id");
            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            model.Item.Code = helper.BindText("code");
            model.Item.Name = helper.BindText("name");
            model.Item.Description = helper.BindText("description");
            
            model.Item.AboxReportType = helper.BindEntityByGuid("aboxreporttype", x => AboxReportsService.GetAboxReportType(x));
            model.Item.SavedSearch = helper.BindEntityByGuid("savedsearch", x => SearchService.GetSavedSearch(x));

            model.Entity = helper.BindText("entity");
            model.Author = helper.BindText("author");

            model.SelectedGroupByFields = helper.BindText("groupby");

            model.SelectedOrder1Fields = helper.BindText("order1");
            model.SelectedOrder1SortTypes = helper.BindText("order1sorttype");

            model.SelectedOrder2Fields = helper.BindText("order2");
            model.SelectedOrder2SortTypes = helper.BindText("order2sorttype");

            model.SelectedOrder3Fields = helper.BindText("order3");
            model.SelectedOrder3SortTypes = helper.BindText("order3sorttype");

            model.ActionToRedirect = helper.BindText("actionToRedirect");
            model.SelectedTab = helper.BindText("selectedTab");

            HttpPostedFileBase httpPostedFileBase = controllerContext.HttpContext.Request.Files["aboxReportLogo"];

            if (httpPostedFileBase != null)
            {
                if (httpPostedFileBase.ContentLength > 0)
                {
                    model.Logo = httpPostedFileBase;
                }
            }

            model.Item.AboxReportCategory = helper.BindEntityByGuid("category", x => AboxReportsService.GetAboxReportCategory(x));

            model.Item.DocumentType = helper.BindEntityByGuid("hDocumentTypeId", x => DocumentService.GetDocumentType(x));
            model.Item.CheckPermissions = helper.BindBool("checkPermissions");
            model.Item.AllowSelection = helper.BindBool("allowSelection");
            model.Item.EditSearch = helper.BindBool("editSearch");

            model.GoToPreview = helper.BindBool("goToPreview");
            model.ReCalculate = helper.BindBool("reCalculate");

            model.Item.AutomaticGenerate = helper.BindBool("automaticGenerate");


            //automatizmo
            #region listado de dias (semana)
            var listweek = new Dictionary<int, bool>();
            listweek.Add(1, helper.BindBool("Lunes"));
            listweek.Add(2, helper.BindBool("Martes"));
            listweek.Add(3, helper.BindBool("Miercoles"));
            listweek.Add(4, helper.BindBool("Jueves"));
            listweek.Add(5, helper.BindBool("Viernes"));
            listweek.Add(6, helper.BindBool("Sabado"));
            listweek.Add(7, helper.BindBool("Domingo"));
            
            foreach (var dayWeek in listweek.Where(dayWeek => dayWeek.Value))
            {
                if (listweek.Last(x=> x.Value).Key == dayWeek.Key)
                {
                    if (string.IsNullOrEmpty(model.Item.DayWeek) || !model.Item.DayWeek.Contains(dayWeek.Key.ToString())) model.Item.DayWeek += dayWeek.Key;
                }
                else
                {
                    if (string.IsNullOrEmpty(model.Item.DayWeek) || !model.Item.DayWeek.Contains(dayWeek.Key.ToString())) model.Item.DayWeek += dayWeek.Key + ","; 
                }

            }
            #endregion

            #region listado de dias (mes)
            var listDaysMonth = new Dictionary<int, bool>();
            
            for (var i = 1; i <= 31; i++)
            {
                listDaysMonth.Add(i, helper.BindBool(i.ToString()));
            }

            foreach (var dayMonth in listDaysMonth.Where(dayMonth => dayMonth.Value))
            {
              if (string.IsNullOrEmpty(model.Item.DayMonth) || !model.Item.DayMonth.Contains(dayMonth.Key.ToString())) model.Item.DayMonth += dayMonth.Key + ",";
            }
            if (!string.IsNullOrEmpty(model.Item.DayMonth))
            {
                model.Item.DayMonth = model.Item.DayMonth.TrimEnd(',');
            }
            #endregion

            model.Item.TypeAnnex = helper.BindText("TypeAnnex");

            model.Item.ShowDocVersion = helper.BindBool("showVersion");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof (AboxReportFormViewModel));
        }

        #endregion
    }
}