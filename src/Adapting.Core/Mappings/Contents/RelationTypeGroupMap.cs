namespace Adapting.Core.Mappings.Contents
{
    using Core.Contents;
    using FluentNHibernate.Mapping;
     public class RelationTypeGroupMap : ClassMap<RelationTypeGroup>
    {
        public RelationTypeGroupMap()
        {
            Table("ContentRelationsTypesGroup");

            Id(x => x.Id);

            Map(x => x.Name).Not.Nullable();
            References(x => x.RelationTypeForSourceContent).Column("RelationTypeIdForSourceContent");
            References(x => x.RelationTypeIdForTargetContent).Column("RelationTypeIdForTargetContent");
        }
    }
}
