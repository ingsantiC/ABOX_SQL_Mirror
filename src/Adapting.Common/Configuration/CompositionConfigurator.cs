// <copyright file="CompositionConfigurator.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-09-18</date>
// <summary>Configurator based on the Composition Application Block.</summary>

namespace Adapting.Common.Configuration
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using Interfaces;

    /// <summary>
    /// Configurator based on the Composition Application Block.
    /// </summary>
    [Export(typeof(IConfigurator))]
    public class CompositionConfigurator : IConfigurator
    {
        /// <summary>
        /// Crea una nuava instancia de la clase <see cref="CompositionConfigurator" />.
        /// </summary>
        public CompositionConfigurator()
        {
            this.Initialize();
        }

        /// <summary>
        /// Gets the registered modules.
        /// </summary>
        /// <value>The modules.</value>
        [ImportMany]
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public IEnumerable<Lazy<IModule, IModuleMetadata>> Modules { get; set; }

        /// <summary>
        /// Initializes this instance.
        /// **NOT IMPLEMENTED**
        /// </summary>
        public void Initialize()
        {
        }

        /// <summary>
        /// Registers the modules.
        /// </summary>
        /// <returns>List of registered modules.</returns>
        public IList<IModule> RegisterModules()
        {
            return (from m in this.Modules select m.Value).ToList();
        }
    }
}