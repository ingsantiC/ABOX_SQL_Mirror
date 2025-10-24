// <copyright file="ILoggerAdapter.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-06-16</date>
// <summary>ILoggerAdapter interface</summary>

namespace Adapting.Common.Logging
{
    using System;

    /// <summary>
    /// Adapter for logging frameworks.
    /// </summary>
    internal interface ILoggerAdapter : IDisposable
    {
        /// <summary>
        /// Gets the logger for a specified type.
        /// </summary>
        /// <param name="type">The type of the class to log for.</param>
        /// <returns>A proper logger.</returns>
        ILogger GetLogger(Type type);
    }
}