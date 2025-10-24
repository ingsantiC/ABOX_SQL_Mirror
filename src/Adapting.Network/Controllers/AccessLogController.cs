namespace Adapting.Network.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.UI.DataVisualization.Charting;
    using Common.NH;
    using Core.Application;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Common.Util;
    using Core.Web.ActionResults;
    using Models.Portal;
    using Common.Attributes;
    using Common.Interfaces;
    using Network.Models.Portal;
    using FileResult = Network.Models.FileResult;
    using NHibernate;
    using MvcContrib.Pagination;

    [Area("Network")]
    [ManagesEntity("AccessLog")]
    public class AccessLogController : CommonController<AccessLog, int, AccessLogViewModel>
    {
        private readonly IAuditService auditService;
        private readonly IUserService userService;

        public IAuditService AuditService { get; set; }

        public AccessLogController(IAuditService auditService, IUserService userService)
        {
            this.auditService = auditService;
            this.userService = userService;
        }

        [RequiresPermission("View")]
        public ActionResult LastAccessLog(ListInfo listInfo)
        {
            var model = new AccessLogViewModel
                            {
                                Items = auditService.FindAllAccessLogEntries()
                            };

            listInfo.PageSize = 3;
            
            return View("LastAccessLog", model);
        }

        [RequiresPermission("View")]
        public FileResult AccessStatsChart()
        {                               
            /************** DRAW CHART *******************/
            var chart1 = new Chart
            {
                Width = 400,
                Height = 175,
                RenderType = RenderType.ImageTag,
                Palette = ChartColorPalette.BrightPastel
            };

            chart1.ChartAreas.Add("Default");
            chart1.ChartAreas["Default"].AxisY.MajorGrid.LineColor = Color.Gray;
            chart1.ChartAreas["Default"].AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chart1.ChartAreas["Default"].AxisX.MajorGrid.Enabled = false;
            chart1.ChartAreas["Default"].AxisY.MinorTickMark.LineColor = Color.Gray;
            chart1.ChartAreas["Default"].AxisX.MinorTickMark.LineColor = Color.Gray;
            chart1.ChartAreas["Default"].AxisX.LineColor = Color.Gray;
            chart1.ChartAreas["Default"].AxisX.LineWidth = 2;
            chart1.ChartAreas["Default"].AxisY.LineColor = Color.Gray;
            chart1.ChartAreas["Default"].AxisY.LineWidth = 2;
            chart1.ChartAreas["Default"].AxisX.LabelStyle.ForeColor = Color.Gray;
            chart1.ChartAreas["Default"].AxisY.LabelStyle.ForeColor = Color.Gray;
            chart1.ChartAreas["Default"].AxisX.LabelStyle.Angle = -60;
            chart1.ChartAreas["Default"].AxisY.Title = this.Resource("Core, AccessNum");

            chart1.Series.Add("Default");
            chart1.Series["Default"].ChartType = SeriesChartType.Column;
            chart1.Series["Default"]["DrawingStyle"] = "Cylinder";

            chart1.Series["Default"].BorderWidth = 2;
            chart1.Series["Default"].Color = Color.Gray;


            // Set series tooltips
            chart1.Series["Default"].ToolTip = "#VALY: #VAL{C} test";

            /*************** GET CHART DATA ******************/
            var data = auditService.GetUserAccessNumberByDayInLastWeek();
            var minDate = DateTime.Today;
            foreach (var item in data)
            {                
                chart1.Series["Default"].Points.AddXY(item.Key.Date, item.Value);
                if(item.Key.Date < minDate)
                {
                    minDate = item.Key.Date;
                }
            }

            for (int i = 1; data.Count < 7; i++ )
            {
                data.Add(minDate.AddDays(-i), 0);
                chart1.Series["Default"].Points.AddXY(minDate.AddDays(-i), 0);
            }

            chart1.BorderlineWidth = 2;
            chart1.BorderColor = Color.Black;
            chart1.BorderlineDashStyle = ChartDashStyle.Solid;
            chart1.BorderWidth = 2;
            
            /*********** RENDER IMAGE ********************/
            MemoryStream imageStream = new MemoryStream();
            chart1.SaveImage(imageStream, ChartImageFormat.Png);
            return new FileResult("Adp.png", "image/png", imageStream.ToArray());
        }               

        protected override void OnList(AccessLogViewModel model)
        {
            model.ListInfo.SetDefaults("Date", true);

            model.QueryItems = auditService.FindAllAccessLogEntriesQueryOver();

            DateTime defaultDateFilter = DateTime.UtcNow.AddDays(-7);

            if (!model.Filter.IsActive ||
                model.Filter is AccessLogFilter accessLogFilter && !accessLogFilter.StartDate.HasValue)
            {
                model.QueryItems = model.QueryItems.Where(x => x.Date >= defaultDateFilter);
            }

            // Guardamos log del acceso al registro de accesos
            AuditService.RegisterAction(HttpContext.User, EventAction.View, typeof(AccessLog), "Network", "Acceso al registro de accesos");
        }

        protected override IViewFilter<AccessLog> BindFilter()
        {
            var filter = new AccessLogFilter();

            this.UpdateModel(filter);

            filter.HasOrganizations = GlobalSettings.Current.HasOrganizations;
            filter.HasUserGroups = GlobalSettings.Current.HasUserGroups;

            filter.Organizations = new List<Organization>();// userService.FindAllOrganizations().ToList();
            filter.Roles = userService.FindAllRoles(false).ToList();
            filter.UserGroups = userService.FindAllUserGroups();

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(AccessLogViewModel model)
        {
            var actions = this.GetCommonListAction();

            var resetAction = new RelatedAction(this.Resource("Core, ResetStats"),
                                                      Url.Action("ResetStats", "AccessLog", new { }), string.Empty, "resetStats");

            actions.Add(resetAction);
            
            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };
        }

        public override void ApplyFilter(AccessLogViewModel model)
        {
            model.QueryItems = ApplyFilterToQueryOver(model.Filter, model.QueryItems);
        }

        private IQueryOver<AccessLog, AccessLog> ApplyFilterToQueryOver(IViewFilter<AccessLog> filter, IQueryOver<AccessLog, AccessLog> items)
        {

            var accesLogFilter = filter as  AccessLogFilter;

            if (accesLogFilter != null)
            {
                try
                {
                    items = accesLogFilter.Apply(items);

                    var err = ((AccessLogFilter)accesLogFilter).ErrorMessage;
                    if (!err.IsNullOrEmpty()) TempData[MessageType.Error] = this.Resource(err);
                }
                catch (Exception ex)
                {
                    TempData[MessageType.Error] = this.Resource(ex.Message);
                }
            }

            return items;
        }


        public override void OrderAndPaginationItems(AccessLogViewModel model)
        {
            if (model.QueryItems != null)
            {
                var total = model.QueryItems.TotalCount();

                model.QueryItems = model.QueryItems.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);

                model.PagedItems = model.QueryItems.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize, total);
            }
        }

        protected override ActionResult GetListResult(AccessLogViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id" };

                var listadoAccessLogs = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new CsvResult(listadoAccessLogs, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Id" };

                var listadoAccessLogs = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new XmlResult<AccessLog>(listadoAccessLogs, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"User", this.Resource("Core, User")},
                                             {"Action", this.Resource("Core, Action")},
                                             {"Date", this.Resource("Core, Date")},
                                             {"IP", "IP"},
                                         };

                if (model.QueryItems == null) return new PdfResult(model.Items, "Listado de auditoría", properties);

                var listadoAccessLogs = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new PdfResult(listadoAccessLogs, "Listado de auditoría", properties);

            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"User", this.Resource("Core, User")},
                                                {"Action", this.Resource("Core, action")},
                                                {"Date", this.Resource("Core, date")},
                                                {"IP", "IP"}                                                  
                                            };

                if (model.QueryItems == null) new PrintPreviewResult(model.Items, "Listado de auditoría", printProperties);

                var listadoAccessLogs = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new PrintPreviewResult(listadoAccessLogs, "Listado de auditoría", printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        private IPagination<AccessLog> PaginationQueryOver(IQueryOver<AccessLog, AccessLog> items, ListInfo listInfo)
        {
            if (items != null)
            {
                int pageSize = listInfo.PageSize - (listInfo.Page - 1);
                IEnumerable<AccessLog> listado = items.Skip((listInfo.Page - 1)).Take(pageSize).Future<AccessLog>();
                return new CustomPagination<AccessLog>(listado, listInfo.Page, listInfo.PageSize, items.RowCount());
            }

            return new List<AccessLog>().AsPagination(listInfo.Page);
        }

        /// <summary>
        /// Establece las pestañas de la derecha de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListRightTabs(AccessLogViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(AccessLogViewModel model)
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
                AuditService.DeleteAccessLogs(model.StartDate, model.EndDate);               

                // Guardamos log del borrado de estadísticas
                AuditService.RegisterAction(HttpContext.User, EventAction.Delete, typeof(AccessLog), "Network", this.Resource("Core, AccessLogStatsReset"));

                TempData[MessageType.Success] = this.Resource("Messages, OKDelete");

                return RedirectToAction("List");
            }

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");

            return View("ResetStats", model);
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetAccessLogInfo(string Id)
        {
            int accessLogId;
            var result = "<table><tbody>";
            if (int.TryParse(Id, out accessLogId))
            {
                const string formatdivs = "<tr><td class=\"tcolumna1\"><strong>{0}</strong></td><td class=\"tcolumna2\"><strong>{1}</strong></td></tr>";
                if (accessLogId == 0)
                {
                    result += string.Format(formatdivs, this.Resource("Core, NoResultsFound"), "");
                }
                else
                {
                    var accessLog = auditService.FindAllAccessLogEntries().FirstOrDefault(x => x.Id == accessLogId);
                    if (accessLog != null)
                    {
                        result += string.Format(formatdivs, this.Resource("Core, Date") + ":", accessLog.Date.ToLocalTime());
                        result += string.Format(formatdivs, "IP:", accessLog.IP);
                    }
                }
            }
            result += "</tbody></table>";
            return Json(new { error = false, reason = result });
        }

    }
}