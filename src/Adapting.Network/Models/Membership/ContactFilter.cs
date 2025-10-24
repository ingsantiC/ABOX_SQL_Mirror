namespace Adapting.Network.Models.Membership
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Common.Interfaces;
    using Adapting.Common.Util;
    using Adapting.Core.Membership;

    public class ContactFilter : IViewFilter<Contact>
    {
        public int PageSize { get; set; }
        public string FilterString { get; set; }
        public string Email { get; set; }
        public OrigenType OrigenType { get; set; }

        public IEnumerable AllOrigenTypes { get; set; }

        public void Validate()
        {
            
        }

        public IEnumerable<Contact> Apply(IEnumerable<Contact> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection =
                    collection.Where(
                        x =>
                        x.FirstName.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()) ||
                        x.LastName.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            if (!string.IsNullOrEmpty(Email))
            {
                collection = collection.Where(x => x.Email.Contains(Email));
            }


            if (OrigenType!=OrigenType.SelectOrigenContact)
            {
                collection = collection.Where(x => x.Origen == OrigenType);
            }

                return collection;
        }

        public bool IsActive
        {
            get
            {
               return !(string.IsNullOrEmpty(FilterString) && string.IsNullOrEmpty(Email) && OrigenType == OrigenType.SelectOrigenContact);
            }
        }
    }
}
