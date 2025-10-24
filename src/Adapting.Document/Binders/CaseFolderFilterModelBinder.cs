namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Core.Workflow;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Services;

    public class CaseFolderFilterModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public ISiteService SiteService { get; set; }

        public IWorkflowService WorkflowService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(CaseFolderFilter).Name;

            var filter = bindingContext.Model as CaseFolderFilter ?? new CaseFolderFilter();

            // Si exite un filtro en sesión, lo precargamos            
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<CaseFolderFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.Author = sessionFilter.Author;
                filter.MinimumCreationDate = sessionFilter.MinimumCreationDate;
                filter.MaximumCreationDate = sessionFilter.MaximumCreationDate;
                filter.MinimumModificationDate = sessionFilter.MinimumModificationDate;
                filter.MaximumModificationDate = sessionFilter.MaximumModificationDate;
                filter.IsArchived = sessionFilter.IsArchived;
                filter.Parent = sessionFilter.Parent;
                filter.CaseFolderType = sessionFilter.CaseFolderType;
                filter.CaseFolderState = sessionFilter.CaseFolderState;
                filter.Workflow = sessionFilter.Workflow;
                filter.IncludeSubfolders = sessionFilter.IncludeSubfolders;
                filter.IsCompleted = sessionFilter.IsCompleted;
                filter.CaseFolderTypeContain = sessionFilter.CaseFolderTypeContain;
                filter.TrdVersionId = sessionFilter.TrdVersionId;
                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.CaseFolderTypeContain = helper.BindText("CaseFolderTypeContain");

            filter.Author = helper.BindText("author");
            filter.MinimumCreationDate = helper.BindNullableDateTime("minimumCreationDate");
            filter.MaximumCreationDate = helper.BindNullableDateTime("maximumCreationDate");
            filter.MinimumModificationDate = helper.BindNullableDateTime("minimumModificationDate");
            filter.MaximumModificationDate = helper.BindNullableDateTime("maximumModificationDate");
            filter.CaseFolderType = helper.BindEntityByGuidOrString("hCaseFolderTypeId", x => DocumentService.GetCaseFolderType(x), x => DocumentService.GetCaseFolderType(x));
            filter.CaseFolderTypeString = helper.BindText("hCaseFolderTypeId");
            filter.Parent = helper.BindEntityByGuidOrString("hFolderId", x => DocumentService.GetFolder(x), x => DocumentService.GetFolder(x));
            
            filter.IncludeSubfolders = helper.BindBool("includeSubfolders");
            filter.IncludeRemoved = helper.BindBool("includeRemoved");

            filter.CaseFolderState = helper.BindText("workflowState");
            filter.Workflow = helper.BindEntityByGuidOrString("workflow", x => WorkflowService.GetWorkflow(x), x => WorkflowService.GetWorkflow(x));
            
            var archived = helper.BindText("isArchived");

            if (string.IsNullOrEmpty(archived))
            {
                filter.IsArchived = null;
            }
            else
            {
                bool isArchived;
                bool.TryParse(archived, out isArchived);
                filter.IsArchived = isArchived;
            }

            var closed = helper.BindText("isClosed");

            if (string.IsNullOrEmpty(closed))
            {
                filter.IsClosed = null;
            }
            else
            {
                bool isClosed;
                bool.TryParse(closed, out isClosed);
                filter.IsClosed = isClosed;
            }

            var completed = helper.BindText("isCompleted");

            if (string.IsNullOrEmpty(completed))
            {
                filter.IsCompleted = null;
            }
            else
            {
                bool isCompleted;
                bool.TryParse(completed, out isCompleted);
                filter.IsCompleted = isCompleted;
            }

            filter.TrdVersionId = helper.BindText("listTrd");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(CaseFolderFilter));
        }
    }
}
