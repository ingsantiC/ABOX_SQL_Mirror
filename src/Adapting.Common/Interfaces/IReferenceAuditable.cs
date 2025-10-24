using System;

namespace Adapting.Common.Interfaces
{
    public interface IReferenceAuditable
    {
        Guid TargetIdReference { get; set; }
        string TargetNameReference { get; set; }
        Type TargetTypeReference { get; set; }
        string AuditParamName { get; set; }
        string Reason { get; set; }
    }
}
