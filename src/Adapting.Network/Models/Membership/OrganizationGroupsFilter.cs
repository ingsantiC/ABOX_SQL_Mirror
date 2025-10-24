namespace Adapting.Network.Models.Membership
{
    using System.Collections.Generic;
    using Adapting.Core.Membership;
    using Adapting.Common.Interfaces;
    using System.Linq;
    using Common.Util;

    public class OrganizationGroupsFilter :IViewFilter<OrganizationGroup>
    {

        public string StringFilter { get; set; }

        public int PageSize { get; set; }

        public void Validate()
        {
            
        }

        public IEnumerable<OrganizationGroup> Apply(IEnumerable<OrganizationGroup> collection)
        {
            if (!string.IsNullOrEmpty(StringFilter))
            {
                collection =
                    collection.Where(
                        x => x.Name.RemoveAccentsAndLowercase().Contains(this.StringFilter.RemoveAccentsAndLowercase()));
            }
            return collection;
        }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(this.StringFilter)); }
        }
    }
}
