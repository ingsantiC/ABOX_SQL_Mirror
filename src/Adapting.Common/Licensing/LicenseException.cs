#region Copyright Adapting, S.L.
// <copyright file="LicenseException.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2011-01-31</date>
// <summary></summary>
#endregion

namespace Adapting.Common.Licensing
{
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Excepción que se lanza cuando hay algún problema a la hora de obtener o almacenar la licencia.
    /// Los problemas de validación no lanzan una excepción si no un código de error.
    /// </summary>
    [Serializable]
    public sealed class LicenseException : Exception
    {
        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="LicenseException" />.
        /// </summary>
        public LicenseException()
        {
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="LicenseException" />.
        /// </summary>
        /// <param name="message"></param>
        public LicenseException(string message) : base(message)
        {
        }

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="LicenseException" />.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="inner"></param>
        public LicenseException(string message, Exception inner) : base(message, inner)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        private LicenseException(
            SerializationInfo info,
            StreamingContext context) : base(info, context)
        {
        }
    }
}
