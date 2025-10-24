namespace Adapting.Network.Models.Membership
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Common.Interfaces;
    using Adapting.Common.Util;
    using Adapting.Core.Membership;

    public class BaseContactFilter : IViewFilter<BaseContact>
    {
        public int PageSize { get; set; }
        public string FilterString { get; set; }
        public string Email { get; set; }
        public string BaseContactType { get; set; }
        public OrigenType OrigenType { get; set; }

        public IEnumerable AllOrigenTypes { get; set; }


        public void Validate()
        {
            
        }

        public IEnumerable<BaseContact> Apply(IEnumerable<BaseContact> collection)
        {
            var queryableCollection = collection.AsQueryable();

            if (!string.IsNullOrEmpty(FilterString))
            {
                queryableCollection =
                    queryableCollection.Where(
                        x => x.Name.ToLower().Contains(FilterString.RemoveAccentsAndLowercase().Trim())
                        || x.Code.ToLower().Contains(FilterString.RemoveAccentsAndLowercase().Trim ()));
            }

            if(!string.IsNullOrEmpty(BaseContactType))
            {
                queryableCollection =
                    queryableCollection.Where(x => x.Type == BaseContactType);
            }

            return queryableCollection;
        }

        public bool IsActive
        {
            get
            {
               return !(string.IsNullOrEmpty(FilterString) && string.IsNullOrEmpty(BaseContactType) && OrigenType == OrigenType.SelectOrigenContact);
            }
        }
    }
}
