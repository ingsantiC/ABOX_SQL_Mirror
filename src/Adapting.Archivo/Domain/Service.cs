namespace Adapting.Archivo.Domain
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using Services;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Interfaces;
    using Core.Metadata;
    using Document.Domain;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Search.Attributes;


    [Indexed(Index = "Service")]
    [RegistryEntity(SearchableCondition = "Services", IsSearchable = true,
        HasWorkflowCondition = "Services", LabeledCondition = "")]
    [DataContract(Name = "Service", Namespace = "Adapting.Archivo.Domain")]
      
    public class Service :StaticContent, IWorkflableContent,IAuditable
    {  
        public override string Reference
        {
            get { return Name.Sanitize(); }
        }
        private IServiceService _serviceService;
        private IServiceService ServiceService
        {
            get
            {
                return _serviceService ??
                       (_serviceService = ServiceLocator.Current.GetInstance<IServiceService>());
            }
        }
        public static string RootCode = "RootService";
        public virtual EntityTypeBase EntityType { get; set; }
        public virtual DateTime FechaInicioServicio { get; set; }
        public virtual DateTime FechaFin { get; set; }
        public virtual string Autor { get; set; }
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string WorkflowState {get;set;}
        public virtual DateTime WorkflowStateDate { get; set;}
        public virtual IList<ServiceDocumentState> ServiceDocumentStates { get; set; }
        public virtual IList<ServiceContainerState> ServiceContainerStates { get; set; }
        private IQueryable<ServiceDocumentState> _serviceDocumentStatesQO;
        public virtual IQueryable<ServiceDocumentState> ServiceDocumentStatesQO {
            get
            {
                return _serviceDocumentStatesQO ?? ServiceService.FindAllDocumentsInServiceQO(this);
            }
            set { _serviceDocumentStatesQO = value; }
        }
        private IQueryable<ServiceContainerState> _serviceContainerStatesQO { get; set; }
        public virtual IQueryable<ServiceContainerState> ServiceContainerStatesQO
        {
            get
            {
                return _serviceContainerStatesQO ?? ServiceService.FindAllContainersInServiceQO(this);
            }
            set { _serviceContainerStatesQO = value; }
        }
        public virtual IList<Keyword> Keywords { get; set; }
        public virtual string Motivo { get; set; }
        public virtual bool IsClosed { get; set; }
        public virtual bool IsArchived { get; set; }

        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string Issue
        {
            get { return this.Name; }
            set
            {
                this.Name = value;
            }
        }

        public virtual string Organization { get; set; }
        public virtual void AddDocument(Document document,string state)
        {
            if (ServiceDocumentStates == null)
            {
                ServiceDocumentStates = new List<ServiceDocumentState>();
            }
            var serviceDocumentState = new ServiceDocumentState();
            
            serviceDocumentState.SetServiceDocumentState(document, this, state);
            this.ServiceDocumentStates.Add(serviceDocumentState);
        }
       
        public virtual void AddContainer(Container container, string state)
        {
            if (ServiceContainerStates == null)
                ServiceContainerStates = new List<ServiceContainerState>();

            var serviceContainerState = new ServiceContainerState();

            serviceContainerState.SetServiceContainerState(container, this, state);
            this.ServiceContainerStates.Add(serviceContainerState);
        }

        public virtual void AddCaseFolder(Guid folderId, string state)
        {
            if (ServiceContainerStates == null)
                ServiceContainerStates = new List<ServiceContainerState>();

            var serviceContainerState = new ServiceContainerState();

            serviceContainerState.SetServiceCaseFolderState(folderId, this, state);

            this.ServiceContainerStates.Add(serviceContainerState);
        }
        public virtual void AddKeyWord(Keyword keyword)
        {
            if (Keywords == null)
            {
                Keywords = new List<Keyword>();
            }

            this.Keywords.Add(keyword);
        }
        /// <summary>
        /// Método para saber cuales documentos
        /// se encuentran en estado de préstamo
        /// </summary>
        /// <returns>Lista con los documentos prestado</returns>
        public virtual string Reason { get; set; }

        /// <summary>
        /// Gets the parent.
        /// </summary>
        /// <value>The parent.</value>
        public  virtual  IList<ServiceDocumentState> GetDocumentosPrestados()
        {
           if(ServiceDocumentStates==null)
               ServiceDocumentStates=new List<ServiceDocumentState>();
           
           return ServiceDocumentStates.Where(x => x.State.Equals("Realizado")).ToList();
        }
        public virtual IList<ServiceDocumentState> GetDocumentosSolicitados()
        {
            if (ServiceDocumentStates == null)
                ServiceDocumentStates = new List<ServiceDocumentState>();

            return ServiceDocumentStates.Where(x => x.State.Equals("Solicitado")).ToList();
        }
        public virtual IList<ServiceDocumentState> GetDocumentosCerrados()
        {
            if (ServiceDocumentStates == null)
                ServiceDocumentStates = new List<ServiceDocumentState>();

            return ServiceDocumentStates.Where(x => x.State.Equals("Cerrado")).ToList();
        }
        public virtual IList<ServiceDocumentState> GetDocumentosRechazados()
        {
            if (ServiceDocumentStates == null)
                ServiceDocumentStates = new List<ServiceDocumentState>();

            return ServiceDocumentStates.Where(x => x.State.Equals("Rechazado")).ToList();
        }
        public virtual IList<ServiceContainerState> GetContenedoresPrestados()
        {
            if(ServiceContainerStates==null)
                ServiceContainerStates= new List<ServiceContainerState>();
            return ServiceContainerStates.Where(x => x.State.Equals("Realizado")).ToList();
        }
        public virtual IList<ServiceContainerState> GetContenedoresSolicitados()
        {
            if (ServiceContainerStates == null)
                ServiceContainerStates = new List<ServiceContainerState>();
            return ServiceContainerStates.Where(x => x.State.Equals("Solicitado")).ToList();
        }
        public virtual IList<ServiceContainerState> GetContenedoresCerrados()
        {
            if (ServiceContainerStates == null)
                ServiceContainerStates = new List<ServiceContainerState>();
            return ServiceContainerStates.Where(x => x.State.Equals("Cerrado")).ToList();
        }
        public virtual IList<ServiceContainerState> GetContenedoresRechazados()
        {
            if (ServiceContainerStates == null)
                ServiceContainerStates = new List<ServiceContainerState>();
            return ServiceContainerStates.Where(x => x.State.Equals("Rechazado")).ToList();
        }
        public virtual int CountDocumentosPrestados()
        {
            if (ServiceDocumentStatesQO == null)
                return 0;

            return ServiceDocumentStatesQO.Count(x => x.State.Equals("Realizado"));
        }
        public virtual int CountDocumentosSolicitados()
        {
            if (ServiceDocumentStatesQO == null)
                return 0;

            return ServiceDocumentStatesQO.Count(x => x.State.Equals("Solicitado"));
        }
        public virtual int CountDocumentosCerrados()
        {
            if (ServiceDocumentStatesQO == null)
                return 0;

            return ServiceDocumentStatesQO.Count(x => x.State.Equals("Cerrado"));
        }
        public virtual int CountDocumentosRechazados()
        {
            if (ServiceDocumentStatesQO == null)
                return 0;

            return ServiceDocumentStatesQO.Count(x => x.State.Equals("Rechazado"));
        }
        public virtual int CountContenedoresPrestados()
        {
            if (ServiceContainerStatesQO == null)
                return 0;
            return ServiceContainerStatesQO.Count(x => x.State.Equals("Realizado"));
        }
        public virtual int CountContenedoresSolicitados()
        {
            if (ServiceContainerStatesQO == null)
                return 0;
            return ServiceContainerStatesQO.Count(x => x.State.Equals("Solicitado"));
        }
        public virtual int CountContenedoresCerrados()
        {
            if (ServiceContainerStatesQO == null)
                return 0;
            return ServiceContainerStatesQO.Count(x => x.State.Equals("Cerrado"));
        }
        public virtual int CountContenedoresRechazados()
        {
            if (ServiceContainerStatesQO == null)
                return 0;
            return ServiceContainerStatesQO.Count(x => x.State.Equals("Rechazado"));
        }
        public virtual  bool IsDocumentBorrowing(Document document)
        {
            var field = document.GetFieldValue("Doc.DatosRetDisp.Prestado");
            if (field != null && field.Value.Equals("true"))
                return true;
            return false;
        }
        public virtual Guid WorkflowId
        {
            get

            {
                var workflow = this.EntityType.AssociatedWorkflow;
                return workflow != null ? workflow.Id : Guid.Empty;

            }

        }
        /// <summary>
        /// Obtiene el nombre del workflow asociado a este expediente (puede venir heredado)
        /// </summary>
        public virtual string WorkflowName
        {
            get

            {
                var workflow = this.EntityType.AssociatedWorkflow;
                return workflow != null ? workflow.Name.SingleString : string.Empty;
            }

        }
        public virtual bool AreAllDocumentsReturned()
        {
            foreach (var serviceDocumentState in ServiceDocumentStates)
            {
                if (serviceDocumentState.State.Equals("Realizado"))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
