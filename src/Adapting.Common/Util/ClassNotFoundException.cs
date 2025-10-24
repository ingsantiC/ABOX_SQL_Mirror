// <copyright file="ClassNotFoundException.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-07-17</date>
// <summary>ClassNotFound Exception</summary>

namespace Adapting.Common.Util
{
    using System;
    using System.Runtime.Serialization;
    using Properties;

    /// <summary>
    /// Exception thrown when a class is not found during reflection and discovering.
    /// </summary>
    [Serializable]
    public class ClassNotFoundException : CommonException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClassNotFoundException"/> class.
        /// </summary>
        public ClassNotFoundException()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassNotFoundException"/> class.
        /// </summary>
        /// <param name="assemblyName">Name of the assembly.</param>
        public ClassNotFoundException(string assemblyName)
            : base(Resources.ExceptionClassNotFoundForAssembly, assemblyName)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassNotFoundException"/> class.
        /// </summary>
        /// <param name="className">Name of the class.</param>
        /// <param name="assemblyName">Name of the assembly.</param>
        public ClassNotFoundException(string className, string assemblyName)
            : base(Resources.ExceptionClassNotFoundForClassAndAssembly, className, assemblyName)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassNotFoundException"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="innerException">The inner exception.</param>
        public ClassNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassNotFoundException"/> class.
        /// </summary>
        /// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo"/> that holds the serialized object data about the exception being thrown.</param>
        /// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext"/> that contains contextual information about the source or destination.</param>
        /// <exception cref="T:System.ArgumentNullException">
        /// The <paramref name="info"/> parameter is null.
        /// </exception>
        /// <exception cref="T:System.Runtime.Serialization.SerializationException">
        /// The class name is null or <see cref="P:System.Exception.HResult"/> is zero (0).
        /// </exception>
        protected ClassNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }
}
