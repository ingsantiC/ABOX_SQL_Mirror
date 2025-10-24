namespace Adapting.Core.Web.Controllers
{
    using System.Web.Mvc;

    public interface IErrorsController : IController
    {
        ActionResult Http404(string url);
    }
}
