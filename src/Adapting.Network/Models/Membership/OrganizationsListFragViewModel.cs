namespace Adapting.Network.Models.Membership
{
    using System.Collections.Generic;
    using Core.Membership;
    using Core.Web.Models;
    using Common.Interfaces;

    public class OrganizationsListFragViewModel : IViewModelWithSelectableItems<Organization>
    {
        public bool SingleResult { get; set; }

        public IViewFilter<Organization> Filter { get; set; }

        public IEnumerable<Organization> All { get; set; }

        public string LabelName { get; set; }

        public IList<Organization> Selected { get; set; }

        public string SelectedIds { get; set; }

        public ListInfo ListInfo { get; set; }

        public bool IsForPopup { get; set; }
    }
}
