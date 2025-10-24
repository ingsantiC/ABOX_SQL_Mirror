using Adapting.Common.Culture;
using FluentNHibernate.Mapping;

namespace Adapting.AboxReport.Domain.Mappings
{
    public class AboxReportCategoryMap : ClassMap<AboxReportCategory>
    {
        public AboxReportCategoryMap()
        {
            Table("AboxReportCategories");

            Id(x => x.Id).GeneratedBy.GuidComb();

            Map(x => x.Code).Length(50).Not.Nullable();
            Map(x => x.Name).CustomType(typeof (CultureStringUserType)).Column("Name").Not.Nullable();
            Map(x => x.Description).CustomType(typeof(CultureStringUserType)).Column("Description");
            
            HasMany(x => x.AboxReports).KeyColumn("AboxReportCategoryId").KeyNullable();
        }
    }
}
