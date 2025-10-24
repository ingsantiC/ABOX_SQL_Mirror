namespace Adapting.Network.Services
{
    using System.Security.Principal;
    using Common.Interfaces;
    using Core.Portal;
    using Providers;

    public interface IAuthenticationService : IService
    {
        AuthenticationResponse AuthenticateUser(string userName, string password);

        AuthenticationResponse AuthenticateUser(string userName, string password, bool countAttempts);

        bool HasSiteViewPermission(IPrincipal user, SiteView siteView);
    }
}
