// <copyright file="NullLoggerAdapter.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-06-16</date>
// <summary>NullLogger Adapter</summary>

namespace Adapting.Common.Logging
{
    using System;

    /// <summary>
    /// Adapter for <see cref="NullLogger"/>.
    /// </summary>
    internal class NullLoggerAdapter : ILoggerAdapter
    {
        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Gets the logger for a specified type.
        /// </summary>
        /// <param name="type">The type of the class to log for.</param>
        /// <returns>A proper logger.</returns>
        public ILogger GetLogger(Type type)
        {
            return new NullLogger();
        }
    }
}