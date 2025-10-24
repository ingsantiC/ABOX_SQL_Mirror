namespace Adapting.Common.NH
{
    using FluentNHibernate.Conventions;
    using FluentNHibernate.Conventions.Instances;

    /// <summary>
    /// Convención para la generación de nombres de tablas en plural de Fluent NHibernate.
    /// </summary>
    public class PluralTableNameConvention : IClassConvention
    {
        /// <summary>
        /// Convención para la generación de nombres de tablas en plural de Fluent NHibernate.
        /// </summary>
        public void Apply(IClassInstance instance)
        {
            // TODO :: Esto no funciona bien, me machaca todas aunque las ponga a mano
        }
    }
}
