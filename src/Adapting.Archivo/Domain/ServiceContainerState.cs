using System;
using Adapting.Common;
using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Adapting.Common.Util;

namespace Adapting.Archivo.Domain
{
    using Adapting.Document.Domain;
    [RegistryEntity(SearchableCondition = "", IsSearchable = false,
        HasWorkflowCondition = "", LabeledCondition = "")]


    public class ServiceContainerState : PersistentObjectWithTypedId<Guid>, IEntity<Guid>, IAuditable
    {
        public virtual Container Container { get; set; }
        public virtual Service Service { get; set; }
        public virtual Guid FolderId { get; set; }
        public virtual string State { get; set; }
        public virtual bool IsArchived { get; set; }
        public virtual string Reason { get; set; }
        public virtual bool IsClosed { get; set; }
        public virtual string Name { get; set; }
        public virtual string Code { get; set; }
        public virtual DateTime DateCreated { get; set; }
        public virtual DateTime DateModified { get; set; }

        public virtual ServiceContainerState SetServiceContainerState(Container container, Service service, string state)
        {
            Container = container;
            Service = service;
            State = state;
            IsClosed = false;
            IsArchived = false;
            return this;
        }
        public virtual ServiceContainerState SetServiceCaseFolderState(Guid folderId, Service service, string state)
        {
            FolderId = folderId;
            Container = null;
            Service = service;
            State = state;
            IsClosed = false;
            IsArchived = false;
            return this;
        }
        public virtual string Reference
        {
            get { return Name.Sanitize(); }
        }
    }
}
