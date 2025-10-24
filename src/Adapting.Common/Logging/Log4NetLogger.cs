// <copyright file="Log4NetLogger.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-06-05</date>
// <summary>Logger for Log4Net</summary>

namespace Adapting.Common.Logging
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using log4net;

    /// <summary>
    /// Log4Net implementation of the ILogger
    /// </summary>
    public class Log4NetLogger : ILogger
    {
        /// <summary>
        /// Logger instance.
        /// </summary>
        private static ILog logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="Log4NetLogger"/> class.
        /// </summary>
        /// <param name="type">Type, generally System.Reflection.MethodBase.GetCurrentMethod().DeclaringType</param>
        public Log4NetLogger(Type type)
        {
            log4net.Config.XmlConfigurator.Configure();

            logger = LogManager.GetLogger(type);
        }

        /// <summary>
        /// Gets a value indicating whether debug messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if debug messages are enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsDebugEnabled
        {
            get { return logger.IsDebugEnabled; }
        }

        /// <summary>
        /// Gets a value indicating whether error messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if error messages are enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsErrorEnabled
        {
            get { return logger.IsErrorEnabled; }
        }

        /// <summary>
        /// Gets a value indicating whether fatal messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if fatal messages are enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsFatalEnabled
        {
            get { return logger.IsFatalEnabled; }
        }

        /// <summary>
        /// Gets a value indicating whether information messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if information messages are enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsInfoEnabled
        {
            get { return logger.IsInfoEnabled; }
        }

        /// <summary>
        /// Gets a value indicating whether warning messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if warning messages are enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsWarnEnabled
        {
            get { return logger.IsWarnEnabled; }
        }

        /// <summary>
        /// Log the message with debug level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        public void Debug(string message, params object[] args)
        {
            if (logger.IsDebugEnabled)
            {
                logger.DebugFormat(CultureInfo.CurrentCulture, message, args);
            }
        }

        /// <summary>
        /// Log the message with error level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        [SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Error")]
        public void Error(string message, params object[] args)
        {
            if (logger.IsErrorEnabled)
            {
                logger.ErrorFormat(CultureInfo.CurrentCulture, message, args);
            }
        }

        /// <summary>
        /// Log the message with fatal level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        public void Fatal(string message, params object[] args)
        {
            if (logger.IsFatalEnabled)
            {
                logger.FatalFormat(CultureInfo.CurrentCulture, message, args);
            }
        }

        /// <summary>
        /// Log the message with information level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        public void Info(string message, params object[] args)
        {
            if (logger.IsInfoEnabled)
            {
                logger.InfoFormat(CultureInfo.CurrentCulture, message, args);
            }
        }

        /// <summary>
        /// Log the message with warning level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        public void Warn(string message, params object[] args)
        {
            if (logger.IsWarnEnabled)
            {
                logger.WarnFormat(CultureInfo.CurrentCulture, message, args);
            }
        }
    }
}