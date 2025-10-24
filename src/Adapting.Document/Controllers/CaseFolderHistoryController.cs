namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Workflow;
    using Domain;
    using Models;
    using MvcContrib.Pagination;
    using NHibernate;
    using Services;
    using Workflow;

    [ManagesEntity("CaseFolder")]
    [Area("Document")]
    public class CaseFolderHistoryController : CommonController<CaseFolder, Guid, CaseFolderHistoryListViewModel, CaseFolderHistoryFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IContentService ContentsService { get; set; }
        public IUserService UserService { get; set; }
        public IAuditService AuditService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IDocumentSettings DocumentSettings { get; set; }

        protected override void OnList(CaseFolderHistoryListViewModel model)
        {
            
        }

        protected override IViewFilter<CaseFolder> BindFilter()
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

        protected override IList<RelatedActionsGroup> GetListRelatedActions(CaseFolderHistoryListViewModel model)
        {
           return new List<RelatedActionsGroup>();
        }

        protected override IList<RelatedAction> GetListRightTabs(CaseFolderHistoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(CaseFolderHistoryListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override CaseFolder LoadItem(CaseFolderHistoryFormViewModel model)
        {
            CaseFolder caseFolder;

            if (!string.IsNullOrEmpty(model.CaseFolderCode) && model.CaseFolderCode != Guid.Empty.ToString())
            {
                caseFolder = this.DocumentService.GetCaseFolder(model.CaseFolderCode);
                if (caseFolder != null)
                {
                    model.Id = caseFolder.Id;
                }
            }
            else
            {
                caseFolder = this.DocumentService.GetCaseFolder(model.Id);
            }

            return caseFolder;
        }

        protected override void LoadFormModelData(CaseFolderHistoryFormViewModel model)
        {
            CaseFolder caseFolder = this.DocumentService.GetCaseFolder(model.Id);
            var items = AuditService.FindAllEventLogEntriesQueryOver().Where(x => x.TargetId == model.Id);
            model.Events = OrderAndPaginationItems(items);
        }

        protected override void OnNew(CaseFolderHistoryFormViewModel model)
        {
            
        }

        protected override void OnEdit(CaseFolderHistoryFormViewModel model)
        {
        
        }

        protected override void OnSave(CaseFolderHistoryFormViewModel model, CaseFolder item)
        {
          
        }

        protected override void OnDelete(CaseFolderHistoryFormViewModel model, CaseFolder item)
        {
            
        }

        protected override void OnShow(CaseFolderHistoryFormViewModel model)
        {
            // Si el workflow esta habilitado            
            var result = this.ValueProvider.GetValue("transition");

            if (DocumentSettings.HasCaseFolderWorkflow && result != null)
            {
                // Si ha fallado la ejecución de una transición por no cumplir una guarda, muestro el mensaje
                var workflowContext = new WorkflowContextBase(model.Item.WorkflowState, result.AttemptedValue, HttpContext.User)
                    {
                        Content = model.Item
                    };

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
        }

        protected override IList<ListAction> GetFormActions(CaseFolderHistoryFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(CaseFolderHistoryFormViewModel model)
        {
            return new ListAction(string.Empty, string.Empty);
        }

        protected override IList<RelatedAction> GetFormRightTabs(CaseFolderHistoryFormViewModel model)
        {
            return CaseFoldersController.GetCaseFolderFormRightTabs(this, model.Item, DocumentTabs.History);
        }

        protected override IList<RelatedAction> GetFormLeftTabs(CaseFolderHistoryFormViewModel model)
        {
            var showTabMetadata = CustomFieldService.SomeSchemaAvailable(model.Item.EntityType);

            return CaseFoldersController.GetLeftTabs(this, model.Item, showTabMetadata);
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(CaseFolderHistoryFormViewModel model)
        {
            return CaseFoldersController.GetCaseFolderCommonOperations(this, model.Item);
        }

        protected override PageInfo GetPageInfo(CaseFolderHistoryFormViewModel model)
        {
            return new PageInfo
                    {
                        Title = this.Resource("Document, CaseFolder") + "," + model.Item.Name,
                    };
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
