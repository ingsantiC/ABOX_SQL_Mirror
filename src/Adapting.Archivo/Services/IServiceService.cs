using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Common.Interfaces;
using Adapting.Common.Messaging;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using NHibernate;

namespace Adapting.Archivo.Services
{
    using Adapting.Document.Domain;
    public interface IServiceService:IService
    {  //Service Types
        /// <summary>
        /// Obtain a service type
        /// there are 4 service types defined 
        /// ->consulta
        /// ->préstamo
        /// ->reprografía
        /// ->envío 
        /// </summary>
        /// <param name="id">service type id</param>
        /// <returns>service type</returns>
        ServiceType GetServiceType(Guid id);

        /// <summary>
        /// Obtain a service type
        /// </summary>
        /// <param name="code">service type code</param>
        ServiceType GetServiceType(String code);

        /// <summary>
        /// Save a new service type  
        /// </summary>
        /// <param name="ServiceType">service type</param>
        /// <returns>save in the data base the service type</returns>
        ServiceType SaveServiceType(ServiceType ServiceType);

        /// <summary>
        /// Update an existing service type  
        /// </summary>
        /// <param name="ServiceType"></param>
        void UpdateServiceType(ServiceType ServiceType);

        /// <summary>
        /// Delete an existing service type
        /// </summary>
        /// <param name="ServiceType">service type that will be eliminated</param>
        void DeleteServiceType(ServiceType ServiceType);

        /// <summary>
        /// Search all service types existing
        /// </summary>
        /// <returns>a list with all service types</returns>
        IList<ServiceType> FindAllServiceType();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="code"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        IList<ServiceType> FindServiceTypeByCodeExceptActual(string code, Guid id);

        /// <summary>
        /// Método para autogenerar el código del tipo de servicio
        /// </summary>
        /// <param name="parentEntityType">Tipo de Servicio</param>
        /// <returns>Código secuencial</returns>
        string GenerateServiceTypeCode(EntityTypeBase parentEntityType);


        //Services
        /// <summary>
        /// Obtain an especific service
        /// </summary>
        /// <param name="id">Service id</param>
        /// <returns></returns>
        Service GetService(Guid id);

        /// <summary>
        /// Obtain an especific service
        /// </summary>
        /// <param name="code">Service code</param>
        /// <returns></returns>
        Service GetService(string code);

        /// <summary>
        /// Obtain an especific service optimized
        /// </summary>
        /// <param name="id">Service id</param>
        /// <returns></returns>
        Service GetServiceQ(Guid id);

        /// <summary>
        /// Obtain an especific service optimized
        /// </summary>
        /// <param name="code">Service code</param>
        /// <returns></returns>
        Service GetServiceQ(string code);

        /// <summary>
        /// Devuelve el servicio en el que se encuentra prestado el contenedor
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        Service GetService(Container container);

        /// <summary>
        /// Save a new service
        /// </summary>
        /// <param name="service">service</param>
        /// <returns></returns>
        Service SaveService(Service service);

        /// <summary>
        /// Guarda solo el servicio, sin actualizar las relaciones con documentos y contenedores
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        Service SaveServiceOnly(Service service);

        /// <summary>
        ///  Delete an existing service
        /// </summary>
        /// <param name="service">a service type that will be eliminated</param>
        void DeleteService(Service service);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="code"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        IList<Service> FindServiceByCodeExceptActual(string code, Guid id);

        /// <summary>
        /// Search all service existing
        /// </summary>
        /// <returns>>a list with all service</returns>
        IList<Service> FindAllService();

        /// <summary>
        /// Lista los servicios que no están cerrados
        /// </summary>
        /// <returns>>a list with all service no close</returns>
        IList<Service> FindAllServiceNoClose();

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
        IQueryOver<Service, Service> FindAllAllowedService(IPrincipal user, string permission, IEnumerable<Guid> guids);

        /// <summary>
        /// Obtiene todos los servicios que se encuentra dentro de los Guids definidos por el parametro <paramref name="guids"/>
        /// </summary>
        /// <param name="guids">Listado de guids a filtrar dentro del resutado, en el caso que sea nula o vacia
        /// se retorna todos los servicios</param>
        /// <returns>listado filtrado de servicios</returns>
        IQueryOver<Service, Service> FindAllServices(IEnumerable<Guid> guids);

        /// <summary>
        /// Obtiene todos los servicios que se encuentra dentro de los Guids definidos por el parametro <paramref name="guids"/>
        /// </summary>
        /// <param name="guids">Listado de guids a filtrar dentro del resutado, en el caso que sea nula o vacia
        /// se retorna todos los servicios</param>
        /// <returns>listado filtrado de servicios</returns>
        IList<Service> FindAllServicesList(IEnumerable<Guid> guids);

