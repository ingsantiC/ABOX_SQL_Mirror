namespace Adapting.Network.Models
{
    using Core.Web.Models;
    using Core.Contents;
    using Adapting.Core.Membership;
    using Microsoft.Practices.ServiceLocation;
    using System.Web;

    public class KeywordNetworkPopupViewModel : DialogViewModelBase<KeywordNetwork>
    {

        private IAuthorizationService authorizationService;
        private IAuthorizationService AuthorizationService { get { return this.authorizationService ?? (this.authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>()); } }
        public string SelectedIds { get; set; }

        public bool EntityTypeFilter { get; set; }

        public string EntityTypeFilterCode { get; set; }


        public bool KeywordPermissions()
        {
            bool partner = HttpContext.Current.User.IsInRole(Role.Partner);
            bool super = HttpContext.Current.User.IsInRole(Role.SuperUser);
            if (partner || super)
            {
                return true;
            }
            bool hasPermissions = AuthorizationService.CheckAccess(HttpContext.Current.User, new[] { "Keyword_New" });
            if (hasPermissions)
            {
                return true;
            }
            return false;
        }

    }
}
