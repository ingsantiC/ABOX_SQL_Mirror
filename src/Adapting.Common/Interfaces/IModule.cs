// <copyright file="IModule.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-07-17</date>
// <summary>IModule interface for plugin implementation.</summary>

namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// Representa un módulo, que es cada una de las partes indivisibles de funcionalidad,
    /// implementados en una DLL concreta y cargados al inicio según la configuración.
    /// </summary>
    public interface IModule
    {
        /// <summary>
        /// Gets the name of the module.
        /// </summary>
        /// <value>The module name.</value>
        string Name { get; }

        /// <summary>
        /// Gets the name of the assembly.
        /// </summary>
        /// <value>The name of the assembly.</value>
        string AssemblyName { get; }

        /// <summary>
        /// Inicializa el módulo. Generalmente se registran los eventos en los servicios.
        /// </summary>
        void Init();
    }
}