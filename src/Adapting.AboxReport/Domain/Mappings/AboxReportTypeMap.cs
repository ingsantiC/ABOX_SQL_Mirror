namespace Adapting.AboxReport.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class AboxReportTypeMap : ClassMap<AboxReportType>
    {
        public AboxReportTypeMap()
        {
            Table("AboxReportTypes");
            Id(x => x.Id).GeneratedBy.GuidComb().Column("AboxReportTypeId");

            Map(x => x.Code).Not.Nullable();
            Map(x => x.Name);
            Map(x => x.Entity).Not.Nullable();
            Map(x => x.Description);
        }
    }
}