namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Models.Membership;
    using Web.Models.Contents;

    public class OrganizationTypesController : CommonController<OrganizationType, Guid, OrganizationTypeListViewModel, OrganizationTypeFormViewModel>
    {
        public IUserService UserService { get; set; }

        /// <summary>
        /// Llamado dentro de la acción List. Debe completarse porque aquí se carga la información en los
        /// listados para luego aplicar los filtros.
        /// </summary>
        /// <param name="model">The model.</param>
        protected override void OnList(OrganizationTypeListViewModel model)
        {


            model.ListInfo.SetDefaults("Name", false);

            model.Items = UserService.FindAllOrganizationTypes();

            model.RootParents = UserService.FindAllRootOrganizationTypes() as IList<EntityTypeBase>;




        }

        /// <summary>
        /// Carga los datos del filtro a partir de lo que se recoge en el formulario de filtro.
        /// </summary>
        /// <returns>Devuelve el filtro para aplicar o null si no hay filtro.</returns>
        protected override IViewFilter<OrganizationType> BindFilter()
        {
            var filter = new OrganizationTypeFilter();

            this.UpdateModel(filter);

            return filter;
        }

        /// <summary>
        /// Obtiene las acciones de los botones de la lista.
        /// </summary>
        /// <returns>Listado de acciones múltiples.</returns>
        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                                    {
                                        new ListAction("MultipleDelete", this.Resource("Core,Delete"), this.Resource("Core, AlertDelete"))
                                    };
        }

        /// <summary>
        /// Obtiene los elementos del combo de acciones de la lista.
        /// </summary>
        /// <returns>Listado de acciones múltiples.</returns>
        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();

        }

        /// <summary>
        /// Establece las pestañas de la derecha de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListRightTabs(OrganizationTypeListViewModel model)
        {
            return new List<RelatedAction>();

        }

        /// <summary>
        /// Establece las pestañas de la izquierda de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListLeftTabs(OrganizationTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        /// <summary>
        /// Carga el item con los datos básicos especificados.
        /// </summary>
        /// <param name="model">The model. Debería tener por lo menos el Id establecido.</param>
        /// <returns>Una objeto del tipo de la entidad manejada.</returns>
        protected override OrganizationType LoadItem(OrganizationTypeFormViewModel model)
        {
            return this.UserService.GetOrganizationType(model.Id);
        }

        /// <summary>
        /// Carga los datos necesarios para mostrar el formulario de vista o edición.
        /// </summary>
        /// <param name="model">El modelo a completar.</param>
        protected override void LoadFormModelData(OrganizationTypeFormViewModel model)
        {
            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }

        /// <summary>
        /// Llamado dentro de la acción New. En general puede estar en blanco salvo que se necesite
        /// precargar datos del elemento específicos como valores por defecto.
        /// </summary>
        /// <param name="model">El modelo nuevo.</param>
        protected override void OnNew(OrganizationTypeFormViewModel model)
        {
            model.Item = new OrganizationType();

            var parentId = Request["parentId"];

            if (parentId.IsGuid() && parentId != Guid.Empty.ToString())
            {
                model.Item.Parent = UserService.GetOrganizationType(new Guid(parentId));
            }
            else
            {
                model.Item.Parent = UserService.GetOrganizationType(OrganizationType.RootCode);
            }

            model.Items = UserService.FindAllOrganizationTypes().ToList();

            model.RootOrganizationType = UserService.GetOrganizationType(OrganizationType.RootCode);


        }

        /// <summary>
        /// Llamado dentro de la acción Edit. En general puede estar en blanco salvo que haya que realizar
        /// alguna operación específica al editar una entidad.
        /// </summary>
        /// <param name="model">El modelo a editar.</param>
        protected override void OnEdit(OrganizationTypeFormViewModel model)
        {

            model.Items = UserService.FindAllOrganizationTypesWithoutChildren(model.Item);

            model.RootOrganizationType = UserService.GetOrganizationType(OrganizationType.RootCode);
        }

        /// <summary>
        /// Llamado dentro de la acción Save. No debe dejarse en blanco ya que es el único punto donde se
        /// puede persistir el objeto creado/editado. Generalmente contendrá una llamada al servicio para
        /// hacer un Save de la entidad, como mínimo.
        /// </summary>
        /// <param name="model">El modelo cargado.</param>
        /// <param name="item">La entidad a guardar.</param>
        protected override void OnSave(OrganizationTypeFormViewModel model, OrganizationType item)
        {

            if (model.Item.Parent != null)
            {
                model.Item.Parent.Children.Add(item);
                UserService.UpdateOrganizationType(model.Item.Parent as OrganizationType);
            }

            UserService.SaveOrganizationType(item);
        }

        /// <summary>
        /// Llamado dentro de la acción Delete. No debe dejarse en blanco y contendrá los métodos específicos
        /// para eliminar la entidad indicada, típicamente una llamada al método Delete del servicio.
        /// </summary>
        /// <param name="model">El modelo cargado.</param>
        /// <param name="item">La entidad a eliminar.</param>
        protected override void OnDelete(OrganizationTypeFormViewModel model, OrganizationType item)
        {
            if (item.IsProtected)
            {
                TempData[MessageType.Error] = "No se puede borrar un tipo protegido";

                return;
            }

            try
            {
                this.UserService.DeleteOrganizationType(item);

                TempData[MessageType.Success] = "Tipos de organizaciones borradas con éxito";
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override bool OnMultipleDelete(OrganizationTypeListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            var msgError = string.Empty;

            foreach (var organizationType in model.Items)
            {
                try
                {
                    if (!organizationType.IsProtected)
                    {
                        this.UserService.DeleteOrganizationType(organizationType);
                    }
                }
                catch (OperationNotPossibleException ex)
                {
                    msgError += ex.Message + "<br />";
                    error = true;
                }
            }

            if (error)
            {
                TempData[MessageType.Error] = msgError;
            }
            else
            {
                TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");
            }

            return error;

        }
        /// <summary>
        /// Llamado dentro de la acción Show. Puede dejarse en blanco si no hay nada especial que cargar
        /// a la hora de mostrar la entidad.
        /// </summary>
        /// <param name="model">The model.</param>
        protected override void OnShow(OrganizationTypeFormViewModel model)
        {

        }




        /// <summary>
        /// Obtiene las acciones que aparecen al pie del formulario.
        /// </summary>
        /// <param name="model">El modelo, para recoger el Id.</param>
        /// <returns>Listado de acciones.</returns>
        protected override IList<ListAction> GetFormActions(OrganizationTypeFormViewModel model)
        {
            var buttonActions = new List<ListAction>();

            if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {

                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "OrganizationType_Edit" }))
                {
                    buttonActions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                    buttonActions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
                }
            }

            return buttonActions;
        }

        /// <summary>
        /// Obtiene la accion de cancelar del formulario.
        /// </summary>
        /// <returns>Acción de cancelar.</returns>
        protected override ListAction GetCancelAction(OrganizationTypeFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        /// <summary>
        /// Establece las pestañas de la derecha de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormRightTabs(OrganizationTypeFormViewModel model)
        {
            var rigthTabsActions = new List<RelatedAction>();

            if (!model.IsNew())
            {
                rigthTabsActions.Add(new RelatedAction(this.Resource("Core, MetadataSchemas"),
                                                       this.Url.Action("ListSchemas", "OrganizationTypes",
                                                                       new { Id = model.Item.Id }),
                                                       new { Class = "tabgrande" }, string.Empty)
                    );
            }

            return rigthTabsActions;
        }

        /// <summary>
        /// Establece las pestañas de la izquierda de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormLeftTabs(OrganizationTypeFormViewModel model)
        {
            var leftTabsActions = new List<RelatedAction>();

            if (!model.IsNew())
            {
                leftTabsActions.Add(new RelatedAction(this.Resource("Core, MetadataSchemas"),
                                                       this.Url.Action("ListSchemas", "OrganizationTypes",
                                                                       new { Id = model.Item.Id }),
                                                       new { Class = "tabgrande" }, string.Empty));


            }

            return leftTabsActions;
        }

        /// <summary>
        /// Obtiene las acciones relacionadas con la entidad.
        /// </summary>
        /// <returns>Listado de acciones relacionadas.</returns>
        protected override IList<RelatedActionsGroup> GetFormRelatedActions(OrganizationTypeFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override ActionResult GetListResult(OrganizationTypeListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id", "Reference", "Reason", "Children", "Schemas", "Entity", "Workflow", "NoInheritWorkflow", "Template", "MailingSummaryTemplate", "ListSummaryTemplate", "NoInheritMailingSummaryTemplate", "NoInheritListSummaryTemplate", "NoInheritTemplate", "AssociatedWorkflowId", "AssociatedTemplate", "AssociatedMailingSummaryTemplate", "AssociatedListSummaryTemplate" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Id", "Reference", "Reason", "Children", "Schemas", "Entity", "Workflow", "NoInheritWorkflow", "Template", "MailingSummaryTemplate", "ListSummaryTemplate", "NoInheritMailingSummaryTemplate", "NoInheritListSummaryTemplate", "NoInheritTemplate", "AssociatedWorkflowId", "AssociatedTemplate", "AssociatedMailingSummaryTemplate", "AssociatedListSummaryTemplate" };

                return new XmlResult<OrganizationType>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}
                                         };

                return new PdfResult(model.Items, this.Resource("Core, OrganizationTypes"), properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Core, OrganizationTypes"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        /// <summary>
        /// Acción para mostrar la pestaña de esquemas de metadatos
        /// </summary>    
        [RequiresPermission("View")]
        public ActionResult ListSchemas(OrganizationTypeFormViewModel model, ListInfo listInfo)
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

                model.CanAddSchemas = !model.Item.IsProtected ||
                                      (model.Item.IsProtected &&
                                       (HttpContext.User.IsInRole(Role.SuperUser) ||
                                        HttpContext.User.IsInRole(Role.Partner)));


                this.SetMetadataButtonAction(model);
                this.SetMetadataLeftTabs(model);
                this.SetMetadataRightTabs(model);
            }



            model.PageInfo = this.GetPageInfo(model);


            return View("Metadata", model);
        }

        protected override PageInfo GetPageInfo(OrganizationTypeFormViewModel model)
        {
            return new PageInfo
            {
                Title =
                   model.IsNew()
                        ? this.Resource("Core, NewEntity", this.Resource("Core, OrganizationType"))
                        : string.Format("{0},{1}", this.Resource("Core, OrganizationType"), model.Item.Name.SingleString)
            };
        }
        [RequiresPermission("View")]
        public ActionResult SaveSchemas(OrganizationTypeFormViewModel model, string hSelectedSchemasIds)
        {
            model.Item = LoadItem(model);

            if (model.Item != null)
            {
                if (!string.IsNullOrEmpty(hSelectedSchemasIds))
                {
                    foreach (var selectedSchemaId in hSelectedSchemasIds.Split(','))
                    {
                        int schemaId;

                        if (int.TryParse(selectedSchemaId, out schemaId))
                        {
                            var schema = CustomFieldService.GetSchema(schemaId);

                            if (!model.Item.Schemas.Contains(schema))
                            {
                                model.Item.AddSchema(schema);
                            }

                            //Eliminamos el esquema si algún tipo hijo lo tiene. Así el item continua teniendo los metadatos
                            //pero no tiene dos veces el esquema
                            foreach (var childrenType in model.Item.Children)
                            {
                                if (childrenType.Schemas.Contains(schema))
                                {
                                    childrenType.Schemas.Remove(schema);
                                    UserService.SaveOrganizationType((OrganizationType)childrenType);
                                }
                            }
                        }
                    }

                    UserService.SaveOrganizationType(model.Item);
                }

            }

            return RedirectToAction("ListSchemas", model);
        }


        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDeleteSchemasInType(Guid organizationTypeId)
        {
            var organizationType = UserService.GetOrganizationType(organizationTypeId);

            var schemasToDelete = new List<Schema>();

            schemasToDelete.BindCheckBoxList("ids_check", this.ValueProvider, x => this.CustomFieldService.GetSchema(x), this);

            foreach (var schema in schemasToDelete)
            {
                organizationType.RemoveSchema(schema);
            }

            UserService.SaveOrganizationType(organizationType);

            TempData["success"] = this.Resource("Messages, SchemaDeleted");

            return RedirectToAction("ListSchemas", new { id = organizationTypeId });
        }


        [RequiresPermission("View")]
        public ActionResult ShowPopupOrganizationTypeSelection(Guid id, string selectedId)
        {
            var model = new OrganizationTypeFormViewModel();

            if (selectedId.IsGuid())
            {
                model.SelectedOrganizationType = UserService.GetOrganizationType(new Guid(selectedId));

                // Solo mostramos los tipos hijos del actual
                model.RootParents = model.SelectedOrganizationType.Children;

                foreach (var rootParent in model.RootParents)
                {
                    if (rootParent.Children != null)
                    {
                        rootParent.Children = rootParent.Children.OrderBy(x => x.Name).ToList();
                    }
                }
            }

            model.Item = UserService.GetOrganizationType(id);
            model.Items = UserService.FindAllOrganizationTypes().ToList();

            return View("PopupOrganizationtypeSelector", model);
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, Guid actualId)
        {
            var organizationTypes = UserService.FindOrganizationTypesByCodeExpectActual(code, actualId);

            return Json(organizationTypes.Count == 0);
        }

        protected void SetMetadataButtonAction(OrganizationTypeFormViewModel model)
        {
            if (model.Item.Id != Guid.Empty &&
                (!model.Item.IsProtected ||
                 (model.Item.IsProtected &&
                  (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner)))))
            {
                model.ButtonActions = new List<ListAction>
                                          {
                                              new ListAction("MultipleDeleteSchemasInType",
                                                             this.Resource("Core, Remove"),
                                                             this.Resource("Core, RemoveSchemaAlert"),
                                                             new {organizationTypeId = model.Item.Id})
                                          };
            }
        }

        protected void SetMetadataLeftTabs(OrganizationTypeFormViewModel model)
        {
            if (model.Item.Id != Guid.Empty)
            {
                model.LeftTabsActions = new List<RelatedAction>
                                        {
                                            new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","OrganizationTypes",new {Id=model.Item.Id}),new {Class="tabgrande"},string.Empty)
                                        };
            }

        }

        protected void SetMetadataRightTabs(OrganizationTypeFormViewModel model)
        {
            if (model.Item.Id != Guid.Empty)
            {
                model.RigthTabsActions = new List<RelatedAction>
                                        {
                                            new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("ListSchemas","OrganizationTypes",new {Id=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)
                                        };
            }

        }
    }
}
