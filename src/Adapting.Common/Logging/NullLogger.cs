// <copyright file="NullLogger.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-06-05</date>
// <summary>Null Logger</summary>

namespace Adapting.Common.Logging
{
    /// <summary>
    /// Null logger. Does nothing.
    /// </summary>
    public class NullLogger : ILogger
    {
        /// <summary>
        /// Gets a value indicating whether debug messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if debug messages are enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsDebugEnabled
        {
            get { return false; }
        }

        /// <summary>
        /// Gets a value indicating whether error messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if error messages are enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsErrorEnabled
        {
            get { return false; }
        }

        /// <summary>
        /// Gets a value indicating whether fatal messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if fatal messages are enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsFatalEnabled
        {
            get { return false; }
        }

        /// <summary>
        /// Gets a value indicating whether information messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if information messages are enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsInfoEnabled
        {
            get { return false; }
        }

        /// <summary>
        /// Gets a value indicating whether warning messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if warning messages are enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsWarnEnabled
        {
            get { return false; }
        }

        /// <summary>
        /// Log the message with debug level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        public void Debug(string message, params object[] args)
        {
        }

        /// <summary>
        /// Log the message with error level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        public void Error(string message, params object[] args)
        {
        }

        /// <summary>
        /// Log the message with fatal level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        public void Fatal(string message, params object[] args)
        {
        }

        /// <summary>
        /// Log the message with information level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        public void Info(string message, params object[] args)
        {
        }

        /// <summary>
        /// Log the message with warning level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        public void Warn(string message, params object[] args)
        {
        }
    }
}