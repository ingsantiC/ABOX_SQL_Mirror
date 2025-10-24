namespace Adapting.Common.NH
{
    using System;
    using FluentNHibernate.Conventions;
    using FluentNHibernate.Conventions.Instances;
    using Util;

    /// <summary>
    /// Convención para la creación de nombres de Tabla en Fluent NHibernate
    /// </summary>
    public class CustomTableNameConvention : IClassConvention
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        public void Apply(IClassInstance instance)
        {
            // Excepciónes para estas entidades
            if (instance.EntityType.Name == "MenuEntry" || instance.EntityType.Name == "Menu" || instance.EntityType.Name == "SiteView")
            {
                return;
            }

            // Más excepciones...
            if (instance.EntityType.Name.EndsWith("Log", StringComparison.Ordinal) || instance.EntityType.Name.EndsWith("Cache", StringComparison.Ordinal))
            {
                return;
            }
            
            var tableName = Inflector.Pluralize(instance.EntityType.Name);

            instance.Table(tableName);
        }
    }
}
