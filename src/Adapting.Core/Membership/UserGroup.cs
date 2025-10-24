// <copyright file="UserGroup.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-06-27</date>
// <summary>User Group entity</summary>

namespace Adapting.Core.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using Common;
    using Common.Interfaces;
    using Common.Attributes;
    using NHibernate.Validator.Constraints;
    using NHibernate.Search.Attributes;

    /// <summary>
    /// Represents a group of users.
    /// </summary>
    [Indexed(Index = "UserGroup")]
    [RegistryEntityAttribute(IsSearchable = true, IsExportable = true)]
    [DataContract(Name = "UserGroup", Namespace = "Adapting.Core.Membership")]
    public class UserGroup : PersistentObjectWithTypedId<Guid>, IEntity<Guid>, IHasRoles
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserGroup"/> class.
        /// </summary>
        public UserGroup()
        {
            this.Users = new List<User>();
            this.Roles = new List<Role>();
        }

        /// <summary>
        /// Gets or sets the group name.
        /// </summary>
        /// <value>The name of the group.</value>
        [DataMember]
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(100)]
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string Name { get; set; }

        /// <summary>
        /// Gets or sets the code of the group
        /// </summary>
        [DataMember]
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(20)]
        public virtual string Code { get; set; }

        /// <summary>
        /// Gets or sets the description of the Group.
        /// </summary>
        /// <value>The description of the group.</value>
        [DataMember]
        public virtual string Description { get; set; }

        /// <summary>
        /// Gets or sets the date when the entity was created. Should not be modified within the
        /// life of the entity.
        /// </summary>
        /// <value>The date created.</value>
        [Field(Index.UnTokenized, Store = Store.No)]
        public virtual DateTime DateCreated { get; set; }

        /// <summary>
        /// Gets or sets the date when the entity was modified. Should be update every time a change is
        /// performed to the entity.
        /// </summary>
        /// <value>The date modified.</value>
        [Field(Index.UnTokenized, Store = Store.No)]
        public virtual DateTime DateModified { get; set; }

        /// <summary>
        /// Gets the users that belong to this group.
        /// </summary>
        /// <value>The users.</value>
        public virtual IList<User> Users { get; set; }

        /// <summary>
        /// Gets the roles that belong to this group.
        /// </summary>
        /// <value>The users.</value>
        public virtual IList<Role> Roles { get; set; }

        /// <summary>
        /// Obtiene todos los usuarios del grupo que sean visibles.
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<User> GetNotHiddenUsers()
        {
            return from u in Users where !u.Hidden select u;
        }
    }
}