        /// <summary>
        /// verify if the specific service exist
        /// </summary>
        /// <param name="code">service code</param>
        /// <returns></returns>
        bool ExistService(string code);

        string ResumeService(Service service, string typeFolder);

        /// <summary>
        /// Devuelve la lista de documentos que pertenecen a un contenedor y que pueden ser prestados
        /// </summary>
        /// <param name="container"></param>
        /// <param name="service"></param>
        /// <returns></returns>
        IList<Document> GetDocumentsAvaibleToBorrow(Container container, Service service);

        string GenerateServiceCode(EntityTypeBase entityType);
        
        /// <summary>
        /// Devuelve la lista de DocumentsStates asosiados al servicio
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        IList<ServiceDocumentState> FindAllDocumentsInService(Service service);

        /// <summary>
        /// Devuelve la lista de documentos que pertenecen a un servicio en un estado específico
        /// </summary>
        /// /// <param name="service"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        IList<Document> FindAllDocumentsInServiceWithState(Service service, string state);

        ServiceDocumentState GetServiceDocumentState(Service service,Guid documentId);
        /// <summary>
        /// Devuelve la lista de ServiceDocumentState relacionadas a un servicio y contenedor
        /// </summary>
        /// <param name="service"></param>
        /// <param name="container"></param>
        /// <returns></returns>
        IList<ServiceDocumentState> FindAllServiceDocumentState(Service service, Container container);

        /// <summary>
        /// Devuelve la lista de ServiceContainerState relacionadas a un servicio y contenedor
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        IList<ServiceContainerState> FindAllServiceContainerState(Container container);

        ServiceDocumentState SaveServiceDocumentState(Service service, Document document, string state);
        bool IsAvalibleToBorrowing(Document document, Service service);
        ServiceDocumentState SaveServiceDocumentState(ServiceDocumentState serviceDocumentState);
        void SetStateBorrowing(Document document, Service service);
        void DeleteServiceDocumentState(ServiceDocumentState serviceDocumentState);
        string CloseServiceValidation(Service service);
        void CloseService(Service service,Controller controller);
        string GetOrganizacionInService(Service service);
        void OpenService(Service service);
        void Archive(Service service);
        void UnArchive(Service service);
        /// <summary>
        /// Indica si el documento correspondiente al id se encuentra o no prestado.
        /// </summary>
        /// <param name="documentId"></param>
        /// <returns></returns>
        bool IsBorrowing(Guid documentId, bool isCasefolder = false);
        /// <summary>
        /// Indica si el documento se encuentra o no prestado.
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        bool IsBorrowing(Document document);
        /// <summary>
        /// Indica si el expediente se encuentra o no prestado.
        /// </summary>
        /// <param name="casefolder"></param>
        /// <returns></returns>
        bool IsBorrowing(CaseFolder casefolder);
        ServiceDocumentState IsInService(Document document);
        /// <summary>
        /// Devuelve el listado de documentos asociados al servicio, sin importar el estado en el que se encuentren.
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        List<Document> GetDocumentsInService(Service service);


        /// <summary>
        /// Crea la relación entre el servicio y los contenedores, marcando también sus hijos como Solicitados
        /// </summary>
        /// <param name="service"></param>
        /// <param name="container"></param>
        void SolicitarPrestamoHijos(Service service, Container container);

        /// <summary>
        /// Devuelve la lista de todos los ServiceContainerState
        /// </summary>
        /// <returns></returns>
        IList<ServiceContainerState> FindAllServiceContainerState();

        /// <summary>
        /// Devuelve la lista de todos los ServiceContainerState que tiene un servicio;
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        IList<ServiceContainerState> FindAllContainersInService(Service service);

        /// <summary>
        /// Devuelve la lista de todos los ServiceContainerStateQO que tiene un servicio de forma óptima
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        IQueryable<ServiceContainerState> FindAllContainersInServiceQO(Service service);

        /// <summary>
        /// Devuelve la lista de todos los DocumentsInServiceQO que tiene un servicio de forma óptima
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        IQueryable<ServiceDocumentState> FindAllDocumentsInServiceQO(Service service);

        /// <summary>
        /// Devuelte la lista de contenedores que se encuentra en estado Realizado
        /// </summary>
        /// <returns></returns>
        IList<Container> FindAllContainersBorrowed();

        /// <summary>
        /// Devuelte la lista de contenedores que se encuentra en estado Realizado en el servicio indicado
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        IList<Container> FindAllContainersBorrowed(Service service);

        /// <summary>
        /// Indica si el contenedor enviado por parámetro que encuentra prestado (Con estado Realizado)
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        bool IsContainerBorrowed(Container container);

