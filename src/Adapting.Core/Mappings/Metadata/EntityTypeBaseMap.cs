namespace Adapting.Core.Mappings.Metadata
{
    using Common.Culture;
    using Core.Metadata;
    using FluentNHibernate.Mapping;

    public class EntityTypeBaseMap : ClassMap<EntityTypeBase>
    {
        public EntityTypeBaseMap()
        {
            Table("EntityTypes");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.Name).CustomType(typeof(CultureStringUserType)).Column("Name");
            Map(x => x.Code).Length(255);
            Map(x => x.Image);
            Map(x => x.Description).CustomSqlType("nvarchar(max)");
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.IsLocked).Not.Nullable();
            Map(x => x.IsProtected).Not.Nullable().Default("false");
            Map(x => x.NoInheritWorkflow).Not.Nullable().Default("false");
            Map(x => x.NoInheritTemplate).Not.Nullable().Default("false");
            Map(x => x.NoInheritMailingSummaryTemplate).Not.Nullable().Default("false");
            Map(x => x.NoInheritListSummaryTemplate).Not.Nullable().Default("false");
            Map(x => x.OrderChildrenByDate).Column("OrderChildrenByDate").Default("false");
            Map(x => x.Inactive).Column("Inactive").Not.Nullable().Default("false");
            Map(x => x.VersionId).Column("VersionId");
            Map(x => x.TrdVersionId);
            Map(x => x.AllowEditTrd);

            References(x => x.Class).Column("ClasseId");


            References(x => x.Workflow);
            References(x => x.Template);
            References(x => x.MailingSummaryTemplate);
            References(x => x.ListSummaryTemplate);

            HasManyToMany(x => x.Schemas).Not.Inverse().Table("EntityTypesSchemas").ParentKeyColumn("EntityTypeBaseId").ChildKeyColumn("SchemaId");

            DiscriminateSubClassesOnColumn("Type");
        }
    }
}
