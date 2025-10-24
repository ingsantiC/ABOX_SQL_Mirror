// <copyright file="Organization.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-06-09</date>
// <summary>Organization entity</summary>

namespace Adapting.Core.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Runtime.Serialization;
    using Common;
    using Common.Interfaces;
    using Common.Attributes;
    using Contents;
    using Metadata;
    using NHibernate.Search.Attributes;
    using NHibernate.Validator.Constraints;
    using Web.Contents;

    /// <summary>
    /// Represents an organization or user community.
    /// </summary>
    [Indexed(Index = "Organization")]
    [RegistryEntityAttribute(IsSearchable = true, IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    [DataContract(Name = "Organization", Namespace = "Adapting.Core.Membership")]
    public class Organization : PersistentObjectWithTypedId<Guid>, IEntity<Guid>, IAuditable, IComposite<Organization>, IHasRoles, IHasContent
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Organization"/> class.
        /// </summary>
        public Organization()
        {
            this.Users = new List<User>();
            this.OrganizationGroups = new List<OrganizationGroup>();
            this.Content = new OrganizationContent();
            this.Roles = new List<Role>();
        }

        public static string RootCode = "rootOrganization";


        /// <summary>
        /// Gets or sets the name of the organization.
        /// </summary>
        /// <value>The name of the organization.</value>
        [DataMember]
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(Max = 250)]
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string Name { get; set; }

        /// <summary>
        /// Gets or sets the description of the organization.
        /// </summary>
        /// <value>The description of the organization.</value>
        [DataMember]
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string Description { get; set; }

        /// <summary>
        /// Gets or sets the code of the Role
        /// </summary>
        [DataMember]
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(50)]
        [Field(Index.Tokenized, Store = Store.Yes)]
        public virtual string Code { get; set; }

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
        /// Gets the users that belong to this organization.
        /// </summary>
        /// <value>The users.</value>
        public virtual IList<User> Users { get;  set; }

        /// <summary>
        /// Gets the roles that belong to this organization.
        /// </summary>
        /// <value>The users.</value>
        public virtual IList<Role> Roles { get; set; }

        /// <summary>
        /// Gets the organization groups to where this organization belongs.
        /// </summary>
        /// <value>The organization groups.</value>
        public virtual IList<OrganizationGroup> OrganizationGroups { get; set; }

        /// <summary>
        /// Gets or sets the type of the organization.
        /// </summary>
        /// <value>The type of the organization.</value>
        public virtual OrganizationType OrganizationType { get; set; }

        /// <summary>
        /// Establece si la organización está activada/desactivada
        /// </summary>
        public virtual bool Enabled { get; set; }

        //Implementamos la jerarquía, por si las categorías son jerárquicas

        private IList<Organization> children;

        /// <summary>
        /// Devuelve todos los contenidos de un tipo T
        /// </summary>
        /// <returns>Los contenidos de un determinado tipo</returns>
        public virtual IList<Organization> GetContents()
        {
           try
            {
                var session = new NHibernate.Burrow.BurrowFramework().GetSession(typeof(Organization));

                var query = string.Format("from {0} where Parent=:parent", typeof(Organization).FullName);
                var hql = session.CreateQuery(query).SetParameter("parent", this);

                var list = hql.List<Organization>();

                return list;
            }
            catch (NHibernate.Burrow.Exceptions.ConversationUnavailableException)
            {
                return new List<Organization>();
            }
            catch (NHibernate.TransientObjectException)
            {
                return new List<Organization>();
            }
        }


        /// <summary>
        /// Gets the children.
        /// </summary>
        /// <value>The children.</value>
        public virtual IList<Organization> Children
        {
            get { return children ?? (children = this.GetContents().OrderBy(x => x.Name).ToList()); }
        }

        public virtual void AddChildren(Organization item)
        {
            if (item != null)
            {
                this.Children.Add(item);
                item.Parent = this;
            }
        }

        public virtual void RemoveChildren(Organization item)
        {
            if (item == null)
            {
                return;
            }

            this.Children.Remove(item);
            item.Parent = null;
        }

        /// <summary>
        /// Añade un usuario a la organización y añade la organización al usuario
        /// </summary>
        /// <param name="user"></param>
        public virtual void AddUser(User user)
        {
            if (!this.Users.Contains(user))
            {
                this.Users.Add(user);
            }

            if (!user.Organizations.Contains(this))
            {
                user.Organizations.Add(this);
            }
        }

        /// <summary>
        /// Elimina un usuario de la organización y elimina la organización del usuario.
        /// </summary>
        /// <param name="user"></param>
        public virtual void RemoveUser(User user)
        {
            if (this.Users.Contains(user))
            {
                this.Users.Remove(user);

            }
            if (user.Organizations.Contains(this))
            {
                user.Organizations.Remove(this);
            }


        }

        /// <summary>
        /// Gets the parent organization. This permits a <see cref="Organization"/> hierarchy.
        /// </summary>
        /// <value>The parent menu entry.</value>
        public virtual Organization Parent { get; set; }

        /// <summary>
        /// Obtiene o establece el contenido asociado. Esto sirve para añadir los metadatos a las organizaciones
        /// de una forma homogenea al resto de contenidos.
        /// </summary>
        /// <value>El contenido asociado a la organización.</value>
        public virtual StaticContent Content { get; set; }

        /// <summary>
        /// Gets the schemas. Es decir, las secciones de metadatos.
        /// </summary>
        /// <value>The schemas.</value>
        public virtual IList<Schema> Schemas
        {
            get { return this.Content.Schemas; }
        }

        /// <summary>
        /// Gets the metadata. Un diccionario con los campos y los valores.
        /// </summary>
        /// <value>The metadata dictionary.</value>
        [Field(Index.Tokenized, Store = Store.Yes)]
        [FieldBridge(typeof(MetadataBridge))]
        public virtual IDictionary<IProperty, IPropertyValue> Metadata
        {
            get { return this.Content.Metadata; }
        }

        /// <summary>
        /// Gets or sets the reason. Este es el motivo por el cual se realiza el cambio.
        /// </summary>
        /// <value>The reason of the change.</value>
        public virtual string Reason { get; set; }

        /// <summary>
        /// Por defecto esta en vacio y sera el encargado de propagar la version de Trd a los hijos
        /// </summary>
        public virtual string AllowEditTrd { get; set; }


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
        /// Obtiene todos los usuarios de la organización que sean visibles.
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<User> GetNotHiddenUsers()
        {
            return from u in Users where !u.Hidden select u;
        }

        public override bool Equals(object obj)
        {
            var org = obj as Organization;

            if (org != null)
            {
                return org.Code == this.Code;
            }

            return false;
        }
    }
}