        /// <summary>
        /// Indica si el expediente enviado por parámetro que encuentra prestado (Con estado Realizado)
        /// </summary>
        /// <param name="folderId"></param>
        /// <returns></returns>
        bool IsCaseFolderBorrowed(Guid folderId);

        /// <summary>
        /// Indica si el contenedor enviado por parámetro que encuentra prestado (Con estado Realizado) en el servicio indicado
        /// </summary>
        /// <param name="container"></param>
        /// <param name="service"></param>
        /// <returns></returns>
        bool IsContainerBorrowed(Container container, Service service);

        /// <summary>
        /// Indica si por lo menos un contenedor hijo, o de unos de sus "nietos", está prestado en un servicio diferente al actual.
        /// </summary>
        /// <param name="container"></param>
        /// <param name="service"></param>
        /// <returns></returns>
        bool AreChildenContainerBorrowed(Container container, Service service);

        /// <summary>
        /// Indica si al menos un documento del contenedor esta prestado en un servicio diferente al indicado.
        /// </summary>
        /// <param name="container"></param>
        /// <param name="service"></param>
        /// <returns></returns>
        bool AreDocumentsInContainerBorrowed(Container container, Service service);

        /// <summary>
        /// Indica si al menos un expediente del contenedor esta prestado en un servicio diferente al indicado.
        /// </summary>
        /// <param name="container"></param>
        /// <param name="service"></param>
        /// <returns></returns>
        bool AreCaseFoldersInContainerBorrowed(Container container, Service service, bool lendContainer = false);

        /// <summary>
        /// Indica si al menos un documento de sus contenedores hijos esta prestado en un servicio diferente al indicado
        /// </summary>
        /// <param name="container"></param>
        /// <param name="service"></param>
        /// <returns></returns>
        bool AreDocumentsInChildrenContainerBorrowed(Container container, Service service);

        /// <summary>
        /// Indica si al menos un expedientes de sus contenedores hijos esta prestado en un servicio diferente al indicado
        /// </summary>
        /// <param name="container"></param>
        /// <param name="service"></param>
        /// <returns></returns>
        bool AreCaseFoldersInChildrenContainerBorrowed(Container container, Service service, bool lendContainer = false);

        /// <summary>
        /// Indica si los documentos que estan dentro del contenedor se pueden prestar.
        /// </summary>
        /// <param name="container"></param>
        /// <param name="service"></param>
        /// <returns></returns>
        bool AreDocumentsInContainerAvaibleToBorrow(Container container, Service service);

        /// <summary>
        /// Indica si los documentos que estan dentro de uno de sus contenedores hijos se pueden prestar.
        /// </summary>
        /// <param name="container"></param>
        /// <param name="service"></param>
        /// <returns></returns>
        bool AreDocumentsInChildrenContainerAvaibleToBorrow(Container container, Service service);


        /// <summary>
        /// Verifica si no están prestados él o uno de sus documentos, uno de sus hijos o sus documentos.
        /// </summary>
        /// <param name="container"></param>
        /// <param name="service"></param>
        /// <returns></returns>
        bool IsContainerAvailableToBorrow(Container container, Service service);

        /// <summary>
        /// Verifica si no están prestados él.
        /// </summary>
        /// <param name="folderId"></param>
        /// <param name="service"></param>
        /// <returns></returns>
        bool IsCaseFolderAvailableToBorrow(Guid folderId, Service service);

        /// <summary>
        /// Devuelve vacio si se puede prestar, en caso contrario retorna el mensaje de error.
        /// </summary>
        /// <param name="container"></param>
        /// <param name="service"></param>
        /// <returns></returns>
        string IsContainerAvailableToBorrowWithMessage(Container container, Service service);

        /// <summary>
        /// Devuelve vacio si se puede prestar, en caso contrario retorna el mensaje de error.
        /// </summary>
        /// <param name="folderId"></param>
        /// <param name="service"></param>
        /// <returns></returns>
        string IsCaseFolderAvailableToBorrowWithMessage(Guid folderId, Service service);

        /// <summary>
        /// Dado un servicio y el id de un contenedor, devuelve el ServiceContainerState relacionado a ambos
        /// </summary>
        /// <param name="service"></param>
        /// <param name="containerId"></param>
        /// <returns></returns>
        ServiceContainerState GetServiceContainerState(Service service, Guid containerId);

        /// <summary>
        /// Dado un servicio y el id de un expediente, devuelve el ServiceContainerState relacionado a ambos
        /// </summary>
        /// <param name="service"></param>
        /// <param name="folderId"></param>
        /// <returns></returns>
        ServiceContainerState GetServiceCaseFolderState(Service service, Guid folderId);

