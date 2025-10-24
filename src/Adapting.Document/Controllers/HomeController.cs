namespace Adapting.Document.Controllers
{
    using Core.Application;
    using Microsoft.Practices.ServiceLocation;
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Licensing;
    using Common.Providers;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Network.Web.Models;

    /// <summary>
    /// Controlador de la home del document para la zona de administración
    /// </summary>
    public class HomeController : BaseController<HomeViewModel>
    {
        public IRepositoryService RepositoryService { get; set; }

        private const string ShowLowDiskSpaceMessage = "ShowLowDiskSpaceMessage";

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult Index()
        {
            if (HttpContext != null && !HttpContext.User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Login", new { area = "Network" });
            }

            ValidateShowLowDiskSpaceMessage();

            var model = new HomeViewModel
                            {
                                KnownEntities = GetKnownEntities(DocumentModule.ModuleName)
                            };

            return View("Document", model);
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult Invoice()
        {
            if (HttpContext != null && !HttpContext.User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Login", new { area = "Network" });
            }

            ValidateShowLowDiskSpaceMessage();

            var model = new HomeViewModel
            {
                KnownEntities = GetKnownEntities(DocumentModule.ModuleName)
            };

            return View("Invoice", model);
        }

        private void ValidateShowLowDiskSpaceMessage()
        {
            var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();
            var showLowHardDiskSpaceRawValue = configurationService.GetStringValue("Network", ShowLowDiskSpaceMessage);
            bool showLowHardDiskSpace;
            bool.TryParse(showLowHardDiskSpaceRawValue, out showLowHardDiskSpace);
            if (showLowHardDiskSpace)
            {
                var message = GetMessageForAdmin();
                if (!string.IsNullOrEmpty(message))
                {
                    TempData[MessageType.Warning] = message;
                }
            }           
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

        private string GetMessageForAdmin()
        {
            var message = string.Empty;

            if (!HttpContext.User.IsInRole(Role.Admin) && !HttpContext.User.IsInRole(Role.Partner) && !HttpContext.User.IsInRole(Role.SuperUser))
            {
                return message;
            }

            // LICENSE::ExpirationDate --> Si es Admin, aviso si faltan menos de 30 días para que caduque la licencia
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            try
            {
                var license = License.Load(dataPath);

                if ((license.ExpirationDate != DateTime.MaxValue && license.ExpirationDate.AddDays(-30) < DateTime.Now)
                    || license.RemainingUsageDays < 30)
                {
                    var daysToExpire = (license.ExpirationDate - DateTime.Now).TotalDays;

                    if (license.RemainingUsageDays < 30 && license.RemainingUsageDays < daysToExpire)
                    {
                        daysToExpire = license.RemainingUsageDays;
                    }

                    if (daysToExpire > 0)
                    {
                        message += this.Resource("Configuration, LicenseExpirationDate", Math.Truncate(daysToExpire));
                    }
                }
            }
            catch (LicenseException ex)
            {
                message += ex.Message;
            }


            // Mostramos mensaje si queda menos de un 10% de espacio en disco

            var repository = RepositoryService.GetRepository(FileRepository.DataRepository);

            if (!repository.IsUnc)
            {
                var letter = repository.RootPath.Substring(0, 1);

                var freeSpace = (HardDiskHelper.GetDiskFreeSpace(letter) / 1024) / 1024;
                var totalSize = (HardDiskHelper.GetDiskSize(letter) / 1024) / 1024;
                var usedSpace = totalSize - freeSpace;

                if (totalSize != 0)
                {
                    double percent = 100 - ((usedSpace * 100) / totalSize);

                    if (percent < 10)
                    {
                        message += "\n" + this.Resource("Messages, HardDiskSpace", Math.Truncate(percent));
                    }
                }
            }

            return message;
        }

    }
}
