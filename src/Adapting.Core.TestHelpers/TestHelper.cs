// <copyright file="TestHelper.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-11-17</date>
// <summary>Test Helper</summary>

namespace Adapting.Core.TestHelpers
{
    using System;
    using System.Reflection;

    /// <summary>
    /// Test helper.
    /// </summary>
    public static class TestHelper
    {
        /// <summary>
        /// Sets a private field with a specified value.
        /// </summary>
        /// <param name="target">The object to change.</param>
        /// <param name="field">The field to modifiy.</param>
        /// <param name="value">The value to establish.</param>
        public static void SetPrivateField(object target, string field, object value)
        {
            var privateField = target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic);

            if (privateField == null)
            {
                throw new InvalidOperationException("Private field not found in class.");
            }

            privateField.SetValue(target, value);
        }
    }
}