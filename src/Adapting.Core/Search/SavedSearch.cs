namespace Adapting.Core.Search
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using Common;
    using Common.Interfaces;
    using Common.Attributes;
    using Membership;
    using NHibernate.Validator.Constraints;

    [RegistryEntity(IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    public class SavedSearch : PersistentObjectWithTypedId<Guid>, IEntity<Guid>
    {
        public SavedSearch()
        {
            this.ViewRoles = new List<Role>();
            this.EditRoles = new List<Role>();

            this.ViewUsers = new List<User>();
            this.EditUsers = new List<User>();

            this.ViewOrganizations = new List<Organization>();
            this.EditOrganizations = new List<Organization>();
        }

        public virtual string GetInitalTempSec()
        {
            return "temp_";
        }

        public virtual string GetTempCodeByUser(string usercode)
        {
            return GetTempCodeByUser(usercode, this.Id.ToString());
        }

        public virtual string GetTempCodeByUser(string usercode, string guid)
        {
            return string.Format("{2}{0}_{1}", usercode.ToLower(), guid.ToLower(), GetInitalTempSec());
        }

        public virtual bool IsBookmark()
        {
            return Operator.ToLower() != "or" && Operator.ToLower() != "and";
        }

        public virtual bool IsSearch()
        {
            return !IsBookmark() && (string.IsNullOrEmpty(Code) || !Code.StartsWith(GetInitalTempSec()));
        }

        /// <summary>
        /// Gets or sets the name of the SavedSearch.
        /// </summary>
        /// <value>The name of the searchentry.</value>
        [NotNullNotEmpty]
        public virtual string Name { get; set; }

        /// <summary>
        /// Gets or sets the code of the SavedSearch.
        /// </summary>
        public virtual string Code { get; set; }

        /// <summary>
        /// Gets or sets the date when the entity was created. Should not be modified within the
        /// life of the entity.
        /// </summary>
        /// <value>The date created.</value>
        public virtual DateTime DateCreated { get; set; }

        /// <summary>
        /// Gets or sets the date when the entity was modified. Should be update every time a change is
        /// performed to the entity.
        /// </summary>
        /// <value>The date modified.</value>
        public virtual DateTime DateModified { get; set; }

        [NotNull]
        public virtual User User { get; set; }

        public virtual string ModuleName { get; set; }

        public virtual string EntityName { get; set; }

        [SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Operator")]
        public virtual string Operator { get; set; }

        [NotNullNotEmpty]
        public virtual string SearchUrl { get; set; }

        /// <summary>
        /// Gets the roles that have permission to see the saved search
        /// </summary>
        public virtual IList<Role> ViewRoles { get; set; }

        public virtual IList<User> ViewUsers { get; set; }

        public virtual IList<Organization> ViewOrganizations { get; set; }

        /// <summary>
        /// Gets the roles that have permission to edit the saved search
        /// </summary>
        public virtual IList<Role> EditRoles { get; set; }

        public virtual IList<User> EditUsers { get; set; }

        public virtual IList<Organization> EditOrganizations { get; set; }

        public virtual SavedSearchCategory SavedSearchCategory { get; set; }
    }
}
