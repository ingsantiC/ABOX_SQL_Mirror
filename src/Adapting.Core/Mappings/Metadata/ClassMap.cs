using FluentNHibernate.Mapping;
using Adapting.Core.Metadata;

namespace AAdapting.Core.Mappings.Metadata
{
    class ClassMap : ClassMap<Class>
    {
        public ClassMap()
        {
            Table("Classes");
            Id(x => x.Id).GeneratedBy.GuidComb().Column("Id");
            Map(x => x.Code).Column("Code");
            Map(x => x.Name).Column("Name");
            Map(x => x.Mode).Column("Mode");
            Map(x=>x.Icon).Column("Icon");
            Map(x => x.BlockedRoles).Column("BlockedRoles");
        }
    }
}
