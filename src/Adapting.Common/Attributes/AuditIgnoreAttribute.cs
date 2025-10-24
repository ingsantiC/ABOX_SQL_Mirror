#region Copyright Adapting, S.L.
// <copyright file="AuditIgnoreAttribute.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2010-06-18</date>
// <summary>Atributos generales.</summary>
#endregion

namespace Adapting.Common.Attributes
{
    using System;

    /// <summary>
    /// Atributo para especificar que el campo debe ignorarse a la hora de realizar auditoría de modificaciones.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class AuditIgnoreAttribute : Attribute
    {
    }
}
