namespace Adapting.Common.NH
{
    using System;
    using FluentNHibernate;
    using FluentNHibernate.Conventions;

    /// <summary>
    /// Convención para la generación de claves ajenas de Fluent NHibernate.
    /// </summary>
    public class CustomForeignKeyConvention : ForeignKeyConvention
    {
        /// <summary>
        /// Obtiene el nombre de la clave
        /// </summary>
        /// <param name="property"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        protected override string GetKeyName(Member property, Type type)
        {
            if (property == null)
            {
                return type.Name + "Id";
            }

            return property.Name + "Id";
        }
    }
}
