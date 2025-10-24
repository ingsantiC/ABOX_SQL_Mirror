namespace Adapting.Core.Mappings.Portal
{
    using Common.Culture;
    using Core.Metadata;
    using FluentNHibernate.Mapping;

    public class ListElementBaseMap : ClassMap<ListElementBase>
    {
        public ListElementBaseMap()
        {
            Table("ListElements");

            Id(x => x.Id);

            Map(x => x.Value).CustomType(typeof(CultureStringUserType)).Column("value");
            Map(x => x.Position);
            Map(x => x.Code).Column("Code");

            DiscriminateSubClassesOnColumn("Type");
        }
    }
}
