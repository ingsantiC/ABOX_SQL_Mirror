using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Models;
using Adapting.Archivo.Services;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Binding;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Helpers;
using Adapting.Document.Domain;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Binders
{
   public  class ServiceFormViewModelBinder : IFilteredModelBinder
    {
        public IServiceService ServiceService { get; set; }
        public IArchivoService ArchivoService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }
        public IDocumentService DocumentService { get; set; }

        private ICompressService _CompressService;
        private ICompressService CompressService
        {
            get { return _CompressService ?? (_CompressService = ServiceLocator.Current.GetInstance<ICompressService>()); }
        }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as ServiceFormViewModel ?? new ServiceFormViewModel();

            model.Item = new Service();
            model.Id = helper.BindGuid("id");
            string orderBy = helper.BindText("orderBy");

            if (!string.IsNullOrEmpty(orderBy))
            {
                var order = orderBy.Split(',');

                model.SortColumn = order[0];
                model.SortAscending = bool.Parse(order[1]);
            }
            

            if (helper.BindText("serviceId") != string.Empty)
            {

                model.Code = helper.BindText("serviceId");
                model.Id = ServiceService.GetService(model.Code).Id;

                model.CasefoldersAGuardar = helper.BindGuidList("contsSeleccionados", x => GetCaseFolder(x));
                model.DocsAGuardar = helper.BindGuidList("docsSeleccionados", x => DocumentService.GetDocument(x));
                model.ContsAGuardar = helper.BindGuidList("contsSeleccionados", x => ArchivoService.GetContainer(x));
            }
           
            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }
            

            model.Item.Keywords = new List<Keyword>();
            model.RootFolder = new Folder();
            model.Item.Code = helper.BindText("code");
            model.Item.Name = helper.BindText("issue");
            model.Item.FechaInicioServicio = helper.BindDateAndTime("startDate").GetValueOrDefault();
            model.Item.FechaFin = helper.BindDateAndTime("endDate").GetValueOrDefault();
            model.Item.Keywords = helper.BindGuidList("keywords", x => DocumentService.GetKeyword(x));
            model.Item.Autor = helper.BindText("autor");
            model.Item.EntityType = helper.BindEntityByGuid("serviceType", x => ServiceService.GetServiceType(x));
            model.Item.ServiceContainerStates = helper.BindGuidList("containers",
                                                                    x =>
                                                                    ServiceService.GetServiceContainerState(model.Item,
                                                                                                            x));
            model.Item.ServiceDocumentStates = helper.BindGuidList("documents", x => ServiceService.GetServiceDocumentState(model.Item, x));
            model.Item.WorkflowState = helper.BindText("state");
            model.Item.IsArchived = helper.BindBool("isArchived");
            model.Item.IsClosed = helper.BindBool("isClosed");
            if (model.Item.FechaInicioServicio < DateTime.Now)
            {
                model.Item.FechaInicioServicio = DateTime.Now;
                model.Item.WorkflowStateDate = DateTime.Now;
            }
            if (model.Item.FechaFin < DateTime.Now)
            {
                model.Item.FechaFin = DateTime.Now;
            }

            if (model.Item.EntityType != null)
            {

                CustomFieldHelper.BindCustomFields(model.Item, (CommonController)controllerContext.Controller, model.Files, CustomFieldService);

            }

            model.ContainersCode = helper.BindText("codigos");
            model.initImport = helper.BindInt("init");
            model.batchSizeImport = helper.BindInt("batchSize");

            model.SaveAndContinue = helper.BindBool("hSaveAndContinue");
            model.ActionToRedirect = helper.BindText("actionToRedirect");

            model.SelectedTab = helper.BindText("selectedTab");
            return model;

        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(ServiceFormViewModel));
        }

        private ArchiveViewerEntity GetCaseFolder(Guid id)
        {
            var caseFolder = DocumentService.GetCaseFolder(id);
            var caseFolderI = CompressService.GetFolderCompressed(id);

            if (caseFolder != null || caseFolderI != null)
            {
                return new ArchiveViewerEntity() { Id = id };
            }

            return null;
        }
    }
}
