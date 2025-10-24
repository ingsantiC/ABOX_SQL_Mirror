using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Common.Attributes;
using Adapting.Common.Exceptions;
using Adapting.Common.Interfaces;
using Adapting.Common.Util;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.ActionResults;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Adapting.Core.Web.Settings;
using Adapting.Core.Workflow;
using Adapting.Network.Web.Models.Contents;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Controllers
{
    [Area("Archivo")]
    [ManagesEntity("ContainerType")]
    public class ContainerTypesController: CommonController<ContainerType, Guid, ContainerTypeListViewModel, ContainerTypeFormViewModel>
    {
        public IArchivoService ArchivoService { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public IWorkflowService WorkflowService { get; set; }

        protected override void OnList(ContainerTypeListViewModel model)
        {
            model.ListInfo.SetDefaults("Code", false);
            model.Items = ArchivoService.FindAllContainerTypes().ToList();
        }

        protected override IViewFilter<ContainerType> BindFilter()
        {
            var filter = new ContainerTypeFilter();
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

        protected override bool OnMultipleDelete(ContainerTypeListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    if (!item.IsProtected && item.Code != ContainerType.RootCode)
                    {
                        if (ArchivoService.AllowDeleteContainerType(item))
                        {
                            this.ArchivoService.DeleteContainerType(item);
                        }
                        else
                        {
                            TempData[MessageType.Error] =  "El Tipo de contenedor seleccionado no puede ser eliminado posee Contenedores asociados";
                        }
                    }
                    else
                    {
                            TempData[MessageType.Error] = this.Resource("Messages, ForbidenDeleteProtectedEntity");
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

        [RequiresPermission("Edit")]
        public ActionResult DeleteTypeImage(Guid id, string imageCode)
        {
            var containerType = ArchivoService.GetContainerType(id);
            if (containerType != null)
            {
                var photo = ContentService.GetFile(imageCode);
                // Borrado físico
                RepositoryService.DeleteFile(FileRepository.ImageTypeRepository, photo.Id);
                // Borrado lógico
                ContentService.DeleteFile(photo);
            }

            return Json(true);
        }

        protected override IList<RelatedAction> GetListRightTabs(ContainerTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ContainerTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override ContainerType LoadItem(ContainerTypeFormViewModel model)
        {
            if (!string.IsNullOrEmpty(model.Code) && model.Code != Guid.Empty.ToString())
            {
                var containerType = ArchivoService.GetContainerType(model.Code);
                if (containerType == null)
                {
                    containerType = ArchivoService.GetContainerType(new Guid(model.Code));
                }
                model.Id = containerType.Id;
                return containerType;
            }
            return ArchivoService.GetContainerType(model.Id);
        }

        protected override void LoadFormModelData(ContainerTypeFormViewModel model)
        {
            var workflows = WorkflowService.FindAllWorkflows().Where(x => x.IsAvailable);
            // Si no tiene un workflow asociado, busco si tiene uno aplicado por herencia
            if (model.Item.Workflow == null && model.Item.Parent != null)
            {
                var type = model.Item;
                while (type != null && type.Workflow != null && type.Parent != null)
                {
                    type = type.Parent as ContainerType;
                }
                model.Item.Workflow = type.Workflow;
            }
            model.Workflows = new SelectList(workflows, "Id", "Name.SingleString", model.Item.Workflow != null ? model.Item.Workflow.Id : Guid.Empty);
            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }

        protected override void OnNew(ContainerTypeFormViewModel model)
        {
            model.Item.Code = ArchivoService.GenerateContainerTypeCode(model.Item.Parent);
        }

        protected override void OnEdit(ContainerTypeFormViewModel model)
        {
            
        }

        protected override void OnSave(ContainerTypeFormViewModel model, ContainerType item)
        {
                ArchivoService.SaveContainerType(item);
                SaveContainerTypeRelatedImages(model, item);
        }

        private static void SaveContainerTypeRelatedImages(ContainerTypeFormViewModel model, EntityTypeBase item)
        {
            if (model == null) return;
            Helpers.ContainerExtensions.SaveImageType(item, model.SmallFilledContainerImage, ContainerType.SmallFilledContainerImage);
            Helpers.ContainerExtensions.SaveImageType(item, model.LargeFilledContainerImage, ContainerType.LargeFilledContainerImage);
            Helpers.ContainerExtensions.SaveImageType(item, model.SmallEmptyContainerImage, ContainerType.SmallEmptyContainerImage);
            Helpers.ContainerExtensions.SaveImageType(item, model.LargeEmptyContainerImage, ContainerType.LargeEmptyContainerImage);
        }

        protected override void OnDelete(ContainerTypeFormViewModel model, ContainerType item)
        {
            try
            {
                if (!item.IsProtected && item.Code != ContainerType.RootCode)
                {
                    if (ArchivoService.AllowDeleteContainerType(item))
                    {
                            ArchivoService.DeleteContainerType(item);
                            TempData[MessageType.Success] = "Tipo de contenedores borrados con éxito";
                    }
                    else
                    {
                        TempData[MessageType.Error] = "El Tipo de contenedor seleccionado no puede ser eliminado posee Contenedores asociados";
                    }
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

        protected override void OnShow(ContainerTypeFormViewModel model)
        {
        }

        protected override IList<ListAction> GetFormActions(ContainerTypeFormViewModel model)
        {
            var actions = new List<ListAction>();
            if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "ContainerType_Edit" }))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                    if(!model.Item.Code.Equals("RootContainerType"))
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
                }
            }
            return actions;
        }

        protected override ListAction GetCancelAction(ContainerTypeFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(ContainerTypeFormViewModel model)
        {
            return new List<RelatedAction>
            { new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("ListSchemas","ContainerTypes",new {Id= model.Code}), new { Class="tabgrande"} ,string.Empty)
            };
        }

        protected IList<RelatedAction> GetMetadataFormRightTabs(ContainerTypeFormViewModel model)
        {
            return new List<RelatedAction>
            {
                new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("ListSchemas","ContainerTypes",new {Id=model.Code}),new {Class="tabgrande selected"} ,string.Empty)
            };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ContainerTypeFormViewModel model)
        {
            return GetContainerTypesFormLeftTabs(model);
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ContainerTypeFormViewModel model)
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

        protected IList<ListAction> GetMetadataButtonActions(string containerTypeId)
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDeleteSchemasInType", this.Resource("Core, Remove"), this.Resource("Core, RemoveSchemaAlert"), new {ContainerTypeId = containerTypeId})
                       };
        }

        protected IList<RelatedAction> GetMetadataFormLeftTabs(ContainerTypeFormViewModel model)
        {
            return new List<RelatedAction>
            {
                new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","ContainerTypes",new {Id=model.Code}),new {Class="tabgrande"},string.Empty)
            };
        }

        [RequiresPermission("View")]
        public ActionResult ListSchemas(ContainerTypeFormViewModel model, ListInfo listInfo)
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
        public ActionResult SaveSchemas(ContainerTypeFormViewModel model, string hSelectedSchemasIds)
        {
            var containerType = ArchivoService.GetContainerType(model.Id);
            if (!string.IsNullOrEmpty(hSelectedSchemasIds))
            {
                foreach (var selectedSchemaId in hSelectedSchemasIds.Split(','))
                {
                    if (int.TryParse(selectedSchemaId, out int schemaId))
                    {
                        var schema = CustomFieldService.GetSchema(schemaId);
                        if (!containerType.Schemas.Contains(schema))
                        {
                            containerType.AddSchema(schema);
                        }
                    }
                }
                ArchivoService.SaveContainerType(containerType);
            }
            return RedirectToAction("ListSchemas", new { Id = containerType.Code });
        }


        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDeleteSchemasInType(string containerTypeId)
        {
             var containerType = ArchivoService.GetContainerType(containerTypeId);
             var schemasToDelete = new List<Schema>();
             schemasToDelete.BindCheckBoxList("ids_check", this.ValueProvider, x => this.CustomFieldService.GetSchema(x), this);
             foreach (var schema in schemasToDelete)
             {
                 containerType.RemoveSchema(schema);
             }
             ArchivoService.SaveContainerType(containerType);
             TempData[MessageType.Success] = this.Resource("Messages, SchemaDeleted");
             return RedirectToAction("ListSchemas", new { Id = containerType.Code });
         }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, Guid actualId)
        {
            var caseFolderTypes = ArchivoService.FindContainerTypeByCodeExceptActual(code, actualId);
            return Json(caseFolderTypes.Count == 0);
        }

        protected override PageInfo GetListPageInfo(ContainerTypeListViewModel model)
        {
            return new PageInfo
            {
                Title = string.Format("{0},{1}",
                                      this.Resource("Core, List"), "Tipo de Contenedor")

            };
        }
        protected override PageInfo GetPageInfo(ContainerTypeFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.IsNew()
                        ? string.Format("{0},{1}",this.Resource("Core, New"), "Tipo de Contenedor")
                        : this.Resource("Archivo, ContainerType") + "," + model.Item.Name.SingleString,
                Header = this.Resource("Archivo, Container"),
                        SubHeader = this.Resource("Archivo, ContainerType")
            };
        }

        protected override ActionResult GetListResult(ContainerTypeListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id", "Reference", "Reason" };
                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> { "Id", "Reference", "Reason" };
                return new XmlResult<ContainerType>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}
                                         };

                return new PdfResult(model.Items, this.Resource("Archivo, ContainerTypes"), properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Archivo, ContainerTypes"), printProperties);
            }
            else
            {
                //ningun caso
            }
            return View("List", model);
        }


       
        protected IList<RelatedAction> GetContainerTypesFormLeftTabs(ContainerTypeFormViewModel model)
        {
            var formLeftTabs = new List<RelatedAction>();
            if (model.Item.Id != Guid.Empty || !model.Item.Code.IsNullOrEmpty())
            {
                formLeftTabs.Add(
                 new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show", "ContainerTypes", new { Id = model.Code }), new { Class = "tabgrande selected" }, string.Empty));
            }
            return formLeftTabs;
        }
    }
}
