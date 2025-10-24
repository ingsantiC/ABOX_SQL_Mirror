// <copyright file="ActionMenuEntry.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-05-29</date>
// <summary>Menu Entry for Actions</summary>

namespace Adapting.Core.Portal
{
    using System;
    using System.Collections.Generic;
    using Membership;
    using Contents;
    using Common.Attributes;

    /// <summary>
    /// MenuEntry that points to an IAction.
    /// </summary>
    [RegistryEntity(IsExportable = true, IsImportable = true, IsAjaxImportable = true)]
    public class ActionMenuEntry : MenuEntry, ICloneable
    {
        /// <summary>
        ///  Gets or sets the entry type (internal or external)
        /// </summary>
        public virtual MenuLinkType LinkType { get; set;}

        /// <summary>
        /// Obtiene o establece el nombre del controlador al que irá asociada la entrada de menú
        /// </summary>
        public virtual string ControllerName { get; set; }
        
        /// <summary>
        /// Obtiene o establece el nombre de la acción a la que irá asociada la entrada de menú
        /// </summary>
        public virtual string ActionName { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del módulo al que corresponde la acción. Si se especifica
        /// una URL externa no importa el valor, pero si no, se usa para determinar el área a la que
        /// se enrutan las llamadas.
        /// </summary>
        public virtual string Module { get; set; }
        
        /// <summary>
        /// Obtiene o establece un enlace a una página web externa
        /// </summary>
        public virtual string Url { get; set; }


        /// <summary>
        /// Obtiene o establece una relación con una página web
        /// </summary>
        public virtual StaticContent StaticContent { get; set; }

        /// <summary>
        /// Crea un nuevo objeto copiado de la instancia actual.
        /// </summary>
        /// <returns>
        /// Nuevo objeto que es una copia de esta instancia.
        /// </returns>
        /// <filterpriority>2</filterpriority>
        public virtual object Clone()
        {
            var copy = new ActionMenuEntry
            {
                Active = this.Active,
                Name = this.Name,
                Position = this.Position,
                Parameters = this.Parameters,
                Target = this.Target,
                ActionName = this.ActionName,
                ControllerName = this.ControllerName,
                LinkType = this.LinkType,
                Module = this.Module,
                Url = this.Url,
                ViewRoles = new List<Role>(),
            };

            return copy;
        }
    }

    public enum MenuLinkType
    {
        Internal,
        External,
        WebPage,
        NoAction
    }
}