namespace Adapting.Document.Domain.Mappings
{
    using Common.Culture;
    using FluentNHibernate.Mapping;

    public class CaseFolderMap : SubclassMap<CaseFolder>
    {
        public CaseFolderMap()
        {
            Table("CaseFolders");

            KeyColumn("caseFolderId");

            Map(x => x.Title).CustomType(typeof(CultureStringUserType)).Column("Title").Not.Nullable();

            Map(x => x.WorkflowState).Length(255);
            Map(x => x.WorkflowStateDate);
            Map(x => x.Author).Length(255).Not.Nullable();

            Map(x => x.HasRelations).Not.Nullable();
            Map(x => x.IsLabeled).Not.Nullable().Default("false");
            Map(x => x.IsCompleted).Not.Nullable().Default("false");
            Map(x => x.LabeledDate);
            Map(x => x.TrdEntityType);

            References(x => x.EntityType).Not.LazyLoad();

            HasMany(x => x.CaseFolderHolders).Cascade.All();
        }
    }
}
