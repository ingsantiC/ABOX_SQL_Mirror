namespace Adapting.Core.Mappings.Metadata
{
    using Core.Metadata;
    using FluentNHibernate.Mapping;

    public class ListElementMap : SubclassMap<ListElement>
    {
        public ListElementMap()
        {
            DiscriminatorValue("field");
            References(x => x.Field).Column("fieldId");
        }
    }
}
