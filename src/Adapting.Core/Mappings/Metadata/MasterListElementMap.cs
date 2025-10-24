namespace Adapting.Core.Mappings.Metadata
{
    using Common.Culture;
    using Core.Metadata;
    using FluentNHibernate.Mapping;

    public class MasterListElementMap : ClassMap<MasterListElement>
    {
        public MasterListElementMap()
        {
            Table("MasterListElements");

            Id(x => x.Id);

            Map(x => x.Code).Column("reference").Length(255).Not.Nullable();
            Map(x => x.Value).CustomType(typeof(CultureStringUserType)).Column("value");
            Map(x => x.Position).Not.Nullable();

            Map(x => x.IsInactive).Not.Nullable().Default("false").Column("isInactive");

            References(x => x.ChildList).Column("childMasterId");

            References(x => x.MasterList).Column("masterId");

            Map(x => x.Description).CustomType(typeof(CultureStringUserType)).Column("description");
        }
    }
}
