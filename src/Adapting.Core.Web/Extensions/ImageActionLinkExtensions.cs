namespace Adapting.Core.Web.Extensions
{
    using System;
    using System.Linq.Expressions;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Common.Util;
    using Core.Contents;
    using Microsoft.Web.Mvc;
    using Common.Providers;    

    public static class ImageActionLinkExtensions
    {

        public static MvcHtmlString ImageActionLink(this HtmlHelper helper, string route,string imageRelativeUrl, string alt) 
        {
            return ImageActionLink(helper, route, imageRelativeUrl, alt, string.Empty);
        }
        
        public static MvcHtmlString ImageActionLink(this HtmlHelper helper, string route, string imageRelativeUrl, string alt, object htmlAttributes) 
        {
            var image = helper.Image(imageRelativeUrl, alt).ToString();

            if (route !=  null && !route.StartsWith("/"))
            {
                route = "/" + route;
            }
            
            var link = string.Format("<a href='{0}' {1}>{2}</a>", route, htmlAttributes, image);

            return MvcHtmlString.Create(link);
        }
        
        
        public static MvcHtmlString ImageActionLink<T>(this HtmlHelper helper, Expression<Action<T>> action, string imageRelativeUrl, string alt) where T : Controller
        {
            return helper.ImageActionLink<T>(action, imageRelativeUrl, alt, null);
        }

        public static MvcHtmlString ImageActionLink<T>(this HtmlHelper helper, Expression<Action<T>> action, string imageRelativeUrl, string alt, object htmlAttributes) where T : Controller
        {
            string link = helper.ActionLink<T>(action, "Image link", htmlAttributes).ToString();

            string image = helper.Image(imageRelativeUrl, alt).ToString();

            return MvcHtmlString.Create(link.Insert(link.LastIndexOf("</a>"), image).Replace("Image link", string.Empty));
        }

        public static MvcHtmlString ImageActionLink(this HtmlHelper helper, string imageRelativeUrl, string linkText, string actionName, string controllerName, string alt, object values, object htmlAttributes)
        {
            string url = helper.ActionLink("[replaceMe]", actionName, controllerName, values, htmlAttributes).ToString();

            url = url.Replace("[replaceMe]", helper.Image(imageRelativeUrl, string.IsNullOrEmpty(alt) ? linkText : alt).ToString());

            return MvcHtmlString.Create(url);
        }

        public static MvcHtmlString ImageActionLink(this HtmlHelper helper, string imageRelativeUrl, string linkText, string actionName, string controllerName, string alt, object values)
        {
            return ImageActionLink(helper, imageRelativeUrl, linkText, actionName, controllerName, alt, values, null);
        }

        public static MvcHtmlString ImageActionLink(this HtmlHelper helper, string imageRelativeUrl, string linkText, string actionName, string controllerName, object values)
        {
            string url = helper.ActionLink("[replaceMe]", actionName, controllerName, values, null).ToString();

            url = url.Replace("[replaceMe]", helper.Image(imageRelativeUrl, linkText).ToString());

            return MvcHtmlString.Create(url);
        }

        public static MvcHtmlString ImageActionLink(this HtmlHelper helper, MvcHtmlString innerHtml, string linkText, string actionName, string controllerName, object values)
        {
            string url = helper.ActionLink("[replaceMe]", actionName, controllerName, values, null).ToString();

            url = url.Replace("[replaceMe]", innerHtml.ToString());

            return MvcHtmlString.Create(url);
        }

        public static MvcHtmlString FileImageActionLink(this HtmlHelper helper, File file, string actionName, string controllerName, object values)
        {
            return FileImageActionLink(helper, file, actionName, controllerName, values, true);
        }

        public static MvcHtmlString FileImageActionLink(this HtmlHelper helper, File file, string actionName, string controllerName, object values, bool smallImage)
        {
            return FileImageActionLink(helper, file, actionName, controllerName, values,null, smallImage);
        }
        
        public static MvcHtmlString FileImageActionLink(this HtmlHelper helper, File file, string actionName, string controllerName, object values, object htmlAttributes, bool smallImage)
        {
            if (file == null)
            {
                return MvcHtmlString.Empty;
            }

            string url = helper.ActionLink("[replaceMe]", actionName, controllerName, values, htmlAttributes).ToString();

            var isDefault = false;

            var srcImage = MimeHelper.MimeTypeImageSource(file.MimeType, smallImage, System.IO.Path.GetExtension(file.Path),
                                                          ref isDefault);

            if(isDefault || string.IsNullOrEmpty(srcImage))
                try
                {
                    url = url.Replace("[replaceMe]", helper.SystemFileIcon(file, System.IO.Path.GetExtension(file.Path), smallImage).ToString());
                }catch(Exception)
                {
                    if (srcImage == null)
                    {
                        return MvcHtmlString.Empty;
                    }

                    url = url.Replace("[replaceMe]", helper.Image(srcImage, helper.Resource("Core, DownloadFile")).ToString());
                }
            else
            {
                url = url.Replace("[replaceMe]", helper.Image(srcImage, helper.Resource("Core, DownloadFile")).ToString());
            }

            return MvcHtmlString.Create(url);
        }

        public static MvcHtmlString SystemFileIcon(this HtmlHelper helper, File file, string extension, bool smallImage)
        {
            if (file == null)
                return MvcHtmlString.Empty;
            var route = System.IO.Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath(file.RepositoryName), file.Path);
            return MvcHtmlString.Create(MimeHelper.MimeTypeImageSource(file.MimeType, smallImage, route, extension, helper.Resource("Core, DownloadFile")));
        }

        public static MvcHtmlString ImageActionLink<T>(this HtmlHelper helper, Expression<Action<T>> action, MvcHtmlString imageHtml, object htmlAttributes) where T : Controller
        {
            string link = helper.ActionLink<T>(action, "Image link", htmlAttributes).ToString();


            return MvcHtmlString.Create(link.Insert(link.LastIndexOf("</a>"), imageHtml.ToHtmlString()).Replace("Image link", string.Empty));
        }

        public static MvcHtmlString ImageActionLink(this HtmlHelper helper, string route, MvcHtmlString imageHtml, object htmlAttributes)
        {
            if (!route.StartsWith("/"))
            {
                route = "/" + route;
            }

            var link = string.Format("<a href='{0}' {1}>{2}</a>", route, (htmlAttributes!=null && htmlAttributes.ToString() != "{ }") ? htmlAttributes : "", imageHtml);

            return MvcHtmlString.Create(link);
        }
    }
}
