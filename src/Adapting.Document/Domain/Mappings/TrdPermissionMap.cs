namespace Adapting.Document.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class TrdPermissionMap : ClassMap<TrdPermission>
    {
        public TrdPermissionMap()
        {
            Table("TrdPermission");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.Code);
            Map(x => x.DateCreated);
            Map(x => x.State);
            Map(x => x.Entity).Column("Entity");
            Map(x => x.ContentId);
            Map(x => x.RecalculatePermission);
            Map(x => x.Trd);
        }
    }
}
