// <copyright file="NHUtils.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-07-16</date>
// <summary>NHibernate Utils</summary>

namespace Adapting.Common.Util
{
    using NHibernate.Cfg;
    using NHibernate.Tool.hbm2ddl;

    /// <summary>
    /// Some utilities for NHibernate.
    /// </summary>
    public static class NHUtils
    {
        /// <summary>
        /// Creates the database schema schema.
        /// </summary>
        /// <param name="configuration">The NHibernate configuration.</param>
        public static void CreateSchema(Configuration configuration)
        {
            SchemaExport exporter = new SchemaExport(configuration);

            exporter.Create(false, true);
        }

        /// <summary>
        /// Creates the output file schema.
        /// </summary>
        /// <param name="configuration">The NHibernate configuration.</param>
        /// <param name="scriptName">Name of the script.</param>
        public static void CreateOutputFileSchema(Configuration configuration, string scriptName)
        {
            var exporter = new SchemaExport(configuration);

            exporter.SetOutputFile("Scripts/" + scriptName + ".sql").Execute(false, false, false);
        }
    }
}