namespace Adapting.Document.Controllers
{
    using Adapting.Common.Exceptions;
    using Adapting.Core.Workflow;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Domain;
    using Helpers;
    using Models;
    using Services;
    using System;

    [ManagesEntity("CaseFolder")]
    [Area("Document")]
    public class CaseFolderRelationsController : CommonController<ContentRelation, int, CaseFolderRelationListViewModel, CaseFolderRelationFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IContentService ContentService { get; set; }
        public IDocumentSettings DocumentSettings { get; set; }
        public IWorkflowService WorkflowService { get; set; }

        protected override void OnList(CaseFolderRelationListViewModel model)
        {

            UpdateModel(model);

            model.ListInfo.SetDefaults("DateCreated", true);

            if (!AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(), User, model.Item))
            {
                AuditService.RegisterAccessDenied(this.User, model.Item, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            var relations = DocumentService.GetRelationsQueryOver(model.Item).List();

            var relatedCasefolders = relations.Where(x => !x.Target.IsRemoved).Select(x => x.Target).Cast<CaseFolder>().ToList();

            model.RelatedCaseFolders = relatedCasefolders.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending).ToList();

            model.GridItems = new List<CaseFolderRelationGridItem>();

            this.ShowGuardMessageIfRequired(model);

            foreach (var caseFolder in model.RelatedCaseFolders)
            {
                var caseFolderRelation = new CaseFolderRelationGridItem
                {
                    CaseFolder = caseFolder,
                    IsBidirecctional = ContentService.HasBidirectionalRelation(caseFolder, model.Item),
                    RelationType = ContentService.GetRelationType(model.Item, caseFolder)
                };
                model.GridItems.Add(caseFolderRelation);
            }

            //TODO: Esto se hace para que no falle y se pueda mostrar un listado de documentos relacionados.
            model.Items = ContentService.FindAllContentRelations(model.Item);
            model.ListInfo.SortColumn = "Position";
        }

        protected override IViewFilter<ContentRelation> BindFilter()
        {
            return  null;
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

        protected override IList<RelatedActionsGroup> GetListRelatedActions(CaseFolderRelationListViewModel model)
        {

            return CaseFoldersController.GetCaseFolderCommonOperations(this, model.Item);
        }

        protected override IList<RelatedAction> GetListRightTabs(CaseFolderRelationListViewModel model)
        {
            return CaseFoldersController.GetCaseFolderFormRightTabs(this, model.Item, DocumentTabs.Relations);
        }

        protected override IList<RelatedAction> GetListLeftTabs(CaseFolderRelationListViewModel model)
        {
            var showTabMetadata = CustomFieldService.SomeSchemaAvailable(model.Item.EntityType);

            return CaseFoldersController.GetLeftTabs(this, model.Item, showTabMetadata);
        }

        protected override ContentRelation LoadItem(CaseFolderRelationFormViewModel model)
        {
            return null;
        }

        protected override void LoadFormModelData(CaseFolderRelationFormViewModel model)
        {
            
        }

        protected override void OnNew(CaseFolderRelationFormViewModel model)
        {
            
        }

        protected override void OnEdit(CaseFolderRelationFormViewModel model)
        {
            
        }

        protected override void OnSave(CaseFolderRelationFormViewModel model, ContentRelation item)
        {
            if (model.Targets.Contains((CaseFolder)model.Item.Source))
            {
                model.Targets.Remove((CaseFolder)model.Item.Source);
            }

            var relationTypeGroup = GetRelationTypeGroup(this.Request.Params["relationTypeGroup"]);

            if(relationTypeGroup != null)
            {
                foreach (var target in model.Targets)
                {
                    var relation = new ContentRelation { Target = target, Source = model.Item.Source, RelationType = relationTypeGroup.RelationTypeForSourceContent };

                    // Si la relación ya existía no la duplico
                    if (!ContentService.FindAllContentRelations(relation.Source).Any(x => x.Target == relation.Target))
                    {
                        ContentService.SaveContentRelation(relation);
                    }
                }

                SetHasRelationsProperty(model.Item.Source as CaseFolder);

                if (model.Targets.Any()) TempData[MessageType.Success] = this.Resource("Document, NewRelationMessage", this.Resource("Document, CaseFolders").ToLower());

                if (model.Bidirectional || relationTypeGroup.RelationTypeIdForTargetContent != null)
                {
                    foreach (var target in model.Targets)
                    {
                        var oppositeRelation = new ContentRelation { Source = target, Target = model.Item.Source, RelationType = relationTypeGroup.RelationTypeIdForTargetContent };

                        if (!ContentService.FindAllContentRelations(oppositeRelation.Source).Any(x => x.Target == oppositeRelation.Target))
                        {
                            ContentService.SaveContentRelation(oppositeRelation);
                        }

                        SetHasRelationsProperty(target);
                    }
                }
            }            
        }

        private void SetHasRelationsProperty(CaseFolder caseFolder)
        {
            if (caseFolder != null && !caseFolder.HasRelations)
            {
                caseFolder.HasRelations = true;
                DocumentService.UpdateCaseFolder(caseFolder);
            }
        }

        protected override void OnDelete(CaseFolderRelationFormViewModel model, ContentRelation item)
        {
            
        }

        protected override void OnShow(CaseFolderRelationFormViewModel model)
        {
            
        }

        private void ShowGuardMessageIfRequired(CaseFolderRelationListViewModel model)
        {
            // Si el workflow esta habilitado            
            var result = this.ValueProvider.GetValue("transition");

            
            if (this.DocumentSettings.HasCaseFolderWorkflow && result != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var transitionInfo = this.WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Item, null);

                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    this.TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }
        }

        protected override IList<ListAction> GetFormActions(CaseFolderRelationFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(CaseFolderRelationFormViewModel model)
        {
            return new ListAction(this.Resource("Core, Cancel"),"List");
        }

        protected override IList<RelatedAction> GetFormRightTabs(CaseFolderRelationFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(CaseFolderRelationFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(CaseFolderRelationFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }
        
        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete(CaseFolderRelationListViewModel model)
        {
            var relations = new List<CaseFolder>();

            relations.BindCheckBoxList("ids_check", this.ValueProvider, x => this.DocumentService.GetCaseFolder(x), this);

            foreach (var relation in relations)
            {
                ContentService.DeleteContentRelation(model.Item.Id, relation.Id);
                ContentService.DeleteContentRelation(relation.Id, model.Item.Id);

                // TODO :: parametrizar si borrar o no la relación inversa (de momento no se borra)
              
                // Comprobamos si el expediente tiene más relaciones
                if (ContentService.FindAllContentRelations(model.Item).Count == 0)
                {
                    model.Item.HasRelations = false;
                    DocumentService.UpdateCaseFolder(model.Item);
                }
            }

            TempData["success"] = this.Resource("Messages, RelationsDeleted");

            return RedirectToAction("List", new { caseFolderId = model.Item.Id });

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
    }
}
