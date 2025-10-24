namespace Adapting.Network.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.NH;
    using Common.Util;
    using Core.Application;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Models.Portal;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Web.ActionResults;
    using Network.Models.Portal;
    using Services;
    using Adapting.Core.Contents;
    using NHibernate;
    using System.Text;
    using MvcContrib.Pagination;

    [Area("Network")]
    [ManagesEntity("MessageLog")]
    public class MessageLogController : CommonController<MessageLog, Guid, MessageLogListViewModel, MessageLogFormViewModel>
    {
        public IUserService UserService { get; set; }
        public IApplicationService ApplicationService { get; set; }
        public ICoreSettings CoreSettings { get; set; }
        

        public IContentService ContentService { get; set; }

        protected override MessageLog LoadItem(MessageLogFormViewModel model)
        {
            return this.AuditService.GetMessageLog(model.Id);
        }

        protected override void LoadFormModelData(MessageLogFormViewModel model)
        {

        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(MessageLogListViewModel model)
        {
            var actions = this.GetCommonListAction();
            var canDeleteMessageLog = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "MessageLog_Delete" });
            if(canDeleteMessageLog)
            {
                var resetAction = new RelatedAction(this.Resource("Core, ResetStats"),
                                                      Url.Action("ResetStats", "MessageLog", new { }), string.Empty, "resetStats");

                actions.Add(resetAction);
            }
            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };
        }

        protected override void OnNew(MessageLogFormViewModel model)
        {

        }

        protected override void OnEdit(MessageLogFormViewModel model)
        {

        }

        protected override void OnSave(MessageLogFormViewModel model, MessageLog item)
        {

        }

        protected override void OnDelete(MessageLogFormViewModel model, MessageLog item)
        {

        }

        protected override void OnShow(MessageLogFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(MessageLogFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(MessageLogFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(MessageLogFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(MessageLogFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(MessageLogFormViewModel model)
        {
            return new List<RelatedActionsGroup> { new RelatedActionsGroup() };
        }

        protected override void OnList(MessageLogListViewModel model)
        {
            model.ListInfo.SetDefaults("SentDate", true);
            model.QueryItems = AuditService.FindAllMessageLogEntriesQO();

            DateTime defaultDateFilter = DateTime.UtcNow.AddDays(-7);

            if (!model.Filter.IsActive ||
                model.Filter is MessageLogFilter messageLogFilter && !messageLogFilter.StartDate.HasValue)
            {
                model.QueryItems = model.QueryItems.Where(x => x.SentDate >= defaultDateFilter);
            }

            // Guardamos log del acceso al registro de mensajes
            AuditService.RegisterAction(HttpContext.User, EventAction.View, typeof(MessageLog), "Network", "Acceso al registro de mensajes");
        }


        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult ListTable(string id)
        {

            var sb = new StringBuilder();
            IQueryOver<MessageLog, MessageLog> queryItems = null;
            IPagination<MessageLog> query = null;
   
            var guidContent =  Guid.Parse(id);
            queryItems = AuditService.FindAllMessageLogEntriesQO().Where(x => x.IdContent == guidContent);
            query = queryItems.AsPagination(1, queryItems.TotalCount());

            #region Construir Tabla

            bool estilo = false;
            sb.Append("<table class=\"grid\">");
            sb.Append("<thead>");
            sb.Append("<tr>");
            sb.Append("<th> " + this.Resource("Core, Sender") + "</th>");
            sb.Append("<th> " + this.Resource("Core, Recipient") + "</th>");
            sb.Append("<th> " + this.Resource("Core, Date") + "</th>");
            sb.Append("<th> " + this.Resource("Core, Transport") + "</th>");
            sb.Append("<th> " + this.Resource("Core, Status") + "</th>");
            sb.Append("<th> " + this.Resource("Core, Subject") + "</th>");
            sb.Append("<th> " + this.Resource("Core, IdContent") + "</th>");
            sb.Append("</tr>");
            sb.Append("</thead>");
            sb.Append("<tbody>");
            foreach (var table in query)
            {
                if (estilo)
                {
                    sb.Append("<tr class=\"gridrow_alternate\">");
                    estilo = false;
                }
                else
                {
                    sb.Append("<tr class=\"gridrow\">");
                    estilo = true;
                }


                sb.Append("<td> " + table.Sender.HtmlSimpleEncode() + "</td>");
                sb.Append("<td> " + table.Recipient.HtmlSimpleEncode() + "</td>");
                sb.Append("<td> " + table.SentDate.ToLocalTime() + "</td>");
                sb.Append("<td> " + table.Transport + "</td>");
                sb.Append("<td> " + table.Status + "</td>");
                sb.Append("<td> " + table.Subject + "</td>");
                sb.Append("<td> " + table.IdContent + "</td>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody>");
            sb.Append("</table>");

            #endregion


            return Json(sb.ToString());
        }

        protected override IViewFilter<MessageLog> BindFilter()
        {
            var filter = new MessageLogFilter();

            this.UpdateModel(filter);

            return filter;
        }

        public override void ApplyFilter(MessageLogListViewModel model)
        {
            model.QueryItems = ApplyFilterToQueryOver(model.Filter, model.QueryItems);
        }

        private IQueryOver<MessageLog, MessageLog> ApplyFilterToQueryOver(IViewFilter<MessageLog> filter, IQueryOver<MessageLog, MessageLog> items)
        {

            var messageLogFilter = filter as INhViewFilter<MessageLog>;

            if (messageLogFilter != null)
            {
                try
                {
                    return messageLogFilter.Apply(items);
                }
                catch (Exception ex)
                {
                    TempData[MessageType.Error] = this.Resource(ex.Message);
                }
            }

            return items;
        }

        public override void OrderAndPaginationItems(MessageLogListViewModel model)
        {
            if (model.QueryItems != null)
            {
                var total = model.QueryItems.TotalCount();

                model.QueryItems = model.QueryItems.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);

                model.PagedItems = model.QueryItems.AsPagination(model.ListInfo.Page, model.ListInfo.PageSize, total);

                
              
            }
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(MessageLogListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(MessageLogListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override ActionResult GetListResult(MessageLogListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id" };

                return model.QueryItems == null ? new CsvResult(model.Items, excludedCsvProperties) : new CsvResult(model.QueryItems.List<MessageLog>(), excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Id" };
                
                return model.QueryItems == null ? new XmlResult<MessageLog>(model.Items, excludedXmlProperties) : new XmlResult<MessageLog>(model.QueryItems.List<MessageLog>(), excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"Sender", this.Resource("Core, Sender")},
                                             {"Recipient", this.Resource("Core, Recipient")},
                                             {"SentDate", this.Resource("Core, Date")},
                                             {"Transport", this.Resource("Core, Transport")},
                                             {"Status", this.Resource("Core, Status")},
                                             {"Subject", this.Resource("Core, Subject")},
                                             {"Subcode", this.Resource("Core, Subcode")}
                                         };

                if (model.QueryItems == null) return new PdfResult(model.Items, "Listado de estadísticas", properties);

                var listadoMessageLogs = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new PdfResult(listadoMessageLogs, "Listado de estadísticas", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Sender", this.Resource("Core, Sender")},
                                                {"Recipient", this.Resource("Core, Recipient")},
                                                {"SentDate", this.Resource("Core, Date")},
                                                {"Transport", this.Resource("Core, Transport")},
                                                {"Status", this.Resource("Core, Status")},
                                                {"Subject", this.Resource("Core, Subject")}
                                            
                                            };

                if (model.QueryItems == null) new PrintPreviewResult(model.Items, "Listado de estadísticas", printProperties);

                var listadoMessageLogs = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new PrintPreviewResult(listadoMessageLogs, "Listado de estadísticas", printProperties);


            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        private IPagination<MessageLog> PaginationQueryOver(IQueryOver<MessageLog, MessageLog> items, ListInfo listInfo)
        {
            if (items != null)
            {
                int pageSize = listInfo.PageSize - (listInfo.Page - 1);
                IEnumerable<MessageLog> listado = items.Skip((listInfo.Page - 1)).Take(pageSize).Future<MessageLog>();
                return new CustomPagination<MessageLog>(listado, listInfo.Page, listInfo.PageSize, items.RowCount());
            }

            return new List<MessageLog>().AsPagination(listInfo.Page);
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
                AuditService.DeleteMessageLogs(model.StartDate, model.EndDate);

                // Guardamos log del borrado de estadísticas
                AuditService.RegisterAction(HttpContext.User, EventAction.Delete, typeof(MessageLog), "Network", this.Resource("Core, MessageLogStatsReset"));

                TempData[MessageType.Success] = this.Resource("Messages, OKDelete");

                return RedirectToAction("List");
            }

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");

            return View("ResetStats", model);
        }
    }
}
