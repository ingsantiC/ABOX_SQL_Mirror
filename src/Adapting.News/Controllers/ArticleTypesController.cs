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
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Core.Workflow;
    using Domain;
    using Models;
    using Network.Web.Models.Contents;
    using Services;
    using File = Core.Contents.File;


    [Area("News")]
    [ManagesEntity("ArticleType")]
    public class ArticleTypesController : CommonController<ArticleType, Guid, ArticleTypeListViewModel, ArticleTypeFormViewModel>
    {
        public INewsService NewsService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IContentService ContentService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public ITemplateService TemplateService { get; set; }

        [RequiresPermission("View")]
        public ActionResult ShowPopupUserTypes(ArticleTypePopupViewModel model, ListInfo listInfo)
        {
            model.All = NewsService.FindAllArticleType();

            model.Selected = new List<ArticleType>();
            model.ListInfo = listInfo;
            model.ListInfo.SetDefaults("Name", false);


            model.Filter = BindFilter();

            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        model.All = model.Filter.Apply(model.All).ToList();
                    }
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }

            foreach (var userId in model.SelectedIds.Split(','))
            {
                foreach (var userType in model.All)
                {
                    if (userId == userType.Id.ToString())
                    {
                        model.Selected.Add(userType);
                        break;
                    }
                }
            }

            return View("PopupArticleTypes", model);
        }

        protected override void OnList(ArticleTypeListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);

            model.Items = NewsService.FindAllArticleType();

            model.CanNewArticleType = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "ArticleType_New" });
        }

        protected override IViewFilter<ArticleType> BindFilter()
        {
            var filter = new ArticleTypeFilter();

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

        protected IList<ListAction> GetMetadataButtonActions(string articleTypeId)
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDeleteSchemasInType", this.Resource("Core, Remove"), this.Resource("Core, RemoveSchemaAlert"),new {articleTypeId = articleTypeId})
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }
        
        protected override IList<RelatedAction> GetListRightTabs(ArticleTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(ArticleTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override ArticleType LoadItem(ArticleTypeFormViewModel model)
        {
            return NewsService.GetArticleType(model.Id);
        }

        protected override void LoadFormModelData(ArticleTypeFormViewModel model)
        {
            // Cargamos el workflow asociado al tipo, puede ser propio, heredado o no tener
            Workflow associatedWorkflow = null;

            if (model.IsNew())
            {
                associatedWorkflow = model.Item.AssociatedWorkflow;
            }
            else
            {
                if (model.Item.Parent != null && model.Item.Parent.AssociatedWorkflow != null)
                {
                    associatedWorkflow = model.Item.Parent.AssociatedWorkflow;
                }
            }

            var allWorkflows = WorkflowService.FindAllWorkflowsAvailableWorkflowsByEntity("article");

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

            model.Cultures = GlobalSettings.Current.AvailableCultures;

            var allTemplates = TemplateService.FindAllTemplatesByEntityAndType(TemplateEntity.Article, TemplateType.Content).OrderBy(x => x.Name);
            model.DefaultTemplate = TemplateService.GetDefaultTemplateByEntityAndType(TemplateEntity.Article,TemplateType.Content);

            model.ShowTemplate = model.Item.NoInheritTemplate ? model.Item.Template : model.Item.AssociatedTemplate;
            model.AllTemplates = new SelectList(allTemplates, "Id", "Name", model.ShowTemplate == null ? model.DefaultTemplate==null ? Guid.Empty : model.DefaultTemplate.Id : model.ShowTemplate.Id);
            model.TemplateMode = model.Item.Template != null ? TemplateMode.OwnTemplate : TemplateMode.InheritTemplate;

            var allSummaryMailingTemplates = TemplateService.FindAllTemplatesByEntityAndType(TemplateEntity.Article, TemplateType.MailingSummary).OrderBy(x=>x.Name);
            model.DefaultMailingSummaryTemplate = TemplateService.GetDefaultTemplateByEntityAndType(TemplateEntity.Article, TemplateType.MailingSummary);

            model.ShowMailingSummaryTemplate = model.Item.NoInheritMailingSummaryTemplate ? model.Item.MailingSummaryTemplate : model.Item.AssociatedMailingSummaryTemplate;
            model.AllMailingSummaryTemplates = new SelectList(allSummaryMailingTemplates, "Id", "Name", model.ShowMailingSummaryTemplate == null ? model.DefaultMailingSummaryTemplate == null ? Guid.Empty : model.DefaultMailingSummaryTemplate.Id : model.ShowMailingSummaryTemplate.Id);
            model.MailingSummaryTemplateMode = model.Item.MailingSummaryTemplate != null ? TemplateMode.OwnTemplate : TemplateMode.InheritTemplate;

            var allListMailingTemplates = TemplateService.FindAllTemplatesByEntityAndType(TemplateEntity.Article, TemplateType.ListSummary).OrderBy(x => x.Name);
            model.DefaultListSummaryTemplate = TemplateService.GetDefaultTemplateByEntityAndType(TemplateEntity.Article, TemplateType.ListSummary);

            model.ShowListSummaryTemplate = model.Item.NoInheritListSummaryTemplate ? model.Item.ListSummaryTemplate : model.Item.AssociatedListSummaryTemplate;
            model.AllListSummaryTemplates = new SelectList(allListMailingTemplates, "Id", "Name", model.ShowListSummaryTemplate == null ? model.DefaultListSummaryTemplate == null ? Guid.Empty : model.DefaultListSummaryTemplate.Id : model.ShowListSummaryTemplate.Id);
            model.ListSummaryTemplateMode = model.Item.ListSummaryTemplate != null ? TemplateMode.OwnTemplate : TemplateMode.InheritTemplate;

        }

        protected override void OnNew(ArticleTypeFormViewModel model)
        {
            model.Item.Code = NewsService.GenerateArticleTypeCode();
        }

        protected override void OnEdit(ArticleTypeFormViewModel model)
        {

        }

        protected override void OnSave(ArticleTypeFormViewModel model, ArticleType item)
        {
            var image = model.Image;

            if (image != null)
            {
                // Borramos foto antigua
                if (item.Image.HasValue && item.Image != Guid.Empty && item.Image.ToString() != ArticleType.DefaultArticleTypeImageId)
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


            NewsService.SaveArticleType(item);

            if (item.Code != ArticleType.RootCode)
            {
                var rootArticleType = NewsService.GetArticleType(ArticleType.RootCode);

                rootArticleType.AddChildren(item);

                NewsService.SaveArticleType(rootArticleType);
            }
        }

        protected override void OnDelete(ArticleTypeFormViewModel model, ArticleType item)
        {
            try
            {
                NewsService.DeleteArticleType(item);

                TempData[MessageType.Success] = "Tipos de noticias borrados con éxito";
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override void OnShow(ArticleTypeFormViewModel model)
        {
        }

        protected override IList<ListAction> GetFormActions(ArticleTypeFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "ArticleType_Edit" }))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                    actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
                }
            }

            return actions;
        }

        protected override ListAction GetCancelAction(ArticleTypeFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { });
        }

        protected override IList<RelatedAction> GetFormRightTabs(ArticleTypeFormViewModel model)
        {
            return new List<RelatedAction>
                                       {
                                           new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("ListSchemas","ArticleTypes",new {Id=model.Item.Id}), new {Class="tabgrande"},string.Empty)
                                          
                                      };
        }

        protected IList<RelatedAction> GetMetadataFormRightTabs(ArticleTypeFormViewModel model)
        {
            return new List<RelatedAction>
                                       {
                                           new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("List","Schemas",new {Id=model.Item.Id}), new {Class="tabgrande selected"},string.Empty)
                                      };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(ArticleTypeFormViewModel model)
        {
            return new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","ArticleTypes",new {Id=model.Item.Id}), new {Class="tabgrande selected"},string.Empty)
                                      };
        }

        protected IList<RelatedAction> GetMetadataFormLeftTabs(ArticleTypeFormViewModel model)
        {
            return new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","ArticleTypes",new {Id=model.Item.Id}), new {Class="tabgrande"},string.Empty)
                                      };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(ArticleTypeFormViewModel model)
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

        protected override PageInfo GetPageInfo(ArticleTypeFormViewModel model)
        {
            var title = model.Item.Name == null ? string.Empty : model.Item.Name.SingleString;

            return new PageInfo
            {
                Title = model.IsNew()
                                   ? string.Format("{0} : {1}", this.Resource("News, ArticleType"), this.Resource("Core, New"))
                                   : this.Resource("News, ArticleType") + "," + model.Item.Name.SingleString,
                Header = this.Resource("News, ArticleType") + ": ",
                SubHeader = title
            };
        }

        [RequiresPermission("View")]
        public ActionResult SaveSchemas(ArticleTypeFormViewModel model, string hSelectedSchemasIds)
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
                                NewsService.SaveArticleType((ArticleType)childrenType);
                            }
                        }
                    }
                }

                NewsService.SaveArticleType(model.Item);
            }

            return RedirectToAction("ListSchemas", model);
        }


        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDeleteSchemasInType(Guid articleTypeId)
        {
            var articleType = NewsService.GetArticleType(articleTypeId);

            var schemasToDelete = new List<Schema>();

            schemasToDelete.BindCheckBoxList("ids_check", this.ValueProvider, x => this.CustomFieldService.GetSchema(x), this);

            foreach (var schema in schemasToDelete)
            {
                articleType.RemoveSchema(schema);
            }

            NewsService.SaveArticleType(articleType);

            TempData["success"] = this.Resource("Messages, SchemaDeleted");

            return RedirectToAction("ListSchemas", new { Id = articleTypeId });
        }


        protected override bool OnMultipleDelete(ArticleTypeListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    this.NewsService.DeleteArticleType(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }



        protected override ActionResult GetListResult(ArticleTypeListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id", "Reference", "Reason" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Id", "Reference", "Reason" };

                return new XmlResult<ArticleType>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")}
                                         };

                return new PdfResult(model.Items, "Listado de tipos de noticias", properties);
            }
            else if(model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Core, articleTypes"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        /// <summary>
        /// Comprueba si el código del tipo existe en la BD y no es el del tipo q se esta editando
        /// </summary>
        /// <param name="code">Código del tipo a comprobar</param>
        /// <param name="oldCode">Código del tipo que se esta editando</param>
        /// <returns>Resultado de la acción.</returns>
        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, string oldCode)
        {
            // Si el usuario editado ya tenía ese código, no hay problema.
            if (!string.IsNullOrEmpty(oldCode))
            {
                if (code == oldCode)
                {
                    return Json(true);
                }
            }

            var articleType = NewsService.FindAllArticleTypeByCode(code);

            return Json(articleType.Count == 0);
        }

        /// <summary>
        /// Acción para mostrar la pestaña de esquemas de metadatos
        /// </summary>
        [RequiresPermission("View")]
        public ActionResult ListSchemas(ArticleTypeFormViewModel model, ListInfo listInfo)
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


        [RequiresPermission("Edit")]
        public ActionResult DeleteArticleTypeImage(Guid id)
        {
            var articleType = NewsService.GetArticleType(id);

            if (articleType.Image.HasValue && articleType.Image != Guid.Empty)
            {
                ImageHelper.DeleteImage(articleType.Image.Value, FileRepository.ImageTypeRepository);
                articleType.Image = null;
                NewsService.SaveArticleType(articleType);
            }

            return Json(true);
        }
    }
}
