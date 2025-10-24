namespace Adapting.Core.Web.Helpers
{
    using System;
    using System.Text;
    using System.Web.Mvc;
    using Core.Contents;
    using Microsoft.Practices.ServiceLocation;

    public static class FlashHelper
    {
        public static MvcHtmlString ShowFlash(this HtmlHelper helper, Guid? imageId, string repository, string alt, string htmlProperties)
        {
            var sb = new StringBuilder();

            var contentsService = ServiceLocator.Current.GetInstance<IContentService>();

            var file = contentsService.GetFile(imageId ?? Guid.Empty);

            var urlHelper = new UrlHelper(helper.ViewContext.RequestContext);

            if (file != null && ExistsFlash(repository, file.Id))
            {
                sb.Append(GetHtmlFlash(urlHelper,  file, alt, htmlProperties));
            }
            
            return MvcHtmlString.Create(sb.ToString());
        }

        private static bool ExistsFlash(string repository, Guid? flashId)
        {
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            return flashId.HasValue && flashId != Guid.Empty && repositoryService.ExistFile(repository, flashId.Value);
        }

        public static MvcHtmlString GetHtmlFlash(UrlHelper urlHelper, File file, string alt, string htmlProperties)
        {
            var sb=new StringBuilder();

            sb.Append("<object classid=\"clsid:D27CDB6E-AE6D-11cf-96B8-444553540000\" codebase=\"http://download.macromedia.com/pub/shockwave/cabs/flash/swflash.cab#version=6,0,29,0\" width=\"970\" height=\"140\">");
            sb.AppendFormat("<param name=\"movie\" value=\"{0}\" />", urlHelper.Action("GetBannerSwf", "File", new { area = "Network", id =file.Id }));
            sb.Append("<param name=\"quality\" value=\"high\" />");
            sb.AppendFormat("<embed src=\"{0}\" quality=\"high\" pluginspage=\"http://www.macromedia.com/go/getflashplayer\" type=\"application/x-shockwave-flash\" width=\"970\" height=\"140\"></embed>", urlHelper.Action("GetBannerSwf", "File", new { area = "Network", id = file.Id }));
            sb.Append("</object>");

            return MvcHtmlString.Create(sb.ToString());
        }
    }
}
