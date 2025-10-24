namespace Adapting.Network.Models.Membership
{
    using System.Collections.Generic;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Models;

    public class OrganizationTypeListViewModel : ListViewModel<OrganizationType>
    {
        public IList<EntityTypeBase> RootParents { get; set; }
    }
}
