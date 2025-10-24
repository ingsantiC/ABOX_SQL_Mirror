namespace Adapting.Network.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.NH;
    using Common.Providers;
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
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Core.Metadata;
    using System.Xml;
    using System.IO;
    using NHibernate;
    using MvcContrib.Pagination;
	
    [Area("Network")]
    [ManagesEntity("EventLog")]
    public class EventLogController : CommonController<EventLog, int, EventLogListViewModel, EventLogFormViewModel>
    {
        public IUserService UserService { get; set; }
        public IAuditService AuditService { get; set; }
        public IApplicationService ApplicationService { get; set; }
        public ICoreSettings CoreSettings { get; set; }

        public IContentService ContentService { get; set; }

        protected override EventLog LoadItem(EventLogFormViewModel model)
        {
            return this.AuditService.GetEventLog(model.Id);
        }

        protected override void LoadFormModelData(EventLogFormViewModel model)
        {

        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(EventLogListViewModel model)
        {
            var actions = this.GetCommonListAction();
            var canDeleteEventLog=AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "EventLog_Delete" });
            if(canDeleteEventLog)
            {
                var resetAction = new RelatedAction(this.Resource("Core, ResetStats"),
                                                      Url.Action("ResetStats", "EventLog", new { }), string.Empty, "resetStats");

                actions.Add(resetAction);
            }
            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = actions, Title = this.Resource("Core, Actions") } };
        }

        protected override void OnNew(EventLogFormViewModel model)
        {

        }

        protected override void OnEdit(EventLogFormViewModel model)
        {

        }

        protected override void OnSave(EventLogFormViewModel model, EventLog item)
        {

        }

        protected override void OnDelete(EventLogFormViewModel model, EventLog item)
        {

        }

        protected override void OnShow(EventLogFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(EventLogFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(EventLogFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(EventLogFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(EventLogFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(EventLogFormViewModel model)
        {
            return new List<RelatedActionsGroup> { new RelatedActionsGroup() };
        }

        [RequiresPermission("View")]
        public ActionResult LastEventsLog(string title, string module)
        {
            var model = new EventLogListViewModel
            {
                ListInfo = new ListInfo { PageSize = 3, Page = 1 },
                ModuleName = module,
                Title = title
            };

            model.ListInfo.SetDefaults("Date", true);

            DateTime dateFilter = DateTime.Now.ToUniversalTime().AddDays(-7);
            var eventsLogQO = AuditService.FindAllEventLogEntriesQueryOver().Where(x => x.Module == module.ToLowerInvariant());
            eventsLogQO = eventsLogQO.Where(x => x.Date >= dateFilter && x.Date < DateTime.Now.ToUniversalTime());

            model.Items = OrderAndPaginationQueryOver(eventsLogQO, model.ListInfo);

            return View("LastEventsLog", model);
        }

        /// <summary>
        /// Obtiene los últimos logs del usuario pasado como parámetro
        /// </summary>
        [RequiresPermission("View")]
        public ActionResult MyLastEventsLog(string title, string module, string username)
        {
            var model = new EventLogListViewModel
                            {
                                ListInfo = new ListInfo { PageSize = 3, Page = 1 },
                                ModuleName = module,
                                Title = title
                            };

            model.ListInfo.SetDefaults("Date", true);

            DateTime dateFilter = DateTime.Now.ToUniversalTime().AddDays(-7);
            var eventsLogQO = AuditService.FindAllEventLogEntriesQueryOver().Where(x => x.Module == module.ToLowerInvariant());
            eventsLogQO = eventsLogQO.Where(x => x.Date >= dateFilter && x.Date < DateTime.Now.ToUniversalTime());

            if (string.IsNullOrEmpty(username))
            {
                model.Items = OrderAndPaginationQueryOver(eventsLogQO, model.ListInfo);
            }
            else
            {
                eventsLogQO = eventsLogQO.Where(x => x.UserName == username.ToLowerInvariant());
                model.Items = OrderAndPaginationQueryOver(eventsLogQO, model.ListInfo);
            }

            model.Title = this.Resource("Core, MyLastActions");

            return View("MyLastEventsLog", model);
        }

        private IPagination<EventLog> OrderAndPaginationQueryOver(IQueryOver<EventLog, EventLog> items, ListInfo listInfo)
        {
            if (items != null)
            {
                items = items.OrderBy(listInfo.SortColumn, listInfo.SortAscending);

                return items.AsPagination(listInfo.Page, listInfo.PageSize);
            }

            return new List<EventLog>().AsPagination(listInfo.Page);
        }

        protected override void OnList(EventLogListViewModel model)
        {
            model.ListInfo.SetDefaults("Date", true);
            
            model.QueryItems = AuditService.FindAllEventLogEntriesQueryOver();

            DateTime defaultDateFilter = DateTime.UtcNow.AddDays(-7);

            if (!model.Filter.IsActive ||
                model.Filter is EventLogFilter eventLogFilter && !eventLogFilter.StartDate.HasValue)
            {
                model.QueryItems = model.QueryItems.Where(x => x.Date >= defaultDateFilter);
            }


            // Guardamos log del acceso al registro de eventos
            AuditService.RegisterAction(HttpContext.User, EventAction.View, typeof(EventLog), "Network", "Acceso al registro de eventos");
        }


        protected override IViewFilter<EventLog> BindFilter()
        {
            var filter = new EventLogFilter();

            this.UpdateModel(filter);

            filter.HasUserGroups = GlobalSettings.Current.HasUserGroups;
            filter.HasOrganizations = GlobalSettings.Current.HasOrganizations;

            filter.Roles = new List<Role>();//UserService.FindAllRoles(false).OrderBy(x => x.Name).ToList();

            if (GlobalSettings.Current.ShowOrganizationsTreeDropDownList)
            {
                filter.Organizations = new List<Organization>();//UserService.FindAllOrganizations().OrderBy(x => x.Name).ToList();

            }

            filter.UserGroups = UserService.FindAllUserGroups().OrderBy(x => x.Name).ToList();

            filter.Modules = new Dictionary<string, string>();
            foreach (var module in ApplicationService.GetModules())
            {
                if (!filter.Modules.ContainsKey(module.Name) && CoreSettings.AllowedModules.Contains(module.Name))
                {
                    filter.Modules.Add(module.Name, this.Resource("Core, " + module.Name));
                }
            }

            var myOrderDict = (from entry in filter.Modules orderby entry.Value ascending select entry);

            filter.Modules = myOrderDict.ToDictionary(keyValuePair => keyValuePair.Key, keyValuePair => keyValuePair.Value);


            var auditableEntity = EntityRegistry.GetKeys(KnowTypes.AuditableTypes);

            var entities = new Dictionary<string, string>();


            foreach (var entity in auditableEntity)
            {
                var entityModule = EntityRegistry.GetModuleName(KnowTypes.AuditableTypes, entity);                

                if (!filter.Module.IsNullOrEmpty())
                {
                    if (entityModule.ToLower() == filter.Module.ToLower())
                    {
                        entities.Add(entity, this.Resource(string.Format("{0}, {1}", entityModule, entity)));
                    }
                    else
                    {
                        if (entityModule.ToLower() == "core" && filter.Module.ToLower() == "network")
                        {
                            entities.Add(entity, this.Resource(string.Format("{0}, {1}", entityModule, entity)));
                        }
                    }
                }
                else
                {
                    entities.Add(entity, this.Resource(string.Format("{0}, {1}", entityModule, entity)));
                }
            }

            filter.Entities = new SelectList(entities, "Key", "Value", !string.IsNullOrEmpty(filter.Entity) ? filter.Entity : string.Empty);

            var eventActions = Enum.GetValues(typeof(EventAction)).Cast<EventAction>();

            var eventActionsDic = new Dictionary<string, string>();

            foreach (var eventAction in eventActions)
            {
                eventActionsDic.Add(eventAction.ToString(), this.Resource(string.Format("Core, {0}", eventAction.ToString())));
            }
                   

            filter.Actions = new SelectList(eventActionsDic, "Key", "Value", !string.IsNullOrEmpty(filter.Action) ? filter.Action : string.Empty);

            return filter;
        }

        [RequiresPermission("")]
        public JsonResult GetEntitysByModule(string module)
        {               
            var auditableEntities = EntityRegistry.GetKeys(KnowTypes.AuditableTypes);

            var entities = new List<object>();

            foreach (var auditableEntity in auditableEntities)
            {
                var entityModule = EntityRegistry.GetModuleName(KnowTypes.AuditableTypes, auditableEntity);

                if (!module.IsNullOrEmpty())
                {
                    if (entityModule.ToLower() == module.ToLower())
                    {
                        entities.Add(new { Name = auditableEntity, Text = this.Resource(string.Format("{0}, {1}", entityModule, auditableEntity)) });
                    }
                    else
                    {
                        if (entityModule.ToLower() == "core" && module.ToLower() == "network")
                        {
                            entities.Add(new { Name = auditableEntity, Text = this.Resource(string.Format("{0}, {1}", entityModule, auditableEntity)) });
                        }
                    }                    
                }
                else
                {
                    entities.Add(new { Name = auditableEntity, Text = this.Resource(string.Format("{0}, {1}", entityModule, auditableEntity)) });
                }
                             
            }          

            return Json(entities);
        }

        public override void ApplyFilter(EventLogListViewModel model)
        {
            model.QueryItems = ApplyFilterToQueryOver(model.Filter, model.QueryItems);
        }

        private IQueryOver<EventLog, EventLog> ApplyFilterToQueryOver(IViewFilter<EventLog> filter, IQueryOver<EventLog, EventLog> items)
        {

            var messageLogFilter = filter as INhViewFilter<EventLog>;

            if (messageLogFilter != null)
            {
                try
                {
                    items = messageLogFilter.Apply(items);

                    var err = ((EventLogFilter)messageLogFilter).ErrorMessage;
                    if (!err.IsNullOrEmpty()) TempData[MessageType.Error] = this.Resource(err);
                }
                catch (Exception ex)
                {
                    TempData[MessageType.Error] = this.Resource(ex.Message);
                }
            }

            return items;
        }

        public override void OrderAndPaginationItems(EventLogListViewModel model)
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

        protected override IList<RelatedAction> GetListRightTabs(EventLogListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(EventLogListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override ActionResult GetListResult(EventLogListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id" };

                var listadoEventLogs = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new CsvResult(listadoEventLogs, excludedCsvProperties);

            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Id" };
                var listadoEventLogs = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new XmlResult<EventLog>(listadoEventLogs, excludedXmlProperties);
               
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"UserName", this.Resource("Core, User")},
                                             {"Action", this.Resource("Core, Action")},
                                             {"Date", this.Resource("Core, Date")},
                                             {"Description", this.Resource("Core, Description")},
                                             {"Parameters", this.Resource("Core, Parameters")},
                                         };

                if (model.QueryItems == null) return new PdfResult(model.Items, "Listado de estadísticas", properties);

                var listadoEventLogs = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new PdfResult(listadoEventLogs, "Listado de estadísticas", properties);

               
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"UserName", this.Resource("Core, Username")},
                                                {"Action", this.Resource("Core, action")},
                                                {"Date", this.Resource("Core, date")},
                                                {"Description", this.Resource("Core, Description")},
                                                {"Parameters", this.Resource("Core, parameters")}
                                            };

                if (model.QueryItems == null) new PrintPreviewResult(model.Items, "Listado de estadísticas", printProperties);

                var listadoEventLogs = PaginationQueryOver(model.QueryItems, model.ListInfo);
                return new PrintPreviewResult(listadoEventLogs, "Listado de estadísticas", printProperties);

                
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }


        private IPagination<EventLog> PaginationQueryOver(IQueryOver<EventLog, EventLog> items, ListInfo listInfo)
        {
            if (items != null)
            {
                int pageSize = listInfo.PageSize - (listInfo.Page - 1);
                IEnumerable<EventLog> listado = items.Skip((listInfo.Page - 1)).Take(pageSize).Future<EventLog>();
                return new CustomPagination<EventLog>(listado, listInfo.Page, listInfo.PageSize, items.RowCount());
            }

            return new List<EventLog>().AsPagination(listInfo.Page);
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
                AuditService.DeleteEvenLogs(model.StartDate, model.EndDate);

                // Guardamos log del borrado de estadísticas
                AuditService.RegisterAction(HttpContext.User, EventAction.Delete, typeof(EventLog), "Network", this.Resource("Core, EventLogStatsReset"));

                TempData[MessageType.Success] = this.Resource("Messages, OKDelete");

                return RedirectToAction("List");
            }

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");

            return View("ResetStats", model);
        }

        private const string WORKFLOWSTATE = "workflowstate";

        [RequiresPermission("")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GetParseValueFieldJson(string fieldId, string staticContentId, string valOld, string valNew, string name)
        {
            List<object> result = new List<object>();
            var newValor = string.Empty;
            var oldValor = string.Empty;

            try
            {
                var contentService = ServiceLocator.Current.GetInstance<IContentService>();
                var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

                if (!string.IsNullOrEmpty(staticContentId) && Guid.TryParse(staticContentId, out var idStaticContent))
                {
                    var content = contentService.GetContent(idStaticContent);

                    if (content != null)
                    {
                        Field field = int.TryParse(fieldId, out int intFieldId) ? customFieldService.GetField(intFieldId) : null;

                        if (field != null)
                        {
                            oldValor = GetValueField(field, content, valOld);
                            newValor = GetValueField(field, content, valNew);
                        }
                        else
                        {
                            if (string.Equals(fieldId, "relations",StringComparison.OrdinalIgnoreCase))
                            {
                                oldValor = GetValueRelation(valOld);
                                newValor = GetValueRelation(valNew);
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(name))
                                {
                                    oldValor = GetValueNoField(name, valOld);
                                    newValor = GetValueNoField(name, valNew);
                                }
                                else
                                {
                                    oldValor = valOld;
                                    newValor = valNew;
                                }
                            }
                        }
                    }
                    else
                    {
                        oldValor = string.IsNullOrEmpty(oldValor) ? valOld : oldValor;
                        newValor = string.IsNullOrEmpty(newValor) ? valNew : newValor;
                    }
                }
            }
            catch (Exception)
            {
                oldValor = string.IsNullOrEmpty(oldValor) ? valOld : oldValor;
                newValor = string.IsNullOrEmpty(newValor) ? valNew : newValor;
            }

            result.Add(new { OldValor = oldValor, NewValor = newValor });

            return Json(result);
        }

        private string GetValueField(Field field, StaticContent content, string val)
        {
            var helper = GetNewHtmlHelper(this.ControllerContext);

            switch (field.Type)
            {
                case "List":
                case "MasterList":
                    var id = field.StoreValue(val);
                    return field.ViewValue(helper, id, content).ToString();
                default:
                    return field.ViewValue(helper, val, content).ToString();
            }
        }

        private string GetValueNoField(string name, string val)
        {
            

            var result = string.Empty;

            switch(name.ToLower())
            {
                case WORKFLOWSTATE:
                    var objXml = GetGlobalResource("Workflow");

                    if (objXml == null) return val;

                    XmlNode select = objXml.DocumentElement.SelectSingleNode("descendant::data[@name='" + val + "']");

                    if (select != null)
                    {
                        var nameValue = select.SelectSingleNode("descendant::value").InnerText;
                        result = string.Format("{0} : {1}",nameValue, val);
                    }
                    else
                    {
                        return val;
                    }
                    break;
                default:
                    result = val;
                    break;
            }

            return result;
        }

        internal XmlDocument GetGlobalResource(string name)
        {
            var serverUrl = HttpContext.Request.PhysicalApplicationPath;
            var path = Path.Combine(serverUrl + "/App_GlobalResources/" + name + ".resx");
            var xmlDoc = new XmlDocument();
            xmlDoc.XmlResolver = null;

            try
            {
                xmlDoc.Load(path);
                return xmlDoc;
            }
            catch (Exception)
            {
                return null;
            }

        }

        private string GetValueRelation(string formatRelation)
        {
            var resultValue = string.Empty;

            foreach (var item in formatRelation.Split(','))
            {
                var valueItem = item.Replace(" ", "");

                var pos = valueItem.IndexOf(':');

                if (pos > -1)
                {
                    var codeDocument = valueItem.Substring(0, pos);

                    var codeTypeRelation = valueItem.Substring(pos + 1);

                    var contentRelation = ContentService.GetContentByCode(codeDocument);
                    var typeRelation = ContentService.FindAllRelationsTypes().FirstOrDefault(x => string.Equals(codeTypeRelation, x.Code, StringComparison.OrdinalIgnoreCase));

                    if (contentRelation != null && typeRelation != null)
                    {
                        var valFormat = string.Format("{0} : {1}", contentRelation.Name, typeRelation.Name);
                        resultValue += string.IsNullOrEmpty(resultValue) ? valFormat : ",\n" + valFormat;
                    }
                }
            }

            return resultValue;
        }
    }
}
