using System;
using System.Collections.Generic;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Adapting.Core.Application;
using Adapting.Core.Contents;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Document.Models;

namespace Adapting.Archivo.Controllers
{
    [ManagesEntity("Container")]
    [Area("Archivo")]
    public class ContainerHistoryController : CommonController<Container, Guid, ContainerHistoryListViewModel, ContainerHistoryFormViewModel>
    {
        public IArchivoService ArchivoService { get; set; }
        public IServiceService ServiceService { get; set; }
        public IAuditService AuditService { get; set; }
      
       

        protected override void OnList(ContainerHistoryListViewModel model)
        {
           
        }

        protected override IViewFilter<Container> BindFilter()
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

        protected override IList<RelatedAction> GetListRightTabs(ContainerHistoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ContainerHistoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Container LoadItem(ContainerHistoryFormViewModel model)
        {
            Container container;

            if (!string.IsNullOrEmpty(model.ContainerCode) && model.ContainerCode != Guid.Empty.ToString())
            {
                container = this.ArchivoService.GetContainer(model.ContainerCode);
                if (container != null)
                {
                    model.Id = container.Id;
                }
            }
            else
            {
                container = this.ArchivoService.GetContainer(model.Id);
            }

            return container;
        }

        protected override void LoadFormModelData(ContainerHistoryFormViewModel model)
        {
            model.Events = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == model.Id).ToList();
            
            var serviceContainerState = ServiceService.FindAllServiceContainerState(model.Item);

            foreach (var containerState in serviceContainerState)
            {
                ServiceContainerState state = containerState;
                var logs = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == state.Id).ToList();
                foreach (var eventLog in logs)
                {

                    model.Events.Add(new EventLog()
                                {
                                    Action = eventLog.Action,
                                    Date = eventLog.Date,
                                    Description = eventLog.Description,
                                    Module = eventLog.Module,
                                    Parameters = eventLog.Parameters,
                                    TargetName = "Préstamo: " + state.Service.Code,
                                    UserName = eventLog.UserName
                                });
                }

            }
        }

        protected override void OnNew(ContainerHistoryFormViewModel model)
        {
           
        }

        protected override void OnEdit(ContainerHistoryFormViewModel model)
        {
            
        }

        protected override void OnSave(ContainerHistoryFormViewModel model, Container item)
        {
            
        }

        protected override void OnDelete(ContainerHistoryFormViewModel model, Container item)
        {
            
        }

        protected override void OnShow(ContainerHistoryFormViewModel model)
        {
            model.UsersNumber = AuditService.GetUsersHaveVisitStaticContent(model.Item).Count;

            model.VisitsNumber = AuditService.GetStaticContentTimesVisited(model.Item);

        }

        protected override IList<ListAction> GetFormActions(ContainerHistoryFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(ContainerHistoryFormViewModel model)
        {
            return new ListAction(string.Empty, string.Empty);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ContainerHistoryFormViewModel model)
        {


            var relatedActions = new List<RelatedAction>
                                     {
                                        new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Containers",new {Id=model.Item.Code}),string.Empty)
                                     };

            if (CustomFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                relatedActions.Add(new RelatedAction(this.Resource("Core, Metadatas"),
                                  this.Url.Action("Show", "Containers",
                                                  new { Id = model.Item.Code, selectedTab = "tabMetadata" }), string.Empty));
            }

            return relatedActions;
        }

        protected override IList<RelatedAction> GetFormRightTabs(ContainerHistoryFormViewModel model)
        {
            model.Item = LoadItem(model);


            return ContainersController.GetContainerFormRightTabs(this, model.Item, "History").ToList();

        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ContainerHistoryFormViewModel model)
        {
           return ContainersController.GetContainersCommonOperations(this, model.Item);
        }
        protected override PageInfo GetPageInfo(ContainerHistoryFormViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("Archivo, Container") + "," + model.Item.Name,
            };
        }
    }
}
