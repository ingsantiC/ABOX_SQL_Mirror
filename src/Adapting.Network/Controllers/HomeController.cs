namespace Adapting.Network.Web.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Licensing;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.Portal;
    using Core.Web.Controllers;
    using Core.Web.Helpers;
    using System.Web.Mvc;
    using Core.Web.ActionFilters;
    using Common.Attributes;
    using Common.Providers;
    using Common.Util;
    using Core.Web.Extensions;
    using Core.Web.Settings;
    using Models;
    using Services;
    using Settings;
    using Microsoft.Practices.ServiceLocation;


    public class HomeController : BaseController<HomeViewModel>
    {
        public ISessionContainer SessionContainer { get; set; }
        public INetworkSettings NetworkSettings { get; set; }
        public ISiteService SiteService { get; set; }
        public IAuthorizationService AuthorizationService { get; set; }

        private readonly IApplicationService applicationService;

        public HomeController(IApplicationService applicationService)
        {
            this.applicationService = applicationService;
        }

        private static IUserService _userService;
        private static IUserService userService
        {
            get { return _userService ?? (_userService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult Index()
        {
            var currentSiteView = SiteViewHelpers.GetSiteViewFromUrl(this.HttpContext);
            
            if (AuthorizationService != null && !AuthorizationService.HasSiteViewPermission(HttpContext.User, currentSiteView))
            {
                return RedirectToAction("Index", "Login", new { area = string.Empty });
            }

            if (!string.IsNullOrEmpty(currentSiteView.DefaultRoute))
            {
                var defaultUrl = currentSiteView.DefaultRoute;
                if (defaultUrl.Contains('#'))
                {
                    var user = userService.GetUser(HttpContext.User.Identity.Name);

                    if (user != null && user.Content.FieldValues != null && user.Content.FieldValues.Any())
                    {
                        foreach (var defaulrRoute in defaultUrl.Split('#'))
                        {
                            foreach (var field in user.Content.FieldValues)
                            {
                                if (field.Field.Code == defaulrRoute)
                                {
                                    defaultUrl = defaultUrl.Replace("#" + defaulrRoute + "#", field.Value);
                                    break;
                                }
                            }
                        }
                    }
                }
                var route = defaultUrl.Split('/');

                string defaultController = route.Length == 3 ? route[1] : route[0];
                string defaultAction = route.Length == 3 ? route[2] : route[1];

                if (defaultController != "Home" || defaultAction != "Index")
                {
                    return Redirect("~/" + defaultUrl);
                }
            }


            var model = new HomeViewModel
                            {
                                Modules = this.applicationService.GetModules(),
                                KnownEntities = GetKnownEntities(NetworkModule.ModuleName)
                            };

            if (HttpContext != null && HttpContext.User.Identity.IsAuthenticated)
            {
                // LICENSE::ExpirationDate --> Si es Admin, aviso si faltan menos de 30 días para que caduque la licencia
                if (HttpContext.User.IsInRole(Role.Admin) || HttpContext.User.IsInRole(Role.Partner) || HttpContext.User.IsInRole(Role.SuperUser))
                {
                    var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);
                    try
                    {
                        var license = License.Load(dataPath);

                        if (license.ExpirationDate != DateTime.MaxValue && license.ExpirationDate.AddDays(-30) < DateTime.Now
                            || license.RemainingUsageDays < 30)
                        {
                            var daysToExpire = (license.ExpirationDate - DateTime.Now).TotalDays;

                            if (license.RemainingUsageDays < 30 && license.RemainingUsageDays < daysToExpire)
                            {
                                daysToExpire = license.RemainingUsageDays;
                            }

                            if (daysToExpire > 0)
                            {
                                TempData[MessageType.Warning] = this.Resource("Configuration, LicenseExpirationDate", Math.Truncate(daysToExpire));
                            }
                        }
                    }
                    catch (LicenseException)
                    {
                        return RedirectToAction("InvalidLicense", "Errors", new { area = "Network" });
                    }
                }

                return View("Index", model);
            }

            // Si no está autenticado pero All tiene acceso también vamos al Index
            if (currentSiteView.Roles.Any(x => x.Code == Role.All))
            {
                return View("Index", model);
            }

            return RedirectToAction("Index", "Login");
        }

        private IDictionary<string, string> GetKnownEntities(string moduleName)
        {
            var result = new Dictionary<string, string>();

            foreach (var key in EntityRegistry.GetKeys(moduleName))
            {
                result.Add(key, this.Resource(string.Format("{0}, {1}", moduleName, Inflector.Pluralize(key))));
            }

            return result;
        }
    }
}