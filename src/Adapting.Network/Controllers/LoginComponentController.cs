namespace Adapting.Network.Web.Controllers
{
    using System.Web.Mvc;
    using Core.Portal;
    using Core.Web.ActionFilters;
    using Common.Attributes;

    [Area("Components")]
    [IsProtected]
    [ValidateInput(false)]
    public class LoginComponentController : Controller
    {
        private readonly ISiteService siteService;

        public LoginComponentController(ISiteService siteService)
        {
            this.siteService = siteService;
        }

        [RequiresPermission("")]
        public ActionResult Show()
        {
            return View("LoginComponent", null);
        }
    }
}
