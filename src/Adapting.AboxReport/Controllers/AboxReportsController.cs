namespace Adapting.AboxReport.Controllers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Diagnostics;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Security.Principal;
    using System.Text;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Attributes;
    using Common.Culture;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Providers;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Search;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Workflow;
    using Document;
    using Document.Domain;
    using Document.Services;
    using Domain;
    using Helpers;
    using Lucene.Net.Search;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Network.Models;
    using Network.Services;
    using Services;
    using File = Core.Contents.File;
    using GlobalSettings = Core.Web.Settings.GlobalSettings;
    using Adapting.Common.NH;

    [Area("AboxReport")]
    [ManagesEntity("AboxReport")]
    public class AboxReportsController :
        CommonController<AboxReport, Guid, AboxReportListViewModel, AboxReportFormViewModel>
    {
        public IContentService ContentService { get; set; }
        public IDocumentService DocumentService { get; set; }
        public ISearchService SearchService { get; set; }
        
        public IRepositoryService RepositoryService { get; set; }

        public IAboxReportsService AboxReportService { get; set; }
        public IReportService ReportService { get; set; }
        public ISortReportService SortReportService { get; set; }
        public IReportGenerator ReportGenerator { get; set; }

        protected override void OnList(AboxReportListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);
            model.Items = AboxReportService.FindAllAboxReport();
        }

        protected override IViewFilter<AboxReport> BindFilter()
        {
            var filter = new AboxReportFilter();
            UpdateModel(filter);

            filter.Categories = AboxReportService.FindAllAboxReportCategories().ToList();

            if (filter.Categories.Count > 0)
                filter.Categories = filter.Categories.OrderBy(x => x.Name).ToList();

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("AboxReport, Delete"),
                                          this.Resource("AboxReport, AlertDelete"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(AboxReportListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(AboxReportListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override AboxReport LoadItem(AboxReportFormViewModel model)
        {
            return Guid.Empty != model.Id ? AboxReportService.GetAboxReport(model.Id) : AboxReportService.GetAboxReport(model.Code);
        }

        protected override void LoadFormModelData(AboxReportFormViewModel model)
        {
            var entityTranslations = new Dictionary<string, string>();
            
            //cargar valores de las listas de automatizmo
            model.ListDayWeek = new Dictionary<int, bool>{{1,false},{2,false},{3,false},{4,false},{5,false},{6,false},{7,false}};
            model.ListDayMonth = new Dictionary<int, bool>(); 

            for (var i = 1; i <= 31; i++)
            {
                model.ListDayMonth.Add(i,false);
            }
            if (model.Item.Id != Guid.Empty)
            {
                AboxReport aboxReport = AboxReportService.GetAboxReport(model.Item.Id);
                if(!string.IsNullOrEmpty(aboxReport.DayWeek))
                {
                    foreach (var daysWeek in aboxReport.DayWeek.Split(','))
                    {
                        model.ListDayWeek[Convert.ToInt16(daysWeek)] = true;
                    }
                }
                if (!string.IsNullOrEmpty(aboxReport.DayMonth))
                {
                    foreach (var daysMonth in aboxReport.DayMonth.Split(','))
                    {
                        model.ListDayMonth[Convert.ToInt16(daysMonth)] = true;
                    }
                }
                model.Item.TypeAnnex = aboxReport.TypeAnnex;
            }
            
            model.ListTypeAnnex = new Dictionary<string, string>{{"PDF","PDF"},{"CSV","CSV"}};

            entityTranslations.Add("Document", this.Resource("Core, Document"));
            entityTranslations.Add("Folder", this.Resource("Core, Folder"));
            entityTranslations.Add("CaseFolder", this.Resource("Core, CaseFolder"));

            entityTranslations.Add("Container", this.Resource("Core, Container"));
            entityTranslations.Add("Service", this.Resource("Core, Service"));

            model.Entities = new SelectList(entityTranslations.OrderBy("Value"), "Key", "Value", model.Entity);

            model.Categories = new List<AboxReportCategory>();

            IQueryable<AboxReportCategory> findAllSavedSearchCategories = AboxReportService.FindAllAboxReportCategories();

            if (findAllSavedSearchCategories.Any())
            {
                model.Categories = AboxReportService.FindAllAboxReportCategories().ToList();
            }

            model.AboxReportTypes = new SelectList(new Dictionary<string, string>());
            model.SavedSearchs = new SelectList(new Dictionary<string, string>());

            model.GroupByFields = new SelectList(new Dictionary<string, string>());

            model.Order1Fields = new SelectList(new Dictionary<string, string>());
            model.Order2Fields = new SelectList(new Dictionary<string, string>());
            model.Order3Fields = new SelectList(new Dictionary<string, string>());

            var sortDic = new Dictionary<string, string>();
            sortDic.Add("ascendant", "Ascedente");
            sortDic.Add("descendant", "Descendente");

            model.Order1SortTypes = new SelectList(sortDic.OrderBy("Value"), "key", "Value", string.Empty);
            model.Order2SortTypes = new SelectList(sortDic.OrderBy("Value"), "key", "Value", string.Empty);
            model.Order3SortTypes = new SelectList(sortDic.OrderBy("Value"), "key", "Value", string.Empty);

            if (model.Item.AboxReportType != null)
            {
                model.Entity = model.Item.AboxReportType.Entity;
            }

            if (model.Id != Guid.Empty || !string.IsNullOrEmpty(model.Entity))
            {
                // SavedSearch
                List<SavedSearch> savedSearchs =
                    SearchService.FindAllSavedSearches().Where(
                        x => x.EntityName.ToLower() == model.Entity.ToLower()).ToList().Where( x => x.IsSearch()).ToList();

                Dictionary<string, string> searchs = savedSearchs.ToDictionary(x => x.Id.ToString(), x => x.Name);

                if (model.Item.SavedSearch != null)
                {
                    model.SavedSearchs = new SelectList(searchs.OrderBy("Value"), "Key", "Value",
                                                        model.Item.SavedSearch.Id);
                }
                else
                {
                    model.SavedSearchs = new SelectList(searchs.OrderBy("Value"), "Key", "Value",
                                                        string.Empty);
                }

                // AboxREportType
                List<AboxReportType> aboxReportTypes =
                    AboxReportService.FindAllAboxReportType().Where(
                        x => x.Entity.ToLower() == model.Entity.ToLower()).ToList();

                Dictionary<string, string> reportTypes = aboxReportTypes.ToDictionary(x => x.Id.ToString(),
                                                                                      x => x.Name);

                if (model.Item.AboxReportType != null)
                {
                    model.AboxReportTypes = new SelectList(reportTypes.OrderBy("Value"), "Key", "Value",
                                                           model.Item.AboxReportType.Id);

                    // All Fields
                    Dictionary<string, string> fieldsDic =
                        model.Item.AboxReportType.AboxReportTypeFields.ToDictionary(x => x.Field.Id.ToString(),
                                                                                    x =>
                                                                                    x.Field.Schema.Name.ToString() +
                                                                                    " > " + x.Field.Name.ToString());

                    // RowsOrder
                    List<RowOrder> orders = AboxReportService.FindAllRowsOrder().ToList();
                    model.Item.RowsOrder = new List<RowOrder>();

                    if (orders.Count > 0)
                    {
                        model.Item.RowsOrder = orders.Where(x => x.AboxReport.Id == model.Item.Id).ToList();

                        // GroupBy
                        if (model.Item.RowsOrder.Where(x => x.OrderName.ToLower() == "groupby").Count() > 0)
                        {
                            int id =
                                model.Item.RowsOrder.Where(x => x.OrderName.ToLower() == "groupby").First().
                                    AboxReportTypeField.Field.Id;
                            model.GroupByFields = new SelectList(fieldsDic.OrderBy("Value"), "Key", "Value", id);
                        }
                        else
                        {
                            model.GroupByFields = new SelectList(fieldsDic.OrderBy("Value"), "Key", "Value",
                                                                 string.Empty);
                        }

                        // Order1
                        if (model.Item.RowsOrder.Where(x => x.OrderName.ToLower() == "order1").Count() > 0)
                        {
                            int id =
                                model.Item.RowsOrder.Where(x => x.OrderName.ToLower() == "order1").First().
                                    AboxReportTypeField.Field.Id;
                            model.Order1Fields = new SelectList(fieldsDic.OrderBy("Value"), "Key", "Value", id);

                            string sortType =
                                model.Item.RowsOrder.Where(x => x.OrderName.ToLower() == "order1").First().SortType;
                            model.Order1SortTypes = new SelectList(sortDic.OrderBy("Value"), "key", "Value", sortType);
                        }
                        else
                        {
                            model.Order1Fields = new SelectList(fieldsDic.OrderBy("Value"), "Key", "Value", string.Empty);
                            model.Order1SortTypes = new SelectList(sortDic.OrderBy("Value"), "key", "Value",
                                                                   string.Empty);
                        }

                        // Order2
                        if (model.Item.RowsOrder.Where(x => x.OrderName.ToLower() == "order2").Count() > 0)
                        {
                            int id =
                                model.Item.RowsOrder.Where(x => x.OrderName.ToLower() == "order2").First().
                                    AboxReportTypeField.Field.Id;
                            model.Order2Fields = new SelectList(fieldsDic.OrderBy("Value"), "Key", "Value", id);

                            string sortType =
                                model.Item.RowsOrder.Where(x => x.OrderName.ToLower() == "order2").First().SortType;
                            model.Order2SortTypes = new SelectList(sortDic.OrderBy("Value"), "key", "Value", sortType);
                        }
                        else
                        {
                            model.Order2Fields = new SelectList(fieldsDic.OrderBy("Value"), "Key", "Value", string.Empty);
                            model.Order2SortTypes = new SelectList(sortDic.OrderBy("Value"), "key", "Value",
                                                                   string.Empty);
                        }

                        // Order3
                        if (model.Item.RowsOrder.Where(x => x.OrderName.ToLower() == "order3").Count() > 0)
                        {
                            int id =
                                model.Item.RowsOrder.Where(x => x.OrderName.ToLower() == "order3").First().
                                    AboxReportTypeField.Field.Id;
                            model.Order3Fields = new SelectList(fieldsDic.OrderBy("Value"), "Key", "Value", id);

                            string sortType =
                                model.Item.RowsOrder.Where(x => x.OrderName.ToLower() == "order3").First().SortType;
                            model.Order3SortTypes = new SelectList(sortDic.OrderBy("Value"), "key", "Value", sortType);
                        }
                        else
                        {
                            model.Order3Fields = new SelectList(fieldsDic.OrderBy("Value"), "Key", "Value", string.Empty);
                            model.Order3SortTypes = new SelectList(sortDic.OrderBy("Value"), "key", "Value",
                                                                   string.Empty);
                        }
                    }
                    else
                    {
                        model.GroupByFields = new SelectList(fieldsDic.OrderBy("Value"), "Key", "Value", model.SelectedGroupByFields);

                        model.Order1Fields = new SelectList(fieldsDic.OrderBy("Value"), "Key", "Value", model.SelectedOrder1Fields);
                        model.Order1SortTypes = new SelectList(sortDic.OrderBy("Value"), "key", "Value", model.SelectedOrder1SortTypes);

                        model.Order2Fields = new SelectList(fieldsDic.OrderBy("Value"), "Key", "Value", model.SelectedOrder2Fields);
                        model.Order2SortTypes = new SelectList(sortDic.OrderBy("Value"), "key", "Value", model.SelectedOrder2SortTypes);

                        model.Order3Fields = new SelectList(fieldsDic.OrderBy("Value"), "Key", "Value", model.SelectedOrder3Fields);
                        model.Order3SortTypes = new SelectList(sortDic.OrderBy("Value"), "key", "Value", model.SelectedOrder3SortTypes);
                    }
                }
                else
                {
                    model.AboxReportTypes = new SelectList(reportTypes.OrderBy("Value"), "Key", "Value",
                                                           string.Empty);
                }
            }
        }

        protected override void OnNew(AboxReportFormViewModel model)
        {
        }

        protected override void OnEdit(AboxReportFormViewModel model)
        {
            
        }

        protected override void OnSave(AboxReportFormViewModel model, AboxReport item)
        {
            AboxReport aboxReport = AboxReportService.GetAboxReport(item.Id);
            item.DocumentType = model.Item.DocumentType;
            item.EditSearch = model.Item.EditSearch;

            if (!string.IsNullOrEmpty(model.SelectedGroupByFields))
            {
                if(aboxReport != null && aboxReport.RowsOrder.Any(x => x.OrderName== "GroupBy"))
                {
                    RowOrder order = aboxReport.RowsOrder.First(x => x.OrderName == "GroupBy");
                    order.AboxReportTypeField = item.AboxReportType.AboxReportTypeFields.Where(x => x.Field.Id.ToString() == model.SelectedGroupByFields).FirstOrDefault();
                }
                else
                {
                    var rowOrder = new RowOrder();
                    rowOrder.OrderName = "GroupBy";
                    rowOrder.AboxReport = item;
                    rowOrder.AboxReportTypeField = item.AboxReportType.AboxReportTypeFields.Where(x => x.Field.Id.ToString() == model.SelectedGroupByFields).FirstOrDefault();
                    rowOrder.SortType = "ascendant";
                    item.RowsOrder.Add(rowOrder);
                }
            }
            else
            {
                if (aboxReport != null && aboxReport.RowsOrder.Any(x => x.OrderName == "GroupBy"))
                {
                    for (int i = item.RowsOrder.Count; i > 0; i--)
                    {
                        if (item.RowsOrder[i - 1].OrderName == "GroupBy")
                        {
                            item.RowsOrder.RemoveAt(i - 1);
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(model.SelectedOrder1Fields))
            {
                if (aboxReport != null &&  aboxReport.RowsOrder.Any(x => x.OrderName == "Order1"))
                {
                    RowOrder order = aboxReport.RowsOrder.First(x => x.OrderName == "Order1");
                    order.AboxReportTypeField = item.AboxReportType.AboxReportTypeFields.Where(x => x.Field.Id.ToString() == model.SelectedOrder1Fields).FirstOrDefault();
                    order.SortType = !string.IsNullOrEmpty(model.SelectedOrder1SortTypes) ? model.SelectedOrder1SortTypes : "ascendant";
                }
                else
                {
                    var rowOrder = new RowOrder();
                    rowOrder.OrderName = "Order1";
                    rowOrder.AboxReport = model.Item;
                    rowOrder.AboxReportTypeField = model.Item.AboxReportType.AboxReportTypeFields.Where(x => x.Field.Id.ToString() == model.SelectedOrder1Fields).FirstOrDefault();
                    rowOrder.SortType = !string.IsNullOrEmpty(model.SelectedOrder1SortTypes) ? model.SelectedOrder1SortTypes : "ascendant";
                    item.RowsOrder.Add(rowOrder);
                }
            }
            else
            {
                if (aboxReport != null &&  aboxReport.RowsOrder.Any(x => x.OrderName == "Order1"))
                {
                    for (int i = item.RowsOrder.Count; i > 0; i--)
                    {
                        if (item.RowsOrder[i - 1].OrderName == "Order1")
                        {
                            item.RowsOrder.RemoveAt(i - 1);
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(model.SelectedOrder2Fields))
            {
                if (aboxReport != null &&  aboxReport.RowsOrder.Any(x => x.OrderName == "Order2"))
                {
                    RowOrder order = aboxReport.RowsOrder.First(x => x.OrderName == "Order2");
                    order.AboxReportTypeField = item.AboxReportType.AboxReportTypeFields.Where(x => x.Field.Id.ToString() == model.SelectedOrder2Fields).FirstOrDefault();
                    order.SortType = !string.IsNullOrEmpty(model.SelectedOrder2SortTypes) ? model.SelectedOrder2SortTypes : "ascendant";
                }
                else
                {
                    var rowOrder = new RowOrder();
                    rowOrder.OrderName = "Order2";
                    rowOrder.AboxReport = model.Item;
                    rowOrder.AboxReportTypeField = model.Item.AboxReportType.AboxReportTypeFields.Where(x => x.Field.Id.ToString() == model.SelectedOrder2Fields).FirstOrDefault();
                    rowOrder.SortType = !string.IsNullOrEmpty(model.SelectedOrder2SortTypes) ? model.SelectedOrder2SortTypes : "ascendant";
                    item.RowsOrder.Add(rowOrder);
                }
            }
            else
            {
                if (aboxReport != null &&  aboxReport.RowsOrder.Any(x => x.OrderName == "Order2"))
                {
                    for (int i = item.RowsOrder.Count; i > 0; i--)
                    {
                        if (item.RowsOrder[i - 1].OrderName == "Order2")
                        {
                            item.RowsOrder.RemoveAt(i - 1);
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(model.SelectedOrder3Fields))
            {
                if (aboxReport != null && aboxReport.RowsOrder.Any(x => x.OrderName == "Order3"))
                {
                    RowOrder order = aboxReport.RowsOrder.First(x => x.OrderName == "Order3");
                    order.AboxReportTypeField = item.AboxReportType.AboxReportTypeFields.Where(x => x.Field.Id.ToString() == model.SelectedOrder3Fields).FirstOrDefault();
                    order.SortType = !string.IsNullOrEmpty(model.SelectedOrder3SortTypes) ? model.SelectedOrder3SortTypes : "ascendant";
                }
                else
                {
                    var rowOrder = new RowOrder();
                    rowOrder.OrderName = "Order3";
                    rowOrder.AboxReport = model.Item;
                    rowOrder.AboxReportTypeField = model.Item.AboxReportType.AboxReportTypeFields.Where(x => x.Field.Id.ToString() == model.SelectedOrder3Fields).FirstOrDefault();
                    rowOrder.SortType = !string.IsNullOrEmpty(model.SelectedOrder3SortTypes) ? model.SelectedOrder3SortTypes : "ascendant";
                    item.RowsOrder.Add(rowOrder);
                }
            }
            else
            {
                if (aboxReport != null && aboxReport.RowsOrder.Any(x => x.OrderName == "Order3"))
                {
                    for (int i = item.RowsOrder.Count; i > 0; i--)
                    {
                        if (item.RowsOrder[i - 1].OrderName == "Order3")
                        {
                            item.RowsOrder.RemoveAt(i - 1);
                        }
                    }
                }
            }
            AboxReportService.SaveOrUpdateAboxReport(item);

            if (model.Logo != null)
            {
                var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
                workflowService.SaveImage(null, model.Logo, "AboxReportLogo", item.Id.ToString(), item.Code);
            }          
        }     

        protected override void OnDelete(AboxReportFormViewModel model, AboxReport item)
        {
            try
            {
                AboxReportService.DeleteAboxReport(item);
                TempData[MessageType.Success] = this.Resource("AboxReport, AboxReportDeleteSuccess");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override void OnShow(AboxReportFormViewModel model)
        {
        }

        protected override IList<ListAction> GetFormActions(AboxReportFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] {"AboxReportType_Edit"}))
            {
                actions.Add(new ListAction("Edit", this.Resource("AboxReport, Edit"), new {model.Item.Id}));
            }

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] {"AboxReportType_Delete"}))
            {
                actions.Add(new ListAction("Delete", this.Resource("AboxReport, Delete"),
                                           this.Resource("AboxReport, AlertDelete"),
                                           new {model.Item.Id}));
            }

            return actions;
        }

        protected override ListAction GetCancelAction(AboxReportFormViewModel model)
        {
            return new ListAction("List", this.Resource("AboxReport, Cancel"), new {});
        }

        protected override IList<RelatedAction> GetFormRightTabs(AboxReportFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(AboxReportFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("AboxReport, BasicData"),
                                             Url.Action("Show", "AboxReports", new {model.Id}),
                                             new {Class = "tabgrande selected"}, string.Empty),
                       };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(AboxReportFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, Print"), "javascript:print();", "print"),
                                         new RelatedAction(this.Resource("Core, SearchResults"), Url.Action("Apply","../Core/SavedSearches",new {Id = model.Item.SavedSearch.Id}), "search")
                                     };

            return new List<RelatedActionsGroup>
                       {
                           new RelatedActionsGroup
                               {RelatedActions = relatedActions, Title = this.Resource("Core, Actions")}
                       };
        }

        protected override ActionResult GetListResult(AboxReportListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> { "Id", };

                return new XmlResult<AboxReport>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                        {
                                            {"Name", this.Resource("Core, Name")},
                                            {"Code", this.Resource("Core, Code")},
                                            {"Description", this.Resource("AboxReport, Description")},
                                        };

                return new PdfResult(model.Items, "Listado de tipos de informes", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"Description", this.Resource("AboxReport, Description")},
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("AboxReport, AboxReportTypes"),
                                                printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        protected override PageInfo GetPageInfo(AboxReportFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("AboxReport, AboxReports"), this.Resource("Core, New")) : this.Resource("AboxReport, AboxReports") + "," + model.Item.Name,
            };
        }

        protected override PageInfo GetListPageInfo(AboxReportListViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("Core, List")
            };
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Export(AboxReportListViewModel model)
        {
            model.ListInfo = new ListInfo
            {
                Format = model.Format
            };

            return GetListResult(model);
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var aboxReports = new List<AboxReport>();

            aboxReports.BindCheckBoxList("Ids_Check", ValueProvider, x => AboxReportService.GetAboxReport(x), this);

            bool error = false;
            string msgError = string.Empty;

            foreach (AboxReport report in aboxReports)
            {
                try
                {
                    AboxReportService.DeleteAboxReport(report);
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

            return RedirectToRoute("AboxReports/List");
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult PopulateAboxReportTypes(string entityCode)
        {
            List<AboxReportType> aboxReportTypes =
                AboxReportService.FindAllAboxReportType().Where(x => x.Entity.ToLower() == entityCode.ToLower()).ToList();
            var returnList = new List<object>();

            foreach (AboxReportType aboxReportType in aboxReportTypes)
            {
                returnList.Add(new {key = aboxReportType.Id.ToString(), value = aboxReportType.Name});
            }

            return Json(returnList);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult PopulateSearchs(string entityCode)
        {
            List<SavedSearch> savedSearchs =
                SearchService.FindAllSavedSearches().Where(x => x.EntityName.ToLower() == entityCode.ToLower()).ToList().Where(x => x.IsSearch()).ToList();
            var returnList = new List<object>();

            foreach (SavedSearch savedSearch in savedSearchs)
            {
                returnList.Add(new {key = savedSearch.Id.ToString(), value = savedSearch.Name});
            }

            return Json(returnList);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult PopulateFields(string aboxReportTypeId)
        {
            Guid result;

            if (!Guid.TryParse(aboxReportTypeId, out result))
            {
                return Json(false);
            }

            AboxReportType reportType = AboxReportService.GetAboxReportType(result);
            IList<Field> fields = reportType.AboxReportTypeFields.Select(x => x.Field).ToList();

            var returnList = new List<object>();

            foreach (Field field in fields)
            {
                returnList.Add(new { key = field.Id, value = string.Format("{0} > {1}", field.Schema.Name.ToString(), field.Name.ToString()) });
            }

            return Json(returnList);
        }
        
        [RequiresPermission("View")]
        public ActionResult Preview(AboxReportFormViewModel model, SearchFormViewModel searchModel)
        {
            model.Item = LoadItem(model);

            var previewModel = new ListStaticContentViewModel();
            //Si el usuario es diferente de partner o super, siempre buscara solo sus reportes
            if (string.IsNullOrWhiteSpace(model.Author) || !(HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner)))
            {
                previewModel.Author = HttpContext.User.Identity.Name;
            }
            previewModel.Author = model.Author;

            bool isNew;
            var cReport = CreateCurrentReport(model.Item.Code, out isNew, model.Author);
            if (!isNew)
            {
                if (cReport.IsExecuting)
                {
                    return Management("", model.Item.Code);
                }
                TempData[MessageType.Info] = "Este reporte fue generado con anterioridad el " + cReport.DateCreated.ToString("g");

                //Guardamos log de la ejecución del informe                    
                AuditService.RegisterEntityAction(EventAction.ExecuteReport, HttpContext.User, model.Item, model.Item.Id,
                string.Format("Ejecución del informe: {0} ({1}) - Tipo: {2} ({3}) - Número de registros: {4} - Búsqueda: {5}",
                model.Item.Name, model.Item.Code, model.Item.AboxReportType.Name, model.Item.AboxReportType.Code, cReport.WorkTotal,
                searchModel.SavedSearch.Name, searchModel.SavedSearch.Code, searchModel.Query.ToString()));

                return View("Preview", cReport.Preview);
            }

            cReport.Starting = true;
            cReport.UpdateDatetime();
            Query query = searchModel.Query;
            Type entity = EntityRegistry.GetType(model.Item.AboxReportType.Entity);

            object results;

            if (model.Item.CheckPermissions)
            {
                MethodInfo searchMethod = SearchService.GetType().GetMethod("SearchPaginatedLimited",
                                                                            new[]
                                                                                {
                                                                                    typeof (Query),
                                                                                    typeof (IPrincipal),
                                                                                    typeof (int),
                                                                                    typeof (int),
                                                                                    typeof (int)

                                                                                }).MakeGenericMethod(entity);

                results = searchMethod.Invoke(SearchService, new object[] { query, HttpContext.User, 1, -1, 50000 });
            }
            else
            {

                MethodInfo searchMethod = SearchService.GetType().GetMethod("SearchPaginatedLimited",
                                                                            new[]
                                                                                {
                                                                                    typeof (Query),
                                                                                    typeof (int),
                                                                                    typeof (int),
                                                                                    typeof (int)
                                                                                }).MakeGenericMethod(entity);

                results = searchMethod.Invoke(SearchService, new object[] { query, 1, -1, 50000 });
               
            }
            cReport.SearchContents = true;
            cReport.UpdateDatetime();

            if (results != null)
            {
                if (model.Item.AboxReportType.Entity.ToLower() == "document")
                {
                    var documents = model.Item.ShowDocVersion ? ((IEnumerable<Document>) results).Where(x=> x.IsActiveVersion) : (IEnumerable<Document>)results;
                    cReport.LoadingWorkflow = true;
                    cReport.UpdateDatetime();
                    previewModel.Items = ReportService.GetDocumentsReport(model.Item, documents);
                    if (!cReport.IsDeleting)
                    {
                        cReport.LoadingContents = true;
                        cReport.UpdateDatetime();
                        previewModel.ControllerName = "Documents";
                        previewModel.Items = SortReportService.SortReport(model.Item, previewModel.Items);
                        cReport.SortingContents = true;
                        cReport.UpdateDatetime();
                        previewModel.Items = ReportService.GetDocumentGroups(model.Item,
                            (List<ObjectWithProperties>) previewModel.Items, documents);
                        cReport.GroupingContents = true;
                        cReport.UpdateDatetime();
                    }
                }
                else if (model.Item.AboxReportType.Entity.ToLower() == "casefolder")
                {
                    var caseFolders = (IEnumerable<CaseFolder>) results;
                    cReport.LoadingWorkflow = true;
                    cReport.UpdateDatetime();
                    previewModel.Items = ReportService.GetCaseFoldersReport(model.Item, caseFolders);
                    if (!cReport.IsDeleting)
                    {
                        cReport.LoadingContents = true;
                        cReport.UpdateDatetime();
                        previewModel.ControllerName = "CaseFolders";
                        previewModel.Items = SortReportService.SortReport(model.Item, previewModel.Items);
                        cReport.SortingContents = true;
                        cReport.UpdateDatetime();
                        previewModel.Items = ReportService.GetCaseFolderGroups(model.Item,
                            (List<ObjectWithProperties>) previewModel.Items, caseFolders);
                        cReport.GroupingContents = true;
                        cReport.UpdateDatetime();
                    }
                }
                else if (model.Item.AboxReportType.Entity.ToLower() == "folder")
                {
                    var folders = (IEnumerable<Folder>) results;
                    cReport.LoadingWorkflow = true;
                    cReport.UpdateDatetime();
                    previewModel.Items = ReportService.GetFoldersReport(model.Item, folders);
                    if (!cReport.IsDeleting)
                    {
                        cReport.LoadingContents = true;
                        cReport.UpdateDatetime();
                        previewModel.ControllerName = "Folders";
                        previewModel.Items = SortReportService.SortReport(model.Item, previewModel.Items);
                        cReport.SortingContents = true;
                        cReport.UpdateDatetime();
                        previewModel.Items = ReportService.GetFolderGroups(model.Item,
                            (List<ObjectWithProperties>) previewModel.Items, folders);
                        cReport.GroupingContents = true;
                        cReport.UpdateDatetime();
                    }
                }else
                {
                    var contents = (IEnumerable<StaticContent>)results;
                    cReport.LoadingWorkflow = true;
                    cReport.UpdateDatetime();
                    previewModel.Items = ReportService.GetContentsReport(model.Item, contents);
                    if (!cReport.IsDeleting)
                    {
                        cReport.LoadingContents = true;
                        cReport.UpdateDatetime();
                        previewModel.ControllerName = model.Item.AboxReportType.Entity + "s";
                        previewModel.Items = SortReportService.SortReport(model.Item, previewModel.Items);
                        cReport.SortingContents = true;
                        cReport.UpdateDatetime();
                        previewModel.Items = ReportService.GetContentGroups(model.Item,
                            (List<ObjectWithProperties>)previewModel.Items, contents);
                        cReport.GroupingContents = true;
                        cReport.UpdateDatetime();
                    }
                }
             }
            else
            {
                TempData[MessageType.Error] = this.Resource("AboxReport, ReportOverLimit", new object[] { "2099" });
                results = new object();
                previewModel.Items = new List<ObjectWithProperties>();
            }

            if (cReport.IsDeleting)
            {
                if (AboxReportHelper.ReportUsersMap != null &&
                AboxReportHelper.ReportUsersMap.ContainsKey(model.Author) &&
                AboxReportHelper.ReportUsersMap[model.Author].Contains(cReport))
                {
                    AboxReportHelper.ReportUsersMap[model.Author].Remove(cReport);
                }
                return Management("", "");
            }

            previewModel.ListInfo = new ListInfo();
            previewModel.ListInfo.Page = 1;
            previewModel.ListInfo.PageSize = 1000000;

            previewModel.PageInfo = new PageInfo();
            previewModel.PageInfo.Title = string.Format("{0}: {1}",this.Resource("AboxReport, Preview"),model.Item.Name);
            previewModel.RelatedActions = (searchModel.SavedSearch != null && searchModel.SavedSearch.Code != null &&
                searchModel.SavedSearch.Code.StartsWith(searchModel.SavedSearch.GetInitalTempSec())) ? GetPreviewFormRelatedActions(model.Item, searchModel.SavedSearch) : previewModel.RelatedActions = GetPreviewFormRelatedActions(model.Item);
            cReport.LoadingActions = true;

            SetCurrentReports(model.Item, results, previewModel);
            cReport.SavingReport = true;

            //Guardamos log de la ejecución del informe                    
            AuditService.RegisterEntityAction(EventAction.ExecuteReport, HttpContext.User, model.Item, model.Item.Id,
            string.Format("Ejecución del informe: {0} ({1}) - Tipo: {2} ({3}) - Número de registros: {4} - Búsqueda: {5}",
            model.Item.Name, model.Item.Code, model.Item.AboxReportType.Name, model.Item.AboxReportType.Code, cReport.WorkTotal, searchModel.Query.ToString()));          

            return View("Preview", previewModel);
        }

        private CurrentReport CreateCurrentReport(string reportCode, out bool isNew, string user)
        {
            var author = user;
            var cReport = GetCurrentReportFromCache(reportCode, ref author);
            if (cReport != null)
            {
                isNew = false;
                return cReport;
            }

            isNew = true;
            if (AboxReportHelper.ReportUsersMap == null)
            {
                AboxReportHelper.ReportUsersMap = new Dictionary<string, List<CurrentReport>>();
            }

            if (!AboxReportHelper.ReportUsersMap.ContainsKey(HttpContext.User.Identity.Name))
            {
                var currentReport = new CurrentReport
                {
                    AboxReport = {Code = reportCode},
                    Preview = null,
                    IsExecuting = true,
                    WorkCurrent = 0,
                    GroupWorkCurrent = 0,
                    IsInMemory = true,
                    IsDeleting = false,
                    Author = HttpContext.User.Identity.Name,
                    Automatic = false
                };

                List<CurrentReport> currentReports = new List<CurrentReport>();
                currentReports.Add(currentReport);

                AboxReportHelper.ReportUsersMap.Add(HttpContext.User.Identity.Name, currentReports);
                return currentReport;
            }
            else
            {
                var currentReport = new CurrentReport
                {
                    AboxReport = {Code = reportCode},
                    Preview = null,
                    IsExecuting = true,
                    WorkCurrent = 0,
                    GroupWorkCurrent = 0,
                    IsInMemory = true,
                    IsDeleting = false,
                    Author = HttpContext.User.Identity.Name,
                    Automatic = false
                };

                AboxReportHelper.ReportUsersMap[HttpContext.User.Identity.Name].Add(currentReport);

                return currentReport;
            }
        }

        private void SetCurrentReports(AboxReport aboxReport, object results, ListStaticContentViewModel previewModel)
        {
            if(AboxReportHelper.ReportUsersMap == null)
            {
                AboxReportHelper.ReportUsersMap = new Dictionary<string, List<CurrentReport>>();
            }

            if (!AboxReportHelper.ReportUsersMap.ContainsKey(HttpContext.User.Identity.Name))
            {
                var currentReport = new CurrentReport();
                currentReport.AboxReport = aboxReport;
                currentReport.AboxReport.Contents = results;
                previewModel.ReportCode = aboxReport.Code;
                currentReport.Preview = previewModel;

                List<CurrentReport> currentReports = new List<CurrentReport>();
                currentReports.Add(currentReport);

                AboxReportHelper.ReportUsersMap.Add(HttpContext.User.Identity.Name, currentReports);
            } 
            else
            {
                if (AboxReportHelper.ReportUsersMap[HttpContext.User.Identity.Name].Any(x => x.AboxReport.Code == aboxReport.Code))
                {
                    CurrentReport cr = AboxReportHelper.ReportUsersMap[HttpContext.User.Identity.Name].First(x => x.AboxReport.Code == aboxReport.Code);

                    cr.AboxReport = aboxReport;
                    cr.AboxReport.Contents = results;
                    previewModel.ReportCode = aboxReport.Code;
                    cr.Preview = previewModel;
                    cr.IsExecuting = false;
                    cr.DateCreated = DateTime.Now;
                    cr.LastUpdate = DateTime.Now;
                }
                else
                {
                    var currentReport = new CurrentReport();
                    currentReport.AboxReport = aboxReport;
                    currentReport.AboxReport.Contents = results;
                    previewModel.ReportCode = aboxReport.Code;
                    currentReport.Preview = previewModel;

                    AboxReportHelper.ReportUsersMap[HttpContext.User.Identity.Name].Add(currentReport);
                }
            }
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult Management(string category, string reportCode)
        {
            var reports = new List<AboxReport>();
            var model = new AboxReportManagement();
            var results = new List<CurrentReport>();

            if (string.IsNullOrWhiteSpace(category) && string.IsNullOrWhiteSpace(reportCode))
            {
                if (AboxReportHelper.ReportUsersMap != null)
                {
                    foreach (var reportFromUser in AboxReportHelper.ReportUsersMap)
                    {
                        if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner) ||
                            reportFromUser.Key == HttpContext.User.Identity.Name)
                        {
                            var toRemove = new List<CurrentReport>();
                            foreach (var cReport in reportFromUser.Value)
                            {
                                if (cReport.IsOutOfDate())
                                {
                                    toRemove.Add(cReport);
                                }
                                else
                                {
                                    results.Add(cReport);
                                }
                            }
                            foreach (var crRemove in toRemove)
                            {
                                reportFromUser.Value.Remove(crRemove);
                            }
                            foreach (var res in results.Where(res => res.AboxReport != null && string.IsNullOrEmpty(res.AboxReport.Name) && !string.IsNullOrEmpty(res.AboxReport.Code)))
                            {
                                res.AboxReport = AboxReportService.GetAboxReport(res.AboxReport.Code);
                            }
                        }
                    }
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(category))
                {
                    reports = AboxReportService.FindAllAboxReport()
                        .Where(x => x.AboxReportCategory.Code == category).ToList();
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(reportCode))
                    {
                        var r = AboxReportService.FindAllAboxReport().FirstOrDefault(x => x.Code == reportCode);
                        if (r != null) reports.Add(r);
                    }
                }

                if (reports.Count > 0)
                {
                    List<CurrentReport> cr = null;
                    if (AboxReportHelper.ReportUsersMap != null &&
                        AboxReportHelper.ReportUsersMap.ContainsKey(HttpContext.User.Identity.Name))
                    {
                        cr = AboxReportHelper.ReportUsersMap[HttpContext.User.Identity.Name];
                    }

                    foreach (var report in reports)
                    {
                        if (cr != null && cr.Any(x => x.AboxReport.Code == report.Code))
                        {
                            var cReport = cr.FirstOrDefault(x => x.AboxReport.Code == report.Code);

                            if (cReport != null)
                            {
                                if (cReport.IsOutOfDate())
                                {
                                    cr.Remove(cReport);
                                }
                                else
                                {
                                    var toAdd = cReport.CloneForViewList(report);
                                    toAdd.IsInMemory = true;
                                    results.Add(toAdd);
                                }
                            }
                        }
                        else
                        {
                            var crFake = new CurrentReport
                            {
                                AboxReport = report,
                                IsInMemory = false
                            };
                            results.Add(crFake);
                        }
                    }
                }
            }

            model.Items = results;

            model.PageInfo = new PageInfo();
            model.PageInfo.Title = this.Resource("AboxReport, Management") + " " + this.Resource("AboxReport, Report");

            return View("Management", model);
        }

        [RequiresPermission("View")]
        public ActionResult DeleteReportFromMemory(string reportCode, string author)
        {
            var user = author;
            var cReport = GetCurrentReportFromCache(reportCode, ref user);
            if (cReport != null)
            {
                AboxReportHelper.ReportUsersMap[user].Remove(cReport);
            }
            return Redirect(Request.UrlReferrer.ToString());
        }

        [RequiresPermission("View")]
        public JsonResult DeleteReportFromMemoryJson(string reportCode)
        {
            if (HttpContext.User == null)
            {
                return Json(false);
            }

            var user = HttpContext.User.Identity.Name;
            var cReport = GetCurrentReportFromCache(reportCode, ref user);
            if (cReport != null)
            {
                AboxReportHelper.ReportUsersMap[user].Remove(cReport);
            }
            return Json(true, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("View")]
        public ActionResult DeleteCurrentReportFromMemory(string reportCode, string author)
        {
            var user = author;
            var cReport = GetCurrentReportFromCache(reportCode, ref user);
            if (cReport != null)
            {
                cReport.IsDeleting = true;
            }
            return Management("","");
        }

        [RequiresPermission("View")]
        public ActionResult ExternalPreviewFromMultipleTransitions(string reportCode, string idsa, string results)
        {
            var ids = idsa.Split(',').Select(id => new Guid(id)).ToList();
            var resultMessage = results.Split(',').Select(id => id).ToList();
            
            if (string.IsNullOrEmpty(reportCode) && ids == null) return Json(true);
            
            var aboxReport = AboxReportService.FindAboxReportByCode(reportCode);

            if (aboxReport == null) return Json("Código del informe no corresponde a ningún informe en la aplicación");

            var entity = aboxReport.AboxReportType.Entity;

            var documents = new List<Document>();
            var caseFolders = new List<CaseFolder>();
            var folders = new List<Folder>();

            var previewModel = new ListStaticContentViewModel();

            switch (entity.ToLower())
            {
                case "document":
                    documents.AddRange(ids.Select(id => DocumentService.GetDocument(id)).Where(x => x != null));
                    previewModel.Items = ReportService.GetDocumentsReport(aboxReport, documents);

                    for (int i = 0; i < previewModel.Items.Count(); i++)
                    {
                        previewModel.Items.ElementAt(i).Properties.Add("Result", resultMessage.ElementAt(i));
                    }

                    previewModel.ControllerName = "Documents";
                    previewModel.Items = SortReportService.SortReport(aboxReport, previewModel.Items);
                    previewModel.Items = ReportService.GetDocumentGroups(aboxReport, (List<ObjectWithProperties>)previewModel.Items, documents);

                    SetCurrentReports(aboxReport, documents, previewModel);

                    break;

                case "casefolder":
                    caseFolders.AddRange(ids.Select(id => DocumentService.GetCaseFolder(id)).Where(x => x != null));
                    previewModel.Items = ReportService.GetCaseFoldersReport(aboxReport, caseFolders);

                    for (int i = 0; i < previewModel.Items.Count(); i++)
                    {
                        previewModel.Items.ElementAt(i).Properties.Add("Result", resultMessage.ElementAt(i));
                    }

                    previewModel.ControllerName = "CaseFolders";
                    previewModel.Items = SortReportService.SortReport(aboxReport, previewModel.Items);
                    previewModel.Items = ReportService.GetCaseFolderGroups(aboxReport, (List<ObjectWithProperties>)previewModel.Items, caseFolders);

                    SetCurrentReports(aboxReport, documents, previewModel);

                    break;

                case "folder":
                    folders.AddRange(ids.Select(id => DocumentService.GetFolder(id)).Where(x => x != null));
                    previewModel.Items = ReportService.GetFoldersReport(aboxReport, folders);
                    previewModel.ControllerName = "Folders";
                    previewModel.Items = SortReportService.SortReport(aboxReport, previewModel.Items);
                    previewModel.Items = ReportService.GetFolderGroups(aboxReport, (List<ObjectWithProperties>)previewModel.Items, folders);

                    SetCurrentReports(aboxReport, documents, previewModel);

                    break;
            }

            previewModel.ListInfo = new ListInfo();
            previewModel.ListInfo.Page = 1;
            previewModel.ListInfo.PageSize = 1000000;

            previewModel.PageInfo = new PageInfo();
            previewModel.PageInfo.Title = this.Resource("AboxReport, Preview");

            previewModel.RelatedActions = GetPreviewFormRelatedActions(aboxReport);

            return View("Preview", previewModel);
        }

        [RequiresPermission("View")]
        public ActionResult ExternalPreview(string reportCode, List<Guid> ids)
        {
            if (string.IsNullOrEmpty(reportCode) && ids == null) return Json(true);

            var aboxReport = AboxReportService.FindAboxReportByCode(reportCode);

            if (aboxReport == null) return Json(true);

            var entity = aboxReport.AboxReportType.Entity;
            
            var documents = new List<Document>();
            var caseFolders = new List<CaseFolder>();
            var folders = new List<Folder>();

            var previewModel = new ListStaticContentViewModel();

            switch (entity.ToLower())
            {
                case "document":
                    documents.AddRange(ids.Select(id => DocumentService.GetDocument(id)).Where(x => x != null));
                    previewModel.Items = ReportService.GetDocumentsReport(aboxReport, documents);
                    previewModel.ControllerName = "Documents";
                    previewModel.Items = SortReportService.SortReport(aboxReport, previewModel.Items);
                    previewModel.Items = ReportService.GetDocumentGroups(aboxReport, (List<ObjectWithProperties>)previewModel.Items, documents);

                    SetCurrentReports(aboxReport, documents, previewModel);
                    
                    break;

                case "casefolder":
                    caseFolders.AddRange(ids.Select(id => DocumentService.GetCaseFolder(id)).Where(x => x != null));
                    previewModel.Items = ReportService.GetCaseFoldersReport(aboxReport, caseFolders);
                    previewModel.ControllerName = "CaseFolders";
                    previewModel.Items = SortReportService.SortReport(aboxReport, previewModel.Items);
                    previewModel.Items = ReportService.GetCaseFolderGroups(aboxReport, (List<ObjectWithProperties>)previewModel.Items, caseFolders);

                    SetCurrentReports(aboxReport, documents, previewModel);

                    break;

                case "folder":
                    folders.AddRange(ids.Select(id => DocumentService.GetFolder(id)).Where(x => x != null));
                    previewModel.Items = ReportService.GetFoldersReport(aboxReport, folders);
                    previewModel.ControllerName = "Folders";
                    previewModel.Items = SortReportService.SortReport(aboxReport, previewModel.Items);
                    previewModel.Items = ReportService.GetFolderGroups(aboxReport, (List<ObjectWithProperties>)previewModel.Items, folders);

                    SetCurrentReports(aboxReport, documents, previewModel);

                    break;
            }

            previewModel.ListInfo = new ListInfo();
            previewModel.ListInfo.Page = 1;
            previewModel.ListInfo.PageSize = 1000000;

            previewModel.PageInfo = new PageInfo();
            previewModel.PageInfo.Title = this.Resource("AboxReport, Preview");

            previewModel.RelatedActions = GetPreviewFormRelatedActions(aboxReport);

            return View("Preview", previewModel);
        }
        
        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult ReportPreview(AboxReportFormViewModel model)
        {
            try
            {
                model.Item = LoadItem(model);

                if (string.IsNullOrWhiteSpace(model.Author))
                {
                    model.Author = HttpContext.User.Identity.Name;
                }

                var user = model.Author;
                var cReport = GetCurrentReportFromCache(model.Item.Code, ref user);

                if (cReport != null)
                {
                    if (model.ReCalculate)
                    {
                        AboxReportHelper.ReportUsersMap[user].Remove(cReport);
                    }
                    else
                    {
                        if (cReport.IsExecuting)
                        {
                            return Management("", "");
                        }
                    }
                }

                if (!model.Item.EditSearch || model.GoToPreview)
                {
                    var savedSearch = SearchService.GetSavedSearch(
                        model.Item.SavedSearch.GetTempCodeByUser(this.HttpContext.User.Identity.Name)) ??
                                      model.Item.SavedSearch;

                    var dic =
                        new RouteValueDictionary(
                            new
                            {
                                actualModule = model.Item.AboxReportType.Entity,
                                entity = model.Item.AboxReportType.Entity,
                                @operator = savedSearch.Operator,
                                savedSearchId = savedSearch.Id,
                                author = model.Author
                            });

                    AddQueryStringToDictionary(dic, savedSearch.SearchUrl);
                    dic.Add("Id", model.Item.Id.ToString());                                       

                    return RedirectToAction("Preview", "AboxReports", dic);
                }
                else
                {
                    SearchService.DeleteSavedSearch(model.Item.SavedSearch.GetTempCodeByUser(this.HttpContext.User.Identity.Name));
                    return RedirectToAction("Edit", "SavedSearches", new { id = model.Item.SavedSearch.Id, area = "Network", reportId = model.Item.Id, simpleMode = true });
                }
            }
            catch (Exception e)
            {
                TempData[MessageType.Error] = string.Concat("No se pudo generar el informe: <br/><br/>Error: ", e.Message);
                return RedirectToAction("List", model);
            }
        }

        [RequiresPermission("View")]
        public ActionResult GetReport(AboxReportFormViewModel model, string type)
        {
            try
            {
                model.Item = LoadItem(model);

                var dic =
                    new RouteValueDictionary(
                        new
                            {
                                actualModule = model.Item.AboxReportType.Entity,
                                entity = model.Item.AboxReportType.Entity,
                                @operator = model.Item.SavedSearch.Operator,
                                savedSearchId = model.Item.SavedSearch.Id
                            });

                AddQueryStringToDictionary(dic, model.Item.SavedSearch.SearchUrl);
                dic.Add("Id", model.Item.Id.ToString());

                RedirectToAction("Preview", "AboxReports", dic);

                return ExportReport(type, model.Item.Code);
            }
            catch (Exception e)
            {
                TempData[MessageType.Error] = string.Concat("No se pudo generar el informe: <br/><br/>Error: ", e.Message);
                return RedirectToAction("List", model);
            }
        }

        private CurrentReport GetCurrentReportFromCache(string reportCode)
        {
            var user = HttpContext.User.Identity.Name;
            return GetCurrentReportFromCache(reportCode, ref user);
        }

        private CurrentReport GetCurrentReportFromCache(string reportCode, ref string user)
        {
            //Si el usuario es diferente de partner o super, siempre buscara solo sus reportes
            if (string.IsNullOrWhiteSpace(user) || !(HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner)))
            {
                user = HttpContext.User.Identity.Name;
            }

            if (AboxReportHelper.ReportUsersMap != null &&
                AboxReportHelper.ReportUsersMap.ContainsKey(user) &&
                AboxReportHelper.ReportUsersMap[user].Any(
                    x => x.AboxReport.Code == reportCode))
            {
                return AboxReportHelper.ReportUsersMap[user].First(x => x.AboxReport.Code == reportCode);
            }
            return null;
        }

        private static void AddQueryStringToDictionary(IDictionary<string, object> dictionary, string queryString)
        {
            NameValueCollection dic = HttpUtility.ParseQueryString(queryString);
            foreach (string val in dic.AllKeys)
            {
                dictionary.Add(val, dic[val]);
            }
        }

        private IList<RelatedActionsGroup> GetPreviewFormRelatedActions(AboxReport aboxReport)
        {
            return GetPreviewFormRelatedActions(aboxReport, aboxReport.SavedSearch);
        }

        private IList<RelatedActionsGroup> GetPreviewFormRelatedActions(AboxReport aboxReport, SavedSearch savedSearch)
        {
            var relatedActions = new List<RelatedAction>();
            
            relatedActions.Add(new RelatedAction(this.Resource("Core, Print"), "javascript:print();", "print"));
            
            relatedActions.Add(new RelatedAction(this.Resource("Core, ExportPdf"), 
                "javascript:validateExportation('" + Url.Action("ValidateExportation", "AboxReports") + "', '" + Url.Action("ExportReport", "AboxReports", new {exportType = "pdf"}) + "', 'pdf')" , "exportpdf"));
            
            relatedActions.Add(new RelatedAction(this.Resource("Core, ExportCsv"),
                "javascript:validateExportation('" + Url.Action("ValidateExportation", "AboxReports") + "', '" + Url.Action("ExportReport", "AboxReports", new { exportType = "csv" }) + "', 'csv')", "exportcsv"));

            if(aboxReport.DocumentType != null)
            {
                relatedActions.Add(new RelatedAction(this.Resource("AboxReport, CreateMinutes"),
                    "javascript:saveReportAsDocumentMessage('" + Url.Action("SaveReportAsDocument", "AboxReports", new { type = "pdf" }) + "', '" + 
                     this.Resource("Document, SaveReportAsDocumentMessage") + "', 'pdf');", "exportpdf"));

                relatedActions.Add(new RelatedAction(this.Resource("AboxReport, CreateForm"),
                    "javascript:saveReportAsDocumentMessage('" + Url.Action("SaveReportAsDocument", "AboxReports", new { type = "csv" }) + "', '" +
                     this.Resource("Document, SaveReportAsDocumentMessage") + "', 'csv');", "exportcsv"));
            }

            relatedActions.Add(new RelatedAction(this.Resource("Core, GoToSearch"),
                    string.Format("{0}?module={1}&entity={2}&operator={3}&{4}&savedSearchId={5}",
                    Url.Action("AdvancedSearch", "Search", new {area = "Network"}), savedSearch.ModuleName,
                    savedSearch.EntityName, savedSearch.Operator, savedSearch.SearchUrl,
                    savedSearch.Id), "search"));

            if (aboxReport.EditSearch)
            {
                relatedActions.Add(new RelatedAction(this.Resource("Core, EditSearch"),
                    Url.Action("Edit", "SavedSearches",
                        new {area = "Network", id = savedSearch.Id, reportId = aboxReport.Id, simpleMode = true}),
                    "search"));
            }

            relatedActions.Add(new RelatedAction(this.Resource("AboxReport, ReCalculate"), Url.Action("ReportPreview", "AboxReports", new { area = "AboxReport", id = aboxReport.Id, goToPreview = true, reCalculate = true }), "search"));

            relatedActions.Add(new RelatedAction(this.Resource("AboxReport, Management"), Url.Action("Management", "AboxReports", new { area = "AboxReport", id = aboxReport.Id}), "rebuild_doc"));

            return new List<RelatedActionsGroup>
                       {
                           new RelatedActionsGroup
                               {RelatedActions = relatedActions, Title = this.Resource("Core, Actions")}
                       };
        }
        
        [RequiresPermission("View")]
        public ActionResult ExportReport(string exportType, string reportCode)
        {
            var aboxReport = AboxReportHelper.GetCurrentAboxReport(reportCode);
            var report = AboxReportHelper.GetCurrentReport(reportCode);

            if(!CanExport(aboxReport, report))
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }
            
            switch (exportType)
            {
                case "pdf":

                    var pdf = ReportGenerator.GeneratePdfReport(aboxReport, report, false);

                    if (pdf == null)
                    {
                        TempData[MessageType.Error] =
                            string.Concat("No se pudo generar el informe porque el tipo no tiene columnas");
                        return Json(true);
                    }
                    HttpContext.Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });
                    return File(pdf, "application/pdf", string.Concat(aboxReport.Name, ".pdf"));

                case "csv":

                    var csv = ReportGenerator.GenerateCsvReport(aboxReport, report, false);
                    HttpContext.Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });
                    return new CsvFileResult(csv, string.Concat(aboxReport.Name, ".csv"));

                case "xml":

                    var xml = ReportGenerator.GenerateXmlReport(aboxReport, report);
                    HttpContext.Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });
                    return new XmlFileResult(xml);
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }

        private static bool CanExport(AboxReport aboxReport, List<ObjectWithProperties> report)
        {
            if (!aboxReport.AllowSelection)
            {
                if (aboxReport.Groups == null)
                {
                    for (int index = 0; index < report.Count; index++)
                    {
                        report[index].Exportable = true;
                    }
                }
                else
                {
                    for (int i = 0; i < aboxReport.GroupsList.Count; i++)
                    {
                        var groupList = aboxReport.GroupsList[i];

                        foreach (var obj in groupList.Elements)
                        {
                            obj.Exportable = true;
                        }
                    }
                }

                return true;
            }

            if (aboxReport.GroupsList != null && aboxReport.GroupsList.Count > 0)
            {
                List<bool> results = new List<bool>();
                int count = 0;

                foreach (var g in aboxReport.GroupsList)
                {
                    foreach (var element in g.Elements)
                    {
                        count++;

                        if (!element.Exportable)
                        {
                            results.Add(false);
                        }
                    }
                }

                if (count == results.Count)
                {
                    return false;
                }
            }
            else
            {
                var objectWithProperties = report;

                if (objectWithProperties.All(x => !x.Exportable))
                {
                    return false;
                }
            }

            return true;
        }

        [RequiresPermission("View")]
        public ActionResult ValidateExportation(string reportCode)
        {
            var aboxReport = AboxReportHelper.GetCurrentAboxReport(reportCode);
            var report = AboxReportHelper.GetCurrentReport(reportCode);

            if (!CanExport(aboxReport, report))
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }

            return Json(true, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("Edit")]
        public ActionResult DeleteAboxReportLogo(Guid id, string imageCode)
        {
            AboxReport aboxReport = AboxReportService.GetAboxReport(id);

            if (aboxReport != null)
            {
                var photo = ContentService.GetFile(imageCode);

                // Borrado físico
                RepositoryService.DeleteFile(FileRepository.ImageTypeRepository, photo.Id);

                // Borrado lógico
                ContentService.DeleteFile(photo);
            }

            return Json(true);
        }

        [RequiresPermission("Edit")]
        public ActionResult DuplicateReport(AboxReportFormViewModel model)
        {
            AboxReportService.DuplicateReport(model.Id);
            return RedirectToAction("List", model);
        }

        [RequiresPermission("New")]
        public ActionResult SaveReportAsDocument(AboxReportFormViewModel model, string type, string reportCode)
        {
            var aboxReport = AboxReportHelper.GetCurrentAboxReport(reportCode);
            var report = AboxReportHelper.GetCurrentReport(reportCode);

            aboxReport.DocumentType = DocumentService.GetDocumentType(aboxReport.DocumentType.Id);

            try
            {
                var time = Stopwatch.StartNew();

                if (!CanExport(aboxReport, report))
                {
                    return Json("Error: No tiene contenidos seleccionados");
                }
                
                var document = CreateReportDocument(aboxReport);

                SetCaptureData(document);
                DocumentService.SetRegistryCaptureValues(document, DocumentCaptureMetadata.FormNewCode, document.Code);

                document.WorkflowStateDate = DateTime.Now;
                document.Description = new CultureString(Thread.CurrentThread.CurrentCulture.ToString(), string.IsNullOrEmpty(document.Description.SingleString) ?  string.Format("{0} <br> {1}", document.Description.SingleString, string.Join(", ", report.Where(x => x.Exportable).Select(x => x.StaticCode))):string.Format("<br> {0} <br> {1}", document.Description.SingleString, string.Join(", ", report.Where(x => x.Exportable).Select(x => x.StaticCode))));
                
                DocumentService.SaveAboxStep1Document(document, false);

                SetReportDocumentFile(document, aboxReport, report, type);

                SetRecordsProperties(document);
                DocumentService.SaveAboxStep2Document(document);


                if (document.EntityType.AssociatedWorkflowId != Guid.Empty)
                {
                    InitializeDocumentWorkflow(document);
                }

                //Actualizar metadatos
                document = CopyMetadataReportToNewDoc(document, report.FirstOrDefault(x=> x.Exportable).StaticCode,aboxReport.AboxReportType);

                DocumentService.SaveDocument(document, true);

                time.Stop();
                TimeSpan ts = time.Elapsed;

                return Json(GetRelatedCompletePath(document));
            }
            catch (Exception exception)
            {
                if (aboxReport != null && aboxReport.DocumentType == null)
                {
                    return Json("El informe no tiene tipo documental asignado");
                }

                return Json("Error: " + exception.Message);
            }
        }

        private Document CopyMetadataReportToNewDoc(Document newDoc, string docCode, AboxReportType aboxReportType)
        {
            var doc = DocumentService.GetDocument(docCode);
            if(doc != null)
            {
                foreach (var fields in aboxReportType.AboxReportTypeFields.Where(x=> !x.Hidden && !x.Field.Code.ToLower().Contains("aboxreportbasicdata")))
                {
                    var fieldValue = CustomFieldService.GetFieldValueContent(doc, fields.Field.Code);
                    if (fieldValue != null)
                    {
                        var newFieldValue = newDoc.GetFieldValue(fields.Field.Code);
                        if (newFieldValue != null)
                        {
                            if ((new ArrayList(){FieldType.Int,
                                FieldType.Currency,
                                FieldType.User,
                                FieldType.CaseFolder,
                                FieldType.Document,
                                FieldType.Decimal,
                                FieldType.RoleLink,
                                FieldType.List,
                                FieldType.MasterList,
                                FieldType.OrganizationDataBaseLink,
                                FieldType.CustomOrganizationDataBaseLink,
                                FieldType.Organization,
                                FieldType.AdvancedDate,
                                FieldType.Boolean,
                                FieldType.Date,
                                FieldType.Memo,
                                FieldType.String}).Contains(fieldValue.Field.Type))
                            {
                                newDoc.SetFieldValue(newFieldValue.Field, doc.GetFieldValue(newFieldValue.Field.Code).Value);
                            }
                            else
                            {
                                //ningun caso
                            }
                        }
                    }
                }                
            }
            return newDoc;
        }


        private Document CreateReportDocument(AboxReport aboxReport)
        {
            var document = new Document();
            var docType = DocumentService.GetDocumentType(aboxReport.DocumentType.Id);
            document.Code = DocumentService.GenerateDocumentCode(docType, docType.DefaultFolder,DocumentRegistryMode.Normal,true);
            document.Title = new CultureString(Thread.CurrentThread.CurrentCulture.ToString(), string.Format("{0} {1}", aboxReport.Name, DateTime.Now.ToLocalTime()));
            document.Name = string.Format("{0} {1}", aboxReport.Name, DateTime.Now.ToLocalTime());

            document.Description =
                new CultureString(Thread.CurrentThread.CurrentCulture.ToString(),
                    string.Format("{0} <br/>Este documento ha sido creado automáticamente a partir del informe con código: {1}.",
                    aboxReport.Description,
                    aboxReport.Code));

            document.Author = System.Web.HttpContext.Current.User.Identity.Name;

            if(aboxReport.DocumentType != null)
            {
                document.EntityType = docType;
            }

            if(document.EntityType.AssociatedWorkflowId != Guid.Empty)
            {
                var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
                document.EntityType.Workflow = workflowService.GetWorkflow(document.EntityType.AssociatedWorkflowId);
            }

            document.VersionSerieId = Guid.NewGuid();
            document.VersionLabel = "1.0";
            document.VersionDetail = "Original document";
            document.IsActiveVersion = true;

            document.Mode = DocumentRegistryMode.Normal;

            return document;
        }

        private void SetReportDocumentFile(Document document, AboxReport aboxReport, List<ObjectWithProperties> report, string type)
        {
            Guid guid = new Guid();

            switch (type)
            {
                case "pdf":
                    
                    var pdfFile = ReportGenerator.GeneratePdfReport(aboxReport, report, true, document);
                    
                    if (pdfFile.Length > 0)
                    {
                        var name = Path.GetFileName(string.Concat(aboxReport.Name, ".pdf"));

                        var file = new File
                        {
                            Code = document.Code + "_" + DateTime.Now.Ticks,
                            MimeType = MimeHelper.MimeType(name),
                            Path = guid + "_" + name,
                            Size = pdfFile.Length,
                            Name = name.Shorten(250),
                            RepositoryName = DocumentModule.DocumentRepository
                        };

                        Stream stream = new MemoryStream(pdfFile);

                        SaveFileInDocumentRepository(file, document, name, stream);
                    }
                    
                    break;

                case "csv":

                    var csvFile = ReportGenerator.GenerateCsvReport(aboxReport, report, true);

                    if (!string.IsNullOrEmpty(csvFile))
                    {
                        var name = Path.GetFileName(string.Concat(aboxReport.Name, ".csv"));

                        var file = new File
                        {
                            MimeType = MimeHelper.MimeType(name),
                            Code = guid.ToString(),
                            Path = guid + "_" + name,
                            Size = csvFile.Length,
                            Name = name.Shorten(250),
                            RepositoryName = DocumentModule.DocumentRepository
                        };

                        MemoryStream mStream = new MemoryStream(ASCIIEncoding.Default.GetBytes(csvFile));
                        Stream stream = mStream;

                        SaveFileInDocumentRepository(file, document, name, stream);
                    }

                    break;
            }
        }
        
        private void SaveFileInDocumentRepository(File file, Document document, string name, Stream stream)
        {
            file.DateCreated = DateTime.Now.ToUniversalTime();
            file.Parent = document;

            if (file.Code.Length > 60)
            {
                file.Code = file.Code.Shorten(60).Sanitize();
            }

            // Lo almacenamos en el directorio definitivo
            ContentService.SaveFile(file);
            file.Path = file.Id + "_" + name;
            RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(stream, file);
            stream.Close();
            
            ContentService.SaveFile(file, true);
            
            document.MainFile = file;
        }

        private static void SetRecordsProperties(Document document)
        {
            if (DocumentSettings.Current.HasRecords && ((DocumentType)document.EntityType).Record && document.MainFile != null)
            {
                document.IsRecord = true;
                document.RecordDateCreated = DateTime.Now.ToUniversalTime();
                document.RecordAuthor = document.Author;
                document.RecordDateHashChecked = DateTime.Now.ToUniversalTime();
            }
        }

        private void SetCaptureData(Document document)
        {
            var deviceCode = DocumentCaptureMetadata.FormNewCode;
            var deviceName = DocumentCaptureMetadata.QuickNewName;

            DocumentService.SetCaptureValues(document, deviceCode, deviceName);
        }

        private void InitializeDocumentWorkflow(Document document)
        {
            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

            if (document.WorkflowId != Guid.Empty)
            {
                if (string.IsNullOrEmpty(document.WorkflowState))
                {
                    var initialState = workflowService.GetAllPossibleInitialStates(document).FirstOrDefault();
                    if (initialState != null)
                    {
                        document.WorkflowState = initialState.StateName;
                    }
                }

                var context = new WorkflowContextBase()
                {
                    Content = document,
                    User = HttpContext.User,
                    HttpContext = HttpContext,
                    Comments = new CultureString(CultureInfo.CurrentUICulture.Name, this.Resource("Document, WorkflowInit"))
                };

                workflowService.OnCreateItemWithWorkflow(document, context);
            }
        }

        private static string GetRelatedCompletePath(Document document)
        {
            var uri = System.Web.HttpContext.Current.Request.Url;
            var url = uri.AbsoluteUri;

            var split = url.Split('/');
            string path = url.Split('/')[3];
            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? "/Document/Documents/Show/" : string.Format("/{0}/Document/Documents/Show/", path);

            string completePath = string.Format("{0}//{1}{2}{3}", split[0], split[2], showPath, document.Code);
            return completePath;
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public ActionResult ChangeExportableValueToAll(string value, string reportCode)
        {
            var report = AboxReportHelper.GetCurrentReport(reportCode);

            for (int i = 0; i < report.Count(); i++)
            {
                report[i].Exportable = bool.Parse(value);
            }

            return Json(true);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public ActionResult ChangeExportableValue(string id, string value, string reportCode)
        {
            var report = AboxReportHelper.GetCurrentReport(reportCode);

            for (int i = 0; i < report.Count(); i++)
            {
                if (report[i].Id == id)
                {
                    report[i].Exportable = bool.Parse(value);
                }
            }

            return Json(true);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public ActionResult ChangeExportableValueForGroupToAll(string numberOfGroup, string value, string reportCode)
        {
            var aboxReport = AboxReportHelper.GetCurrentAboxReport(reportCode);

            if(!string.IsNullOrEmpty(numberOfGroup))
            {
                int result;
                if (int.TryParse(numberOfGroup, out result))
                {
                    for (int i = 0; i < aboxReport.GroupsList.Count(); i++)
                    {
                        if(i != result)
                        {
                            continue;
                        }

                        for (int j = 0; j < aboxReport.GroupsList[i].Elements.Count(); j++)
                        {
                            aboxReport.GroupsList[i].Elements[j].Exportable = bool.Parse(value);
                        }
                    }
                }
            }

            return Json(true);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public ActionResult ChangeExportableValueForGroup(string id, string value, string reportCode)
        {
            var aboxReport = AboxReportHelper.GetCurrentAboxReport(reportCode);

            for (int i = 0; i < aboxReport.GroupsList.Count(); i++)
            {
                for (int j = 0; j < aboxReport.GroupsList[i].Elements.Count(); j++)
                {
                    if (aboxReport.GroupsList[i].Elements[j].Id == id)
                    {
                        aboxReport.GroupsList[i].Elements[j].Exportable = bool.Parse(value);
                    }
                }
            }

            return Json(true);
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult PopulateReports(string type)
        {
            var reports = AboxReportService.FindAllAboxReport().Where(x => x.AboxReportType.Entity.ToLower() == type.ToLower()).ToList();
            var returnList = new List<object>();

            foreach (var r in reports)
            {
                returnList.Add(new { key = r.Code, value = r.Name });
            }

            return Json(returnList);
        }
    }
}