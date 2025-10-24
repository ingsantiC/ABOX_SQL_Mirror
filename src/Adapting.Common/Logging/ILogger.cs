// <copyright file="ILogger.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-06-05</date>
// <summary>ILogger interface</summary>

namespace Adapting.Common.Logging
{
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// ILogger interface to support serveral logging libraries.
    /// </summary>
    public interface ILogger
    {
        /// <summary>
        /// Gets a value indicating whether debug messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if debug messages are enabled; otherwise, <c>false</c>.
        /// </value>
        bool IsDebugEnabled { get; }

        /// <summary>
        /// Gets a value indicating whether error messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if error messages are enabled; otherwise, <c>false</c>.
        /// </value>
        bool IsErrorEnabled { get; }

        /// <summary>
        /// Gets a value indicating whether fatal messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if fatal messages are enabled; otherwise, <c>false</c>.
        /// </value>
        bool IsFatalEnabled { get; }

        /// <summary>
        /// Gets a value indicating whether information messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if information messages are enabled; otherwise, <c>false</c>.
        /// </value>
        bool IsInfoEnabled { get; }

        /// <summary>
        /// Gets a value indicating whether warning messages are enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if warning messages are enabled; otherwise, <c>false</c>.
        /// </value>
        bool IsWarnEnabled { get; }

        /// <summary>
        /// Log the message with debug level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        void Debug(string message, params object[] args);

        /// <summary>
        /// Log the message with error level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        [SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Error")]
        void Error(string message, params object[] args);

        /// <summary>
        /// Log the message with fatal level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        void Fatal(string message, params object[] args);

        /// <summary>
        /// Log the message with information level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        void Info(string message, params object[] args);

        /// <summary>
        /// Log the message with warning level.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="args">Argumentos del mensaje, funciona como string.Format.</param>
        void Warn(string message, params object[] args);
    }
}