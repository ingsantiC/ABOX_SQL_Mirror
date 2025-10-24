namespace Adapting.Network.Models.Membership
{
    using System.Collections.Generic;
    using System.Threading;
    using Common.Interfaces;
    using Common.Util;
    using Core.Membership;
    using System.Linq;

    public class OrganizationTypeFilter : IViewFilter<OrganizationType>
    {
        public string FilterString { get; set; }
        public string Code { get; set; }
        public OrganizationType Parent { get; set; }

        public int PageSize { get; set; }

        public void Validate()
        {
         
        }

        public IEnumerable<OrganizationType> Apply(IEnumerable<OrganizationType> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x.Name.ToString(Thread.CurrentThread.CurrentCulture.Name).RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            if (!string.IsNullOrEmpty(Code))
            {
                collection =
                    collection.Where(x => x.Code.RemoveAccentsAndLowercase().Contains(Code.RemoveAccentsAndLowercase()));
            }

            if (Parent != null)
            {
                collection = collection.Where(x => x.Parent == Parent);
            }

            return collection;
        }

        public bool IsActive
        {
            get
            {
                return !(string.IsNullOrEmpty(FilterString) && string.IsNullOrEmpty(Code));
            }
        }
    }
}
