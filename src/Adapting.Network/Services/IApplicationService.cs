// <copyright file="IApplicationService.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-07-25</date>
// <summary>IApplicationService</summary>

namespace Adapting.Network.Services
{
    using System.Collections.Generic;
    using Adapting.Common.Interfaces;

    /// <summary>
    /// Es el servicio encargado de centralizar la gestión de la aplicación
    /// como por ejemplo: inicializar, gestionar módulos y plugins, licencias, actualizaciones, etc.
    /// </summary>
    public interface IApplicationService : IService
    {
        IModule GetModule(string name);

        IList<IModule> GetModules();
    }
}