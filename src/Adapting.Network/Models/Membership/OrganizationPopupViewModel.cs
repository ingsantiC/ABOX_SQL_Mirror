namespace Adapting.Network.Models.Membership
{
    using Core.Membership;
    using Dialogs;
    using MvcContrib.Pagination;
    using System.Collections.Generic;
    using Core.Web.Models;

    public class OrganizationPopupViewModel : DialogViewModel<Organization>, IViewModelWithSelectableItems<Organization>
    {
        public string SelectedIds { get; set; }
        public bool SingleResult { get; set; }
        public string LabelName { get; set; }
        public IPagination<Organization> PagedItems { get; set; }

        public IList<Organization> RootParents { get; internal set; }

        public OrganizationsListFragViewModel OrganizationsListFragViewModel;
    }
}
