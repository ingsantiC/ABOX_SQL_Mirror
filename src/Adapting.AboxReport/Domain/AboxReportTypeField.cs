namespace Adapting.AboxReport.Domain
{
    using Common;
    using Core.Metadata;

    public class AboxReportTypeField : PersistentObject
    {
        public virtual AboxReportType AboxReportType { get; set; }
        public virtual Field Field { get; set; }
        public virtual int Position { get; set; }
        public virtual bool Hidden { get; set; }
    }
}