// <copyright file="CommonException.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-06-16</date>
// <summary>Common framework exception.</summary>

namespace Adapting.Common
{
    using System;
    using System.Globalization;
    using System.Runtime.Serialization;

    /// <summary>
    /// Common framework exception. Contains some improvements over the base <see cref="Exception" /> class.
    /// </summary>
    [Serializable]
    public class CommonException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CommonException"/> class.
        /// </summary>
        public CommonException() : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonException"/> class.
        /// </summary>
        /// <param name="message">The message that describes the error.</param>
        public CommonException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="innerException">The inner exception.</param>
        public CommonException(string message, Exception innerException) : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonException"/> class.
        /// </summary>
        /// <param name="message">The message that describes the error with formatting.</param>
        /// <param name="args">The arguments for fomratting the message.</param>
        public CommonException(string message, params object[] args) : base(String.Format(CultureInfo.InvariantCulture, message, args))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonException"/> class.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo"/> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext"/> that contains contextual information about the source or destination.</param>
        /// <exception cref="T:System.ArgumentNullException">
        /// The <paramref name="info"/> parameter is null.
        /// </exception>
        /// <exception cref="T:System.Runtime.Serialization.SerializationException">
        /// The class name is null or <see cref="P:System.Exception.HResult"/> is zero (0).
        /// </exception>
        protected CommonException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}