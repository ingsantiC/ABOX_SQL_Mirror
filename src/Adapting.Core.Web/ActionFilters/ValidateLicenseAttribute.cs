namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Licensing;
    using Common.Providers;
    using Common.Util;
    using Core.Contents;

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class ValidateLicenseAttribute : FilterAttribute, IAuthorizationFilter
    {
        private const string CacheKey = "IsLicenseValid";

        // Indicamos aquellos controladores que no queremos que valide la licencia
        private const string AuthorizedControllerTypeName = "Adapting.Network.Controllers.LicenseController";
        private const string ContentsCollectorTypeName = "Adapting.Network.Controllers.ContentsCollectorController";

        public void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null)
            {
                throw new ArgumentNullException(nameof(filterContext));
            }

            if (filterContext.IsChildAction)
            {
                return;
            }

            if (filterContext.Controller.GetType().FullName == AuthorizedControllerTypeName)
            {
                return;
            }

            if (filterContext.Controller.GetType().FullName == ContentsCollectorTypeName)
            {
                return;
            }

            var cacheValue = filterContext.HttpContext.Cache.Get(CacheKey);

            // Si está true cacheado, se sigue como si nada
            if (cacheValue != null && ((bool) cacheValue))
            {
                return;
            }

            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            bool isLicenseValid;

            try
            {
                var license = License.Load(dataPath);

                isLicenseValid = license.IsValid;
            }
            catch (LicenseException)
            {
                isLicenseValid = false;
            }

            if (!isLicenseValid)
            {
                ProcessInvalidResult(filterContext);
                return;
            }

            // Se pone una caducidad de 15 minutos, tras los cuales se volverá a validar la licencia a quien le toque
            filterContext.HttpContext.Cache.Insert(CacheKey, isLicenseValid, null, DateTime.Now.AddMinutes(15),
                                                   TimeSpan.Zero);
        }

        private static void ProcessInvalidResult(AuthorizationContext filterContext)
        {
            filterContext.Controller.TempData[MessageType.Error] = "No se puede validar la licencia.";
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);
            try
            {
                var license = License.Load(dataPath);
            }
            catch (Exception)
            {
                filterContext.Controller.TempData[MessageType.Error] += $" Debido a que no hubo acceso a la ruta del data: {dataPath} archivo license.key";
            }

            filterContext.Result = new RedirectToRouteResult("Core_Default",
                                                             new RouteValueDictionary(
                                                                 new
                                                                 {
                                                                     controller = "License",
                                                                     action = "LicenseInfo",
                                                                 }));
        }
    }
}
