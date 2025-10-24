namespace Adapting.Network.Models.Portal
{
    using System.Linq;
    using System.Collections.Generic;
    using System.Web.Mvc;
    
    using Adapting.Core.Membership;

    using Common.Validation;
    using Core.Portal;
    using Core.Web.Extensions;
    using Core.Web.Models;

    public class MenuFormViewModel : FormViewModel<Menu, int>
    {
        public int SiteViewId { get; set; }

        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string Parameters { get; set;  }

        public string ParameterNames { get; set; }

        public SelectList SiteViews { get; set; }
        public SelectList ModuleNames { get; set; }

        public IEnumerable<SelectListItem> ControllerNames { get; set; }

        public LinkType LinkType { get; set; }

        public IList<Role> ViewRoles { get; set; }

        public string ViewRolesString
        {
            get
            {
                if (this.Item.ViewRoles != null)
                    return string.Join(",", this.Item.ViewRoles.Select(x => x.Id));
                else
                    return string.Empty;
            }
        }

        public override void Validate(Controller controller)
        {
            var message = string.Empty;

            if (this.Item.SiteView == null)
            {
                controller.ModelState.AddModelError("siteView", controller.Resource("Messages, MustSelectSiteView"));
            }

            if (LinkType==LinkType.External && !ValidationHelpers.IsValidUrl(this.Item.DefaultRoute, out message))
            {
                controller.ModelState.AddModelError("url", "La dirección web no es correcta." + message);
            }

            if (LinkType == LinkType.Internal && Item.ModuleName==null)
            {
                controller.ModelState.AddModelError("moduleName", "No puede estar vacio");
            }

            base.Validate(controller);
        }

        public override bool IsNew()
        {
            return Id == 0;
        }

        public override void UpdateItem(Menu item)
        {
            item.Name = this.Item.Name;
            item.Code = this.Item.Code;
            item.DefaultRoute = this.Item.DefaultRoute;
            item.ViewRoles = this.Item.ViewRoles;
            item.SiteView = this.Item.SiteView;
            item.ModuleName = this.Item.ModuleName;
            item.Position = this.Item.Position;
            item.DefaultRouteTarget = this.Item.DefaultRouteTarget;
            item.StaticContent = this.Item.StaticContent;
        }
    }

    public enum LinkType
    {
        Internal, External, WebPage, NoContent
    }
}
