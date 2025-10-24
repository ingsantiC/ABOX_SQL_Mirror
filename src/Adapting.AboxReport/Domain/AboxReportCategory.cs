using System;
using System.Collections.Generic;
using Adapting.Common;
using Adapting.Common.Culture;
using NHibernate.Validator.Constraints;

namespace Adapting.AboxReport.Domain
{
    public class AboxReportCategory : PersistentObjectWithTypedId<Guid>
    {
        public AboxReportCategory()
        {
            AboxReports = new List<AboxReport>();
        }

        [Length(Max = 50)]
        [NotNullNotEmpty]
        [DomainSignature]
        public virtual string Code { get; set; }

        [NotNullNotEmpty]
        public virtual CultureString Name { get; set; }

        public virtual CultureString Description { get; set; }

        public virtual DateTime DateCreated { get; set; }

        public virtual DateTime DateModified { get; set; }

        public virtual IList<AboxReport> AboxReports { get; set; }
    }
}
