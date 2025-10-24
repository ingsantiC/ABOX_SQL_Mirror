namespace Adapting.Core.Mappings.Template
{
    using FluentNHibernate.Mapping;
    using Core.Template;

    public class TemplateMap : ClassMap<Template>
    {
        public TemplateMap()
        {
            Table("Templates");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.Name).Not.Nullable().Length(255);
            Map(x => x.Code).Not.Nullable().Length(80);

            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.IsDefault).Not.Nullable();
            Map(x => x.TemplateType).Length(50).Not.Nullable();
            Map(x => x.Entity).Length(50).Not.Nullable();

            HasManyToMany(x => x.TemplateFiles).Not.Inverse().Cascade.All().Table("FilesTemplates").ForeignKeyConstraintNames("fileId", "templateId");
        }
    }
}
