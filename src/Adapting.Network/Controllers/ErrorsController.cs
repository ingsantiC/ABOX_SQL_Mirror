using Adapting.Core.Web.ActionFilters;

namespace Adapting.Network.Controllers
{
    using System;
    using System.Net;
    using System.Web.Mvc;
    using Adapting.Core.Membership;
    using Common.Attributes;
    using Common.Util;
    using Core.Contents;
    using Core.Portal;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Models;


    public class ErrorsController : BaseErrorController 
    {
        public IUserService UserService { get; set; }
        public ActionResult General(string url)
        {
            Response.StatusCode = (int)HttpStatusCode.InternalServerError;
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
            model.PageInfo = new PageInfo(){Title = this.Resource("Core, Error500")};

            //Esto hay q ponerlo por lo q dice este blog
            //http://blog.janjonas.net/2011-04-13/asp_net-prevent-iis_75_overriding-custom-error-page-iis-default-error-page
            Response.TrySkipIisCustomErrors = true;

            return View("InternalServerError", model);
        }


        public ActionResult Authorization()
        {
            var model = new ErrorViewModel
                            {
                                PageInfo = new PageInfo
                                               {
                                                   Title = this.Resource("Core, AccessDenied")
                                               }
                            };
            
            var userName = HttpContext.User.Identity;
            
            
            var userDB = UserService.GetUser(HttpContext.User.Identity.Name);
            

            TempData[MessageType.Error] = this.Resource("Messages, AuthorizationContentDenied");
            if (userDB == null) { return RedirectToAction("Index", "Login", new { area = "Network" }); }
            return View("AuthorizationDenied", model);
        }

        public ActionResult PopupAuthorization()
        {
            var model = new ErrorViewModel
            {
                PageInfo = new PageInfo
                {
                    Title = this.S("AccessDenied")
                }
            };

            TempData[MessageType.Error] = this.Resource("Messages, AuthorizationPopupDenied");

            return View("PopupAuthorizationDenied", model);
        }

        public ActionResult InvalidLicense(string reason)
        {
            var model = new ErrorViewModel
                            {
                                PageInfo = new PageInfo
                                               {
                                                   Title = this.Resource("Core, InvalidLicense")
                                               }
                            };

            var message = !string.IsNullOrEmpty(reason) ? string.Format("{0}<br />{1}", this.Resource("Messages, AuthorizationLicenseDenied"), reason) : this.Resource("Messages, AuthorizationLicenseDenied");

            TempData[MessageType.Error] = message;

            return View("AuthorizationDenied", model);
        }
    }
}