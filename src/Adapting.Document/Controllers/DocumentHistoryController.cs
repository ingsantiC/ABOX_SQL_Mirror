namespace Adapting.Document.Controllers
{
    using System.Linq;
    using Common.Interfaces;
    using Common.Util;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Models;
    using Core.Workflow;
    using Models;
    using System;
    using System.Collections.Generic;
    using Core.Web.Controllers;
    using Domain;
    using Services;
    using Common.Attributes;
    using Core.Web.ActionFilters;
    using Core.Web.Extensions;
    using MvcContrib.Pagination;
    using NHibernate;

    [ManagesEntity("Document")]
    [Area("Document")]
    public class DocumentHistoryController : CommonController<Document, Guid, DocumentHistoryListViewModel, DocumentHistoryFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IContentService ContentsService { get; set; }
        public IUserService UserService { get; set; }
        public IAuditService AuditService { get; set; }
        public IDocumentSettings DocumentSettings { get; set; }
        public IWorkflowService WorkflowService { get; set; }

        protected override void OnList(DocumentHistoryListViewModel model)
        {

        }

        protected override IViewFilter<Document> BindFilter()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedActionsGroup> GetListRelatedActions(DocumentHistoryListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListRightTabs(DocumentHistoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(DocumentHistoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Document LoadItem(DocumentHistoryFormViewModel model)
        {
            Document document;

            if (!string.IsNullOrEmpty(model.DocumentCode))
            {
                document = string.IsNullOrEmpty(model.DocumentVersion) ? DocumentService.GetActiveDocumentVersionByCode(model.DocumentCode) : DocumentService.GetDocumentByCodeAndVersion(model.DocumentCode, model.DocumentVersion);
                model.Id = document.Id;
            }
            else
            {
                document = DocumentService.GetDocument(model.Id);
            }

            return document;
        }

        protected override void LoadFormModelData(DocumentHistoryFormViewModel model)
        {
            Document document = DocumentService.GetDocument(model.Id);
            var items = AuditService.FindAllEventLogEntriesQueryOver().Where(x => x.TargetId == model.Id);
            model.Events = OrderAndPaginationItems(items);
        }

        protected override void OnNew(DocumentHistoryFormViewModel model)
        {

        }

        protected override void OnEdit(DocumentHistoryFormViewModel model)
        {

        }

        protected override void OnSave(DocumentHistoryFormViewModel model, Document item)
        {

        }

        protected override void OnDelete(DocumentHistoryFormViewModel model, Document item)
        {

        }

        protected override void OnShow(DocumentHistoryFormViewModel model)
        {
            // Si el workflow esta habilitado            
            var result = this.ValueProvider.GetValue("transition");

            if (DocumentSettings.HasDocumentWorkflow && result != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var workflowContext = new WorkflowContextBase(model.Item.WorkflowState, result.AttemptedValue, HttpContext);

                var transitionInfo = WorkflowService.GetTransitionWithCheckedGuard(result.AttemptedValue, model.Item, workflowContext);

                if (transitionInfo != null && transitionInfo.GuardFails)
                {
                    TempData[MessageType.Info] = transitionInfo.GuardFailMessage;
                }
            }

            if (model.Events != null && model.Events.Count() > 0)
            {
                model.Events = model.Events;
            }

            model.CanChangeDocumentTypeOnHolder = DocumentSettings.ChangeDocTypeOnHolder;
        }

        protected override IList<ListAction> GetFormActions(DocumentHistoryFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(DocumentHistoryFormViewModel model)
        {
            return new ListAction(string.Empty, string.Empty);
        }

        protected override IList<RelatedAction> GetFormRightTabs(DocumentHistoryFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>();

            foreach (var action in DocumentsController.GetDocumentFormRightTabs(this, model.Item, DocumentTabs.History))
            {
                relatedActions.Add(action);
            }

            return relatedActions;
        }

        protected override IList<RelatedAction> GetFormLeftTabs(DocumentHistoryFormViewModel model)
        {
            var showTabMetadata = CustomFieldService.SomeSchemaAvailable(model.Item.EntityType);

            return DocumentsController.GetLeftTabs(this, model.Item, showTabMetadata);
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(DocumentHistoryFormViewModel model)
        {
            return DocumentsController.GetDocumentCommonOperations(this, model.Item, this.HttpContext.User.Identity.Name);
        }


        protected override PageInfo GetPageInfo(DocumentHistoryFormViewModel model)
        {
            var pageInfo = new PageInfo
            {
                Title = this.Resource("Document, Document") + "," + model.Item.Title.ToString(),
                Crumbs = new List<ListAction>
                                {
                                    new ListAction(this.Resource("Document, Documents"), "Explore",
                                                   new {Controller = "Browser",Id=model.Item.Parent.Id})
                                }
            };

            return pageInfo;
        }

        internal IPagination<EventLog> OrderAndPaginationItems(IQueryOver<EventLog, EventLog> items)
        {
            if (items != null)
            {
                items = items.OrderBy("Date", true);

                return items.AsPagination(0, 2000, 2000);
            }

            return new List<EventLog>().AsPagination(0);
        }
    }
}
