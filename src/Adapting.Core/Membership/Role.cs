// <copyright file="Role.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-06-13</date>
// <summary>Role entity</summary>

namespace Adapting.Core.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using System.Web;
    using Common;
    using Common.Interfaces;
    using Common.Attributes;
    using Common.Validation;
    using Contents;
    using NHibernate.Search.Attributes;
    using NHibernate.Validator.Constraints;
    using Tasks;

    /// <summary>
    /// This is the Role of a user in the application. This will determine the permissions of the
    /// <see cref="User"/> or <see cref="Organization"/> in the application.
    /// Un Role, es el papel o comportamiento que debe asumir un <see cref="User"/>, 
    /// <see cref="UserGroup"/> u <see cref="Organization"/> dentro de la aplicación.
    /// Los Roles ejercen un papel importante dentro de la aplicación, ya que los <see cref="IContent"/>s y
    /// acciones usan <see cref="Permission"/>s para permitir o denegar una acción sobre
    /// los mismos o sus herederos. Los permisos están directamente relacionados con los roles.
    /// De esta forma una acción, sólo se puede ejecutar si existe un permiso que
    /// relacione la acción con el Role al que pertenece el <see cref="User"/>, <see cref="UserGroup"/>
    /// u <see cref="Organization"/>, que está intentando ejecutar la acción o acceder al
    /// <see cref="StaticContent"/>.
    /// </summary>
    [Indexed(Index = "Role")]
    [RegistryEntityAttribute(IsSearchable = true, IsExportable = true)]
    [DataContract(Name = "Role", Namespace = "Adapting.Core.Membership")]
    public class Role : PersistentObjectWithTypedId<Guid>, IEntity<Guid>, IAuditable, IProtected, IHidden
    {
        public static string SuperUser = "__SUP__";
        public static string Partner = "__PART__";
        public static string Admin = "__ADM__";
        public static string All = "__ALL__";
        public static string Registered = "__REG__";
        public static string Passive = "__PAS__";
        public static string Archivist = "Rol.Int.Archivador";

        /// <summary>
        /// Initializes a new instance of the <see cref="Role"/> class.
        /// </summary>
        public Role()
        {
            this.Users = new List<User>();
            this.Organizations = new List<Organization>();
            this.UserGroups = new List<UserGroup>();
            this.OrganizationGroups = new List<OrganizationGroup>();
            this.UserTypes = new List<UserType>();
            this.Tasks = new List<Task>();
        }

        /// <summary>
        /// Gets or sets the name of the Role.
        /// </summary>
        /// <value>The name of the role.</value>
        [DataMember]
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(50)]
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string Name { get; set; }
        
        /// <summary>
        /// Gets or sets the code of the Role
        /// </summary>
        [DataMember]
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(70)]
        public virtual string Code { get; set; }

        /// <summary>
        /// Gets or sets the description of the Role.
        /// </summary>
        /// <value>The description of the role.</value>
        [Field(Index.Tokenized, Store = Store.Yes)]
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
        /// Gets or sets a value indicating whether this <see cref="Role"/> is hidden in the lists.
        /// </summary>
        /// <value><c>true</c> if hidden; otherwise, <c>false</c>.</value>
        [DataMember]
        public virtual bool Hidden { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="Role"/> is protected and cannot
        /// be modified.
        /// </summary>
        /// <value><c>true</c> if protected; otherwise, <c>false</c>.</value>
        public virtual bool IsProtected { get; set; }

        /// <summary>
        /// Gets the users that belong to this role.
        /// </summary>
        /// <value>The users.</value>
        public virtual IList<User> Users { get; set; }

        /// <summary>
        /// Gets the organizations that belong to this role.
        /// </summary>
        /// <value>The organizations.</value>
        public virtual IList<Organization> Organizations { get; set; }

        /// <summary>
        /// Gets the groups of users that belong to this role.
        /// </summary>
        /// <value>The groups.</value>
        public virtual IList<UserGroup> UserGroups { get; set; }

        /// <summary>
        /// Gets the groups of users that belong to this role.
        /// </summary>
        /// <value>The groups.</value>
        public virtual IList<OrganizationGroup> OrganizationGroups { get; set; }


        /// <summary>
        /// Obtiene o establece los tipos de usuario asociados al rol
        /// </summary>
        [NotEmptyList]
        public virtual IList<UserType> UserTypes { get; set; }

        /// <summary>
        /// Gets or sets the reason. Este es el motivo por el cual se realiza el cambio.
        /// </summary>
        /// <value>The reason of the change.</value>
        public virtual string Reason { get; set; }

        /// <summary>
        /// Obtiene o establece las tareas asociadas al role
        /// </summary>
        public virtual IList<Task> Tasks { get; set; }

        /// <summary>
        /// Returns a <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
        /// </summary>
        /// <returns>
        /// A <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
        /// </returns>
        public override string ToString()
        {
            return this.Name;
        }

        /// <summary>
        /// Obtiene todos los usuarios del rol que sean visibles.
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<User> GetNotHiddenUsers()
        {
            return from u in Users where !u.Hidden select u;
        }

        /// <summary>
        /// Comprueba si el usuario actual pertenece al rol
        /// </summary>
        public virtual bool IsCurrentUserInRole()
        {            
            var user = HttpContext.Current.User;

            return (this.Code == Role.All
                || (user.Identity.IsAuthenticated && this.Code == Role.Registered)
                || user.IsInRole(this.Code));
        }

        /// <summary>
        /// Obtiene el tipo de role que representa internamente (Usuario, Organización o Role)
        /// </summary>
        public virtual Type RoleType
        {
            get
            {
                var entityType = typeof(Role);
                Guid userId;
                if (this.Code.StartsWith("u") && Guid.TryParse(this.Code.Substring(1, this.Code.Length - 1), out userId))
                {
                    entityType = typeof(User);
                }
                else
                {
                    if (this.Code.StartsWith("o") && Guid.TryParse(this.Code.Substring(1, this.Code.Length - 1), out userId))
                    {
                        entityType = typeof(Organization);
                    }
                }
                return entityType;
            }
        }
    }
}