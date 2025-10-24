using Adapting.Core.Membership;
using Adapting.Core.Web.Models;
using Adapting.Document.Services;

namespace Adapting.Archivo.Binders
{
    using System;
    using System.Linq;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Core.Web.Settings;
    using Core.Workflow;
    using Microsoft.Practices.ServiceLocation;
    using Models;

    public class PendingDocumentFilterModelBinder : IFilteredModelBinder
    {
        public IDocumentService DocumentService { get; set; }
        public IUserService UserService { get; set; }
        public IWorkflowService WorkflowService { get; set; }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(PendingDocumentFilter));
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            var sessionFilterName = typeof(PendingDocumentFilter).Name;

            var filter = bindingContext.Model as PendingDocumentFilter ?? new PendingDocumentFilter();

            // Si exite un filtro en sesión, lo precargamos
            var request = controllerContext.HttpContext.Request;

            filter.DocumentPageInfo = new ListInfo();

            if (request.Form.AllKeys.Length == 0 && request.QueryString.AllKeys.Length == 0 && session.HasValue(sessionFilterName))
            {
                var sessionFilter = session.GetValue<PendingDocumentFilter>(sessionFilterName);

                filter.FilterString = sessionFilter.FilterString;
                filter.DocumentType = sessionFilter.DocumentType;
                filter.AllStates = sessionFilter.AllStates;
                filter.State = sessionFilter.State;
                filter.IsAlmacenado = sessionFilter.IsAlmacenado;
                filter.Workflow = sessionFilter.Workflow;
                filter.Author = sessionFilter.Author;
                filter.IsNovelty = sessionFilter.IsNovelty;
                filter.MinimumCreationDate = sessionFilter.MinimumCreationDate;
                filter.MaximumCreationDate = sessionFilter.MaximumCreationDate;
                filter.MinimumModificationDate = sessionFilter.MinimumModificationDate;
                filter.MaximumModificationDate = sessionFilter.MaximumModificationDate;
                filter.ImportId = sessionFilter.ImportId;
                filter.ArchivoCentral = sessionFilter.ArchivoCentral;
                filter.ArchivoGestion = sessionFilter.ArchivoGestion;
                filter.ArchivoHistorico = sessionFilter.ArchivoHistorico;
                filter.EntidadProductora = sessionFilter.EntidadProductora;
                filter.Archivados = sessionFilter.Archivados;
             

                return filter;
            }



            //Paginador de documentos
            int documentpage;

            filter.DocumentPageInfo.Page = int.TryParse(request.QueryString["documentpage"], out documentpage)
                                               ? documentpage
                                               : 1;

            int documentpageSize;
            ;

            filter.DocumentPageInfo.PageSize = int.TryParse(request.QueryString["documentpageSize"],
                                                            out documentpageSize)
                                                   ? documentpageSize
                                                   : 20;

         



            filter.FilterString = helper.BindText("filterString");
            filter.Author = helper.BindText("author");
            filter.IsNovelty = helper.BindBool("isNovelty");
            filter.Archivados = helper.BindBool("ViewArchived");
            filter.DocumentType = helper.BindEntityByGuid("hDocumentTypeId", x => DocumentService.GetDocumentType(x));
            filter.DocumentState = helper.BindText("state");
            filter.ListarAlmacenados = helper.BindText("archive");
            filter.Workflow = helper.BindEntityByGuid("workflow", x => WorkflowService.GetWorkflow(x));
            filter.MinimumCreationDate = helper.BindNullableDateTime("minimumCreationDate");
            filter.MaximumCreationDate = helper.BindNullableDateTime("maximumCreationDate");
            filter.MinimumModificationDate = helper.BindNullableDateTime("minimumModificationDate");
            filter.MaximumModificationDate = helper.BindNullableDateTime("maximumModificationDate");
            filter.EntidadProductora = helper.BindEntityByGuid("hOrganizations", x => UserService.GetOrganization(x));
            filter.ImportId = helper.BindText("importId");
            filter.AllStates = WorkflowService.GetAllStates(filter.Workflow).Where(x => x.StateName != Workflow.BeforeCreateState).ToList();

            var stateName = helper.BindText("workflowState");
            filter.State = filter.AllStates.Where(x => x.StateName == stateName).FirstOrDefault();

          

            filter.PageSize = helper.BindInt("pageSize");

            // Almacenamos filtro en la sesión             
            session.SetValue(sessionFilterName, filter);

            return filter;
        }
    }
}
