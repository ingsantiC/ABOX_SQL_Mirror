namespace Adapting.Core.Mappings.Portal
{
    using Core.Portal;
    using FluentNHibernate.Mapping;

    public class MetaTagListElementMap : SubclassMap<MetaTagListElement>
    {
        public MetaTagListElementMap()
        {
            DiscriminatorValue("metatag");
        }
    }
}
