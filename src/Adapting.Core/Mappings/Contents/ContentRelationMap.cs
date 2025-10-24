namespace Adapting.Core.Mappings.Contents
{
    using Core.Contents;
    using FluentNHibernate.Mapping;

    public class ContentRelationMap : ClassMap<ContentRelation>
    {
        public ContentRelationMap()
        {
            Table("ContentRelations");

            Id(x => x.Id);

            References(x => x.Source).Column("Source");
            // No poner lazy por GetRelatedDocuments/GetRelatedCaseFolders de DocumentService
            References(x => x.Target).Column("Target").Not.LazyLoad();

            Map(x => x.Position);
            Map(x => x.Relationinactive);
            Map(x => x.Code);
            References(x => x.RelationType).Column("RelationType");
        }
    }
}
