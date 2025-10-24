namespace Adapting.Document.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class EntityTypeRefMap : ClassMap<EntityTypeRef>
    {
        public EntityTypeRefMap()
        {
            Table("EntityTypeRef");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.Code);
            Map(x => x.Entity);
            Map(x => x.EntityCompressed);
        }
    }
}
