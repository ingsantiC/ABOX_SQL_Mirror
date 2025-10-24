using System;
using System.Collections.Generic;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Network.Web.Models.Contents;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Controllers
{
    [ManagesEntity("Container")]
    [Area("Archivo")]
    public class ContainerPermissionController : CommonController<Container, Guid, ContainerPermissionsListViewModel, ContainerPermissionsFormViewModel>
    {
        public IArchivoService ArchivoService;
        protected override void OnList(ContainerPermissionsListViewModel model)
        {
            
        }

        protected override IViewFilter<Container> BindFilter()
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

        protected override IList<RelatedAction> GetListRightTabs(ContainerPermissionsListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ContainerPermissionsListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override Container LoadItem(ContainerPermissionsFormViewModel model)
        {
            ArchivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var container = new Container();

            if (model.Id!=Guid.Empty)
            {
                container = ArchivoService.GetContainer(model.Id);
            }
            else
            {
                container = ArchivoService.GetContainer(model.Code);
            }


            return container;
        }

        protected override void LoadFormModelData(ContainerPermissionsFormViewModel model)
        {
            model.CanAssignPermissions = AuthorizationService.CheckAccess(HttpContext.User, new[] { "Permission_Edit" });

            model.PermissionsViewModel = new StaticPermissionsViewModel(model.Item);
        }

        protected override void OnNew(ContainerPermissionsFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnEdit(ContainerPermissionsFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnSave(ContainerPermissionsFormViewModel model, Container item)
        {
            throw new NotImplementedException();
        }

        protected override void OnDelete(ContainerPermissionsFormViewModel model, Container item)
        {
            throw new NotImplementedException();
        }

        protected override void OnShow(ContainerPermissionsFormViewModel model)
        {
            
        }

      

       

       
       
       
        protected override PageInfo GetPageInfo(ContainerPermissionsFormViewModel model)
        {
            var pageInfo = new PageInfo
            {
                Title = this.Resource("Archivo, Container") + "," + model.Item.Title.ToString(),
                Crumbs = new List<ListAction>
                                {
                                    new ListAction(this.Resource("Archivo, Container"), "Explore",
                                                   new {Controller = "Browser",Id=model.Item.Parent.Code})
                                }
            };

            return pageInfo;
        }

        protected override IList<ListAction> GetFormActions(ContainerPermissionsFormViewModel model)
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

        protected override ListAction GetCancelAction(ContainerPermissionsFormViewModel model)
        {
            

            return new ListAction("Explore", this.Resource("Core, BackTo", this.Resource("Document, Browser").ToLower()), new { controller = "Containers", Id = model.Item.Parent != null ? model.Item.Parent.Code : string.Empty });

        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ContainerPermissionsFormViewModel model)
        {
            return ContainersController.GetContainersCommonOperations(this, model.Item);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ContainerPermissionsFormViewModel model)
        {


            var relatedActions = new List<RelatedAction>
                                     {
                                        new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Containers",new {Id=model.Code}),string.Empty)
                                     };

            if (CustomFieldService.SomeSchemaAvailable(model.Item.EntityType))
            {
                relatedActions.Add(new RelatedAction(this.Resource("Core, Metadatas"),
                                  this.Url.Action("Show", "Containers",
                                                  new { Id = model.Item.Code, selectedTab = "tabMetadata" }), string.Empty));
            }

            return relatedActions;
        }

        protected override IList<RelatedAction> GetFormRightTabs(ContainerPermissionsFormViewModel model)
        {
            model.Item = LoadItem(model);
            var relatedActions = new List<RelatedAction>();

            foreach (var action in ContainersController.GetContainerFormRightTabs(this, model.Item, "Permission"))
            {
                relatedActions.Add(action);
            }

            return relatedActions;

        }
    }
}
