// <copyright file="Menu.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-07-21</date>
// <summary>Menu entity</summary>

namespace Adapting.Core.Portal
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Adapting.Core.Membership;

    using Common;
    using Common.Culture;
    using Common.Interfaces;
    using Contents;
    using NHibernate.Validator.Constraints;

    /// <summary>
    /// Representa un menú de usuario
    /// </summary>
    public class Menu : PersistentObject, ISortable, ICloneable
    {
        /// <summary>
        /// Gets or sets the name of the menu.
        /// </summary>
        /// <value>The name of the menu.</value>
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(50)]
        public virtual string Code { get; set; }

        /// <summary>
        /// Gets or sets the name of the menu
        /// </summary>
        [NotNullNotEmpty]
        public virtual CultureString Name { get; set; }

        /// <summary>
        /// Gets or sets the roles which can edit the menuEntry
        /// </summary>
        /// <value>The position.</value>
        public virtual IList<Role> ViewRoles { get; set; }

        /// <summary>
        /// Gets or sets the page to be load by default when the menu is displayed
        /// </summary>
        public virtual string DefaultRoute { get; set; }

        /// <summary>
        /// Gets or sets the target attribute of the link ("_blank = nueva ventana")
        /// </summary>
        public virtual string DefaultRouteTarget { get; set; }

        /// <summary>
        /// Gets or sets the root entry of the menu. This entry will contain the whole structure.
        /// By default this entry is not visible to the user
        /// </summary>
        /// <value>The root entry.</value>
        public virtual MenuEntry RootEntry { get; set; }

        /// <summary>
        /// Gets or sets the site view of the menu
        /// </summary>
        public virtual SiteView SiteView { get; set; }

        /// <summary>
        /// Obtiene o establece una relación con una página web
        /// </summary>
        public virtual StaticContent StaticContent { get; set; }

        /// <summary>
        /// Obtiene o establece si un menú en visible en el mapa del sitio web.
        /// </summary>
        public virtual bool ShowInSiteMap { get; set; }
        /// <summary>
        /// Gets or sets the position of the menu in the list of entries.
        /// </summary>
        /// <value>The position.</value>
        public virtual int Position { get; set; }

        public virtual bool IsFirst(IEnumerable<ISortable> elements)
        {
            return this.Position == elements.Min(x => x.Position);
        }

        public virtual bool IsLast(IEnumerable<ISortable> elements)
        {
            return this.Position == elements.Max(x => x.Position);
        }

        /// <summary>
        /// Gets or sets the name of the module.
        /// </summary>
        /// <value>The name of the module.</value>
        public virtual string ModuleName { get; set; }

        /// <summary>
        /// Crea un nuevo objeto copiado de la instancia actual.
        /// </summary>
        /// <returns>
        /// Nuevo objeto que es una copia de esta instancia.
        /// </returns>
        /// <filterpriority>2</filterpriority>
        public virtual object Clone()
        {
            var copy = new Menu
                           {                               
                               DefaultRoute = this.DefaultRoute,
                               DefaultRouteTarget = this.DefaultRouteTarget,
                               /*ViewRoles = this.ViewRoles,*/
                               ModuleName = this.ModuleName,
                               Name = this.Name,
                               Code = this.Code,
                               Position = this.Position
                           };
            if(ViewRoles!=null && ViewRoles.Count>0)
            {
                copy.ViewRoles=new List<Role>();
                foreach (var viewRole in ViewRoles)
                {
                    copy.ViewRoles.Add(viewRole);
                }
            }
            
            return copy;
        }
    }
}