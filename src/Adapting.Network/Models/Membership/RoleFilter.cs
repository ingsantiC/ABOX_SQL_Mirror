namespace Adapting.Network.Models.Membership
{
    using System.Collections.Generic;
    using Common.Interfaces;
    using Core.Membership;
    using System.Linq;
    using Common.Util;
    using System.Collections;
    using NHibernate.Criterion;

    public class RoleFilter : IViewFilter<Role>
    {
        public string FilterString { get; set; }
        public UserType UserType { get; set; }
        public IList<UserType> UserTypes { get; set; }

        public IList<Role> RolesForFilter { get; set; }

        public int PageSize { get; set; }

        public bool DefaultUserType { get; set; }

        public void Validate()
        {
        }

        public IEnumerable<Role> Apply(IEnumerable<Role> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection =
                    collection.Where(
                        x => x.Name.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()) || x.Code.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            if (UserType!=null)
            {
                collection = collection.Where(x => x.UserTypes.Contains(UserType));
            }

            if (this.RolesForFilter != null && this.RolesForFilter.Any())
            {
                collection = collection.Where(x=> this.RolesForFilter.Contains(x));
            }

            return collection;
        }

        public bool ShowFullFilter
        {
            get
            {
                return false;
            }
        }

        public bool IsActive
        {
            get { return (!string.IsNullOrEmpty(FilterString) || UserType!=null || RolesForFilter != null ); }
        }
    }
}
