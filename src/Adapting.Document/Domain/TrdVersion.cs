using System;
using System.Runtime.Serialization;

namespace Adapting.Document.Domain
{
    using Adapting.Common;
    using Adapting.Common.Attributes;
    using Adapting.Common.Interfaces;
    using Adapting.Core.Contents;
    using Adapting.Core.Search.Lucene;
    using NHibernate.Search.Attributes;
    using NHibernate.Validator.Constraints;

    [RegistryEntityAttribute(IsExportable = false, IsImportable = false, IsAjaxImportable = false)]
    [DataContract(Name = "TrdVersion", Namespace = "Adapting.Document.Domain")]
    public class TrdVersion : PersistentObjectWithTypedId<Guid>, IAuditable
    {
        [NotNullNotEmpty]
        public virtual string Name { get; set; }
        [NotNullNotEmpty]
        public virtual string Description { get; set; }
        [NotNullNotEmpty]
        public virtual string Author { get; set; }
        [NotNullNotEmpty]
        public virtual string VersionLabel { get; set; }
        public virtual string LastVersion { get; set; }
        // IsTVD=true y IsValid=false,Esta es una version historica sin contenidos activos. IsActive=false
        // IsTVD=true y IsValid=true,Esta es una version historica con contenidos activos. IsActive=false
        // IsTVD=false y IsValid=false,Esta es una version para activar. IsActive=false
        // IsTVD=false y IsValid=true y IsActive=true,Esta es una version activa.
        public virtual bool IsActive { get; set; }
        public virtual bool IsTVD { get; set; }
        public virtual bool IsValid { get; set; }
        public virtual bool IsHidden { get; set; }
        public virtual DateTime? ActivationDate { get; set; }
        public virtual string CreatedBy { get; set; }
        public virtual string ValidatedBy { get; set; }
        public virtual string ApprovedBy { get; set; }
        public virtual DateTime? StartDateOfPeriod { get; set; }
        public virtual DateTime? EndDateOfPeriod { get; set; }
        public virtual string XmlTrd { get; set; }
        public virtual DateTime DateCreated { get; set; }
        public virtual DateTime DateModified { get; set; }
        public virtual string Reason { get; set; }
        public virtual string XmlTrdInitialValue { get; set; }
        public virtual string XmlTrdInitialDescription { get; set; }
        public virtual DateTime? DateModifiedToEdit { get; set; }

        public virtual bool LoadingInputTrd { get; set; }

        /// <summary>
        /// Encargado de guardar el valor para el porcentaje realizado por el Job de permisos Trd
        /// </summary>
        public virtual string CountPermission { get; set; }

        public override bool Equals(object obj)
        {
            var trdVersion = obj as TrdVersion;

            return trdVersion != null &&
                Id == trdVersion.Id &&
                Author == trdVersion.Author;
        }

        public override int GetHashCode()
        {
            var hashCode = -1382872544;
            hashCode = hashCode * -1521134295 + Id.GetHashCode();
            hashCode = hashCode * -1521134295 + Author.GetHashCode();

            return hashCode;
        }
    }
}
