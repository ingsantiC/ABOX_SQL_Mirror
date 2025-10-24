namespace Adapting.Network.Models
{
    using System.Web.Routing;
    using Common.Validation;
    using Core.Banners;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using System;

    public class BannerFileFormViewModel : FormViewModel<BannerFile, Guid>
    {
        public Banner Banner { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;

        }

        public override void UpdateItem(BannerFile item)
        {
            item.Title = this.Item.Title;
            item.Description = this.Item.Description;
            item.DownloadFile = this.Item.DownloadFile;
            item.Link = this.Item.Link;
            item.NewWindow = this.Item.NewWindow;

            if (this.IsNew())
            {
                item.Banner = this.Item.Banner;
            }
        }

        public override void Validate(System.Web.Mvc.Controller controller)
        {
            base.Validate(controller);

            if (string.IsNullOrEmpty(this.Item.Link))
            {
                controller.ModelState.AddModelError("Link", controller.Resource("Core, EmptyLink"));
            }
            else
            {
                string message;

                if (!ValidationHelpers.IsValidUrl(this.Item.Link, out message))
                {
                    controller.ModelState.AddModelError("Link", controller.Resource("Core, InvalidUrlReason", message));
                }
            }
        }

        public override System.Web.Routing.RouteValueDictionary GetListRouteValues()
        {
            if (this.Banner != null)
            {
                return new RouteValueDictionary() { { "banner", this.Banner.Id } };
            }

            return base.GetListRouteValues();
        }

    }
}
