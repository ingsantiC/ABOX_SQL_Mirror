// <copyright file="User.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-05-29</date>
// <summary>User entity</summary>

namespace Adapting.Core.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using System.Linq;
    using System.Runtime.Serialization;
    using Common;
    using Common.Interfaces;
    using Common.Lucene;
    using Common.Attributes;
    using Contents;
    using Metadata;
    using NHibernate.Search.Attributes;
    using NHibernate.Validator.Constraints;
    using Web.Contents;

    /// <summary>
    /// Representa un usuario
    /// </summary>
    [Indexed(Index = "User")]
    [RegistryEntityAttribute(IsSearchable = true, IsExportable = true, IsImportable = true,IsAjaxImportable = true)]
    [DataContract(Name = "User", Namespace = "Adapting.Core.Membership")]
    [SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "Había que poner algo por problemas con NHibernate")]
    public class User : PersistentObjectWithTypedId<Guid>, IEntity<Guid>, IHasRoles, IAuditable, IHasContent, IProtected, IHidden, IComparable
    {
        /// <summary>
        /// Nombre de usuario del usuario para pruebas del partner
        /// </summary>
        public static string Test = "test";

        public static string RootCode = "RootUser";

        private string fullname;

        /// <summary>
        /// En la edición no sabemos la contraseña (esta cifrada) por tanto utilizamos una 
        /// constante  para comprobar si un usuario ha cambiado la contraseña o no
        /// </summary>
        public static string DefaultPassword = "carcamusa";

        public static string DefaultPhotoId = "6D0E4045-1422-46C4-B240-F639C415630B";

     

        /// <summary>
        /// Initializes a new instance of the <see cref="User"/> class.
        /// </summary>
        public User()
        {
            this.Content = new UserContent();
            this.Organizations = new List<Organization>();
            this.Roles = new List<Role>();
            this.UserGroups = new List<UserGroup>();
            this.FilesDownloaded = new List<File>();
        }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>The name of the user.</value>
        [DataMember]
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(Min = 2, Max = 50)]
        [Field(Index.UnTokenized, Store = Store.Yes)]
        [Boost(1.5f)]
        //[Analyzer(typeof(StandardAnalyzer))]
        public virtual string UserName { get; set; }

        /// <summary>
        /// Gets or sets the password of the user.
        /// </summary>
        /// <value>The password of the user.</value>
        [NotNullNotEmpty]
        public virtual string Password { get; set; }                 

        /// <summary>
        /// Gets or sets the salt.
        /// </summary>
        /// <value>The salt.</value>
        public virtual string Salt { get; set; }

        public virtual int? FailedLoginAttempt { get; set; }

        public virtual DateTime? LastLoginAttempt { get; set; }

        /// <summary>
        /// Gets or sets the email of the user.
        /// </summary>
        /// <value>The email.</value>
        [DataMember]
        [NotNullNotEmpty]
        [Length(Max = 100)]
        [Email]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [Boost(2.0f)]
        //[Analyzer(typeof(StandardAnalyzer))]
        public virtual string Email { get; set; }

        /// <summary>
        /// Gets or sets the name of the user
        /// </summary>
        [DataMember]
        [NotNullNotEmpty]
        [Length(Min=2, Max = 150)]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [Boost(2.0f)]
        public virtual string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the lastname of the user
        /// </summary>
        [DataMember]
        [Length(Max = 150)]
        [Field(Index.Tokenized, Store = Store.Yes)]
        [Boost(2.2f)]
        public virtual string LastName { get; set; }       

        /// <summary>
        /// Gets or sets the date when the entity was created. Should not be modified within the
        /// life of the entity.
        /// </summary>
        /// <value>The date created.</value>
        [Field(Index.UnTokenized, Store=Store.No)]
        public virtual DateTime DateCreated { get; set; }

        /// <summary>
        /// Gets or sets the date when the entity was modified. Should be update every time a change is
        /// performed to the entity.
        /// </summary>
        /// <value>The date modified.</value>
        [Field(Index.UnTokenized, Store = Store.No)]
        public virtual DateTime DateModified { get; set; }

        /// <summary>
        /// Gets or sets the last time the user logged on. If null, the user has not yet logged on.
        /// </summary>
        /// <value>The last login date.</value>
        public virtual DateTime? LastLogOnDate { get; set; }

        /// <summary>
        /// Gets or sets the date the user login will expire. If null, it will not expire.
        /// </summary>
        /// <value>The login expiration date.</value>
        public virtual DateTime? LogOnExpirationDate { get; set; }

        /// <summary>
        /// Gets or sets the days the user login will expire. If null, it will not expire.
        /// </summary>
        /// <value>The login expiration day.</value>
        public virtual string ExpirationIntervalNumber { get; set; }

        /// <summary>
        /// Gets or sets the expiration type
        /// </summary>
        /// <value>Expiration type</value>
        public virtual string ExpirationOption { get; set; }

        public virtual string MembershipProviders { get; set; }      

        public virtual string Totp { get; set; }

        public virtual DateTime? TotpTimeStamp { get; set; }

        /// <summary>
        /// Optiene o asigna la fecha de desactivación del usuario.
        /// </summary>
        /// <value>Fecha de desactivación del usuario.</value>
        public virtual DateTime? DeactivationDate { get; set; }


        // <summary>
        /// Optiene o asigna la fecha de OLDdesactivación del usuario.
        /// </summary>
        /// <value>Fecha de OLDdesactivación del usuario.</value>
        public virtual DateTime? OldDeactivationDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="User"/> is hidden.
        /// </summary>
        /// <value><c>true</c> if hidden; otherwise, <c>false</c>.</value>
        public virtual bool Hidden { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="User"/> is enabled. If it is not
        /// enabled, the user shouldn't be able to log on.
        /// </summary>
        /// <value><c>true</c> if enabled; otherwise, <c>false</c>.</value>
        public virtual bool Enabled { get; set; }

        /// <summary>
        /// Gets or sets the user image (FileContets)
        /// </summary>
        public virtual Guid? Photo { get; set; }

        /// <summary>
        /// Gets or sets the default language for this user
        /// </summary>
        public virtual string DefaultLanguage { get; set; }

        /// <summary>
        /// Indica si el usuario permite recibir correo electrónico o no
        /// </summary>
        public virtual bool AllowMailing { get; set; }

        /// <summary>
        /// Indica si el usuario permite recibir correo electrónico al momento de crear un nuevo usuario
        /// </summary>
        public virtual bool AllowInfoToUser { get; set; }

        /// <summary>
        /// Indica si la entidad esta protegida (no puede ser editada ni eliminada)
        /// </summary>
        public virtual bool IsProtected { get; set; }

        /// <summary>
        /// Indica si el usuario ha aceptado el EULA
        /// </summary>
        public virtual bool IsEulaConfirmed {
            get { return EulaConfirmedIdLog != null; }
            set
            {
                if (!value)
                {
                    EulaConfirmedIdLog = null;
                }
                else
                {
                    if (EulaConfirmedIdLog == null)
                    {
                        EulaConfirmedIdLog = 0;
                    }
                }
            } }

        /// <summary>
        /// Id del AccesLog que se acepto el eula
        /// </summary>
        public virtual int? EulaConfirmedIdLog { get; set; }  

        /// <summary>
        /// Gets the organizations to where this user belongs.
        /// </summary>
        /// <value>The organizations.</value>   
        [DataMember]
        [Field(Index.UnTokenized, Store = Store.No)]
        [FieldBridge(typeof(EntityListBridge))]
        public virtual IList<Organization> Organizations { get; set; }

        /// <summary>
        /// Gets the roles to where this user belongs.
        /// </summary>
        /// <value>The roles.</value>        
        [Field(Index.UnTokenized, Store = Store.No)]
        [FieldBridge(typeof(EntityListBridge))]
        public virtual IList<Role> Roles { get; set; }

        /// <summary>
        /// Gets the user groups to where this user belongs.
        /// </summary>
        /// <value>The user groups.</value>
        [Field(Index.UnTokenized, Store = Store.No)]
        [FieldBridge(typeof(EntityListBridge))]
        public virtual IList<UserGroup> UserGroups { get; set; }

        /// <summary>
        /// Gets the files downloaded by this user.
        /// </summary>
        /// <value>The files downloaded.</value>
        public virtual IList<File> FilesDownloaded { get; set; }

        /// <summary>
        /// Obtiene o establece el tipo de usuario
        /// </summary>
        [NotNull]
        [Field(Index.UnTokenized, Store = Store.Yes)]
        [FieldBridge(typeof(EntityTypeBridge))]
        public virtual UserType UserType { get; set; }

        /// <summary>
        /// Obtiene o establece el contenido asociado. Esto sirve para añadir los metadatos a los usuarios
        /// de una forma homogenea al resto de contenidos.
        /// </summary>
        /// <value>El contenido asociado al usuario.</value>
        public virtual StaticContent Content { get; set; }

        /// <summary>
        /// Gets a representative name of the entity.
        /// </summary>
        /// <value>The name of the entity</value>
        public virtual string Name
        {
            get { return this.UserName; }
        }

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
        [Field(Index.Tokenized, Store=Store.Yes)]
        [FieldBridge(typeof(MetadataBridge))]
        public virtual IDictionary<IProperty, IPropertyValue> Metadata
        {
            get { return this.Content.Metadata; }
        }

        /// <summary>
        /// Obtiene el nombre completo del usuario en formato: apellidos, nombre
        /// </summary>
        public virtual string FullName
        {
            get
            {
                if (!string.IsNullOrEmpty(this.FirstName) && !string.IsNullOrEmpty(this.LastName))
                {
                    return string.Format(CultureInfo.InvariantCulture, "{0}, {1}", this.LastName, this.FirstName);
                }
                
                if (!string.IsNullOrEmpty(this.LastName))
                {
                    return this.LastName;
                }

                return this.FirstName;
            }

            // Esto se puso porq estaba dando un error en el listado de usuarios porq hibernate no podia resolver FullName.
            set { this.fullname = value; }
        }

        /// <summary>
        /// Gets or sets the reason. Este es el motivo por el cual se realiza el cambio.
        /// </summary>
        /// <value>The reason of the change.</value>
        public virtual string Reason { get; set; }

        /// <summary>
        /// Returns a <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
        /// </summary>
        /// <returns>
        /// A <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
        /// </returns>
        public override string ToString()
        {
            return this.FullName;
        }

        public virtual int CompareTo(object obj)
        {
            var other = obj as User;

            if (other == null)
            {
                return 1;
            }

            return string.Compare(other.UserName, this.UserName, StringComparison.Ordinal);
        }

        /// <summary>
        /// Comprueba si el usuario actual pertenece al rol
        /// </summary>
        public virtual bool IsUserInRoles(IEnumerable<Role> roles)
        {
            return roles.Select(role => this.Roles.Any(r => r.Id == role.Id)).Any(isIn => isIn);
        }

    }
}