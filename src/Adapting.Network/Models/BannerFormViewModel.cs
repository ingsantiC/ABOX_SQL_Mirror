namespace Adapting.Network.Models
{
    using System;
    using System.Linq;
    using System.Web.Mvc;
    using Contents;    
    using Core.Banners;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;

    public class BannerFormViewModel : FormViewModel<Banner, Guid>
    {
        public DownloadFileListModel DownloadFileListModel { get; set; }
        public bool IsCodeEditable { get; set; }

        public override bool IsNew()
        {
            return (this.Id == Guid.Empty && (this.Code == Guid.Empty.ToString() || string.IsNullOrEmpty(this.Code)));
        }

        public override void UpdateItem(Banner item)
        {
            item.Code = this.Item.Code;
            item.Title = this.Item.Title;
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            var bannerService = ServiceLocator.Current.GetInstance<IBannerService>();

            if (string.IsNullOrEmpty(Item.Code))
            {
                controller.ModelState.AddModelError("Code", controller.S("NoCode", "Messages"));
            }

            if (IsNew())
            {
                if (bannerService.GetBanner(Item.Code) != null)
                {
                    controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
                }
            }
            else
            {
                var content = bannerService.FindBannersByCodeExceptActualBanner(Item.Code, Id).ToList();

                if (content.Count > 0)
                {
                    controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
                }
            }
        }
    }
}
