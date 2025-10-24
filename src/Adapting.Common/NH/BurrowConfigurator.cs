namespace Adapting.Common.NH
{
    using System;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using log4net;
    using NHibernate.Burrow;
    using NHibernate.Cfg;
    using FluentNHibernate;

    /// <summary>
    /// Configurador de NHibernate Burrow, para especificar las opciones generales.
    /// </summary>
    public class BurrowConfigurator : IConfigurator
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(BurrowConfigurator));

        /// <summary>
        /// Configura a partir de una configuración de Burrow general.
        /// </summary>
        /// <param name="val"></param>
        public void Config(IBurrowConfig val)
        {
        }

        /// <summary>
        /// Configura a partir de una configuración de Burrow de una unidad de persistencia
        /// </summary>
        /// <param name="puCfg">Unidad de persistencia.</param>
        /// <param name="nhCfg">Configuración de NHibernate de esta unidad.</param>
        public void Config(IPersistenceUnitCfg puCfg, Configuration nhCfg)
        {
            Log.DebugFormat(CultureInfo.CurrentCulture, "Config: Setting up NHibernate...");

            var path = AppDomain.CurrentDomain.BaseDirectory;

            if (Directory.Exists(Path.Combine(path, "bin")))
            {
                path = Path.Combine(path, "bin");
            }
            
            var assemblies =
                from f in Directory.GetFiles(path, "Adapting.*.dll", SearchOption.TopDirectoryOnly)
                where !f.EndsWith("Tests.dll", StringComparison.OrdinalIgnoreCase)
                select f;

            var models = new PersistenceModel();

            models.Conventions.AddFromAssemblyOf<PluralTableNameConvention>();

            foreach (var file in assemblies)
            {
                try
                {
                    models.AddMappingsFromAssembly(Assembly.LoadFrom(file));
                }
                catch (Exception e)
                {
                    throw new Exception(file + " " + e.Message);
                }
            }

            models.Configure(nhCfg);
        }
    }
}
