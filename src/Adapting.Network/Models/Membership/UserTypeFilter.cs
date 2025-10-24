namespace Adapting.Network.Models.Membership
{
    using System.Collections.Generic;
    using System.Threading;
    using Common.Interfaces;
    using Common.Util;
    using Core.Membership;
    using System.Linq;

    public class UserTypeFilter : IViewFilter<UserType>
    {
        public string FilterString { get; set; }
        public bool All { get; set; }

        public int PageSize { get; set; }

        public void Validate()
        {

        }

        public IEnumerable<UserType> Apply(IEnumerable<UserType> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x.Name.ToString(Thread.CurrentThread.CurrentCulture.Name).RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }            

            return collection;
        }

        public bool IsActive
        {
            get { return !(string.IsNullOrEmpty(FilterString)); }
        }
    }
}
