namespace Adapting.Core.Mappings.Metadata
{
    using Common.Culture;
    using Core.Membership;
    using Core.Metadata;
    using FluentNHibernate.Mapping;

    public class FieldMap : ClassMap<Field>
    {
        public FieldMap()
        {
            Table("Fields");
            Not.LazyLoad();

            Id(x => x.Id).Column("fieldId");

            DiscriminateSubClassesOnColumn("type");

            Map(x => x.Code).Length(255);
            Map(x => x.Name).CustomType(typeof(CultureStringUserType)).Column("Name");
            Map(x => x.Description).CustomType(typeof(CultureStringUserType)).Column("Description").Default("<string default=\"es-ES\"><value lang=\"es-ES\"></value></string>");
            Map(x => x.Type).ReadOnly();

            Map(x => x.DateCreated);
            Map(x => x.DateModified);

            Map(x => x.RawDefaultValue).Column("DefaultValue");
            Map(x => x.RawMinValue).Length(255).Column("MinValue");
            Map(x => x.RawMaxValue).Length(255).Column("MaxValue");

            Map(x => x.Compulsory);
            Map(x => x.Searchable);
            Map(x => x.Featured);
            Map(x => x.Compressible).Not.Nullable().Default("false");
            Map(x => x.ShowChildLists);
            Map(x => x.LevelConfidentiality).Column("LevelConfidentiality");

            Map(x => x.Position);

            References(x => x.Schema);

            HasManyToMany<Role>(x => x.ViewRoles).Table("FieldViewRoles").ForeignKeyConstraintNames("fieldId", "roleId");
            HasManyToMany<Role>(x => x.EditRoles).Table("FieldEditRoles").ForeignKeyConstraintNames("fieldId", "roleId");

            HasMany(x => x.FieldValues).Cascade.All().Inverse();

            References(x => x.MasterList);

            HasMany(x => x.ListElements).KeyColumn("fieldId").OrderBy("position");
        }
    }
}
