namespace Adapting.Core.Web.Models
{
    using System.Security.Principal;
    using System.Web.Mvc;

    public class RenderListViewModel<T> : NhListViewModel<T>
    {
        public MvcHtmlString List { get; set; }

        public IPrincipal User { get; set; }
    }
}
