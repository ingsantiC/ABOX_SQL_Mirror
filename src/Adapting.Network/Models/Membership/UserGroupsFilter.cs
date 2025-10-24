namespace Adapting.Network.Models.Membership
{
    using Core.Membership;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Common.Util;

    public class UserGroupsFilter : IViewFilter<UserGroup>
    {
        public string FilterString { get; set; }

        public int PageSize { get; set; }

        public void Validate()
        {
        }

       
        public IEnumerable<UserGroup> Apply(IEnumerable<UserGroup> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection =collection.Where(x=>x.Name.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            return collection;
        }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(FilterString)); }
        }
    }
}
