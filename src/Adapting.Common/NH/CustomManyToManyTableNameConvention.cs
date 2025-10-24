namespace Adapting.Common.NH
{
    using System.Globalization;
    using FluentNHibernate.Conventions;
    using FluentNHibernate.Conventions.Inspections;
    using Util;

    /// <summary>
    /// Convención para la generación de tablas many-to-many de Fluent NHibernate.
    /// </summary>
    public class CustomManyToManyTableNameConvention : ManyToManyTableNameConvention
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="collection"></param>
        /// <param name="otherSide"></param>
        /// <returns></returns>
        protected override string GetBiDirectionalTableName(IManyToManyCollectionInspector collection, IManyToManyCollectionInspector otherSide)
        {
            var thisSide = Inflector.Pluralize(collection.EntityType.Name);
            var theOtherSide = Inflector.Pluralize(otherSide.EntityType.Name);

            return string.Format(CultureInfo.InvariantCulture, "{0}{1}", thisSide, theOtherSide);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="collection"></param>
        /// <returns></returns>
        protected override string GetUniDirectionalTableName(IManyToManyCollectionInspector collection)
        {
            var thisSide = Inflector.Pluralize(collection.EntityType.Name);
            var theOtherSide = Inflector.Pluralize(collection.ChildType.Name);

            return string.Format(CultureInfo.InvariantCulture, "{0}{1}", thisSide, theOtherSide);
        }
    }
}
