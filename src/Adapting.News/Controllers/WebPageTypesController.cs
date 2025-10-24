namespace Adapting.News.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Template;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Core.Workflow;
    using Network.Web.Models.Contents;
    using Domain;
    using Models;
    using Services;
    using File = Core.Contents.File;

    [Area("News")]
    [ManagesEntity("WebPageType")]
    public class WebPageTypesController : CommonController<WebPageType, Guid, WebPageTypeListViewModel, WebPageTypeFormViewModel>
    {
        public IWebManagerService WebManagerService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public ITemplateService TemplateService { get; set; }

        protected override void OnList(WebPageTypeListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);

            model.Items = WebManagerService.FindAllWebPageType();

            model.CanNewWebPageType = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "WebPageType_New" });
        }

        protected override IViewFilter<WebPageType> BindFilter()
        {
            var filter = new WebPageTypeFilter();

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

        protected override bool OnMultipleDelete(WebPageTypeListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    this.WebManagerService.DeleteWebPageType(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }


        protected override IList<RelatedAction> GetListRightTabs(WebPageTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(WebPageTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override WebPageType LoadItem(WebPageTypeFormViewModel model)
        {
            return WebManagerService.GetWebPageType(model.Id);
        }

        protected override void LoadFormModelData(WebPageTypeFormViewModel model)
        {
            model.IsCodeEditable = WebManagerService.IsWebPageTypeCodeEditable();
            model.Cultures = GlobalSettings.Current.AvailableCultures;

            // Cargamos el workflow asociado al tipo, puede ser propio, heredado o no tener
            Workflow associatedWorkflow = null;

            if (model.Item.Parent != null && model.Item.Parent.AssociatedWorkflow != null)
            {
                associatedWorkflow = model.Item.Parent.AssociatedWorkflow;
            }

            var allWorkflows = WorkflowService.FindAllWorkflowsAvailableWorkflowsByEntity("webpage");

            var selected = model.Item.Workflow == null ? Guid.Empty : model.Item.Workflow.Id;

            if (associatedWorkflow != null)
            {
                allWorkflows = allWorkflows.Where(x => x.Code != associatedWorkflow.Code).OrderBy(x => x.Name).ToList();

                if (selected == Guid.Empty && !model.Item.NoInheritWorkflow)
                {
                    selected = associatedWorkflow.Id;
                }
            }

            model.Workflows = new SelectList(allWorkflows, "Id", "Name.SingleString", selected);

            if (model.Item.Workflow != null)
            {
                model.WorkflowMode = WorkflowMode.OwnWorkflow;
            }
            else
            {
                if (!model.Item.NoInheritWorkflow)
                {
                    model.WorkflowMode = associatedWorkflow == null ? WorkflowMode.NoWorkflow : WorkflowMode.InheritWorkflow;
                }
                else
                {
                    model.WorkflowMode = WorkflowMode.NoWorkflow;
                }
            }

            var allTemplates = TemplateService.FindAllTemplatesByEntity(TemplateEntity.WebPage);
            model.DefaultTemplate = TemplateService.GetDefaultTemplateByEntity(TemplateEntity.WebPage);
            
            model.ShowTemplate = model.Item.NoInheritTemplate ? model.Item.Template : model.Item.AssociatedTemplate;
            model.AllTemplates = new SelectList(allTemplates, "Id", "Name", model.ShowTemplate== null ? model.DefaultTemplate.Id: model.ShowTemplate.Id);
            model.TemplateMode = model.Item.Template != null ? TemplateMode.OwnTemplate : TemplateMode.InheritTemplate;
        }

        protected override void OnNew(WebPageTypeFormViewModel model)
        {
            model.Item.Code = WebManagerService.GenerateWebPageTypeCode();
        }

        protected override void OnEdit(WebPageTypeFormViewModel model)
        {

        }

        protected override void OnSave(WebPageTypeFormViewModel model, WebPageType item)
        {
            var image = model.Image;

            if (image != null)
            {
                // Borramos foto antigua
                if (item.Image.HasValue && item.Image != Guid.Empty && item.Image.ToString() != WebPageType.DefaultWebPageTypeImageId)
                {
                    ContentService.DeleteFile(item.Image.Value);
                }

                var ext = Path.GetExtension(image.FileName);
                var file = new File
                {
                    Name = item.Code,
                    Code = item.Code + "_" + DateTime.Now.Ticks,
                    Path = item.Code + ext,
                    Size = image.ContentLength,
                    MimeType = image.ContentType,
                    RepositoryName = FileRepository.ImageTypeRepository
                };

                RepositoryService.GetRepository(FileRepository.ImageTypeRepository).SaveContent(image.InputStream, file);

                ContentService.SaveFile(file);

                item.Image = file.Id;
            }
            
            WebManagerService.SaveWebPageType(item);

            if (item.Code != WebPageType.RootCode)
            {
                var rootWebPageType = WebManagerService.GetWebPageType(WebPageType.RootCode);

                rootWebPageType.AddChildren(item);

                WebManagerService.SaveWebPageType(rootWebPageType);
            }

        }

        protected override void OnDelete(WebPageTypeFormViewModel model, WebPageType item)
        {
            try
            {
                WebManagerService.DeleteWebPageType(item);
                
                TempData[MessageType.Success] = "Tipos de páginas web borrados con éxito";
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override void OnShow(WebPageTypeFormViewModel model)
        {
        }

        protected override PageInfo GetPageInfo(WebPageTypeFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("News, WebPageType"), this.Resource("Core, New")) : this.Resource("News, WebPageType") + "," + model.Item.Name.SingleString
            };
        }

        protected override IList<ListAction> GetFormActions(WebPageTypeFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner)) ))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "WebPageType_Edit" }))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
                }
            }

            return actions;
        }

        protected override ListAction GetCancelAction(WebPageTypeFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        /// <summary>
        /// Establece las pestañas de la derecha de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormRightTabs(WebPageTypeFormViewModel model)
        {
           return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, MetadataSchemas"),this.Url.Action("ListSchemas","WebPageTypes", new {Id=model.Item.Id}),new {Class="tabgrande"},string.Empty)
                       };
        }

        protected IList<RelatedAction> GetMetadataFormRightTabs(WebPageTypeFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, MetadataSchemas"),this.Url.Action("ListSchemas","WebPageTypes", new {Id=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)
                       };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(WebPageTypeFormViewModel model)
        {

            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, BasicData"),this.Url.Action("Show","WebPageTypes", new {Id=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)
                       };
        }


        protected IList<ListAction> GetMetadataButtonActions(string folderTypeId)
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDeleteSchemasInType", this.Resource("Core, Remove"), this.Resource("Core, RemoveSchemaAlert"), new {FolderTypeId = folderTypeId})
                       };
        }

        protected IList<RelatedAction> GetMetadataFormLeftTabs(WebPageTypeFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, BasicData"),this.Url.Action("Show","WebPageTypes", new {Id=model.Item.Id}),new {Class="tabgrande"},string.Empty)
                       };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(WebPageTypeFormViewModel model)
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

        protected override ActionResult GetListResult(WebPageTypeListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id", "Reference", "Reason" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> { "Id", "Reference", "Reason" };

                return new XmlResult<WebPageType>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}
                                         };

                return new PdfResult(model.Items, "Listado de tipos de páginas web", properties);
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
        [RequiresPermission("View")]
        public ActionResult ListSchemas(WebPageTypeFormViewModel model, ListInfo listInfo)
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
        public ActionResult SaveSchemas(WebPageTypeFormViewModel model, string hSelectedSchemasIds)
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
                                WebManagerService.SaveWebPageType((WebPageType)childrenType);
                            }
                        }
                    }
                }

                WebManagerService.SaveWebPageType(model.Item);
            }

            return RedirectToAction("ListSchemas", model);
        }


        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDeleteSchemasInType(Guid webPageTypeId)
        {
            var webPageType = WebManagerService.GetWebPageType(webPageTypeId);

            var schemasToDelete = new List<Schema>();

            schemasToDelete.BindCheckBoxList("ids_check", this.ValueProvider, x => this.CustomFieldService.GetSchema(x), this);

            foreach (var schema in schemasToDelete)
            {
                webPageType.RemoveSchema(schema);
            }

            WebManagerService.SaveWebPageType(webPageType);
            
            TempData[MessageType.Success] = this.Resource("Messages, SchemaDeleted");

            return RedirectToAction("ListSchemas", new { Id = webPageTypeId });
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, Guid actualId)
        {
            var webPageTypes = WebManagerService.FindWebPageTypeByCodeExceptActual(code, actualId);

            return Json(webPageTypes.Count() == 0);
        }

    }
}
