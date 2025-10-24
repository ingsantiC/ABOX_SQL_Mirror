using System.Web.Mvc;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.Controllers;
using Adapting.Network.Models;

namespace Adapting.Network.Controllers
{
    [ValidateInput(false)]
    public class ImagesController : CommonController
    {
        [RequiresPermission("")]
        public ActionResult Show(ImageViewModel model)
        {
            return View("View", model);
        }
    }
}
