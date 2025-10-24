// <copyright file="IConfigurator.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-08-01</date>
// <summary>IConfigurator interface.</summary>

namespace Adapting.Common.Configuration
{
    using System.Collections.Generic;
    using Interfaces;
    using log4net.Config;

    /// <summary>
    /// Interfaz que engloba los servicios para la configuración inicial de la aplicación,
    /// como <see cref="IModule"/>s, see cref="SiteView"/>s, etc.
    /// La implementación basada en XML de esta interfaz está en <see cref="XmlConfigurator"/>.
    /// </summary>
    public interface IConfigurator
    {
        /// <summary>
        /// Initializes this configurator.
        /// </summary>
        void Initialize();

        /// <summary>
        /// Registers the modules.
        /// </summary>
        /// <returns>List of registered modules.</returns>
        IList<IModule> RegisterModules();
    }
}