namespace Adapting.Common.NH
{
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using System.Linq;
    using FluentNHibernate.Conventions;
    using FluentNHibernate.Conventions.Inspections;
    using FluentNHibernate.Conventions.Instances;
    using Util;

    /// <summary>
    /// Convención para nombrar claves externas de Fluent NHibernate
    /// </summary>
    [SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Fk")]
    [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Fk")]
    public class CustomFkNamingConvention : IHasManyConvention, IReferenceConvention, IHasOneConvention, IJoinedSubclassConvention, IHasManyToManyConvention
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        public void Apply(IOneToManyCollectionInstance instance)
        {
            var entity = instance.EntityType.Name;
            var member = instance.Member.Name;
            var child = instance.ChildType.Name;

            instance.Key.ForeignKey(string.Format(CultureInfo.InvariantCulture, "FK_{0}{1}_{2}", entity, member, child));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        public void Apply(IManyToOneInstance instance)
        {
            var entity = instance.EntityType.Name;
            var member = instance.Property.Name;

            instance.ForeignKey(string.Format(CultureInfo.InvariantCulture, "FK_{0}_{1}", entity, member));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        public void Apply(IOneToOneInstance instance)
        {
            var entity = instance.EntityType.Name;
            var parent = ((IOneToOneInspector)instance).Class.Name;

            instance.ForeignKey(string.Format(CultureInfo.InvariantCulture, "FK_{0}_{1}", entity, parent));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        public void Apply(IJoinedSubclassInstance instance)
        {
            var entity = instance.EntityType.Name;
            var parent = instance.Key.Columns.First().Name;

            parent = parent.Substring(0, parent.Length - 2);
            parent = Inflector.Capitalize(parent);

            instance.Key.ForeignKey(string.Format(CultureInfo.InvariantCulture, "FK_{0}_{1}", entity, parent));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        public void Apply(IManyToManyCollectionInstance instance)
        {
            var entity = instance.EntityType.Name;
            var child = instance.ChildType.Name;

            instance.Key.ForeignKey(string.Format(CultureInfo.InvariantCulture, "FK_{0}_{1}", entity, child));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        /// <param name="otherSide"></param>
        public void Apply(IManyToManyCollectionInstance instance, IManyToManyCollectionInstance otherSide)
        {
            var thisSide = Inflector.Pluralize(instance.EntityType.Name);
            var theOtherSide = Inflector.Pluralize(otherSide.EntityType.Name);

            instance.Key.ForeignKey(string.Format(CultureInfo.InvariantCulture, "FK_{0}_{1}", thisSide, theOtherSide));
        }
    }
}
