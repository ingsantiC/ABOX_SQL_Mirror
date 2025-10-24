namespace Adapting.AboxReport.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class AboxReportMap : ClassMap<AboxReport>
    {
        public AboxReportMap()
        {
            Table("AboxReports");
            Id(x => x.Id).GeneratedBy.GuidComb().Column("AboxReportId");

            Map(x => x.Code).Not.Nullable();
            Map(x => x.Name);
            Map(x => x.Description);
            Map(x => x.EditSearch).Not.Nullable();

            Map(x => x.CheckPermissions).Not.Nullable();
            Map(x => x.AllowSelection).Not.Nullable();
            Map(x => x.AutomaticGenerate).Not.Nullable().Default("0");
            Map(x => x.DayWeek);
            Map(x => x.DayMonth);
            Map(x => x.TypeAnnex);
            Map(x => x.ShowDocVersion);

            References(x => x.SavedSearch).Not.Nullable();
            References(x => x.AboxReportType).Not.Nullable();
            References(x => x.DocumentType);

            References(x => x.AboxReportCategory);
        }
    }
}