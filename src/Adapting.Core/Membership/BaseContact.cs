using Adapting.Common;

namespace Adapting.Core.Membership
{
    using System;
    using System.Runtime.Serialization;
    using Adapting.Common.Interfaces;
    using Adapting.Common.NH;
    using Adapting.Common.Validation;
    using Adapting.Core.Application;
    using Common.Attributes;
    using Contents;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Search.Attributes;
    using NHibernate.Search.Bridge.Builtin;
    using NHibernate.Validator.Constraints;
   

    [Indexed(Index = "BaseContact")]
    //[RegistryEntityAttribute(IsSearchable = true, IsExportable = true)]
    [DataContract(Name = "BaseContact", Namespace = "Adapting.Core.Membership")]
    [RegistryEntity(IsExportable = true, IsImportable = true, IsAjaxImportable = true, IsSearchable = true)]
    public class BaseContact : PersistentObjectWithTypedId<Guid>, IEntity<Guid>
    {        

        [NotNullNotEmpty]
        public virtual string IdType { get; set; } 

        [NotNullNotEmpty]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string Code { get; set; }

        [NotNullNotEmpty]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string Name { get; set; }

        [NotNullNotEmpty]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string LastName { get; set; }

        [NotNullNotEmpty]
        public virtual string Address { get; set; }

        [NotNullNotEmpty]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(StringBridge))]
        public virtual string Email { get; set; }

        [ValidDate]
        public virtual DateTime DateCreated { get; set; }
        [ValidDate]
        public virtual DateTime DateModified { get; set; }

        public virtual int ExternalId { get; set; }

        public virtual string Country { get; set; }

        public virtual string Department { get; set; }       
    
        public virtual string Municipality { get; set; }       

        public virtual bool Enabled { get; set; }

        public virtual string Phone { get; set; }

        public virtual string CellPhone { get; set; }
  
        public virtual string SenderName { get; set; }
               
        public virtual string Type { get; set; }       

        public virtual void RegisterActionLog(string properties,string oldValues,string newValues,string description, StaticContent  document )
        {
            var vecProperties = properties.Split(';');
            var vecOldValues = oldValues.Split(';');
            var vecNewValues = newValues.Split(';');
            var Params = AuditModule.GetUpdatedData(this, vecProperties, vecOldValues, vecNewValues);
            AuditModule.Description = description ;
            EventLog eventLog = AuditModule.LogEvent(EventAction.Update, document , document .Id, Params);
            var auditService = ServiceLocator.Current.GetInstance<IAuditService>();
            auditService.RegisterEntityAction(eventLog);
        }

    }

}
