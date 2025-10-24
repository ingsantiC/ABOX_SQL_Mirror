namespace Adapting.Core.Mappings.Metadata
{
    using Common.Culture;
    using Core.Metadata;
    using FluentNHibernate.Mapping;

    public class SchemaMap : ClassMap<Schema>
    {
        public SchemaMap()
        {
            Table("Schemas");

            Id(x => x.Id);

            Map(x => x.Code).Length(255);
            Map(x => x.Name).CustomType(typeof(CultureStringUserType)).Column("Name");
            Map(x => x.Description);
            Map(x => x.Entity).Length(255).Not.Nullable();

            Map(x => x.Hidden);
            Map(x => x.ShowInForm).Column("showInForm");
            Map(x => x.IsProtected);
            Map(x => x.Position);
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.StatesWithoutEdition).Length(255);
            Map(x => x.NumbersColumns).Column("NumbersColumns");

            HasMany(x => x.Fields).Cascade.All();

            HasManyToMany(x => x.Types).Table("EntityTypesSchemas").Inverse();
        }
    }
}