        /// <summary>
        /// Dado un servicio y un contenedor, devuelve el ServiceContainerState relacionado a ambos
        /// </summary>
        /// <param name="service"></param>
        /// <param name="container"></param>
        /// <returns></returns>
        ServiceContainerState GetServiceContainerState(Service service, Container container);


        /// <summary>
        /// Elimina de la base de datos el serviceContainerState enviado
        /// </summary>
        /// <param name="serviceContainerState"></param>
        void DeleteServiceContainerState(ServiceContainerState serviceContainerState);

        /// <summary>
        /// Elimina de la base de datos los ServiceContainerState relacionados al contenedor
        /// </summary>
        /// <param name="container"></param>
        void DeleteServiceContainerState(Container container);

        /// <summary>
        /// Guarda o actualiza en el repositorio de ServiceContainerState el objeto recibido
        /// </summary>
        /// <param name="serviceContainerState"></param>
        /// <returns></returns>
        ServiceContainerState SaveServiceContainerState(ServiceContainerState serviceContainerState);

        /// <summary>
        /// Actualiza el estado de la relación del contenedor con servicios diferentes al enviado.
        /// </summary>
        /// <param name="container"></param>
        /// <param name="service"></param>
        void SetStateBorrowing(Container container, Service service);

        /// <summary>
        /// Actualiza el estado de la relación del exp con servicios diferentes al enviado.
        /// </summary>
        /// <param name="folderId"></param>
        /// <param name="service"></param>
        void SetStateBorrowing(Guid folderId, Service service);
        /// <summary>
        /// Obtiene el valor del metadato MirrorField en un documento
        /// </summary>
        /// <param name="document"> documento que tiene el metadato</param>
        /// <param name="docCode"> codigo del metadato dentro del documento</param>
        /// <returns></returns>
        string GetValue(Document document, string docCode);

        /// <summary>
        /// Cambia el estado de los documentos del listado, a devuelto y cierra la relación con el servicio.
        /// </summary>
        /// <param name="serviceDocumentStates"></param>
        void DevolverDocumentos(List<ServiceDocumentState> serviceDocumentStates);

        /// <summary>
        /// Cambia el estado de los contenedores del listado, a devuelto y cierra la relación con el servicio, al igual que los documentos que están en él.
        /// </summary>
        /// <param name="serviceContainerStates"></param>
        void DevolverContenedores(List<ServiceContainerState> serviceContainerStates);

        /// <summary>
        /// Pasa a Realizado el contenedor dentro del servicio y todos sus hijos
        /// </summary>
        /// <param name="service"></param>
        /// <param name="container"></param>
        void PrestarContenedorEHijos(Service service, Container container);


        /// <summary>
        /// Carga solo los contenedores y documentos que se deben mostrar en el listado
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        Service ShowContentsInList(Service service);

        List<Container> GetContainersInService(Service service);
        List<Guid> GetCaseFoldersInService(Service service);

        void SaveNotificationLog(IEnumerable<StaticContent> contents, IMultipleAddress multipleAddress);


        void AfterServiceNotification(Service service, IList<User> recipients, User sender);

        ServiceDocumentState GetServiceDocumentState(Guid documentId);

        string GetHijosConcatenados(Container container, Service service, string hijos);

        List<ServiceContainerState> GetStatesChildren(Container container, Service service,
                                                      List<ServiceContainerState> serviceContainerStates);

        /// <summary>
        /// Lista todos los servicios que pueda ver un usuario según su permiso
        /// </summary>
        /// <param name="principal"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        IQueryOver<Service, Service> FindAllFiltered(IPrincipal principal, string permission);

        /// <summary>
        /// Lista todos los servicios que no estén cerrados que pueda ver un usuario según su permiso
        /// </summary>
        /// <param name="principal"></param>
        /// <param name="permission"></param>
        /// <returns></returns>
        IQueryOver<Service, Service> FindAllFilteredNoClosed(IPrincipal principal, string permission);

        /// <summary>
        /// Establece el valor por el que se va a ordenar la consulta sobre los servicios.
        /// </summary>
        /// <param name="c"></param>
        /// <param name="column"></param>
        /// <param name="descending"></param>
        /// <returns></returns>
        IQueryOver<Service, Service> OrderServicesQuery(IQueryOver<Service, Service> c, string column, bool @descending);

        /// <summary>
        /// Devuelve información sobre el servicio con la estructura (prestados/total docs) (prestados/total conts)
        /// </summary>
        /// <param name="service"></param>
        /// <returns></returns>
        string GetInfoService(Service service);

        /// <summary>
        /// Devuelve el último servicio creado en el año y del tipo indicado.
        /// </summary>
        /// <param name="year"></param>
        /// <param name="serviceType"></param>
        /// <returns></returns>
        Service LastServiceInYear(int year, string serviceType);
    }
}
