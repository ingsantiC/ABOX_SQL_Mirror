namespace Adapting.Network.Controllers
{
    using System.Web.Mvc;
    using Common.Providers;
    using Core.Web.ActionFilters;
    using Common.Attributes;
    using Common.Licensing;
    using Common.Util;
    using Core.Contents;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Services;

    [Area("Network")]
    [IsProtected]
    public class LicenseController : BaseController<ToolsViewModel>
    {
        public IRepositoryService RepositoryService { get; set; }

        [RequiresPermission("")]
        public ActionResult Install()
        {
            return View("Install", new ToolsViewModel());
        }

        [RequiresPermission("")]
        public ActionResult Reload()
        {

            var applicationService = ServiceLocator.Current.GetInstance<IApplicationService>();

            applicationService.Initialize();

            TempData["success"] = "Datos de ejemplo cargados con éxito";

            return View("Install");
        }

        [RequiresPermission("")]
        [HttpGet]
        public ActionResult LicenseInfo()
        {
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            License license;

            try
            {
                license = License.Load(dataPath);
            }
            catch (LicenseException)
            {
                return View("License", new LicensingViewModel() { PageInfo = new PageInfo() { Title = this.Resource("Core, LicenseInformation") } });
            }

            return View("License", new LicensingViewModel()
            {
                License = license,
                PageInfo = new PageInfo() { Title = this.Resource("Core, LicenseInformation") }
            });
        }


        [RequiresPermission("")]
        [HttpPost]
        [ValidateInput(true)]
        public ActionResult Register(LicensingViewModel model)
        {
            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            var license = License.Register(model.LicenseCode, dataPath);

            if (license.IsValid)
            {
                license.Save();

                return RedirectToAction("LicenseInfo");
            }

            this.TempData[MessageType.Error] =
                "No se ha podido validar la licencia o el código introducido no es correcto.<br /><br />Resultado de la validación: " + license.Status;

            return View("License", new LicensingViewModel()
            {
                License = license,
                PageInfo = new PageInfo() { Title = this.Resource("Core, LicenseInformation") }
            });
        }
    }
}
