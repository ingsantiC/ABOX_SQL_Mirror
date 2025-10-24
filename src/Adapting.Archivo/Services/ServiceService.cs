using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services.CodeGenerators.Context;
using Adapting.Common.Data;
using Adapting.Common.Events;
using Adapting.Common.Messaging;
using Adapting.Common.NH;
using Adapting.Common.Providers;
using Adapting.Core.Application;
using Adapting.Core.Contents;
using Adapting.Core.Data;
using Adapting.Core.Events;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Document;
using Adapting.Document.Services;
using Microsoft.Practices.ServiceLocation;
using NHibernate;

namespace Adapting.Archivo.Services
{
    using Adapting.Archivo.Helpers;
    using Adapting.Document.Domain;
    using System.Security.Principal;
    public class ServiceService : IServiceService
    {
        private IRepository<ServiceType> ServiceTypeRepository { get; set; }
        private IContentRepository<Service> ServiceRepository { get; set; }
        public CodeGenerationProvider CodeGenerationProvider { get; set; }
        public IContentService ContentService { get; set; }
        public IAuditService AuditService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }
        public IRepository<ServiceDocumentState> ServiceDocumentStateRepository { get; set; }
        public IRepository<ServiceContainerState> ServiceContainerStateRepository { get; set; }
        private IUserService UserService { get; set; }
        private IDocumentService DocumentService { get; set; }
        private IArchivoService ArchivoService { get; set; }

        private ICompressService _CompressService;
        private ICompressService CompressService
        {
            get { return _CompressService ?? (_CompressService = ServiceLocator.Current.GetInstance<ICompressService>()); }
        }

        public IRepository<EventLog> EventLogRepository { get; set; }

        public ServiceService(IContentRepository<Service> serviceRepository, IRepository<ServiceType> serviceTypeRepository, IRepository<ServiceDocumentState> serviceDocumentRepository, IRepository<ServiceContainerState> serviceContainerRepository)
        {
            this.ServiceTypeRepository = serviceTypeRepository;
            this.ServiceRepository = serviceRepository;
            this.ServiceDocumentStateRepository = serviceDocumentRepository;
            this.ServiceContainerStateRepository = serviceContainerRepository;
            UserService = ServiceLocator.Current.GetInstance<IUserService>();
            ContentService = ServiceLocator.Current.GetInstance<IContentService>();
            AuditService = ServiceLocator.Current.GetInstance<IAuditService>();
            DocumentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            ArchivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            CustomFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
        }

        public void Initialize()
        {

        }

        public ServiceType GetServiceType(Guid id)
        {

            return ServiceTypeRepository.Get(id);
        }

        public ServiceType GetServiceType(string code)
        {
            return ServiceTypeRepository.FindOne(x => x.Code == code);
        }

        public ServiceType SaveServiceType(ServiceType serviceType)
        {
            return ServiceTypeRepository.SaveOrUpdate(serviceType);
        }

        public void UpdateServiceType(ServiceType serviceType)
        {
            ServiceTypeRepository.Update(serviceType);
        }

        public void DeleteServiceType(ServiceType serviceType)
        {

            ServiceTypeRepository.Delete(serviceType);
        }

        public IList<ServiceType> FindAllServiceType()
        {
            return ServiceTypeRepository.FindAll().ToList();
        }

