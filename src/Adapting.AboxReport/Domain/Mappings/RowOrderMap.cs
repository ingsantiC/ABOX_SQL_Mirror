namespace Adapting.AboxReport.Domain.Mappings
{
    using FluentNHibernate.Mapping;

    public class RowOrderMap : ClassMap<RowOrder>
    {
        public RowOrderMap()
        {
            Table("RowOrders");

            Id(x => x.Id).GeneratedBy.Identity();
            
            Map(x => x.OrderName);
            Map(x => x.SortType);

            References(x => x.AboxReport);
            References(x => x.AboxReportTypeField);
        }
    }
}