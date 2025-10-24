// <copyright file="IService.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-05-29</date>
// <summary>IService interface</summary>

namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// Basic service interface. Se precargarán para poder recuperarlos una vez inicializada la aplicación todos los services que implementes esta interfaz
    /// </summary>
    public interface IService
    {
        /// <summary>
        /// Initializes this instance.
        /// </summary>
        void Initialize();
    }
}