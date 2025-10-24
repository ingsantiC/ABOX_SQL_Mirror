// <copyright file="Log4NetLoggerAdapter.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-06-16</date>
// <summary>LoggerAdapter for Log4Net</summary>

namespace Adapting.Common.Logging
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// LoggerAdapter for Log4Net
    /// </summary>
    internal class Log4NetLoggerAdapter : ILoggerAdapter
    {
        /// <summary>
        /// Collection of loggers for each type.
        /// </summary>
        private static IDictionary<Type, ILogger> loggers;

        /// <summary>
        /// Initializes a new instance of the <see cref="Log4NetLoggerAdapter"/> class.
        /// </summary>
        public Log4NetLoggerAdapter()
        {
            log4net.Config.XmlConfigurator.Configure();

            loggers = new Dictionary<Type, ILogger>();
        }

        /// <summary>
        /// Gets the logger for a specified type.
        /// </summary>
        /// <param name="type">The type of the class to log for.</param>
        /// <returns>A proper logger.</returns>
        public ILogger GetLogger(Type type)
        {
            
            try
            {
                if (!loggers.Keys.Contains(type))
                {
                    loggers.Add(type, new Log4NetLogger(type));
                }
            }
            catch (Exception)
            {
                try
                {
                    if (!loggers.Keys.Contains(type))
                    {
                        loggers.Add(type, new Log4NetLogger(type));
                    }
                }catch(Exception)
                {
                    //Código para capturar excepción
                }
            }

            return loggers[type];
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            loggers = null;
            GC.SuppressFinalize(this);
        }
    }
}