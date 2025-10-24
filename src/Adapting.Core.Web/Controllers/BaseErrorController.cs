namespace Adapting.Core.Web.Controllers
{
    using System;
    using System.Net;
    using System.Web.Mvc;
    using ActionFilters;

    using Adapting.Core.Web.Settings;

    using Common.Attributes;
    using Core.Contents;
    using Helpers;
    using Models;
    using Portal;

    [IsProtected]
    [Localization]
    [SetHeader]
    [SetPermissions]
    [SetMenu]
    [HandleResourceNotFound("Error", Order = 1)]
    [HandleUnauthorizedContent(Order = 2)]
    [CustomHandleError(Order = 2)]
    [SetSeo]
    [ValidateInput(false)]
    public class BaseErrorController : Controller, IErrorsController
    {
        public IContentService ContentsService { get; set; }

        public ActionResult Http404(string url)
        {
            Response.StatusCode = (int)HttpStatusCode.NotFound;
            var model = new NotFoundViewModel();
            // If the url is relative ('NotFound' route) then replace with Requested path.

            model.RequestedUrl = Request.Url.OriginalString;

            if (url != null)
            {
                if (Request.Url.OriginalString != url && !Request.Url.OriginalString.Contains(url))
                {
                    model.RequestedUrl = url;
                }

            }

            // Dont get the user stuck in a 'retry loop' by
            // allowing the Referrer to be the same as the Request
            model.ReferrerUrl = Request.UrlReferrer != null &&
                Request.UrlReferrer.OriginalString != model.RequestedUrl ?
                Request.UrlReferrer.OriginalString : null;

            //Cargo la imagen a mostrar

            var siteView = HttpContext.Items[HttpContextKeys.SiteView] as SiteView ?? SiteViewHelpers.GetSiteViewFromUrl(this.HttpContext);

            if (siteView == null)
            {
                throw new NullReferenceException("No se ha encontrado el SiteView.");
            }

            if (GlobalSettings.Current.Show404Image)
            {
                if (siteView.NotFoundImage == null)
                {
                    var defuaultImgId = new Guid(SiteView.DefaultNotFoundImage);

                    model.ErrorImage = ContentsService.GetFile(defuaultImgId);
                }
                else
                {
                    model.ErrorImage = siteView.NotFoundImage;
                }
            }


            // TODO: insert ILogger here

            //Esto hay q ponerlo por lo q dice este blog
            //http://blog.janjonas.net/2011-04-13/asp_net-prevent-iis_75_overriding-custom-error-page-iis-default-error-page
            Response.TrySkipIisCustomErrors = true;

            return View("NotFound", model);
        }
    }
}
