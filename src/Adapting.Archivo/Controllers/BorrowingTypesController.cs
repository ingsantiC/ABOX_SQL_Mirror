using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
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

namespace Adapting.Archivo.Controllers
{
    public class BorrowingTypesController : CommonController<BorrowingType, Guid, BorrowingTypeListViewModel, BorrowingTypeFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IArchivoService ArchivoService { get; set; }

        protected override void OnList(BorrowingTypeListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);

            var rootBorrowingType = ArchivoService.GetBorrowingType(BorrowingType.RootCode);

            model.Items = ArchivoService.FindAllBorrowingType();
        }

        protected override IViewFilter<BorrowingType> BindFilter()
        {
            return null;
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
        protected override bool OnMultipleDelete(BorrowingTypeListViewModel model, ref string message)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    if (!item.IsProtected && item.Code != BorrowingType.RootCode)
                    {
                        this.ArchivoService.DeleteBorrowingType(item);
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

        protected override IList<RelatedAction> GetListRightTabs(BorrowingTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(BorrowingTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override BorrowingType LoadItem(BorrowingTypeFormViewModel model)
        {
            return ArchivoService.GetBorrowingType(model.Id);
        }

        protected override void LoadFormModelData(BorrowingTypeFormViewModel model)
        {
            var workflows = WorkflowService.FindAllWorkflows().Where(x => x.IsAvailable);

            // Si no tiene un workflow asociado, busco si tiene uno aplicado por herencia
            if (model.Item.Workflow == null && model.Item.Parent != null)
            {
                var type = model.Item;
                while (type != null && type.Workflow != null && type.Parent != null)
                {
                    type = type.Parent as BorrowingType;
                }

                model.Item.Workflow = type.Workflow;
            }

            model.Workflows = new SelectList(workflows, "Id", "Name.SingleString", model.Item.Workflow != null ? model.Item.Workflow.Id : Guid.Empty);


            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }

        //               P E N D I E N T E---------------------------
        protected override void OnNew(BorrowingTypeFormViewModel model)
        {
            model.Item.Code = DocumentService.GenerateFolderTypeCode(model.Item.Parent);
        }

        protected override void OnEdit(BorrowingTypeFormViewModel model)
        {
            
        }

        protected override void OnSave(BorrowingTypeFormViewModel model, BorrowingType item)
        {
            ArchivoService.SaveBorrowingType(item);

            var rootBorrowingType = ArchivoService.GetBorrowingType(BorrowingType.RootCode);

            rootBorrowingType.AddChildren(item);

            ArchivoService.UpdateBorrowingType(rootBorrowingType);
        }

        protected override void OnDelete(BorrowingTypeFormViewModel model, BorrowingType item)
        {
            try
            {
                if (!item.IsProtected && item.Code != BorrowingType.RootCode)
                {
                    ArchivoService.DeleteBorrowingType(item);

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

        protected override void OnShow(BorrowingTypeFormViewModel model)
        {
            
        }
        protected override PageInfo GetPageInfo(BorrowingTypeFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("Archivo, Borrowing"), this.Resource("Core, New")) : this.Resource("Archivo, Borrowing") + "," + model.Item.Name.SingleString
            };
        }

        protected override IList<ListAction> GetFormActions(BorrowingTypeFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "BorrowingType_Edit" }))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
                }
            }

            return actions;
        }

        protected override ListAction GetCancelAction(BorrowingTypeFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(BorrowingTypeFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("ListSchemas","BorrowingTypes",new {Id=model.Item.Id}),string.Empty)
                      };
        }
        protected IList<RelatedAction> GetMetadataFormRightTabs(BorrowingTypeFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                          new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("ListSchemas","BorrowingTypes",new {Id=model.Item.Id}),new {Class="selected"} ,string.Empty)
                      };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(BorrowingTypeFormViewModel model)
        {
            return new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","BorrowingTypes",new {Id=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)
                                      };
        }

        protected IList<ListAction> GetMetadataButtonActions(string borrowingTypeId)
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDeleteSchemasInType", this.Resource("Core, Remove"), this.Resource("Core, RemoveSchemaAlert"), new {BorrowingTypeId = borrowingTypeId})
                       };
        }

        protected IList<RelatedAction> GetMetadataFormLeftTabs(BorrowingTypeFormViewModel model)
        {
            return new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","BorrowingTypes",new {Id=model.Item.Id}),new {Class="tabgrande"},string.Empty)
                                      };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(BorrowingTypeFormViewModel model)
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

        protected override ActionResult GetListResult(BorrowingTypeListViewModel model)
        {
            switch (model.ListInfo.Format)
            {
                case ListFormat.Csv:

                    var excludedCsvProperties = new List<string> { "Id", "Reference", "Reason" };

                    return new CsvResult(model.Items, excludedCsvProperties);

                case ListFormat.Xml:

                    var excludedXmlProperties = new List<string> { "Id", "Reference", "Reason" };

                    return new XmlResult<BorrowingType>(model.Items, excludedXmlProperties);

                case ListFormat.Pdf:

                    var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}
                                         };

                    return new PdfResult(model.Items, this.Resource("Archivo, BorrowingTypes"), properties);

                case ListFormat.Print:

                    var printProperties = new Dictionary<string, string>
                                              {
                                                  {"Name", this.Resource("Core, Name")},
                                                  {"Code", this.Resource("Core, Code")},
                                                  {"DateCreated", this.Resource("Core, DateCreated")}
                                              };

                    return new PrintPreviewResult(model.Items, this.Resource("Archivo, BorrowingTypes"), printProperties);
            }

            return View("List", model);
        }

        /// <summary>
        /// Acción para mostrar la pestaña de esquemas de metadatos
        /// </summary>   
        [RequiresPermission("View")]
        public ActionResult ListSchemas(BorrowingTypeFormViewModel model, ListInfo listInfo)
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

                model.ButtonActions = this.GetMetadataButtonActions(model.Item.Id.ToString());
            }

            model.RelatedActions = this.GetFormRelatedActions(model);
            model.LeftTabsActions = this.GetMetadataFormLeftTabs(model);
            model.RigthTabsActions = this.GetMetadataFormRightTabs(model);
            model.PageInfo = this.GetPageInfo(model);

            return View("Metadata", model);
        }

        [RequiresPermission("View")]
        public ActionResult SaveSchemas(BorrowingTypeFormViewModel model, string hSelectedSchemasIds)
        {
            model.Item = LoadItem(model);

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
                    }
                }

                ArchivoService.SaveBorrowingType(model.Item);
            }

            return RedirectToAction("ListSchemas", model);
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDeleteSchemasInType(Guid borrowingTypeId)
        {
            var borrowingType = ArchivoService.GetBorrowingType(borrowingTypeId);

            var schemasToDelete = new List<Schema>();

            schemasToDelete.BindCheckBoxList("ids_check", this.ValueProvider, x => this.CustomFieldService.GetSchema(x), this);

            foreach (var schema in schemasToDelete)
            {
                borrowingType.RemoveSchema(schema);
            }

            ArchivoService.SaveBorrowingType(borrowingType);

            TempData[MessageType.Success] = this.Resource("Messages, SchemaDeleted");

            return RedirectToAction("ListSchemas", new { Id = borrowingTypeId });
        }


        //---- P E N D I E N T E--------------------
        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, Guid actualId)
        {
            var borrowingTypes = DocumentService.FindFolderTypeByCodeExceptActual(code, actualId);

            return Json(borrowingTypes.Count == 0);
        }
    }
}
