namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Linq;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using System.Web.Security;

    using Adapting.Core.Web.Helpers;

    using Attributes;
    using Common.Licensing;
    using Common.Providers;
    using Common.Util;
    using Common.XmlRpc.Tools;
    using Core.Contents;
    using Membership;
    using Microsoft.Practices.ServiceLocation;
    using Providers;

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public class CheckRequiresPermissionAttribute : FilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext.IsChildAction)
            {
                return;
            }

            if (filterContext == null)
            {
                throw new NullReferenceException("El parámetro filterContext no puede ser nulo.");
            }

            var attributes = filterContext.ActionDescriptor.GetCustomAttributes(typeof(RequiresPermissionAttribute), true);

            if (attributes.Length == 0)
            {
                filterContext.Result = new HttpUnauthorizedResult();
            }
            else
            {
                if (filterContext.HttpContext.User.IsInRole(Role.SuperUser) || filterContext.HttpContext.User.IsInRole(Role.Partner))
                {
                    return;
                }

                var attribute = (RequiresPermissionAttribute)attributes[0];

                if (attribute.PermissionArray.Length > 0)
                {                    
                    // TODO :: Controller debería tener un authorizationService... o no, revisarlo a ver
                    var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
                    var moduleProvider = ServiceLocator.Current.GetInstance<IModuleProvider>();

                    object area;
                    ControllerInfo controllerInfo;

                    if (filterContext.RouteData.DataTokens.TryGetValue("area", out area))
                    {
                        controllerInfo =
                            moduleProvider.GetController(filterContext.RouteData.GetRequiredString("controller"),
                                                         area.ToString());
                    }
                    else
                    {
                        controllerInfo =
                            moduleProvider.GetController(filterContext.RouteData.GetRequiredString("controller"));
                    }

                    if (controllerInfo == null)
                    {
                        filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new { Controller = "Login", Action = "", Area = "" }));

                        return;
                    }

                    // LICENSE::Feature Document, Shop, Webmanager y Campus

                    var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

                    var invalidLicense = false;

                    try
                    {
                        var license = License.Load(dataPath);

                        if (controllerInfo.Module == "Document" && !license.IsFeatureEnabled(LicenseFeatures.Document)
                           || controllerInfo.Module == "News" && !license.IsFeatureEnabled(LicenseFeatures.WebManager)
                            //|| controllerInfo.Module == "Campus" && !license.IsFeatureEnabled(LicenseFeatures.Campus) 
                            //|| controllerInfo.Module == "Shop" && !license.IsFeatureEnabled(LicenseFeatures.Shop)
                            )
                        {
                            invalidLicense = true;
                        }
                    }
                    catch(LicenseException)
                    {
                        invalidLicense = true;
                    }

                    if (invalidLicense)
                    {
                        filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new { Controller = "Errors", Action = "InvalidLicense", Area = "Network" }));

                        return;
                    }

                    // No comprobamos permisos de accion sobre los controladores de las homes 
                    // El acceso en este punto ya viene filtrado por los roles permitidos para el siteView
                    if (controllerInfo.EntityName != null && controllerInfo.EntityName.Contains("Home"))
                    {
                        return;
                    }

                    var completePermissons = from permission in attribute.PermissionArray
                                             let complete =
                                                 string.Format("{0}_{1}", controllerInfo.EntityName, permission)
                                             select complete;

                    CheckAutoLoginRequest(filterContext);
                    
                    if (!authorizationService.CheckAccess(filterContext.HttpContext.User, completePermissons.ToArray()))
                    {                        
                        if (filterContext.HttpContext.User.Identity.IsAuthenticated)
                        {
                            // TODO :: Traducir el mensaje adecuadamente
                            var namePermission = completePermissons.Any()? "(" + completePermissons.First() + ")":"";
                            filterContext.Controller.TempData[MessageType.Error] = string.Format("Permiso denegado {0}", namePermission);

                            var popupActionAttribute =
                                filterContext.ActionDescriptor.GetCustomAttributes(typeof(PopupActionAttribute), true);

                            var resultAction = "Authorization";

                            if (popupActionAttribute.Length > 0)
                            {
                                resultAction = "PopupAuthorization";
                            }

                            filterContext.Result =
                                new RedirectToRouteResult(
                                    new RouteValueDictionary(
                                        new { Controller = "Errors", Action = resultAction, Area = "Network" }));


                        }
                        else
                        {
                            filterContext.Result = new HttpUnauthorizedResult();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Comprueba si se ha solicitado un login automático
        /// </summary>
        /// <param name="filterContext">Contendrá un token válido para realizar el autologin</param>
        /// <returns>True si se ha producido el autologin</returns>
        private bool CheckAutoLoginRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.Request.QueryString.AllKeys.Contains(AutoLoginClientCache.ParameterName))
            {
                var autologinSession = filterContext.HttpContext.Request.QueryString[AutoLoginClientCache.ParameterName];

                if (AutoLoginClientCache.Instance.IsValidSession(autologinSession))
                {
                    var username = AutoLoginClientCache.Instance.GetSessionUser(autologinSession);

                    if (!string.IsNullOrEmpty(username))
                    {
                        var userService = ServiceLocator.Current.GetInstance<IUserService>();

                        var user = userService.GetUser(username);

                        if (user != null)
                        {
                            var currentPrincipal = new UserPrincipal(user);

                            // Comprobar si el usuario pertence a algún rol válido para el siteView actual
                            var siteView = SiteViewHelpers.GetSiteViewFromUrl(new HttpContextWrapper(HttpContext.Current));
                            
                            var autorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

                            var principal = new UserPrincipal(user);

                            bool hasSiteViewPermission = autorizationService.HasSiteViewPermission(principal, siteView);

                            if (hasSiteViewPermission)
                            {
                                HttpContext.Current.User = currentPrincipal;
                                Thread.CurrentPrincipal = currentPrincipal;
                                filterContext.HttpContext.User = currentPrincipal;

                                FormsAuthentication.SetAuthCookie(user.UserName, false);
                            }                            
                        }

                        return true;
                    }
                }
            }

            return false;
        }
    }
}
