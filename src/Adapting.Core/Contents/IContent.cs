// <copyright file="IContent.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-07-04</date>
// <summary>Basic content interface</summary>

namespace Adapting.Core.Contents
{
    using System;
    using Adapting.Common.Interfaces;

    /// <summary>
    /// This interface describes the most basic properties that a content must have.
    /// </summary>
    public interface IContent : IEntity<Guid>
    {
        /// <summary>
        /// Gets the reference to the content.
        /// </summary>
        /// <value>The reference.</value>
        string Reference { get; }

        bool HasCachedAcl { get; }

        string Code { get; set; }
    }
}