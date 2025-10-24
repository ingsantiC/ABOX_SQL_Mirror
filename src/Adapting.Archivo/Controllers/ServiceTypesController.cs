using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web.Routing;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Common.Attributes;
using Adapting.Common.Exceptions;
using Adapting.Common.Interfaces;
using Adapting.Common.Util;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.ActionResults;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Core.Web.Settings;
using Adapting.Core.Workflow;
using Adapting.Document.Services;
using Adapting.Network.Web.Models.Contents;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Controllers
{
    [Area("Archivo")]
    [ManagesEntity("serviceType")]
    public class ServiceTypesController : CommonController<ServiceType, Guid, ServiceTypeListViewModel, ServiceTypeFormViewModel>
    {
        public IWorkflowService WorkflowService { get; set; }
        public IServiceService ServiceService { get; set; }

        protected override void OnList(ServiceTypeListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);
            model.Items = ServiceService.FindAllServiceType();
        }

        protected override IViewFilter<ServiceType> BindFilter()
        {
            var filter = new ServiceTypeFilter();
            UpdateModel(filter);
            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                        new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }
        protected override bool OnMultipleDelete(ServiceTypeListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    if (!item.IsProtected && item.Code != ServiceType.RootCode)
                    {
                        this.ServiceService.DeleteServiceType(item);
                    }
                    else
                    {
                        message += this.Resource("Messages, ForbidenDeleteProtectedEntity") + "<br />";
                        error = true;
                    }
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }
            return error;
        }

        protected override IList<RelatedAction> GetListRightTabs(ServiceTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ServiceTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override ServiceType LoadItem(ServiceTypeFormViewModel model)
        {
            if (model.Id != Guid.Empty)
            {
                return ServiceService.GetServiceType(model.Id);
            }
            else
            {
                var serviceType = ServiceService.GetServiceType(model.Code);
                if (serviceType == null)
                {
                    return null;
                }
                model.Id = serviceType.Id;
                return serviceType;
            }


        }

        protected override void LoadFormModelData(ServiceTypeFormViewModel model)
        {
            var workflows = WorkflowService.FindAllWorkflows().Where(x => x.IsAvailable && x.EntityName.Equals("service"));
            //Si no tiene un workflow asociado, busco si tiene uno aplicado por herencia
            if (model.Item.Workflow == null && model.Item.Parent != null)
            {
                var type = model.Item;
                while (type != null && type.Workflow != null && type.Parent != null)
                {
                    type = type.Parent as ServiceType;
                }
                model.Item.Workflow = type != null ? type.Workflow : new Core.Workflow.Workflow();
            }
            model.Workflows = new SelectList(workflows, "Id", "Name.SingleString", model.Item.Workflow != null ? model.Item.Workflow.Id : Guid.Empty);
            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }

        protected override void OnNew(ServiceTypeFormViewModel model)
        {
            model.Item.Code = ServiceService.GenerateServiceTypeCode(model.Item.Parent);
        }

        protected override void OnEdit(ServiceTypeFormViewModel model)
        {

        }

        protected override void OnSave(ServiceTypeFormViewModel model, ServiceType item)
        {
            ServiceService.SaveServiceType(item);
            var rootServiceType = ServiceService.GetServiceType(ServiceType.RootCode);
            rootServiceType.AddChildren(item);
            ServiceService.UpdateServiceType(rootServiceType);
        }

        protected override void OnDelete(ServiceTypeFormViewModel model, ServiceType item)
        {
            try
            {
                if (!item.IsProtected && item.Code != ServiceType.RootCode)
                {
                    ServiceService.DeleteServiceType(item);
                    TempData[MessageType.Success] = "Tipos de carpetas borrados con éxito";
                }
                else
                {
                    TempData[MessageType.Error] = TempData[MessageType.Error] = this.Resource("Messages, ForbidenDeleteProtectedEntity");
                }
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override void OnShow(ServiceTypeFormViewModel model)
        {

        }


        protected override IList<ListAction> GetFormActions(ServiceTypeFormViewModel model)
        {
            var actions = new List<ListAction>();
            if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "ServiceType_Edit" }))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Code }));
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Code }));
                }
            }
            return actions;
        }

        protected override ListAction GetCancelAction(ServiceTypeFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(ServiceTypeFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("ListSchemas","ServiceTypes",new {Id=model.Code}), new { Class="tabgrande"} ,string.Empty)
                      };
        }
        protected IList<RelatedAction> GetMetadataFormRightTabs(ServiceTypeFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                          new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("ListSchemas","ServiceTypes",new {Id=model.Code}),new {Class="tabgrande selected"} ,string.Empty)
                      };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ServiceTypeFormViewModel model)
        {
            return GetServiceTypesFormLeftTabs(model);

        }

        protected IList<ListAction> GetMetadataButtonActions(string serviceTypeId)
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDeleteSchemasInType", this.Resource("Core, Remove"), this.Resource("Core, RemoveSchemaAlert"), new {ServiceTypeId = serviceTypeId})
                       };
        }

        protected IList<RelatedAction> GetMetadataFormLeftTabs(ServiceTypeFormViewModel model)
        {
            return new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","ServiceTypes",new {Id=model.Code}),new {Class="tabgrande"},string.Empty)
                                      };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ServiceTypeFormViewModel model)
        {
            return new List<RelatedActionsGroup>
                       {
                           new RelatedActionsGroup
                               {
                                   Title = this.Resource("Core, Actions"),
                                   RelatedActions = new List<RelatedAction> { new RelatedAction(this.Resource("Core, Print"), "javascript:print();", "print") }
                               }
                       };
        }

        protected override ActionResult GetListResult(ServiceTypeListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id", "Reference", "Reason" };
                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> { "Id", "Reference", "Reason" };
                return new XmlResult<ServiceType>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}
                                         };

                return new PdfResult(model.Items, this.Resource("Archivo, ServiceTypes"), properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };
                return new PrintPreviewResult(model.Items, this.Resource("Archivo, ServiceTypes"), printProperties);
            }
            else
            {
                //ningun caso
            }
            return View("List", model);
        }

        /// <summary>
        /// Acción para mostrar la pestaña de esquemas de metadatos
        /// </summary>   
        [RequiresPermission("View")]
        public ActionResult ListSchemas(ServiceTypeFormViewModel model, ListInfo listInfo)
        {
            model.Item = LoadItem(model);
            if (model.Item != null)
            {
                model.SchemaViewModel = new SchemaViewModel
                {
                    ListInfo = listInfo,
                    Schemas = CustomFieldService.FindAllSchemas(model.Item as EntityTypeBase),
                    OwnSchemas = model.Item.Schemas
                };
                model.ButtonActions = this.GetMetadataButtonActions(model.Item.Code);
            }
            model.RelatedActions = this.GetFormRelatedActions(model);
            model.LeftTabsActions = this.GetMetadataFormLeftTabs(model);
            model.RigthTabsActions = this.GetMetadataFormRightTabs(model);
            model.PageInfo = this.GetPageInfo(model);
            return View("Metadata", model);
        }

        [RequiresPermission("View")]
        public ActionResult SaveSchemas(ServiceTypeFormViewModel model, string hSelectedSchemasIds)
        {
            var serviceType = ServiceService.GetServiceType(model.Code);
            if (!string.IsNullOrEmpty(hSelectedSchemasIds))
            {
                foreach (var selectedSchemaId in hSelectedSchemasIds.Split(','))
                {
                    if (int.TryParse(selectedSchemaId, out int schemaId))
                    {
                        var schema = CustomFieldService.GetSchema(schemaId);
                        if (!serviceType.Schemas.Contains(schema))
                        {
                            serviceType.AddSchema(schema);
                        }
                    }
                }
                ServiceService.SaveServiceType(serviceType);
            }
            return RedirectToAction("ListSchemas", new { Id = serviceType.Code });
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDeleteSchemasInType(string serviceTypeId)
        {
            var serviceType = ServiceService.GetServiceType(serviceTypeId);
            var schemasToDelete = new List<Schema>();
            schemasToDelete.BindCheckBoxList("ids_check", this.ValueProvider, x => this.CustomFieldService.GetSchema(x), this);

            foreach (var schema in schemasToDelete)
            {
                serviceType.RemoveSchema(schema);
            }
            ServiceService.SaveServiceType(serviceType);
            TempData[MessageType.Success] = this.Resource("Messages, SchemaDeleted");
            return RedirectToAction("ListSchemas", new { Id = serviceType.Code });
        }
        protected override PageInfo GetListPageInfo(ServiceTypeListViewModel model)
        {
            return new PageInfo
            {
                Title = string.Format("{0},{1}",this.Resource("Core, List"), "Tipo de Servicio")
            };
        }
        protected override PageInfo GetPageInfo(ServiceTypeFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.IsNew()
                        ? string.Format("{0},{1}", this.Resource("Core, New"), "Tipo de Servicio")
                        : this.Resource("Archivo, ServiceType") + "," + model.Item.Name.SingleString,
                Header = this.Resource("Core, Network"),
                SubHeader = this.Resource("Archivo, ServiceType")
            };
        }


        //---- P E N D I E N T E--------------------
        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, Guid actualId)
        {
            if (ServiceService.FindServiceTypeByCodeExceptActual(code, actualId).Count > 0)
                return Json(false);

            return Json(true);
        }

        public static IList<RelatedAction> GetServiceTypesFormRightTabs(Controller controller, Container container, string selectedTab)
        {
            var relatedActions = new List<RelatedAction>();
            var routeValues = new RouteValueDictionary();
            routeValues.Add("itemId", container.Id);
            routeValues.Add("containerId", container.Id);
            routeValues.Add("Id", container.Id);
            var selectedHistory = string.Empty;
            var selectedPermission = string.Empty;

            switch (selectedTab)
            {
                case "History":
                    selectedHistory = "selected";
                    break;
                case "Permission":
                    selectedPermission = "selected";
                    break;

            }

            if (container.Parent != null)
            {
                relatedActions.Add(
                    new RelatedAction(controller.Resource("Core, Permissions"),
                                      controller.Url.Action("Show", "ContainerPermission", new { Id = container.Code }),
                                      new { Class = selectedPermission }, string.Empty)
                    );
            }
            relatedActions.Add(
                   new RelatedAction(controller.Resource("Document, History"), controller.Url.Action("Show", "ContainerHistory", new { Id = container.Code }), new { Class = selectedHistory }, string.Empty)
               );

            return relatedActions;
        }

        protected IList<RelatedAction> GetServiceTypesFormLeftTabs(ServiceTypeFormViewModel model)
        {
            var formLeftTabs = new List<RelatedAction>();
            if (model.Item.Id != Guid.Empty || !model.Item.Code.IsNullOrEmpty())
            {
                formLeftTabs.Add(
                    new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show", "ServiceTypes", new { Id = model.Item.Code }), new { Class = "tabgrande selected" }, string.Empty));

            }
            return formLeftTabs;
        }
    }
}
