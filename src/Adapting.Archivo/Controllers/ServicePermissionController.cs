using System;
using System.Collections.Generic;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Archivo.Workflow;
using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Adapting.Common.Util;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Core.Workflow;
using Adapting.Network.Web.Models.Contents;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Controllers
{
    [ManagesEntity("Service")]
    [Area("Archivo")]
   public class ServicePermissionController : CommonController<Service, Guid, ServicePermissionsListViewModel, ServicePermissionsFormViewModel>
    {
        public IWorkflowService WorkflowService { get; set; }
       
        protected override void OnList(ServicePermissionsListViewModel model)
        {

        }

        protected override IViewFilter<Service> BindFilter()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetButtonActions()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListRightTabs(ServicePermissionsListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ServicePermissionsListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override Service LoadItem(ServicePermissionsFormViewModel model)
        {
            var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();
            if (!string.IsNullOrEmpty(model.Code) && model.Code != Guid.Empty.ToString())
            {
                var service = serviceService.GetService(model.Code);
                if (service == null)
                {
                    return null;
                }

                model.Id = service.Id;

                return service;
            }
            return serviceService.GetService(model.Code);
        }

        protected override void LoadFormModelData(ServicePermissionsFormViewModel model)
        {
            model.CanAssignPermissions = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Permission_Edit" });
            model.PermissionsViewModel = new StaticPermissionsViewModel(model.Item);
        }

        protected override void OnNew(ServicePermissionsFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnEdit(ServicePermissionsFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnSave(ServicePermissionsFormViewModel model, Service item)
        {
            throw new NotImplementedException();
        }

        protected override void OnDelete(ServicePermissionsFormViewModel model, Service item)
        {
            throw new NotImplementedException();
        }

        protected override void OnShow(ServicePermissionsFormViewModel model)
        {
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
        protected override PageInfo GetPageInfo(ServicePermissionsFormViewModel model)
        {
            var pageInfo = new PageInfo
            {
                Title = this.Resource("Archivo, Services") + "," + model.Item.Name.ToString(),
            };
            return pageInfo;
        }

        protected override IList<ListAction> GetFormActions(ServicePermissionsFormViewModel model)
        {
            if (!model.CanAssignPermissions)
            {
                return new List<ListAction>();
            }
            var actions = new List<ListAction>
                              {
                                  model.Item.NoInheritPermissions
                                      ?  new ListAction("InheritPermissions",
                                                       this.Resource("Document, InheritPermissions"),
                                                       new {Id = model.Item.Id, Controller="StaticPermissions", Area="Network"})
                                      : new ListAction("NotInheritPermissions",
                                                       this.Resource("Document, NotInheritPermissions"),
                                                       new {Id = model.Item.Id, Controller="StaticPermissions", Area="Network"})
                              };
            return actions;
        }

        protected override ListAction GetCancelAction(ServicePermissionsFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, BackTo", this.Resource("Core, List").ToLower()), new { controller = "Services"});

        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ServicePermissionsFormViewModel model)
        {
            return ServicesController.GetServiceCommonOperations(this, model.Item);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ServicePermissionsFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                        new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Services",new {Id=model.Item.Code}),string.Empty)
                                     };

            if (CustomFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                relatedActions.Add(new RelatedAction(this.Resource("Core, Metadatas"),
                                  this.Url.Action("Show", "Services",
                                                  new { Id = model.Item.Code, selectedTab = "tabMetadata" }), string.Empty));
            }
            return relatedActions;
        }

        protected override IList<RelatedAction> GetFormRightTabs(ServicePermissionsFormViewModel model)
        {
            model.Item = LoadItem(model);
            var relatedActions = new List<RelatedAction>();
            foreach (var action in ServicesController.GetServiceFormRightTabs(this, model.Item, "Permission"))
            {
                relatedActions.Add(action);
            }
            return relatedActions;
        }
    }
}
