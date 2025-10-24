namespace Adapting.Core.Mappings.Contents
{
    using Core.Contents;
    using FluentNHibernate.Mapping;
    public class RelationTypeMap : ClassMap<RelationType>
    {
        public RelationTypeMap()
        {
            Table("ContentRelationsTypes");

            Id(x => x.Id);

            Map(x => x.Code).Not.Nullable();
            Map(x => x.Name).Not.Nullable();
            Map(x => x.Icon);
            Map(x => x.ClassName);
        }

    }
}
