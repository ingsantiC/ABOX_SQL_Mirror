namespace Adapting.Core.Mappings.Utils
{
    using FluentNHibernate.Mapping;

    public class TempDataMap : ClassMap<TempData.TempData>
    {
        public TempDataMap()
        {
            Table("TempData");
            Id(x => x.Id).GeneratedBy.GuidComb();
            Map(x => x.Code).Length(100).Index("IX_TempData_Code").Not.Nullable().Unique();
            Map(x => x.Value);
            Map(x => x.Username).Length(100).Index("IX_TempData_Username").Not.Nullable();
            Map(x => x.Description);
            Map(x => x.DateCreated);
            Map(x => x.DateModified);
            Map(x => x.DateToExpire).Not.Nullable();
        }
    }
}
