// <copyright file="RootMenuEntry.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-08-27</date>
// <summary>Root Menu Entry</summary>

namespace Adapting.Core.Portal
{
    using System;

    /// <summary>
    /// Menu entry that contains other menu entries. Only one root entry is allowed per <see cref="Menu"/>
    /// </summary>
    public class RootMenuEntry : MenuEntry, ICloneable
    {
        /// <summary>
        /// Crea un nuevo objeto copiado de la instancia actual.
        /// </summary>
        /// <returns>
        /// Nuevo objeto que es una copia de esta instancia.
        /// </returns>
        /// <filterpriority>2</filterpriority>
        public virtual object Clone()
        {
            var copy = new RootMenuEntry()
                           {
                               Active = this.Active,
                               Name = this.Name,
                               Position = this.Position,
                               Parameters = this.Parameters,
                               Target = this.Target
                           };

            return copy;
        }
    }
}