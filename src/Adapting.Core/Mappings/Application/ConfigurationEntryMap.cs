namespace Adapting.Core.Mappings.Application
{
    using Core.Application;
    using FluentNHibernate.Mapping;

    public class ConfigurationEntryMap : ClassMap<ConfigurationEntry>
    {
        public ConfigurationEntryMap()
        {
            Table("Configuration");

            Cache.NonStrictReadWrite().Region("Site");

            Id(x => x.Id).GeneratedBy.GuidComb();


            Map(x => x.Section).Length(450).UniqueKey("IX_SectionKeyword").Not.Nullable();
            Map(x => x.Keyword).Length(450).UniqueKey("IX_SectionKeyword").Not.Nullable();
            Map(x => x.Format).Length(255).Not.Nullable();

            Map(x => x.Value).Length(255);            
            Map(x => x.Admin).Not.Nullable();
            Map(x => x.Partner).Not.Nullable();

            
        }
    }
}
