namespace Adapting.Document.Domain.Mappings.Compress
{
    using Adapting.Document.Domain.Compress;
    using FluentNHibernate.Mapping;

    public class CompressedDocumentRelationMap : ClassMap<CompressedDocumentRelation>
    {
        public CompressedDocumentRelationMap()
        {
            Table("CompressedDocumentRelations");
            
            Id(x => x.Id);

            References(x => x.Source).Column("Source");
            // No poner lazy por GetRelatedDocuments/GetRelatedCaseFolders de DocumentService
            References(x => x.Target).Column("Target").Not.LazyLoad();
            Map(x => x.Name);
            Map(x => x.Code);
            Map(x => x.Description);
            References(x => x.RelationType).Column("RelationType");
        }
    }
}
