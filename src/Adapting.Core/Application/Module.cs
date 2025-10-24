// <copyright file="Module.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-05-29</date>
// <summary>Entidad Module</summary>

namespace Adapting.Core.Application
{
    using System;
    using Adapting.Common.Interfaces;

    /// <summary>
    /// Representa una parte indivisible de funcionalidad, implementada en una DLL concreta
    /// y cargada al inicio, según la configuración.
    /// </summary>
    public abstract class Module : IModule
    {
        /// <summary>
        /// Gets the name of the module.
        /// </summary>
        /// <value>The module name.</value>
        public virtual string Name
        {
            get
            {
                var name = this.GetType().Name;

                if (name.EndsWith("Module", StringComparison.Ordinal))
                {
                    return name.Substring(0, name.IndexOf("Module", StringComparison.Ordinal)).TrimEnd();
                }

                return name;
            }
        }

        /// <summary>
        /// Gets the name of the assembly.
        /// </summary>
        /// <value>The name of the assembly.</value>
        public virtual string AssemblyName
        {
            get
            {
                return this.GetType().Assembly.GetName().Name;
            }
        }

        public abstract void Init();
    }
}