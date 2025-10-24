namespace Adapting.Network.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Adapting.Core.Application;
    using Adapting.Core.Web.ActionFilters;
    using Adapting.Core.Web.Controllers;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Providers;
    using Adapting.Network.Web.Models.Portal;
    using Adapting.Common.NH;
    using Adapting.Common.Util;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Web.ActionResults;
    using Core.Web.Models;
    using Network.Models.Portal;
    using Services;
    using NHibernate;
    using MvcContrib.Pagination;

    [Area("Network")]
    [IsProtected]
    //[ManagesEntity("StaticContentLog")] // TODO :: vistas no implementadas
    public class StaticContentLogController : CommonController<StaticContentLog, int, StaticContentLogListViewModel>
    {
        private readonly IAuditService auditService;
        private readonly IModuleProvider moduleProvider;
        private readonly IApplicationService applicationService;
        public IAuditService AuditService { get; set; }

        public StaticContentLogController(IAuditService auditService, IModuleProvider moduleProvider, IApplicationService applicationService)
        {
            this.auditService = auditService;
            this.moduleProvider = moduleProvider;
            this.applicationService = applicationService;
        }

        protected override void OnList(StaticContentLogListViewModel model)
        {            
            UpdateModel(model);

            model.ListInfo.SetDefaults("Date", true);

            model.QueryItems = AuditService.FindAllStaticContentLogsQO();

            DateTime defaultDateFilter = DateTime.UtcNow.AddDays(-7);

            if (!model.Filter.IsActive ||
                model.Filter is StaticContentLogFilter staticContentLogFilter && !staticContentLogFilter.StartDate.HasValue)
            {
                model.QueryItems = model.QueryItems.Where(x => x.Date >= defaultDateFilter);
            }
        }


        public override void ApplyFilter(StaticContentLogListViewModel model)
        {
            model.QueryItems = ApplyFilterToQueryOver(model.Filter, model.QueryItems);
        }

        private IQueryOver<StaticContentLog, StaticContentLog> ApplyFilterToQueryOver(IViewFilter<StaticContentLog> filter, IQueryOver<StaticContentLog, StaticContentLog> items)
        {

            var scLogFilter = filter as INhViewFilter<StaticContentLog>;

            if (scLogFilter != null)
            {
                try
                {
                    return scLogFilter.Apply(items);
                }
                catch (Exception ex)
                {
                    TempData[MessageType.Error] = this.Resource(ex.Message);
                }
            }

            return items;
        }

        public override void OrderAndPaginationItems(StaticContentLogListViewModel model)
        {
            if (model.QueryItems != null)
            {
                var total = model.QueryItems.TotalCount();

                model.QueryItems = model.QueryItems.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);

                model.PagedItems = model.QueryItems.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize, total);



            }
        }

        protected override IViewFilter<StaticContentLog> BindFilter()
        {
            var filter = new StaticContentLogFilter();

            var entitiesToSort = new Dictionary<string, string>
                               {
                                   {"document", this.Resource("Document, document")},
                                   {"folder", this.Resource("Document, folder")},
                                   {"casefolder", this.Resource("Document, caseFolder")}
                               };

            var sortedEntities = (from entity in entitiesToSort orderby entity.Value ascending select entity).ToDictionary(sortedEntity => sortedEntity.Key, sortedEntity => sortedEntity.Value);

            filter.Entities = sortedEntities; 

            this.UpdateModel(filter);

            return filter;
        }

        protected override PageInfo GetListPageInfo(StaticContentLogListViewModel  model)
        {
            return new PageInfo
                       {
                           Title = "Control de accesos a entidades",
                           SubHeader = this.Resource("Core, Statistics")
                       };

        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(StaticContentLogListViewModel staticContentLogListViewModel)
        {
            var actions = this.GetCommonListAction();

            var resetAction = new RelatedAction(this.Resource("Core, ResetStats"),
                                                      Url.Action("ResetStats", "StaticContentLog", new { }), string.Empty, "resetStats");

            actions.Add(resetAction);

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };
        }

        protected override ActionResult GetListResult(StaticContentLogListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                return model.QueryItems == null ? new CsvResult(model.Items) : new CsvResult(model.QueryItems.List<StaticContentLog>());
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                return model.QueryItems == null ? new XmlResult<StaticContentLog>(model.Items) : new XmlResult<StaticContentLog>(model.QueryItems.List<StaticContentLog>());
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"StaticContent", this.Resource("Core, Name")},
                                             {"Date", this.Resource("Core, Date")},
                                             {"User", this.Resource("Core, User")},
                                             {"Ip", "IP"}
                                         };
                if (model.QueryItems == null) return new PdfResult(model.Items, this.Resource("Core, Statistics"), properties);

                var listadoScLogs = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new PdfResult(listadoScLogs, "Listado de estadísticas", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {

                var printProperties = new Dictionary<string, string>
                                            {
                                                {"StaticContent", this.Resource("Core, Name")},
                                                {"Date", this.Resource("Core, Date")},
                                                {"User", this.Resource("Core, User")},
                                                {"Ip", "IP"}       
                                            };


                if (model.QueryItems == null) new PrintPreviewResult(model.Items, this.Resource("Core, Statistics"), printProperties);

                var listadoScLogs = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new PrintPreviewResult(listadoScLogs, this.Resource("Core, Statistics"), printProperties);
            }
            else
            {
                //Para ningun usuario
            }

            return View("List", model);
        }

        private IPagination<StaticContentLog> PaginationQueryOver(IQueryOver<StaticContentLog, StaticContentLog> items, ListInfo listInfo)
        {
            if (items != null)
            {
                int pageSize = listInfo.PageSize - (listInfo.Page - 1);
                IEnumerable<StaticContentLog> listado = items.Skip((listInfo.Page - 1)).Take(pageSize).Future<StaticContentLog>();
                return new CustomPagination<StaticContentLog>(listado, listInfo.Page, listInfo.PageSize, items.RowCount());
            }

            return new List<StaticContentLog>().AsPagination(listInfo.Page);
        }

        protected override IList<RelatedAction> GetListRightTabs(StaticContentLogListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(StaticContentLogListViewModel model)
        {
            return new List<RelatedAction>();
        }

        [RequiresPermission("Delete")]
        public ActionResult ResetStats(StatsResetViewModel model)
        {
            return View("ResetStats", model);
        }

        [RequiresPermission("Delete")]
        public ActionResult DeleteStats(StatsResetViewModel model)
        {
            model.Validate(this);

            if (ModelState.IsValid)
            {
                AuditService.DeleteStaticContentLogs(model.StartDate, model.EndDate);

                // Guardamos log del borrado de estadísticas
                AuditService.RegisterAction(HttpContext.User, EventAction.Delete, typeof(StaticContentLog), "Network", this.Resource("Core, StaticContentLogStatsReset"));

                TempData[MessageType.Success] = this.Resource("Messages, OKDelete");

                return RedirectToAction("List");
            }

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");

            return View("ResetStats", model);
        }
    }
}