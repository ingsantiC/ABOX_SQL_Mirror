namespace Adapting.Network.Web.Controllers
{
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.ActionFilters;
    using Common.Attributes;

    [Area("Components")]
    [IsProtected]
    [ValidateInput(false)]
    [CheckRequiresPermission]
    public class UserDataComponentController : Controller
    {
        private readonly IUserService userService;

        public UserDataComponentController(IUserService userService)
        {
            this.userService = userService;
        }

        [RequiresPermission("")]
        public ActionResult Show()
        {
            string name = ControllerContext.HttpContext.User.Identity.Name;
            
            var user = userService.GetUser(name);

            if (user == null)
            {
                return null;
            }
            
            return View("UserDataComponent", user);            
        }
    }
}
