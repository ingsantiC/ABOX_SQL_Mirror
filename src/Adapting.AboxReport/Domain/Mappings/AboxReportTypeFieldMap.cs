namespace Adapting.AboxReport.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class AboxReportTypeFieldMap : ClassMap<AboxReportTypeField>
    {
        public AboxReportTypeFieldMap()
        {
            Table("AboxReportTypeFields");

            Id(x => x.Id).GeneratedBy.Identity();

            Map(x => x.Position);
            Map(x => x.Hidden).Not.Nullable();

            References(x => x.AboxReportType);
            References(x => x.Field);
        }
    }
}
