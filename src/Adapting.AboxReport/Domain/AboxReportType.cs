namespace Adapting.AboxReport.Domain
{
    using System;
    using System.Collections.Generic;
    using Common;

    public class AboxReportType : PersistentObjectWithTypedId<Guid>
    {
        public AboxReportType()
        {
            AboxReportTypeFields = new List<AboxReportTypeField>();
        }

        public virtual string Code { get; set; }
        public virtual string Name { get; set; }
        public virtual string Entity { get; set; }
        public virtual string Description { get; set; }
        public virtual IList<AboxReportTypeField> AboxReportTypeFields { get; set; }
    }
}