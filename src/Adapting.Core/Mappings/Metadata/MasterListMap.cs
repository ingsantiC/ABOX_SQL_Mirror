namespace Adapting.Core.Mappings.Metadata
{
    using Core.Metadata;
    using FluentNHibernate.Mapping;

    public class MasterListMap : ClassMap<MasterList>
    {
        public MasterListMap()
        {
            Table("MasterLists");

            Id(x => x.Id);

            Map(x => x.Name).Length(255);
            Map(x => x.Code).Length(255).Not.Nullable();
            Map(x => x.IsProtected).Not.Nullable();

            Map(x => x.DateCreated);
            Map(x => x.DateModified);

            HasMany(x => x.ListElements).KeyColumn("masterId");
        }
    }
}
