// <copyright file="IModuleMetadata.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-09-18</date>
// <summary>IModuleMetadata contract.</summary>

namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// This interface represents the contract that modules must implement.
    /// </summary>
    public interface IModuleMetadata
    {
        /// <summary>
        /// Gets the name of the module.
        /// </summary>
        /// <value>The name of the module.</value>
        string Name { get; }
    }
}