namespace Adapting.Document.Controllers
{
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Common.Util;
    using Core.Workflow;
    using Helpers;
    using Models;
    using Services;
    using Domain;
    using Domain.Compress;

    [ManagesEntity("Document")]
    [Area("Document")]
    public class DocumentRelationsController : CommonController<ContentRelation, int, DocumentRelationListViewModel>
    {
        public IContentService ContentService { get; set; }
        public IDocumentService DocumentService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IDocumentSettings DocumentSettings { get; set; }

        public ICompressService CompressService { get; set; }
        protected override void OnList(DocumentRelationListViewModel model)
        {
            model.ListInfo.SetDefaults("DateCreated", true);

            model.Item = BindDocumentSource();

            // Compruebo si tengo permiso para ver el documento que contiene el listado de relaciones
            bool hasAccess = AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(), this.User, model.Item, out bool IsAuthor);

            if (!hasAccess && IsAuthor)
            {
                AuditService.RegisterAccessDenied(this.User, model.Item, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent_User"));
            }
            else if (!hasAccess)
            {
                AuditService.RegisterAccessDenied(this.User, model.Item, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            var relations = DocumentService.GetRelationsQueryOver(model.Item).List();

            var relatedDocuments = relations.Where(x=>x.Target!=null&& !x.Target.IsRemoved&& x.Relationinactive ==false ).Select(x=> x.Target).Cast<Document>().ToList();
            var relatedDocumentsCompress = relations.Where(x => x.Relationinactive == true).ToList();

            model.RelatedDocuments = relatedDocuments.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending).ToList();

            model.GridItems = new List<DocumentRelationGridItem>();
            
            foreach (var document in model.RelatedDocuments)
            {
                var documentrelation = new DocumentRelationGridItem
                {
                                               Document = document,
                                               IsBidirecctional =
                                                   ContentService.HasBidirectionalRelation(document, model.Item),
                                               RelationType = ContentService.GetRelationType(model.Item, document)
                };
                model.GridItems.Add(documentrelation);
            }
            foreach (var RelationDocumentCompress in relatedDocumentsCompress )
            {
                var documentrelation = new DocumentRelationGridItem
                {
                    DocumentCompressed = CompressService.GetDocumentCompressed(RelationDocumentCompress.Code),
                    IsBidirecctional = false,
                    RelationType = null,
                    Relationinactive =RelationDocumentCompress .Relationinactive
                };
                model.GridItems.Add(documentrelation);

            }
            //TODO: Esto se hace para que no falle y se pueda mostrar un listado de documentos relacionados.
            model.Items = ContentService.FindAllContentRelations(model.Item);
            model.ListInfo.SortColumn = "Position";

            // Si el workflow esta habilitado            
            var result = ValueProvider.GetValue("transition");

            if (DocumentSettings.HasDocumentWorkflow && result != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var workflowContext = new WorkflowContextBase
                {
                    User = HttpContext.User,
                    Content = model.Item
                };

                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Item, workflowContext);

                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }


            model.CanChangeDocumentTypeOnHolder = DocumentSettings.ChangeDocTypeOnHolder;
        }

        /// <summary>
        /// Obtiene el documento origen, a partir de este se obtendrán las relaciones
        /// </summary>
        /// <returns></returns>
        private Document BindDocumentSource()
        {
            var source = new Document();

            var resultDocumentId = ValueProvider.GetValue("itemId");

            if (resultDocumentId != null)
            {
                if (resultDocumentId.AttemptedValue.IsGuid())
                {
                    source = DocumentService.GetDocument(new Guid(resultDocumentId.AttemptedValue));
                }
                else
                {
                    var resultVersion = ValueProvider.GetValue("version");

                    if (resultVersion == null)
                    {
                        source = DocumentService.GetActiveDocumentVersionByCode(resultDocumentId.AttemptedValue);
                    }
                    else
                    {
                        source = !string.IsNullOrEmpty(resultVersion.AttemptedValue)
                                     ? DocumentService.GetDocumentByCodeAndVersion(resultDocumentId.AttemptedValue, resultVersion.AttemptedValue)
                                     : DocumentService.GetActiveDocumentVersionByCode(resultDocumentId.AttemptedValue);
                    }
                }
            }

            return source;
        }

