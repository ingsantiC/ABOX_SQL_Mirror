// <copyright file="OrganizationGroup.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-06-20</date>
// <summary>OrganizationGroup</summary>

namespace Adapting.Core.Membership
{
    using System;
    using System.Collections.Generic;
    using Common;
    using Common.Interfaces;
    using NHibernate.Validator.Constraints;

    /// <summary>
    /// Represents a group of organizations.
    /// </summary>
    public class OrganizationGroup : PersistentObjectWithTypedId<Guid>, IEntity<Guid>, IHasRoles
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationGroup"/> class.
        /// </summary>
        public OrganizationGroup()
        {
            this.Organizations = new List<Organization>();
            this.Roles = new List<Role>();
        }

        /// <summary>
        /// Gets or sets the name of the group.
        /// </summary>
        /// <value>The name of the group.</value>
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(1, 100)]
        public virtual string Name { get; set; }


        /// <summary>
        /// Gets or sets the code of the group
        /// </summary>
        [Length(20)]
        public virtual string Code { get; set; }

        /// <summary>
        /// Gets or sets the description of the Group.
        /// </summary>
        /// <value>The description of the group.</value>
        public virtual string Description { get; set; }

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

        /// <summary>
        /// Gets the organizations that belong to this group.
        /// </summary>
        /// <value>The organizations.</value>
        public virtual IList<Organization> Organizations { get; set; }

        /// <summary>
        /// Gets the roles that belong to this organization.
        /// </summary>
        /// <value>The users.</value>
        public virtual IList<Role> Roles { get;  set; }

    }
}