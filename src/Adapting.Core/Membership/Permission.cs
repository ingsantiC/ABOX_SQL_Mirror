// <copyright file="Permission.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-08-28</date>
// <summary>Permission entity</summary>

namespace Adapting.Core.Membership
{
    using System;
    using System.Diagnostics;
    using System.Diagnostics.CodeAnalysis;
    using Adapting.Common;
    using Adapting.Common.Interfaces;

    /// <summary>
    /// Implements the relationship between a <see cref="Role"/> and named permission.
    /// </summary>
    [DebuggerDisplay("{Role},{Action} => {Allow}")]
    public class Permission : PersistentObject, IPermission, IAuditable
    {
        /// <summary>
        /// Gets or sets the role that has access to the action.
        /// </summary>
        /// <value>The assigned role.</value>
        public virtual Role Role { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="Permission"/> means allow or deny.
        /// </summary>
        /// <value><c>true</c> if allow; otherwise, <c>false</c>.</value>
        public virtual bool Allow { get; set; }

        /// <summary>
        /// Gets or sets the name of the action.
        /// </summary>
        /// <value>The name of the action.</value>
        public virtual string Action { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la entidad sobre la que actúa el permiso (User, Role, etc.)
        /// </summary>
        public virtual string Entity { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del módulo al que pertenece el permiso
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Module")]
        public virtual string Module { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la entidad traducido al idioma actual
        /// </summary>
        public virtual string EntityNameTranslated { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre del módulo traducido al idioma actual
        /// </summary>
        public virtual string ModuleNameTranslated { get; set; }
        public virtual string Reason { get; set; }
    }
}