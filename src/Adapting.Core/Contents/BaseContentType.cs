// <copyright file="BaseContentType.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-06-09</date>
// <summary>Content type entity.</summary>

namespace Adapting.Core.Contents
{
    using Adapting.Common;

    /// <summary>
    /// Represents a content type.
    /// </summary>
    public class BaseContentType : PersistentObject
    {
        /// <summary>
        /// Gets or sets the name of the content type.
        /// </summary>
        /// <value>The name of the content type.</value>
        public virtual string Name { get; set; }

        /// <summary>
        /// Gets or sets the parent content type. For content type hierarchy.
        /// </summary>
        /// <value>The parent content type.</value>
        public virtual BaseContentType Parent { get; set; }
    }
}