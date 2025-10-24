namespace Adapting.Core.Web.Extensions
{
    using System.Collections.Generic;
    using System.Web;
    using Common.XmlRpc;
    using Common.XmlRpc.Tools;
    using Core.Contents;
    using Membership;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Network.Services;
    using Portal;
    using Web.Helpers;

    public static class PreviewActionExtensions
    {
        public static IList<RelatedAction> GetPreviewGroupActions(string userToLogIn, string previewIn, string area,
                                                                  string controller, StaticContent staticContent, bool isList)
        {
            var authenticatioService = ServiceLocator.Current.GetInstance<IAuthenticationService>();
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var previewActions = new List<RelatedAction>();

            var sites = siteService.FindAllSiteViews();

            var user = userService.GetUser(userToLogIn);

            if (user != null)
            {
                var principal = new UserPrincipal(user);

                foreach (var siteView in sites)
                {
                    bool hasSiteViewPermission = authenticatioService.HasSiteViewPermission(principal, siteView);

                    if (hasSiteViewPermission)
                    {
                        var renderUrl = GetRenderUrlFromSite(siteView, userToLogIn, staticContent, area, controller, isList);

                        previewActions.Add(new RelatedAction(string.Format("{0} {1}", previewIn, siteView.Name),
                                                             renderUrl, new { rel = "external" }, "publish"));
                    }
                }
            }

            return previewActions;
        }

        public static IList<SiteView> GetAllowSiteViews(string userToLogIn, string area, string controller, StaticContent staticContent)
        {
            var authenticatioService = ServiceLocator.Current.GetInstance<IAuthenticationService>();
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var siteViews = new List<SiteView>();

            var sites = siteService.FindAllSiteViews();

            var user = userService.GetUser(userToLogIn);

            if (user != null)
            {
                var principal = new UserPrincipal(user);

                foreach (var siteView in sites)
                {
                    bool hasSiteViewPermission = authenticatioService.HasSiteViewPermission(principal, siteView);

                    if (hasSiteViewPermission)
                    {
                        siteViews.Add(siteView);
                    }
                }
            }

            return siteViews;
        }


        public static string GetRenderUrlFromSite(SiteView siteView, string userToLogIn, StaticContent staticContent, string area, string controller, bool isList)
        {
            var userToken = CommonApi.CreateToken();

            AutoLoginClientCache.Instance.AddSession(userToken, userToLogIn);

            var url = SiteViewHelpers.GetSiteViewUrl(new HttpContextWrapper(HttpContext.Current),siteView.Domain);

            var action = isList ? "RenderList" : "Render/";
            
            var renderUrl = string.Format("{0}{3}/{4}/{5}{1}?usertoken={2}", url, staticContent== null? string.Empty : staticContent.Code,
                                          userToken, area, controller, action);

            return renderUrl;
        }
    }
}

