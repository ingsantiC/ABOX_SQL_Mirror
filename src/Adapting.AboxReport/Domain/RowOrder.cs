namespace Adapting.AboxReport.Domain
{
    using Common;
    using Core.Metadata;

    public class RowOrder : PersistentObject
    {
        public virtual string OrderName { get; set; }
        public virtual AboxReport AboxReport { get; set; }
        public virtual AboxReportTypeField AboxReportTypeField { get; set; }
        public virtual string SortType { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            RowOrder that = (RowOrder)obj;

            return AboxReport.Id == that.AboxReport.Id && OrderName == that.OrderName;
        }
    }
}