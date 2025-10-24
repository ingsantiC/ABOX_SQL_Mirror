namespace Adapting.Document.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class DocumentTypeMap : SubclassMap<DocumentType>
    {
        public DocumentTypeMap()
        {
            DiscriminatorValue("document");            

            Map(x => x.Versionable);

            Map(x => x.Record);

            Map(x => x.OnlyForms);

            References(x => x.DefaultFolder);

            References(x => x.Parent).Column("parentId").Not.Insert().Not.Update().Not.LazyLoad();            

            HasMany(x => x.Children).Table("EntityTypes").KeyColumn("parentId").LazyLoad();

            HasManyToMany(x => x.FormTemplates).Not.Inverse().Table("DocumentTypeFormTemplates").ForeignKeyConstraintNames("templateId", "id");
        }
    }
}
