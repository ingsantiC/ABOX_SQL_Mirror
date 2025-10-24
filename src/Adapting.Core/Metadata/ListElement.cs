// <copyright file="ListElement.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-10-01</date>
// <summary>List Element entity</summary>

namespace Adapting.Core.Metadata
{
    /// <summary>
    /// Representa un elemento de un listado
    /// </summary>
    public class ListElement : ListElementBase
    {
        /// <summary>
        /// Gets or sets the field where the listElement belongs
        /// </summary>
        public virtual Field Field { get; set; }

        public override object Clone()
        {
            var copy = new ListElement { Value = this.Value, Position = this.Position, Code = this.Code };

            return copy;
        }
    }
}