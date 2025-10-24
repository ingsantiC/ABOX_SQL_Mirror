namespace Adapting.Core.Web.ActionFilters
{
    using System;
    using System.Web.Mvc;

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public class AreaAttribute : ActionFilterAttribute
    {
        public AreaAttribute(string area)
        {
            this.Area = area;
        }

        public string Area { get; private set; }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);

            if (!filterContext.RouteData.Values.ContainsKey("area"))
            {
                filterContext.RouteData.Values.Add("area", this.Area);
            }
            else
            {
                filterContext.RouteData.Values["area"] = this.Area;
            }
        }
    }
}