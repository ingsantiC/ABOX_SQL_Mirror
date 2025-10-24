// <copyright file="ReflectionHelper.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-07-16</date>
// <summary>Reflection Helper</summary>

namespace Adapting.Common.Util
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using System.Reflection;
    using Logging;

    /// <summary>
    /// Helper class for reflection using generics.
    /// </summary>
    public static class ConfigurationHelper
    {
        /// <summary>
        /// Gets an instance of the generic type in the specified type.
        /// </summary>
        /// <typeparam name="T">Type or interface to look for.</typeparam>
        /// <param name="type">The type to look in.</param>
        /// <returns>An instance if found.</returns>
        [SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter")]
        public static T GetInstance<T>(Type type)
        {
            T impl = default(T);
            
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;

            foreach (ConstructorInfo info in type.GetConstructors(flags))
            {
                if (info.GetParameters().Length == 0)
                {
                    impl = (T)type.Assembly.CreateInstance(type.FullName);

                    break;
                }
                else
                {
                    object[] args = new object[info.GetParameters().Length];

                    for (int i = 0; i < info.GetParameters().Length; i++)
                    {
                        var paramInfo = info.GetParameters()[i];

                        // Aquí está la magia... en principio las acciones solamente
                        // necesitarán IService, pero esto lo veremos más adelante.
                        // TODO :: No se debería depender de ServiceLocator, pero es complicado
                        try
                        {
                            args[i] = Microsoft.Practices.ServiceLocation.ServiceLocator.Current.GetInstance(paramInfo.ParameterType);
                        }
                        catch (Microsoft.Practices.ServiceLocation.ActivationException ex)
                        {
                            LogService.GetLogger(typeof(ConfigurationHelper)).Warn(string.Format(CultureInfo.InvariantCulture, "Elemento {0} no encontrado en el contenedor. Excepción: {1}.", paramInfo.ParameterType, ex.Message));
                            args[i] = null;
                        }
                    }

                    impl = (T) type.Assembly.CreateInstance(
                                   type.FullName,
                                   true,
                                   BindingFlags.Public | BindingFlags.Instance,
                                   null,
                                   args,
                                   System.Globalization.CultureInfo.CurrentCulture,
                                   null);

                    break;
                }
            }

            return impl;
        }

        /// <summary>
        /// Gets an instance of the generic type from the speficied class and assembly names.
        /// </summary>
        /// <typeparam name="T">Type or interface to look for.</typeparam>
        /// <param name="className">Name of the class.</param>
        /// <param name="assemblyName">Name of the assembly.</param>
        /// <returns>An instance if found.</returns>
        [SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter")]
        public static T GetInstance<T>(string className, string assemblyName)
        {
            Type type = GetTypeFromName(className, assemblyName);

            return GetInstance<T>(type);
        }

        /// <summary>
        /// Gets the name of the type from.
        /// </summary>
        /// <param name="className">Name of the class.</param>
        /// <param name="assemblyName">Name of the assembly.</param>
        /// <returns>The type found.</returns>
        /// <exception cref="ClassNotFoundException" />
        public static Type GetTypeFromName(string className, string assemblyName)
        {
            Assembly assembly = Assembly.Load(new AssemblyName(assemblyName));

            if (assembly == null)
            {
                throw new ClassNotFoundException(assemblyName);
            }

            Type type = assembly.GetType(className);

            if (type == null)
            {
                type = assembly.GetType(string.Format(CultureInfo.InvariantCulture, "{0}.{1}", assemblyName, className));

                if (type == null)
                {
                    throw new ClassNotFoundException(className, assemblyName);
                }
            }

            return type;
        }
    }
}