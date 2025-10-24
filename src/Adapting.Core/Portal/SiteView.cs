// <copyright file="SiteView.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-05-29</date>
// <summary>Site View entity.</summary>

namespace Adapting.Core.Portal
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using Common;
    using Common.Culture;
    using Common.Interfaces;
    using Contents;
    using Interfaces;
    using Membership;
    using NHibernate.Validator.Constraints;

    /// <summary>
    /// Represents a view of a site.
    /// </summary>
    public class SiteView : PersistentObject, IProtected, ICloneable, IHasSeoEntity, IEntityBase
    {

        public static string PathMode = "path";
        public static string DomainMode = "domain";
        public static string DefaultNotFoundImage = "084f9a66-145a-4e6e-a947-9f9b00a44004";
        /// <summary>
        /// Initializes a new instance of the <see cref="SiteView"/> class.
        /// </summary>
        public SiteView()
        {
            this.Menus = new List<Menu>();
            this.Roles = new List<Role>();
            this.Cultures = new List<CultureInfo>();
            this.MetaKeyWords = new List<MetaTagListElement>();
        }

        /// <summary>
        /// Gets or sets the name of the site view.
        /// </summary>
        /// <value>The name of the site view.</value>
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(50)]
        public virtual string Name { get; set; }

        /// <summary>
        /// Gets or sets the theme. Themes are just folders that contain design elements.
        /// </summary>
        /// <value>The theme name.</value>
        [NotNullNotEmpty]
        public virtual string Theme { get; set; }

        /// <summary>
        /// Gets or sets the domain (url) or route of the site view
        /// </summary>
        [NotNullNotEmpty]
        public virtual string Domain { get; set; }

        /// <summary>
        /// Gets or sets the default route for this site view, where the user will go for the first time.
        /// </summary>
        /// <value>The default route.</value>
        public virtual string DefaultRoute { get; set; }

        /// <summary>
        /// Gets or sets the default language for the site view
        /// </summary>
        [NotNullNotEmpty]
        public virtual string DefaultLanguage { get; set; }

        /// <summary>
        /// Gets or sets the available code languages for the site. Example string format: es-ES,en-US,en-UK
        /// </summary>
        public virtual string Languages { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this SiteView is default.
        /// </summary>
        /// <value>
        /// 	<c>true</c> if this instance is default; otherwise, <c>false</c>.
        /// </value>
        public virtual bool IsDefault { get; set; }

        /// <summary>
        /// Gets or sets the available cultures for the site
        /// </summary>
        public virtual List<CultureInfo> Cultures { get; set; }

        /// <summary>
        /// Obtiene el listado de roles autorizados a entrar al sito
        /// </summary>
        public virtual IList<Role> Roles { get; set; }

        /// <summary>
        /// Gets the menus contained in this site view.
        /// </summary>
        /// <value>The menus.</value>
        public virtual IList<Menu> Menus { get; set; }

        /// <summary>
        /// Indica si la entidad esta protegida (no puede ser editada ni eliminada)
        /// </summary>
        public virtual bool IsProtected { get; set; }

        /// <summary>
        /// Gets or sets SiteView logo.
        /// </summary>
        public virtual File Logo { get; set; }

        /// <summary>
        /// Obtiene o establece la imagen a mostrar cuando no se encuentra una página.
        /// </summary>
        public virtual File NotFoundImage { get; set; }
        /// <summary>
        /// Obtiene o establece el titulo por defecto de las paginas que se muestran en el sitio web
        /// </summary>
        public virtual CultureString MetaTitle { get; set; }

        /// <summary>
        /// Obtiene o estable la metaetiqueta description por defecto de las páginas del sitio web
        /// </summary>
        public virtual CultureString MetaDescription { get; set; }

        /// <summary>
        /// Obtiene o establece las palabras claves por defecto del sitio web
        /// </summary>
        public virtual IList<MetaTagListElement> MetaKeyWords { get; set; }


        /// <summary>
        /// Crea un nuevo objeto copiado de la instancia actual.
        /// </summary>
        /// <returns>
        /// Nuevo objeto que es una copia de esta instancia.
        /// </returns>
        /// <filterpriority>2</filterpriority>
        public virtual object Clone()
        {
            var copy = new SiteView
                           {
                               Cultures = this.Cultures,
                               DefaultLanguage = this.DefaultLanguage,
                               DefaultRoute = this.DefaultRoute,
                               IsProtected = this.IsProtected,
                               Languages = this.Languages,
                               Theme = this.Theme,
                               Name = this.Name,
                               Domain = this.Domain,
                               MetaDescription = this.MetaDescription,
                               MetaTitle = this.MetaTitle
                           };

            return copy;
        }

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
    }
}