        public string GenerateServiceCode(EntityTypeBase entityType)
        {
            var code = string.Empty;
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(Service), ArchivoSettings.Current.ServiceCodeGenerator);
            var context = new ServiceCodeGenerationContext(this, entityType);
            if (generator != null)
            {
                code = generator.Generate(context);
            }
            return code;
        }

        public IList<ServiceDocumentState> FindAllDocumentsInService(Service service)
        {
            var serviceDocuments = ServiceDocumentStateRepository.FindAll().Where(x => x.Service == service).ToList();
            return serviceDocuments;
        }

        public IQueryable<ServiceDocumentState> FindAllDocumentsInServiceQO(Service service)
        {
            var serviceDocuments = ServiceDocumentStateRepository.FindAll().Where(x => x.Service == service);
            return serviceDocuments;
        }

        public IList<ServiceDocumentState> FindAllDocumentsInServiceInContainerNoBorrewed(Service service)
        {
            var serviceDocuments = ServiceDocumentStateRepository.FindAll().Where(x => x.Service == service).ToList();
            foreach (var serviceDocumentState in serviceDocuments)
            {
                var container = ArchivoService.GetContainer(serviceDocumentState.Document);
                var lista = ServiceContainerStateRepository.FindAll().Where(x => (x.State.Equals("Realizado") || x.State.Equals("Solicitado")) && x.Container == container).ToList();
                if (lista.Count() >= 0) serviceDocuments.Remove(serviceDocumentState);
            }
            return serviceDocuments;
        }

        public IList<ServiceContainerState> FindAllContainersInService(Service service)
        {
            var serviceDocuments = ServiceContainerStateRepository.FindAll().Where(x => x.Service == service).ToList();
            return serviceDocuments;
        }

        public IQueryable<ServiceContainerState> FindAllContainersInServiceQO(Service service)
        {
            var serviceDocuments = ServiceContainerStateRepository.FindAll().Where(x => x.Service == service);
            return serviceDocuments;
        }

        public string GetInfoService (Service service)
        {
            var contenedores = FindAllContainersInServiceQO(service);
            var documentos = FindAllDocumentsInServiceQO(service);
            return  string.Format("({0}/{1}) Docs", documentos.Count(x => x.State.Equals("Realizado")), documentos.Count()) + " " +
                    string.Format("({0}/{1}) Conts", contenedores.Count(x => x.State.Equals("Realizado")), contenedores.Count());
        }

        public IList<Document> FindAllDocumentsInServiceWithState(Service service, string state)
        {
            var documents = ServiceDocumentStateRepository.FindAll().Where(x => x.Service == service && x.State == state).Select(x => x.Document).ToList();
            return (IList<Document>)documents;
        }

        public ServiceDocumentState GetServiceDocumentState(Service service, Guid documentId)
        {
            var a = ServiceDocumentStateRepository.FindOne(x => x.Service == service && x.Document.Id == documentId);
            return ServiceDocumentStateRepository.FindOne(x => x.Service == service && x.Document.Id == documentId);
        }

        public IList<ServiceDocumentState> FindAllServiceDocumentState(Service service, Container container)
        {
            return ServiceDocumentStateRepository.Where(x => x.Service == service && container.Documents.Contains(x.Document)).ToList();
        }

        public IList<ServiceContainerState> FindAllServiceContainerState(Container container)
        {
            return ServiceContainerStateRepository.Where(x => x.Container == container).ToList();
        }

        public ServiceDocumentState SaveServiceDocumentState(Service service, Document document, string state)
        {
            var serviceDocumentState = new ServiceDocumentState();//document,service,state
            return ServiceDocumentStateRepository.SaveOrUpdate(serviceDocumentState);

        }

        public IList<ServiceType> FindServiceTypeByCodeExceptActual(string code, Guid id)
        {
            return ServiceTypeRepository.FindAll().Where(x => x.Code == code && x.Id != id).ToList();
        }

        public IList<Service> FindServiceByCodeExceptActual(string code, Guid id)
        {
            return ServiceRepository.FindAll().Where(x => x.Code == code && x.Id != id).ToList();
        }

        public bool ExistService(string code)
        {
            return ServiceRepository.Any(x => x.Code.Equals(code));
        }

        public string GenerateServiceTypeCode(EntityTypeBase parentEntityType)
        {
            var code = string.Empty;
            var generator = this.CodeGenerationProvider.GetGenerator(typeof(ServiceType), ArchivoSettings.Current.ServiceTypeCodeGenerator);
            var context = new ServiceTypeCodeGenerationContext(this);
            if (generator != null)
            {
                code = generator.Generate(context);
            }
            return code;
        }

        public string ResumeService(Service service, string typeFolder)
        {
            string code = "";

            if (service.ServiceDocumentStates != null && service.ServiceDocumentStates.Count > 0)
            {
                var documentsList = GetDocumentsInService(service);
                var linqFolders = from folders in documentsList where folders.Folder.GetType().Name == typeFolder select folders.Folder;
                var Folders = linqFolders.Distinct().ToList();

                var linqDocumentTypes = from documenttypes in documentsList select documenttypes.EntityType;
                var documentTypes = linqDocumentTypes.Distinct().ToList();

                foreach (var folder in Folders)
                {
                    code = code + "(" + folder.Code + ") " + folder.Name + "</br><ul>";
                    foreach (var entityTypeBase in documentTypes)
                    {
                        EntityTypeBase documenttype = entityTypeBase;
                        Folder folder1 = folder;
                        var linqDocuments = (from documents in documentsList
                                             where documents.Folder == folder1 && documents.EntityType == documenttype
                                             select documents).Count();
                        if (linqDocuments > 0)
                        {
                            code = "<li>" + code + "(" + entityTypeBase.Code + ") " + " " + entityTypeBase.Name.SingleString + " " + linqDocuments + " documentos </li>";
                        }
                    }
                    code = code + "</ul>";
                }
            }
            return code;
        }

        public Service GetService(Guid id)
        {
            var service = ServiceRepository.Get(id);
            if (service != null)
            {
                service.ServiceDocumentStates = FindAllDocumentsInService(service);
                service.ServiceContainerStates = FindAllContainersInService(service);
            }
            return service;
        }

        public Service GetService(string code)
        {
            var service = ServiceRepository.FindOne(x => x.Code == code);
            if (service != null)
            {
                service.ServiceDocumentStates = FindAllDocumentsInService(service);
                service.ServiceContainerStates = FindAllContainersInService(service);
            }
            return service;
        }

        public Service GetServiceQ(Guid id)
        {
            var service = ServiceRepository.Get(id);
            if (service != null)
            {
                service.ServiceDocumentStatesQO = FindAllDocumentsInServiceQO(service);
                service.ServiceContainerStatesQO = FindAllContainersInServiceQO(service);
            }
            return service;
        }

        public Service GetServiceQ(string code)
        {
            var service = ServiceRepository.FindOne(x => x.Code == code);
            if (service != null)
            {
                service.ServiceDocumentStatesQO = FindAllDocumentsInServiceQO(service);
                service.ServiceContainerStatesQO = FindAllContainersInServiceQO(service);
            }
            return service;
        }

        public Service SaveService(Service service)
        {
            if (service.Id.Equals(Guid.Empty))
            {
                while (ExistService(service.Code)){service.Code = GenerateServiceCode(service.EntityType);}
            }

            var serviceUpdate = ServiceRepository.SaveOrUpdateContent(service, false);
            if (serviceUpdate.ServiceDocumentStates != null)
            {
                foreach (var serviceDocument in service.ServiceDocumentStates)
                {
                    if (string.IsNullOrEmpty(serviceDocument.Code))
                    {
                        serviceDocument.Code = "SCE " + service.Code + "-" + serviceDocument.Document.Code;
                        serviceDocument.Name = "SCE " + service.Code + "-" + serviceDocument.Document.Code;
                    }
                    ServiceDocumentStateRepository.SaveOrUpdate(serviceDocument);
                }
            }

            if (serviceUpdate.ServiceContainerStates != null)
            {
                foreach (var serviceContainer in service.ServiceContainerStates)
                {
                    if (serviceContainer.Container != null)
                    {
                        if (string.IsNullOrEmpty(serviceContainer.Code))
                        {
                            serviceContainer.Code = "SCE " + service.Code + "-" + serviceContainer.Container.Code;
                            serviceContainer.Name = "SCE " + service.Code + "-" + serviceContainer.Container.Code;
                        }
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(serviceContainer.Code))
                        {
                            serviceContainer.Code = "SCE " + service.Code + "-" + GetCaseFolderCode(serviceContainer.FolderId);
                            serviceContainer.Name = "SCE " + service.Code + "-" + GetCaseFolderCode(serviceContainer.FolderId);
                        }
                    }
                    ServiceContainerStateRepository.SaveOrUpdate(serviceContainer);
                }
            }
            return GetService(serviceUpdate.Id);
        }

        private string GetCaseFolderCode(Guid id)
        {
            var casefolder = DocumentService.GetCaseFolder(id);
            if (casefolder != null)
            {
                return casefolder.Code;
            }
            else
            {
                var casefolderI = CompressService.GetFolderCompressed(id);
                return casefolderI != null ? casefolderI.Code : string.Empty;
            }
        }

        public Service SaveServiceOnly(Service service)
        {
            var e = new SaveEventArgs();
            if (service.Id.Equals(Guid.Empty) && ExistService(service.Code)) service.Code = GenerateServiceCode(service.EntityType);
            var savedService= ServiceRepository.SaveOrUpdateContent(service, false);
            OnAfterSavingService(service, e);
            return savedService;
        }

        public void DeleteService(Service service)
        {
            foreach (var serviceContainerStates in service.ServiceContainerStates)
            {
                DeleteServiceContainerState(serviceContainerStates);
            }
            foreach (var serviceDocumentStates in service.ServiceDocumentStates)
            {
                DeleteServiceDocumentState(serviceDocumentStates);
            }
            ServiceRepository.Delete(service);
        }

        public IList<Service> FindAllService()
        {
            var allService = ServiceRepository.FindAll().ToList();
            foreach (var service in allService)
            {
                service.ServiceDocumentStatesQO = FindAllDocumentsInServiceQO(service);
                service.ServiceContainerStatesQO = FindAllContainersInServiceQO(service);
            }
            return allService;
        }

        public Service LastServiceInYear(int year, string serviceType)
        {
            var services = (from serv in ServiceRepository.FindAll()
                where serv.DateCreated.Year == year
                      && serv.EntityType.Code.Equals(serviceType)
                orderby serv.DateCreated descending
                select serv);
            if (services.Any()) return services.FirstOrDefault();
            return null;
        }

        public IList<Service> FindAllService2()
        {
            var allService = ServiceRepository.FindAll().ToList();
            foreach (var service in allService)
            {
                service.ServiceDocumentStates = FindAllDocumentsInService(service);
                service.ServiceContainerStates = FindAllContainersInService(service);
            }
            return allService;
        }

        public IList<Service> FindAllServiceNoClose()
        {
            var allService = ServiceRepository.FindAllQueryOver().Where(x => !x.IsClosed).List();
            foreach (var service in allService)
            {
                service.ServiceDocumentStatesQO = FindAllDocumentsInServiceQO(service);
                service.ServiceContainerStatesQO = FindAllContainersInServiceQO(service);
            }
            return allService;
        }

        public IQueryOver<Service, Service> FindAllServices(IEnumerable<Guid> guids)
        {
            var results = ServiceRepository.FindAllQueryOver();
            if (guids != null && guids.Count() > 0 && results != null)
            {
                return results.AndRestrictionOn(x => x.Id).IsIn(guids.ToArray());
            }
            return results;
        }

        public IList<Service> FindAllServicesList(IEnumerable<Guid> guids)
        {
            var results = ServiceRepository.FindAllQueryOver();
            if (guids != null && guids.Count() > 0 && results != null)
            {
                var servicios = results.AndRestrictionOn(x => x.Id).IsIn(guids.ToArray()).List<Service>();
                foreach (var service in servicios)
                {
                    service.ServiceDocumentStatesQO = FindAllDocumentsInServiceQO(service);
                    service.ServiceContainerStatesQO = FindAllContainersInServiceQO(service);
                }
                return servicios;
            }
            return new List<Service>();
        }

        public IList<Document> GetDocumentsAvaibleToBorrow(Container container, Service service)
        {
            var notAvailabledDocuments = new List<Document>();
            var metadatoRecibe = service.GetFieldValue("receiveUserOrganization");
            var rolesRecibe = metadatoRecibe.Value.Split(',');
            var usuarios = rolesRecibe.Where(x => x.StartsWith("u_"));
            var organizaciones = rolesRecibe.Where(x => x.StartsWith("o_"));
            var roles = rolesRecibe.Where(x => x.StartsWith("r_"));

            foreach (var document in container.Documents)
            {
                //Valida que el documento pueda ser prestado por el usuario que pide el servicio
                bool userOk = false;
                if (document.Parent is CaseFolder)
                {
                    var fieldValue = GetValue(document, "Doc.DatosRetDisp.AccesiblePrestamo");
                    var tipoAlmacenValues = ArchivoSettings.Current.AccesiblePrestamoExp;
                    if (tipoAlmacenValues != null)
                    {
                        var values = tipoAlmacenValues.Split(',');
                        if (values.Count() >= 3)
                        {
                            if (fieldValue == values[0])
                                userOk = true;
                            if (fieldValue == values[1])
                            {
                                foreach (var user in usuarios)
                                {
                                    userOk =
                                        UserService.GetUser(user.Split('_')[1]).Organizations.Contains(
                                            container.Organizations);
                                }

                            }
                            if (fieldValue == values[2])
                            {
                                var protectedUser = GetValue(document, "Doc.DatosRetDisp.Acceso");


                                var rolesPtrotegidos = protectedUser.Split(',');
                                foreach (var role in rolesPtrotegidos)
                                {
                                    if (role.StartsWith("r_"))
                                    {
                                        var rolesplit = UserService.GetRole(new Guid(role.Split('_')[1]));
                                        if (rolesplit != null)
                                        {
                                            foreach (var userId in usuarios)
                                            {
                                                var user = UserService.GetUser(new Guid(userId.Split('_')[1]));
                                                if (user != null && user.Roles.Contains(rolesplit))
                                                    userOk = true;
                                            }

                                            foreach (var rolId in roles)
                                            {
                                                var a = rolId.Split('_')[1];
                                                var rol = UserService.GetRole(new Guid(rolId.Split('_')[1]));
                                                if (rol != null && rol == rolesplit)
                                                    userOk = true;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (document.Parent is Folder) userOk = true;
                }

                var letBorrowing = IsAvalibleToBorrowing(document, service);
                if (!letBorrowing || userOk == false)
                {
                    notAvailabledDocuments.Add(document);
                }
            }
            return container.Documents.Except(notAvailabledDocuments).ToList();
        }
        public List<Document> GetDocumentsInService(Service service)
        {
            var documents = new List<Document>();
            foreach (var serviceDocument in service.ServiceDocumentStates)
            {
                documents.Add(serviceDocument.Document);
            }
            return documents;
        }

        public List<Container> GetContainersInService(Service service)
        {
            return service.ServiceContainerStates.Select(servicecontainer => servicecontainer.Container).ToList();
        }

        public List<Guid> GetCaseFoldersInService(Service service)
        {
            return service.ServiceContainerStates.Select(servicecontainer => servicecontainer.FolderId).ToList();
        }

        public bool IsAvalibleToBorrowing(Document document, Service service)
        {
            var isAvalible = true;
            var findAllServiceWithMyDocument = ServiceDocumentStateRepository.FindAll().Where(x => x.Document == document).ToList();
            foreach (var serviceDocument in findAllServiceWithMyDocument)
            {
                if (serviceDocument.State.Equals("Realizado") || serviceDocument.Service == service)
                {
                    isAvalible = false;
                    break;
                }
            }
            return isAvalible;
        }

        public List<ServiceDocumentState> FindAllServiceDocumentState()
        {
            return ServiceDocumentStateRepository.FindAll().ToList();
        }

        public void SetStateBorrowing(Document document, Service service)
        {
            var findAllServiceWithMyDocument = FindAllServiceDocumentState();
            findAllServiceWithMyDocument = findAllServiceWithMyDocument.Where(x => x.Document.Id == document.Id).ToList();
            foreach (var serviceDocument in findAllServiceWithMyDocument)
            {
                if (serviceDocument.Service != service)
                    switch (serviceDocument.State)
                    {
                        case "Solicitado":
                            serviceDocument.State = "Rechazado";
                            break;
                        case "Rechazado":
                            serviceDocument.State = "Solicitado";
                            break;
                    }
                SaveServiceDocumentState(serviceDocument);
            }
        }

        public void SetStateBorrowing(Container container, Service service)
        {
            var findAllServiceWithMyContainer = ServiceContainerStateRepository.FindAll().Where(x => x.Container == container).ToList();
            foreach (var serviceContainer in findAllServiceWithMyContainer)
            {
                if (serviceContainer.Service != service)
                    switch (serviceContainer.State)
                    {
                        case "Solicitado":
                            serviceContainer.State = "Rechazado";
                            break;
                        case "Rechazado":
                            serviceContainer.State = "Solicitado";
                            break;
                    }
                SaveServiceContainerState(serviceContainer);
            }
        }

        public void SetStateBorrowing(Guid folderId, Service service)
        {

            var findAllServiceWithMyContainer = ServiceContainerStateRepository.FindAll().Where(x => x.FolderId == folderId).ToList();
            foreach (var serviceContainer in findAllServiceWithMyContainer)
            {
                if (serviceContainer.Service != service)
                    switch (serviceContainer.State)
                    {
                        case "Solicitado":
                            serviceContainer.State = "Rechazado";
                            break;
                        case "Rechazado":
                            serviceContainer.State = "Solicitado";
                            break;
                    }
                SaveServiceContainerState(serviceContainer);
            }
        }

        public void DeleteServiceDocumentState(ServiceDocumentState serviceDocumentState)
        {
            ServiceDocumentStateRepository.Delete(serviceDocumentState);
        }

        public string CloseServiceValidation(Service service)
        {
            string validation = string.Empty;
            var serviceDocuments = service.ServiceDocumentStates;
            if (serviceDocuments != null)
            {
                foreach (var serviceDocument in serviceDocuments)
                {
                    if (serviceDocument.State.Equals("Realizado"))
                        validation += serviceDocument.Document.Name + ",";
                }
            }
            var serviceContainers = service.ServiceContainerStates;
            if (serviceContainers != null)
            {
                foreach (var serviceContainer in serviceContainers)
                {
                    if (serviceContainer.State.Equals("Realizado"))
                        validation += serviceContainer.Container.Name + ",";
                }
            }
            if (!validation.Equals(string.Empty))
            {
                validation = validation.Insert(0, "Los siguientes elementos se encuentran prestados: ");
                validation.Remove(validation.Length - 1, 1);
            }
            return validation;
        }

        public void CloseService(Service service, Controller controllers)
        {
            if (service.IsClosed)
            {
                return;
            }

            var e = new SaveEventArgs();
            OnBeforeCloseService(service, e);
            service.IsClosed = true;
            service = SaveService(service);

            // Cerramos todas las carpetas hijas
            foreach (var serviceDocument in service.ServiceDocumentStates.Where(x => !x.IsClosed))
            {
                if (serviceDocument.GetType() == typeof(ServiceDocumentState))
                {
                    CloseServiceDocument(serviceDocument);
                    SaveServiceDocumentState(serviceDocument);
                }
            }
            OnAfterCloseService(service, e);
        }

        public string GetOrganizacionInService(Service service)
        {
            var organizationNames = string.Empty;
            var idUserOrganization = service.GetFieldValue("receiveOrganization");
            if (idUserOrganization != null && idUserOrganization.Value != null && !idUserOrganization.Value.Equals(string.Empty))
            {
                if (idUserOrganization.Value.Contains(","))
                {
                    idUserOrganization.Value = idUserOrganization.Value.Substring(0, idUserOrganization.Value.Length - 1);
                }
                Organization userOrgRecibe = UserService.GetOrganization(new Guid(idUserOrganization.Value));
                if (userOrgRecibe != null)
                {
                    organizationNames += userOrgRecibe.Name + ",";
                }
            }
            return organizationNames;
        }

        public void OpenService(Service service)
        {
            if (!service.IsClosed)
            {
                return;
            }

            var e = new SaveEventArgs();
            OnBeforeOpenService(service, e);
            service.IsClosed = false;
            SaveService(service);
            // Abrimos todas las carpetas hijas
            foreach (var serviceDocumentState in service.ServiceDocumentStates)
            {
                if (serviceDocumentState.GetType() == typeof(ServiceDocumentState))
                {
                    OpenServiceDocument(serviceDocumentState);
                    SaveServiceDocumentState(serviceDocumentState);
                }
            }
            OnAfterOpenService(service, e);
        }


        public ServiceDocumentState SaveServiceDocumentState(ServiceDocumentState serviceDocumentState)
        {
            return ServiceDocumentStateRepository.SaveOrUpdate(serviceDocumentState);
        }


        public static event EventHandler<SaveEventArgs> BeforeCloseService;

        public void OnBeforeCloseService(Service service, SaveEventArgs e)
        {
            if (BeforeCloseService != null)
            {
                BeforeCloseService(service, e);
            }
        }
        public static event EventHandler<SaveEventArgs> AfterSavingService;

        public void OnAfterSavingService(Service service, SaveEventArgs e)
        {
            if (AfterSavingService != null)
            {
                AfterSavingService(service, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterOpenService;

        public void OnAfterOpenService(Service service, SaveEventArgs e)
        {
            if (AfterOpenService != null)
            {
                AfterOpenService(service, e);
            }
        }

        public static event EventHandler<SaveEventArgs> BeforeOpenService;

        public void OnBeforeOpenService(Service service, SaveEventArgs e)
        {
            if (BeforeOpenService != null)
            {
                BeforeOpenService(service, e);
            }
        }

        public void CloseServiceDocument(ServiceDocumentState serviceDocState)
        {
            if (serviceDocState.IsClosed)
            {
                return;
            }

            var e = new SaveEventArgs();

            serviceDocState.IsClosed = true;
        }

        public void OpenServiceDocument(ServiceDocumentState serviceDocState)
        {
            if (!serviceDocState.IsClosed)
            {
                return;
            }

            var e = new SaveEventArgs();
            serviceDocState.IsClosed = false;
        }
        public static event EventHandler<SaveEventArgs> AfterCloseService;

        public void OnAfterCloseService(Service service, SaveEventArgs e)
        {
            if (AfterCloseService != null)
            {
                AfterCloseService(service, e);
            }
        }
        public void Archive(Service service)
        {
            var e = new SaveEventArgs();
            OnBeforeArchiveService(service, e);
            foreach (var serviceDocument in service.ServiceDocumentStates)
            {
                var document = serviceDocument;
                if (document != null)
                {
                    serviceDocument.IsArchived = true;
                    SaveServiceDocumentState(document);
                }
            }
            service.IsArchived = true;
            SaveService(service);
            OnAfterArchiveService(service, e);
        }

        public void UnArchive(Service service)
        {
            var e = new SaveEventArgs();
            OnBeforeUnArchiveService(service, e);
            foreach (var serviceDocument in service.ServiceDocumentStates)
            {
                if (serviceDocument != null)
                {
                    serviceDocument.IsArchived = false;
                    SaveServiceDocumentState(serviceDocument);
                }
            }

            service.IsArchived = false;
            SaveService(service);
            OnAfterUnArchiveService(service, e);
        }
        public static event EventHandler<SaveEventArgs> BeforeArchiveService;
        public void OnBeforeArchiveService(Service service, SaveEventArgs e)
        {
            if (BeforeArchiveService != null)
            {
                BeforeArchiveService(service, e);
            }
        }

        public static event EventHandler<SaveEventArgs> AfterArchiveService;
        public void OnAfterArchiveService(Service service, SaveEventArgs e)
        {
            if (AfterArchiveService != null)
            {
                AfterArchiveService(service, e);
            }
        }
        public static event EventHandler<SaveEventArgs> BeforeUnArchiveService;

        public void OnBeforeUnArchiveService(Service service, SaveEventArgs e)
        {
            if (BeforeUnArchiveService != null)
            {
                BeforeUnArchiveService(service, e);
            }
        }
        public static event EventHandler<SaveEventArgs> AfterUnArchiveService;

        public void OnAfterUnArchiveService(Service service, SaveEventArgs e)
        {
            if (AfterUnArchiveService != null)
            {
                AfterUnArchiveService(service, e);
            }
        }
        public bool IsBorrowing(Guid documentId, bool isCasefolder = false)
        {
            if (!isCasefolder)
            {
                return IsBorrowing(DocumentService.GetDocument(documentId));
            }
            else
            {
                return IsBorrowing(DocumentService.GetCaseFolder(documentId));
            }
        }

        public bool IsBorrowing(Document documento)
        {
            var estadoprestamoValues = ArchivoSettings.Current.EstadoPrestamoDoc;
            if (estadoprestamoValues != null)
            {
                var values = estadoprestamoValues.Split(',');
                if (values.Count() > 2)
                {
                    var estadoPrestamo = documento.GetFieldValue("Doc.DatosUbicFisica.Estado");
                    if (estadoPrestamo != null && estadoPrestamo.Value != null && estadoPrestamo.Value.Equals(values[2]))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        public bool IsBorrowing(CaseFolder casefolder)
        {
            var estadoprestamoValues = ArchivoSettings.Current.EstadoPrestamoExp;
            if (estadoprestamoValues != null)
            {
                var values = estadoprestamoValues.Split(',');
                if (values.Count() > 2)
                {
                    var estadoPrestamo = casefolder.GetFieldValue("Exp.UbicFisica.EstadoPrest");
                    if(estadoPrestamo!=null && estadoPrestamo.Value != null && estadoPrestamo.Value.Equals(values[2]))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public ServiceDocumentState IsInService(Document document)
        {
            ServiceDocumentState serviceDocument = null;
            var allServices = FindAllService2();
            foreach (var service in allServices)
            {
                if (GetDocumentsInService(service).Contains(document))
                {
                    serviceDocument = GetServiceDocumentState(service, document.Id);
                    break;
                }
            }
            return serviceDocument;
        }

        public void SolicitarPrestamoHijos(Service service, Container container)
        {
            var hijos = ArchivoService.GetChildren(container, typeof(Container));
            foreach (var conts in hijos)
            {
                service.AddContainer(conts, "Solicitado");
                SolicitarPrestamoHijos(service, conts);
            }
        }

        public IList<ServiceContainerState> FindAllServiceContainerState()
        {
            return ServiceContainerStateRepository.FindAll().ToList();

        }

        public IList<Container> FindAllContainersBorrowed()
        {
            return ServiceContainerStateRepository.Where(x => x.State.Equals("Realizado")).Select(x => x.Container).ToList();

        }
        public IList<Container> FindAllContainersBorrowed(Service service)
        {
            return ServiceContainerStateRepository.Where(x => x.State.Equals("Realizado") && x.Service == service).Select(x => x.Container).ToList();
        }

        public bool IsContainerBorrowed(Container container)
        {
            return ServiceContainerStateRepository.Any(x => x.State.Equals("Realizado") && x.Container.Id == container.Id);
        }

        public bool IsCaseFolderBorrowed(Guid folderId)
        {
            return ServiceContainerStateRepository.Any(x => x.State.Equals("Realizado") && x.FolderId == folderId);
        }

        public bool IsContainerBorrowed(Container container, Service service)
        {
            var cont = FindAllContainersBorrowed(service).Where(x => x.Id == container.Id).ToList();
            if (cont.Count > 0) return true;
            return false;
        }

        public Service GetService(Container container)
        {
            return ServiceContainerStateRepository.FindAll().Where(x => x.Container == container && x.State.Equals("Realizado")).Select(x => x.Service).FirstOrDefault();
        }


        public bool AreChildenContainerBorrowed(Container container, Service service)
        {
            var hijos = ArchivoService.GetChildren(container, typeof(Container));
            foreach (var conts in hijos)
            {
                var servicioCont = GetService(conts);
                if (servicioCont != null && servicioCont != service) return true;
                AreChildenContainerBorrowed(conts, service);
            }
            return false;
        }

        public bool AreDocumentsInContainerBorrowed(Container container, Service service)
        {
            if (ServiceDocumentStateRepository.FindAll().Where(x => x.State == "Realizado" && x.Service != service).Select(x => x.Document).ToList().Intersect(container.Documents).Count() > 0)
            {
                return true;
            }
            return false;
        }

        public bool AreCaseFoldersInContainerBorrowed(Container container, Service service, bool lendContainer = false)
        {
            var caseFolderId = new List<Guid>();
            if (container.CaseFolders.Any())
            {
                caseFolderId.AddRange(container.CaseFolders.Select(x => x.Id));
            }

            if (container.FoldersCompressed.Any())
            {
                caseFolderId.AddRange(container.FoldersCompressed.Select(x => x.Id));
            }

            if (ServiceContainerStateRepository.FindAll().Where(x => x.State == "Realizado" && x.FolderId != Guid.Empty).Select(x => x.FolderId).ToList().Intersect(caseFolderId).Count() > 0)
            {
                return true;
            }

            if (lendContainer)
            {
                if (ServiceContainerStateRepository.FindAll().Where(x => x.State == "Solicitado" && x.FolderId != Guid.Empty).Select(x => x.FolderId).ToList().Intersect(caseFolderId).Count() > 0)
                {
                    return true;
                }
            }
            return false;
        }

        public bool AreDocumentsInChildrenContainerBorrowed(Container container, Service service)
        {
            var hijos = ArchivoService.GetChildren(container, typeof(Container));
            foreach (var conts in hijos)
            {
                if (AreDocumentsInContainerBorrowed(conts, service))
                {
                    return true;
                }
                AreDocumentsInChildrenContainerBorrowed(conts, service);
            }
            return false;
        }

        public bool AreCaseFoldersInChildrenContainerBorrowed(Container container, Service service, bool lendContainer = false)
        {
            var hijos = ArchivoService.GetChildren(container, typeof(Container));
            foreach (var conts in hijos)
            {
                if (AreCaseFoldersInContainerBorrowed(conts, service, lendContainer))
                {
                    return true;
                }
                AreCaseFoldersInChildrenContainerBorrowed(conts, service, lendContainer);
            }
            return false;
        }


        public bool AreDocumentsInContainerAvaibleToBorrow(Container container, Service service)
        {
            if (GetDocumentsAvaibleToBorrow(container, service).Count != container.Documents.Count) return false;
            return true;
        }
        public bool AreDocumentsInChildrenContainerAvaibleToBorrow(Container container, Service service)
        {
            var hijos = ArchivoService.GetChildren(container, typeof(Container));
            foreach (var conts in hijos)
            {
                if (AreDocumentsInContainerAvaibleToBorrow(container, service)) return true;
                AreDocumentsInChildrenContainerAvaibleToBorrow(conts, service);
            }
            return false;
        }

        public bool IsContainerAvailableToBorrow(Container container, Service service)
        {
            if (!(((ContainerType)container.EntityType).AllowsDocuments) || IsContainerBorrowed(container) || AreChildenContainerBorrowed(container, service) ||
                AreDocumentsInContainerBorrowed(container, service) || AreDocumentsInChildrenContainerBorrowed(container, service))
                return false;

            return true;
        }

        public bool IsCaseFolderAvailableToBorrow(Guid folderId, Service service)
        {
            if (IsCaseFolderBorrowed(folderId))
                return false;

            return true;
        }

        public string IsContainerAvailableToBorrowWithMessage(Container container, Service service)
        {
            if (GetServiceContainerState(service, container.Id) != null)
                return "El contenedor ya esta relacionado a este servicio.";
            if (!((ContainerType)container.EntityType).AllowsDocuments)
                return "El contenedor no permite documentos.";
            if (IsContainerBorrowed(container))
                return "El contenedor ya esta prestado";
            if (AreChildenContainerBorrowed(container, service))
                return "Uno de sus contenedores hijos ya esta prestado";
            if (AreDocumentsInContainerBorrowed(container, service) ||
                                AreDocumentsInChildrenContainerBorrowed(container, service))
                return "Uno de sus documentos ya esta prestado.";
            if (AreCaseFoldersInContainerBorrowed(container, service) ||
                                AreCaseFoldersInChildrenContainerBorrowed(container, service))
                return "Uno de sus expedientes ya esta prestado.";
            return string.Empty;
        }

        public string IsCaseFolderAvailableToBorrowWithMessage(Guid folderId, Service service)
        {
            if (GetServiceCaseFolderState(service, folderId) != null)
                return "El expediente ya esta relacionado a este servicio.";
            if (IsCaseFolderBorrowed(folderId))
                return "El expediente ya esta prestado";

            return string.Empty;
        }

        public void DeleteServiceContainerState(ServiceContainerState serviceContainerState)
        {
            ServiceContainerStateRepository.Delete(serviceContainerState);
        }
        public void DeleteServiceContainerState(Container container)
        {
            var scs = ServiceContainerStateRepository.FindAll().Where(x => x.Container == container);
            foreach (var serviceContainerStates in scs)
            {
                DeleteServiceContainerState(serviceContainerStates);
            }
        }

        public ServiceContainerState GetServiceContainerState(Service service, Guid containerId)
        {
           return ServiceContainerStateRepository.FindOne(x => x.Service == service && (x.Container.Id == containerId || x.FolderId == containerId));
        }

        public ServiceContainerState GetServiceCaseFolderState(Service service, Guid folderId)
        {
            return ServiceContainerStateRepository.FindOne(x => x.Service == service && x.FolderId == folderId);
        }

        public ServiceContainerState GetServiceContainerState(Service service, Container container)
        {
            return ServiceContainerStateRepository.FindOne(x => x.Service == service && x.Container == container);
        }

        public ServiceContainerState SaveServiceContainerState(ServiceContainerState serviceContainerState)
        {
            return ServiceContainerStateRepository.SaveOrUpdate(serviceContainerState);
        }


        public string GetValue(Document document, string docCode)
        {
            var metadataMirrowCode = "";
            var fieldValue = "";
            if (document.Metadata.ContainsKey(CustomFieldService.GetField(docCode)))
            {
                var metadataMirrow = document.Metadata[CustomFieldService.GetField(docCode)];
                metadataMirrowCode = metadataMirrow.Value.TrimEnd(',');
            }
            else
            {
                metadataMirrowCode = CustomFieldService.GetField(docCode).DefaultValue.TrimEnd(',');
            }
            var parent = new Folder();
            if (document.Parent is Folder)
            {
                parent = (Folder)document.Parent;
            }

            if (parent.Metadata.ContainsKey(CustomFieldService.GetField(metadataMirrowCode)))
            {
                var organizationCode = parent.Metadata[CustomFieldService.GetField(metadataMirrowCode)];
                fieldValue = organizationCode.Value.TrimEnd(',');
            }
            else
            {
                fieldValue = CustomFieldService.GetField(metadataMirrowCode).DefaultValue.TrimEnd(',');
            }
            return fieldValue;
        }

        public void DevolverDocumentos(List<ServiceDocumentState> serviceDocumentStates)
        {
            var estadoPrestamoValues = ArchivoSettings.Current.EstadoPrestamoDoc;
            var estado = "";
            if (estadoPrestamoValues != null)
            {
                var values = estadoPrestamoValues.Split(',');
                if (values.Count() > 2)
                {
                    estado = values[1];
                }
            }
            foreach (var serviceDocument in serviceDocumentStates)
            {
                if (serviceDocument.State.Equals("Realizado"))
                {
                    serviceDocument.State = "Cerrado";
                    serviceDocument.Document.SetFieldValue(CustomFieldService.GetField("Doc.DatosUbicFisica.Estado"), estado);
                    serviceDocument.Document.SetFieldValue(CustomFieldService.GetField("Doc.DatosUbicFisica.FechaDevolucion"), DateTime.Now.ToString());
                    DocumentService.SaveDocument(serviceDocument.Document, false);
                    SetStateBorrowing(serviceDocument.Document, serviceDocument.Service);
                    SaveServiceDocumentState(serviceDocument);
                }
            }
        }

        public void DevolverContenedores(List<ServiceContainerState> serviceContainerStates)
        {
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            foreach (var serviceContainer in serviceContainerStates)
            {

                if (serviceContainer.State.Equals("Realizado"))
                {
                    serviceContainer.State = "Cerrado";

                    if (serviceContainer.Container != null)
                    {
                        SetStateBorrowing(serviceContainer.Container, serviceContainer.Service);
                        SaveServiceContainerState(serviceContainer);
                        serviceContainer.Container.SetFieldValue(customFieldService.GetField("Cod.Almacen.Prestamo"), "false");
                        var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
                        archivoService.SaveContainer(serviceContainer.Container, true);
                        var serviceDocumentsState = FindAllServiceDocumentState(serviceContainer.Service, serviceContainer.Container);
                        DevolverDocumentos(serviceDocumentsState.ToList());
                    }
                    else
                    {
                        var estadoPrestamoValues = ArchivoSettings.Current.EstadoPrestamoDoc;
                        var estado = "";
                        if (estadoPrestamoValues != null)
                        {
                            var values = estadoPrestamoValues.Split(',');
                            if (values.Count() > 2)
                            {
                                estado = values[1];
                            }
                        }

                        SetStateBorrowing(serviceContainer.FolderId, serviceContainer.Service);
                        customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                        var folder = CaseFolderHelper.GetCaseFolder(serviceContainer.FolderId);
                        if (folder != null)
                        {
                            if (!folder.IsInactive)
                            {
                                var caseFolder = DocumentService.GetCaseFolder(folder.Id);
                                if (caseFolder != null)
                                {
                                    caseFolder.SetFieldValue(customFieldService.GetField("Exp.UbicFisica.EstadoPrest"), estado);
                                    caseFolder.SetFieldValue(customFieldService.GetField("Exp.UbicFisica.FechaUltAlmac"), DateTime.Now.ToString());
                                    DocumentService.UpdateFolder(caseFolder);
                                }
                            }
                        }
                    }
                }
            }
        }

        public void PrestarContenedorEHijos(Service service, Container container)
        {
            
        }


        public Service ShowContentsInList(Service service)
        {
            var serviceDocumentState = new List<ServiceDocumentState>();
            var serviceContainerState = new List<ServiceContainerState>();
            foreach (var documents in service.ServiceDocumentStates)
            {
                var container = ArchivoService.GetContainer(documents.Document);
                if (container != null && !IsContainerBorrowed(container))
                {
                    serviceDocumentState.Add(documents);
                }
            }
            service.ServiceDocumentStates = serviceDocumentState;
            foreach (var containers in service.ServiceContainerStates)
            {
                var containerParent = containers.Container.Parent;
                if (containerParent != null && !IsContainerBorrowed(containerParent))
                {
                    serviceContainerState.Add(containers);
                }
            }
            service.ServiceContainerStates = serviceContainerState;
            return service;
        }

        public string GetHijosConcatenados(Container container, Service service, string hijos)
        {
            if (container != null)
            {
                foreach (var child in container.Children)
                {
                    hijos += child.Id + ",";
                    GetHijosConcatenados(child, service, hijos);
                }
            }
            return hijos;
        }

        public List<ServiceContainerState> GetStatesChildren(Container container, Service service, List<ServiceContainerState> serviceContainerStates)
        {
            if (container != null)
            {
                foreach (var child in container.Children)
                {
                    var scs = GetServiceContainerState(service, child.Id);
                    if (scs != null) serviceContainerStates.Add(scs);
                    GetStatesChildren(child, service, serviceContainerStates);
                }
            }
            return serviceContainerStates;
        }

        public void AfterServiceNotification(Service service, IList<User> recipients, User sender)
        {
            var e = new NotifyEventArgs
            {
                Recipients = recipients,
                Sender = sender
            };

            OnAfterNotifyingService(service, e);
        }
        public static event EventHandler<NotifyEventArgs> AfterNotifyingService;

        public void OnAfterNotifyingService(Service service, NotifyEventArgs e)
        {
            if (AfterNotifyingService != null)
            {
                AfterNotifyingService(service, e);
            }
        }

        public void SaveNotificationLog(IEnumerable<StaticContent> contents, IMultipleAddress multipleAddress)
        {
            // Get IP
            var currentIP = "127.0.0.1"; // Localhost, if not hosted

            if (System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                currentIP = HttpContext.Current.Request.UserHostAddress;
            }

            foreach (var staticContent in contents)
            {
                var log = new EventLog
                {
                    Action = EventAction.SendMail,
                    Date = DateTime.Now.ToUniversalTime(),
                    Ip = currentIP,
                    Target = staticContent.GetType().FullName,
                    TargetName = staticContent.Name,
                    TargetId = staticContent.Id,
                    Module = DocumentModule.ModuleName,
                    UserName = HttpContext.Current.User.Identity.Name,
                    Description =
                        multipleAddress.Addresses.Aggregate(string.Empty,
                                                            (current, recipient) =>
                                                            current +
                                                            string.Format("{0} <{1}>, ", recipient.Name,
                                                                          recipient.Address)),
                    Parameters = new XmlData("<data><item><name></name><type></type><value></value><oldValue></oldValue></item></data>")
                };

                EventLogRepository.SaveOrUpdate(log);
            }
        }

        public ServiceDocumentState GetServiceDocumentState(Guid documentId)
        {
            return ServiceDocumentStateRepository.FindAll().FirstOrDefault( x => x.Document.Id == documentId);
        }

        public IQueryOver<Service, Service> FindAllFiltered(IPrincipal principal, string permission)
        {
            return this.ServiceRepository.FindAllFiltered(principal, "View");
        }

        /// <summary>
        /// Obtiene todos los servicios para los que el usuario tiene permiso <paramref name="permission"/> y que se encuentra dentro de
        /// los Guids definidos por el parametro <paramref name="guids"/>
        /// </summary>
        /// <param name="user">Usuario al cual validar permiso</param>
        /// <param name="permission">Permiso a validar</param>
        /// <param name="guids">Listado de guids a filtrar dentro del resutado, en el caso que sea nula o vacia
        /// se retorna todos los servicios permitidos</param>
        /// <returns>
        /// listado filtrado de servicios
        /// </returns>
        public IQueryOver<Service, Service> FindAllAllowedService(IPrincipal user, string permission, IEnumerable<Guid> guids)
        {
            var results = this.FindAllFiltered(user, permission);
            if (guids != null && guids.Count() > 0 && results != null)
            {
                results = results.AndRestrictionOn(x => x.Id).IsIn(guids.ToArray());
            }
            return results;
        }

        public IQueryOver<Service, Service> FindAllFilteredNoClosed(IPrincipal principal, string permission)
        {
            return  ServiceRepository.FindAllFiltered(principal, "View").Where(x => !x.IsClosed);
        }

        public IQueryOver<Service, Service> OrderServicesQuery(IQueryOver<Service, Service> c, string column, bool @descending)
        {
            return this.ServiceRepository.OrderQueryBy(c, column, descending);
        }
    }
}
