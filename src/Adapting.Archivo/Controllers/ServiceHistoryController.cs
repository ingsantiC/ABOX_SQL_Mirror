using System;
using System.Collections.Generic;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Archivo.Workflow;
using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Adapting.Common.Util;
using Adapting.Core.Application;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Core.Workflow;
using MvcContrib.Pagination;
using NHibernate;

namespace Adapting.Archivo.Controllers
{
    [ManagesEntity("Service")]
    [Area("Archivo")]
    public class ServiceHistoryController : CommonController<Service, Guid, ServiceHistoryListViewModel, ServiceHistoryFormViewModel>
    {
        public IServiceService ServiceService { get; set; }
        public IAuditService AuditService { get; set; }
        public IWorkflowService WorkflowService { get; set; }

        protected override void OnList(ServiceHistoryListViewModel model)
        {
        }

        protected override IViewFilter<Service> BindFilter()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(ServiceHistoryListViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override IList<RelatedAction> GetListRightTabs(ServiceHistoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ServiceHistoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Service LoadItem(ServiceHistoryFormViewModel model)
        {
            Service service;
            if (!string.IsNullOrEmpty(model.ServiceCode) && model.ServiceCode != Guid.Empty.ToString())
            {
                service = this.ServiceService.GetService(model.ServiceCode);
                if (service != null)
                {
                    model.Id = service.Id;
                }
            }
            else
            {
                service = this.ServiceService.GetService(model.Id);
            }
            return service;
        }

        protected override void LoadFormModelData(ServiceHistoryFormViewModel model)
        {
            var items = AuditService.FindAllEventLogEntriesQueryOver().Where(x => x.TargetId == model.Id);
            model.Events = OrderAndPaginationItems(items);
            //model.Events = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == model.Id).AsPagination(0, 10000);
            //var serviceDocumentState = ServiceService.FindAllDocumentsInService(model.Item);
            //foreach (var documentState in serviceDocumentState)
            //{
            //    ServiceDocumentState state = documentState;
            //    var logs = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == state.Id).ToList();
            //    foreach (var eventLog in logs)
            //    {
            //        //model.Events.Add(new EventLog()
            //        //{
            //        //    Action = eventLog.Action,
            //        //    Date = eventLog.Date,
            //        //    Description = eventLog.Description,
            //        //    Module = eventLog.Module,
            //        //    Parameters = eventLog.Parameters,
            //        //    TargetName = "Préstamo: " + state.Document.Code,
            //        //    UserName = eventLog.UserName
            //        //}); 
            //    }
            //}
            //var serviceContainerState = ServiceService.FindAllContainersInService(model.Item);
            //foreach (var containerState in serviceContainerState)
            //{
            //    ServiceContainerState state = containerState;
            //    var logs = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == state.Id).ToList();
            //    foreach (var eventLog in logs)
            //    {
            //        //model.Events.Add(new EventLog()
            //        //                     {
            //        //                         Action = eventLog.Action,
            //        //                         Date = eventLog.Date,
            //        //                         Description = eventLog.Description,
            //        //                         Module = eventLog.Module,
            //        //                         Parameters = eventLog.Parameters,
            //        //                         TargetName = "Préstamo: " + state.Container.Code,
            //        //                         UserName = eventLog.UserName
            //        //                     });

            //    }
            //}

        }

        protected override void OnNew(ServiceHistoryFormViewModel model)
        {

        }

        protected override void OnEdit(ServiceHistoryFormViewModel model)
        {

        }

        protected override void OnSave(ServiceHistoryFormViewModel model, Service item)
        {

        }

        protected override void OnDelete(ServiceHistoryFormViewModel model, Service item)
        {

        }

        protected override void OnShow(ServiceHistoryFormViewModel model)
        {
            model.UsersNumber = AuditService.GetUsersHaveVisitStaticContent(model.Item).Count;
            model.VisitsNumber = AuditService.GetStaticContentTimesVisited(model.Item);
            // Si el workflow esta habilitado            
            var result = this.ValueProvider.GetValue("transition");
            if (result != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var workflowContext = new ServiceWorkflowContext(null, result.AttemptedValue, model.Item, HttpContext.User);
                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Item, workflowContext);
                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }
        }

        protected override IList<ListAction> GetFormActions(ServiceHistoryFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(ServiceHistoryFormViewModel model)
        {
            return new ListAction(string.Empty, string.Empty);
        }

        protected override IList<RelatedAction> GetFormRightTabs(ServiceHistoryFormViewModel model)
        {
            return ServicesController.GetServiceFormRightTabs(this, model.Item, "History");
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ServiceHistoryFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                        new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Services",new {Id=model.ServiceCode, entity="service"}),string.Empty)
                                     };

            if (CustomFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                relatedActions.Add( new RelatedAction(this.Resource("Core, Metadatas"),
                                  this.Url.Action("Show", "Services",
                                                  new { Id = model.Item.Code, selectedTab = "tabMetadata" }), string.Empty));
            }
            return relatedActions;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ServiceHistoryFormViewModel model)
        {
            return ServicesController.GetServiceCommonOperations(this, model.Item);
        }

        protected override PageInfo GetPageInfo(ServiceHistoryFormViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("Archivo, Service") + "," + model.Item.Name,
            };
        }

        internal IPagination<EventLog> OrderAndPaginationItems(IQueryOver<EventLog, EventLog> items)
        {
            if (items != null)
            {
                items = items.OrderBy("Date", true);

                return items.AsPagination(0, 2000, 2000);
            }

            return new List<EventLog>().AsPagination(0);
        }
    }
}
