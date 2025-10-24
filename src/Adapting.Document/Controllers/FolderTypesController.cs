namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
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
    using Core.Workflow;
    using Domain;
    using Models;
    using Services;
    using Core.Contents;
    using Network.Web.Models.Contents;

    
    [Area("Document")]
    [ManagesEntity("FolderType")]
    public class FolderTypesController : CommonController<FolderType, Guid, FolderTypeListViewModel, FolderTypeFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }

        [RequiresPermission("Edit")]
        public ActionResult DeleteTypeImage(Guid id, string imageCode)
        {
            var folderType = DocumentService.GetFolderType(id);

            if (folderType != null)
            {
                var photo = ContentService.GetFile(imageCode);

                // Borrado físico
                RepositoryService.DeleteFile(FileRepository.ImageTypeRepository, photo.Id);

                // Borrado lógico
                ContentService.DeleteFile(photo);
            }

            return Json(true);
        }

        protected override void OnList(FolderTypeListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);

            var rootFolderType = DocumentService.GetFolderType(FolderType.RootCode);
            model.IsNewFolderTypeEnabled = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "FolderType_New" });
            model.Items = DocumentService.FindAllFolderTypes().ToList();
        }

        protected override IViewFilter<FolderType> BindFilter()
        {
            var filter = new FolderTypeFilter();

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

        protected override bool OnMultipleDelete(FolderTypeListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    if (!item.IsProtected && item.Code != FolderType.RootCode)
                    {
                        this.DocumentService.DeleteFolderType(item);
                    }
                    else
                    {
                        message += this.Resource("Messages, ForbidenDeleteProtectedEntity") +"<br />";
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

        
        protected override IList<RelatedAction> GetListRightTabs(FolderTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(FolderTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override FolderType LoadItem(FolderTypeFormViewModel model)
        {
            return DocumentService.GetFolderType(model.Id);
        }

         protected override void LoadFormModelData(FolderTypeFormViewModel model)
        {
            var workflows = WorkflowService.FindAllWorkflows().Where(x => x.IsAvailable);

            // Si no tiene un workflow asociado, busco si tiene uno aplicado por herencia
            if (model.Item.Workflow == null && model.Item.Parent != null)
            {
                var type = model.Item;
                while (type != null && type.Workflow != null && type.Parent != null)
                {
                    type = type.Parent as FolderType;
                }

                model.Item.Workflow = type.Workflow;
            }

            model.Workflows = new SelectList(workflows, "Id", "Name.SingleString", model.Item.Workflow != null ? model.Item.Workflow.Id : Guid.Empty);


            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }

        protected override void OnNew(FolderTypeFormViewModel model)
        {
            model.Item.Code = DocumentService.GenerateFolderTypeCode(model.Item.Parent);
        }

        protected override void OnEdit(FolderTypeFormViewModel model)
        {

        }

        protected override void OnSave(FolderTypeFormViewModel model, FolderType item)
        {
            item.OrderChildrenByDate = model.Item.OrderChildrenByDate;
            DocumentService.SaveFolderType(item);
            SaveFolderTypeRelatedImages(model, item);

            if(item.Code != FolderType.RootCode)
            {
                var rootFolderType = DocumentService.GetFolderType(FolderType.RootCode);
                rootFolderType.AddChildren(item);
                DocumentService.UpdateFolderType(rootFolderType);
            }
        }

        private static void SaveFolderTypeRelatedImages(FolderTypeFormViewModel model, EntityTypeBase item)
        {
            if (model == null) return;

            Helpers.ContentExtensions.SaveImageType(item, model.SmallFilledFolderImage, FolderType.SmallFilledFolderImage);
            Helpers.ContentExtensions.SaveImageType(item, model.LargeFilledFolderImage, FolderType.LargeFilledFolderImage);
            Helpers.ContentExtensions.SaveImageType(item, model.SmallEmptyFolderImage, FolderType.SmallEmptyFolderImage);
            Helpers.ContentExtensions.SaveImageType(item, model.LargeEmptyFolderImage, FolderType.LargeEmptyFolderImage);
        }

        protected override void OnDelete(FolderTypeFormViewModel model, FolderType item)
        {
            try
            {
                if (!item.IsProtected && item.Code != FolderType.RootCode)
                {
                    DocumentService.DeleteFolderType(item);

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

        protected override void OnShow(FolderTypeFormViewModel model)
        {
        }

        protected override PageInfo GetPageInfo(FolderTypeFormViewModel model)
        {
            return new PageInfo
                       {
                           Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("Document, FolderType"), this.Resource("Core, New")) : this.Resource("Document, FolderType") + "," + model.Item.Name.SingleString
                       };
        }

        protected override IList<ListAction> GetFormActions(FolderTypeFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] {"FolderType_Edit"}))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new {Id = model.Item.Id}));
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new {Id = model.Item.Id}));
                }
            }

            return actions;
        }

        protected override ListAction GetCancelAction(FolderTypeFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        /// <summary>
        /// Establece las pestañas de la derecha de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormRightTabs(FolderTypeFormViewModel model)
        {
            var tabs = new List<RelatedAction>();
            if (AuthorizationService.CheckAccess(this.User, new[] { "FolderType_Edit" }) || HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))
            {
                tabs = new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("ListSchemas","FolderTypes",new {Id=model.Item.Id}),string.Empty)
                      };
            }
            return tabs;
        }

        protected IList<RelatedAction> GetMetadataFormRightTabs(FolderTypeFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                          new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("ListSchemas","FolderTypes",new {Id=model.Item.Id}),new {Class="selected"} ,string.Empty)
                      };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(FolderTypeFormViewModel model)
        {
            return new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","FolderTypes",new {Id=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)
                                      };
        }


        protected IList<ListAction> GetMetadataButtonActions(string folderTypeId)
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDeleteSchemasInType", this.Resource("Core, Remove"), this.Resource("Core, RemoveSchemaAlert"), new {FolderTypeId = folderTypeId})
                       };
        }
        
        protected IList<RelatedAction> GetMetadataFormLeftTabs(FolderTypeFormViewModel model)
        {
            return new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","FolderTypes",new {Id=model.Item.Id}),new {Class="tabgrande"},string.Empty)
                                      };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(FolderTypeFormViewModel model)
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

        protected override ActionResult GetListResult(FolderTypeListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id", "Reference", "Reason" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> { "Id", "Reference", "Reason" };

                return new XmlResult<FolderType>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}
                                         };

                return new PdfResult(model.Items, this.Resource("Document, FolderTypes"), properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Document, FolderTypes"), printProperties);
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
        [RequiresPermission("Edit")]
        public ActionResult ListSchemas(FolderTypeFormViewModel model, ListInfo listInfo)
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
        public ActionResult SaveSchemas(FolderTypeFormViewModel model, string hSelectedSchemasIds)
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

                        //Eliminamos el esquema si algún tipo hijo lo tiene. Así el item continua teniendo los metadatos
                        //pero no tiene dos veces el esquema
                        foreach (var childrenType in model.Item.Children)
                        {
                            if (childrenType.Schemas.Contains(schema))
                            {
                                childrenType.Schemas.Remove(schema);
                                DocumentService.SaveFolderType((FolderType)childrenType);
                            }
                        }
                    }
                }

                DocumentService.SaveFolderType(model.Item);
            }

            return RedirectToAction("ListSchemas", model);
        }


        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDeleteSchemasInType(Guid folderTypeId)
        {
            var caseFolderType = DocumentService.GetFolderType(folderTypeId);

            var schemasToDelete = new List<Schema>();

            schemasToDelete.BindCheckBoxList("ids_check", this.ValueProvider, x => this.CustomFieldService.GetSchema(x), this);

            foreach (var schema in schemasToDelete)
            {
                caseFolderType.RemoveSchema(schema);
            }

            DocumentService.SaveFolderType(caseFolderType);

            TempData[MessageType.Success] = this.Resource("Messages, SchemaDeleted");

            return RedirectToAction("ListSchemas", new { Id = folderTypeId });
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, Guid actualId)
        {
            var caseFolderTypes = DocumentService.FindFolderTypeByCodeExceptActual(code, actualId);

            return Json(caseFolderTypes.Count == 0);
        }
    }
}
