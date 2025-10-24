// <copyright file="LogService.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-06-06</date>
// <summary>Log Service</summary>

namespace Adapting.Common.Logging
{
    using System;
    using System.Reflection;

    /// <summary>
    /// Enumeration with the available logging mechanisms.
    /// </summary>
    public enum LogType
    {
        /// <summary>
        /// Use Log4Net
        /// </summary>
        Log4Net,

        /// <summary>
        /// Use the null logger
        /// </summary>
        Null
    }

    /// <summary>
    /// Log service to ease and isolate logging system.
    /// </summary>
    public static class LogService
    {
        /// <summary>
        /// Internal adapter instance.
        /// </summary>
        private static ILoggerAdapter adapter;

        /// <summary>
        /// Initializes this instance.
        /// </summary>
        public static void Initialize()
        {
            Initialize(LogType.Log4Net);
        }

        /// <summary>
        /// Initializes the specified log type.
        /// </summary>
        /// <param name="logType">Type of the log.</param>
        public static void Initialize(LogType logType)
        {
            // TODO :: Esto debería hacerse por configuración. Mirar IBatis
            switch (logType)
            {
                case LogType.Log4Net:
                    adapter = new Log4NetLoggerAdapter();
                    break;
                default:
                    adapter = new NullLoggerAdapter();
                    break;
            }
        }

        /// <summary>
        /// Gets a generic logger.
        /// </summary>
        /// <returns>The requested logger.</returns>
        [Obsolete("No usar este método, dado que obtiene el tipo incorrectamente.")]
        public static ILogger GetLogger()
        {
            return GetLogger(Assembly.GetCallingAssembly().GetType());
        }

        /// <summary>
        /// Gets the logger.
        /// </summary>
        /// <param name="type">The type to log for.</param>
        /// <returns>The requested logger.</returns>
        public static ILogger GetLogger(Type type)
        {
            if (adapter == null)
            {
                Initialize();
            }

            return adapter.GetLogger(type);
        }

        /// <summary>
        /// Releases internal data and returns to the initial state. Useful for testing.
        /// </summary>
        public static void Release()
        {
            adapter = null;
        }
    }
}