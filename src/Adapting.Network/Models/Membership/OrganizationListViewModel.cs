
namespace Adapting.Network.Models.Membership
{
    using Adapting.Core.Contents;
    using Adapting.Core.Web.Contents;
    using Core.Membership;
    using Core.Web.Models;
    using NHibernate;
    using System.Collections.Generic;

    public class OrganizationListViewModel : NhListViewModel<Organization>
    {
        public IList<Organization> RootParents { get; internal set; }

        public string  metadataOrganization(Organization org, string metadata)
        {
            if (org == null) return string.Empty;

            try
            {
                foreach (var item in org.Metadata)
                {
                    if (item.Key?.Code.Trim().ToLower() != metadata.Trim().ToLower()) continue;
                    var value = item.Value.Value;
                    return value;
                }
            }
            catch (System.Exception)
            {

                return string.Empty;
            }

            return string.Empty;

        }

        public bool GetFilterIsActiveAndSendState(OrganizationListViewModel model)
        {
            if (!model.Filter.IsActive) return true;
            if (model.Filter is OrganizationsFilter organizationFilter && (organizationFilter?.State == "all"))
                return true;

            return false;
        }

        public string GetFilterState(OrganizationListViewModel model)
        {
            if (model.Filter is OrganizationsFilter organizationFilter)
            {
                if (organizationFilter?.State == "all")
                    return "all";
                if (organizationFilter?.State == "enabled")
                    return "enabled";
                if (organizationFilter?.State == "disabled")
                    return "disabled";
            }

            return "";
        }


    }

    
}
