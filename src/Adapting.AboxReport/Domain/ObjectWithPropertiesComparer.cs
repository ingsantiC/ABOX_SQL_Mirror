using System.Collections.Generic;

namespace Adapting.AboxReport.Domain
{
    public class ObjectWithPropertiesComparer : IEqualityComparer<ObjectWithProperties>
    {
        public bool Equals(ObjectWithProperties x, ObjectWithProperties y)
        {
            if (x.Id == y.Id)
            {
                return true;
            }
            
            return false;
        }

        public int GetHashCode(ObjectWithProperties obj)
        {
            return obj.Id.GetHashCode();
        }
    }
}