        protected override IViewFilter<ContentRelation> BindFilter()
        {
            var filter = new DocumentRelationFilter();

            UpdateModel(filter);

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {                           
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Document, AlertDeleteRelations"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(DocumentRelationListViewModel model)
        {
            return DocumentsController.GetDocumentCommonOperations(this, model.Item, this.HttpContext.User.Identity.Name);

        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {

            var doc = BindDocumentSource();

            var relations = new List<Document>();

            relations.BindCheckBoxList("ids_check", ValueProvider, x => DocumentService.GetDocument(x), this);

            if (doc.Folder != null && doc.Folder.IsClosed)
            {
                TempData[MessageType.Error] = this.Resource("Document, ClosedFolder");
            }
            else
            {
                foreach (var relation in relations)
                {
                    ContentService.DeleteContentRelation(doc.Id, relation.Id);

                    // TODO :: parametrizar si borrar o no la relación inversa (de momento no se borra)
                    this.ContentService.DeleteContentRelation(relation.Id, doc.Id);

                    // Comprobamos si el documento tiene más relaciones
                    if (ContentService.FindAllContentRelations(doc).Count() == 0)
                    {
                        doc.HasRelations = false;
                        DocumentService.SaveDocument(doc, false);
                    }
                }
                TempData[MessageType.Success] = this.Resource("Messages, RelationsDeleted");
            }

            return RedirectToAction("List", new { itemId = doc.Code, version = doc.VersionLabel });
        }

        public ActionResult New()
        {
            return View("");
        }


        [ActionName("Save"), AcceptVerbs("POST")]
        [RequiresPermission("Edit")]
        [IsVisible]
        [ValidateAntiForgeryToken]
        public ActionResult Save(DocumentRelationFormViewModel model)
        {
            model.Validate(this);

            // Controlamos que un documento no se pueda relacionar con él mismo
            if (model.Targets.Contains((Document)model.Item.Source))
            {
                model.Targets.Remove((Document)model.Item.Source);
            }

            var relationTypeGroup = GetRelationTypeGroup(this.Request.Params["relationTypeGroup"]);

            if (ModelState.IsValid && relationTypeGroup != null)
            {
                foreach (var target in model.Targets)
                {
                    var relation = new ContentRelation { Target = target, Source = model.Item.Source, RelationType = relationTypeGroup.RelationTypeForSourceContent};

                    OnSave(model, relation);
                }

                if (model.Targets.Any()) TempData[MessageType.Success] = this.Resource("Document, NewRelationMessage", this.Resource("Document, Documents").ToLower());

                SetHasRelationsProperty(model.Item.Source as Document);

                if (model.Bidirectional || relationTypeGroup.RelationTypeIdForTargetContent != null)
                {
                    foreach (var target in model.Targets)
                    {
                        var oppositeRelation = new ContentRelation { Source = target, Target = model.Item.Source, RelationType = relationTypeGroup.RelationTypeIdForTargetContent };

                        OnSave(model, oppositeRelation);

                        SetHasRelationsProperty(target);
                    }
                }
            }
            else
            {
                TempData[MessageType.Error] = this.Resource("Messages, WrongDatas");
            }

            return RedirectToAction("List", model.GetFormRouteValues());
        }

        // Actualiza el document indicando que tiene relacines
        private void SetHasRelationsProperty(Document document)
        {
            if (document != null && !document.HasRelations)
            {
                document.HasRelations = true;
                DocumentService.SaveDocument(document,false);
            }
        }

        private RelationTypeGroup GetRelationTypeGroup(string idGroup)
        {
            Guid id;
            if (Guid.TryParse(idGroup, out id))
            {
                return ContentService.FindAllRelationsTypesGroup().SingleOrDefault(x => x.Id == id);
            }
            return new RelationTypeGroup();
        }

        private void OnSave(DocumentRelationFormViewModel model, ContentRelation item)
        {
            // Si la relación ya existía no la duplico
            if (ContentService.FindAllContentRelations(item.Source).Where(x => x.Target == item.Target).Count() == 0)
            {
                ContentService.SaveContentRelation(item);
            }
        }

        /// <summary>
        /// Establece las pestañas de la izquierda de un listado
        /// </summary>
        protected override IList<RelatedAction> GetListLeftTabs(DocumentRelationListViewModel model)
        {
            var showTabMetadata = CustomFieldService.SomeSchemaAvailable(model.Item.EntityType);

            return DocumentsController.GetLeftTabs(this, model.Item, showTabMetadata);
        }

        protected override IList<RelatedAction> GetListRightTabs(DocumentRelationListViewModel model)
        {
            return DocumentsController.GetDocumentFormRightTabs(this,model.Item, DocumentTabs.Relations);
        }

        protected override PageInfo GetListPageInfo(DocumentRelationListViewModel model)
        {
            var title = model.Item.Title == null ? "" : model.Item.Title.SingleString;
            return new PageInfo
                       {
                           Title = this.Resource("Document, Document") + ", " + this.Resource("Core, Show") + " " + title,
                           Crumbs = new List<ListAction>
                                        {
                                            new ListAction(this.Resource("Document, Documents"),model.Item.Parent != null
                                                                   ? (model.Item.Parent.GetType() == typeof (Folder)? "Explore": "CaseFolderExplore"):"Explore",
                                                           new
                                                               {
                                                                   Controller = "Browser",
                                                                   Id =
                                                               model.Item.Parent != null
                                                                   ? model.Item.Parent.Id
                                                                   : Guid.Empty})
                                        }
                       };
        }
    }
}
