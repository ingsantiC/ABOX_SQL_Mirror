namespace Adapting.Document.Binders
{
    using System;
    using System.Linq;
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Core.Workflow;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Services;

    public class DocumentFilterModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }

        public IWorkflowService WorkflowService { get; set; }

        public ISiteService SiteService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(DocumentFilter));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(DocumentFilter).Name;

            var filter = bindingContext.Model as DocumentFilter ?? new DocumentFilter();

            // Si exite un filtro en sesión, lo precargamos
            if (SiteService.ApplySessionFilter(controllerContext, session.HasValue(sessionFilterName)))
            {
                var sessionFilter = session.GetValue<DocumentFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.DocumentType = sessionFilter.DocumentType;
                filter.AllStates = sessionFilter.AllStates;
                filter.ModeAll = sessionFilter.ModeAll;
                filter.State = sessionFilter.State;
                filter.IsArchived = sessionFilter.IsArchived;
                filter.Workflow = sessionFilter.Workflow;
                filter.Author = sessionFilter.Author;
                filter.IsNovelty = sessionFilter.IsNovelty;
                filter.MinimumCreationDate = sessionFilter.MinimumCreationDate;
                filter.MaximumCreationDate = sessionFilter.MaximumCreationDate;
                filter.MinimumModificationDate = sessionFilter.MinimumModificationDate;
                filter.MaximumModificationDate = sessionFilter.MaximumModificationDate;
                filter.Parent = sessionFilter.Parent;
                filter.IncludeSubfolders = sessionFilter.IncludeSubfolders;
                filter.ImportId = sessionFilter.ImportId;
                filter.FilterDocumentType = sessionFilter.FilterDocumentType;
                filter.TrdVersionSelected = sessionFilter.TrdVersionSelected;

                return filter;
            }

            filter.FilterString = helper.BindText("filterString");
            filter.Mode = helper.BindText("mode");
            filter.Author = helper.BindText("author");
            filter.IsNovelty = helper.BindBool("isNovelty");
            filter.IsArchived = helper.BindBool("archived");
            var documentTypeId = helper.BindGuid("hDocumentTypeId");
            filter.DocumentType = documentTypeId != Guid.Empty ? DocumentService.GetDocumentType(documentTypeId) : DocumentService.GetDocumentType(helper.BindText("hDocumentTypeId"));
            filter.DocumentState = helper.BindText("state");

            filter.Workflow = helper.BindEntityByGuidOrString("workflow", x => WorkflowService.GetWorkflow(x), x => WorkflowService.GetWorkflow(x));

            filter.MinimumCreationDate = helper.BindNullableDateTime("minimumCreationDate");
            filter.MaximumCreationDate = helper.BindNullableDateTime("maximumCreationDate");
            filter.MinimumModificationDate = helper.BindNullableDateTime("minimumModificationDate");
            filter.MaximumModificationDate = helper.BindNullableDateTime("maximumModificationDate");
            filter.ImportId = helper.BindText("importId");
            filter.Parent = helper.BindEntityByGuid("hFolderId", x => DocumentService.GetFolder(x));
            filter.IncludeSubfolders = helper.BindBool("includeSubfolders");
            filter.IncludeRemoved = helper.BindBool("includeRemoved");

            filter.AllStates = WorkflowService.GetAllStates(filter.Workflow).Where(x => x.StateName != Workflow.BeforeCreateState).ToList();
            
            var stateName = helper.BindText("workflowState");
            filter.State = filter.AllStates.Where(x => x.StateName == stateName).FirstOrDefault();

            filter.PageSize = helper.BindInt("pageSize");


            filter.FilterDocumentType = helper.BindText("filterDocumentType");

            filter.TrdVersionSelected = helper.BindGuid("listTrd");



            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);
        

            return filter;
        }
    }
}
