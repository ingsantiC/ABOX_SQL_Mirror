namespace Adapting.Network.Models.Membership
{
    using Core.Web.Models;

    public class NetworkStatsViewModel : BaseViewModel
    {
        public int Last7DaysUsers { get; set; }

        public int Last30DaysUsers { get; set; }

        public int TotalUsers { get; set; }

        public int Last7DaysOrganizations { get; set; }

        public int Last30DaysOrganizations { get; set; }

        public int TotalOrganizations { get; set; }

        public int Last7DaysRoles { get; set; }

        public int Last30DaysRoles { get; set; }

        public int TotalRoles { get; set; }
    }
}
