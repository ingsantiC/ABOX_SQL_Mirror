namespace Adapting.Network.Web.Helpers
{
    using System.IO;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Util;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using MvcContrib.UI.Html;

    /// <summary>
    /// Helper para mostrar ayudas en el formulario.
    /// </summary>
    public static class TooltipExtensions
    {
        public static MvcHtmlString HelpTooltip(this HtmlHelper htmlHelper, string helpName)
        {
            return htmlHelper.HelpTooltip(helpName, 0, true, helpName);
        }

        public static MvcHtmlString HelpTooltip(this HtmlHelper htmlHelper, string helpName, int helpDelay)
        {
            return htmlHelper.HelpTooltip(helpName, helpDelay, true, helpName);
        }

        public static MvcHtmlString HelpTooltip(this HtmlHelper htmlHelper, string helpName, int helpDelay, bool isResource, string helpId)
        {
            return htmlHelper.HelpTooltip(helpName, helpDelay, true, helpId, htmlHelper.Resource(string.Format("Helps,{0}", helpName)));
        }

        public static MvcHtmlString HelpTooltip(this HtmlHelper htmlHelper, string helpName, int helpDelay, bool isResource, string helpId, string helpText)
        {
            if(!helpText.StartsWith("Helps,"))
            {
                var sb = new StringBuilder();
                var sbOptions = new StringBuilder();
                var scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);

                sbOptions.Append("{");
                sbOptions.Append("track: true,delay: " + helpDelay + ",showURL: false,opacity: 1,fixPNG: true,");
                sbOptions.Append("showBody: ' - ',extraClass: 'pretty fancy',");
                sbOptions.Append("top: -15, left: 2,");

                sbOptions.AppendFormat("bodyHandler:function() {{ return '{0}';}}", isResource ? helpText.RemoveQuotes().StripHtml().RemoveJumpLine() : helpName.RemoveQuotes().StripHtml().RemoveJumpLine());

                sbOptions.Append("}");

                sb.AppendFormat(@"$(""#{0}"").tooltip({1});", helpId, sbOptions);

                scriptContainer.Add(sb.ToString());

                return MvcHtmlString.Create(string.Format("<img id=\"{0}\" src=\"{1}\" alt=\"Ayuda\" />", helpId, htmlHelper.ResolveUrl("~/Content/Images/help.png")));
            }
            return MvcHtmlString.Empty;
        }

        public static string TooltipLink(this HtmlHelper htmlHelper, string helpName, string linkName, string linkURL, string linkParameters, int helpDelay)
        {
            return TooltipLink(htmlHelper, helpName, linkName, linkURL, linkParameters, helpDelay, string.Empty);
        }

        public static string TooltipLink(this HtmlHelper htmlHelper, string helpName, string linkName, string linkURL,
            string linkParameters, int helpDelay, string linkTarget)
        {
            return TooltipLink(htmlHelper, helpName, linkName, linkURL, linkParameters, helpDelay, linkTarget, string.Empty);
        }

        public static string TooltipLink(this HtmlHelper htmlHelper, string helpName, string linkName, string linkURL,
            string linkParameters, int helpDelay, string linkTarget, string code)
        {
            return TooltipLink(htmlHelper, helpName, linkName, linkURL, linkParameters, helpDelay, linkTarget, code, true);
        }

        public static string TooltipLink(this HtmlHelper htmlHelper, string helpName, string linkName, string linkURL, string linkParameters, int helpDelay, string linkTarget, string code, bool withOuterDiv)
        {
            var sb = new StringBuilder();
            var sb2 = new StringBuilder();
            var sbOptions = new StringBuilder();
            var scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);

            var target = string.Empty;

            sbOptions.Append("{");
            sbOptions.Append("track: true,delay: " + helpDelay + ",showURL: false,opacity: 1,fixPNG: true,");
            sbOptions.Append("showBody: ' - ',extraClass: 'pretty fancy',");
            sbOptions.Append("top: 45, left: 2,");
            sbOptions.Append("bodyHandler:function(){ return '" + helpName + "';}");
            sbOptions.Append("}");
            sb.AppendFormat(@"$(""#{0}"").tooltip({1});", helpName, sbOptions);
            
            if (linkURL.Contains("://"))
            {
                target = string.IsNullOrEmpty(linkTarget) ? string.Empty : string.Format(" target=\"{0}\"", linkTarget);
            }
            else
            {
                if (!linkURL.StartsWith("/"))
                {
                    linkURL = "/" + linkURL;
                }
            }

            scriptContainer.Add(sb.ToString());
            if (withOuterDiv)
            {
                sb2.Append("<div id='" + helpName + "'>");
            }

            sb2.AppendFormat("<a href='{1}{2}' onclick=\"setCookie('ProductConfig', '{0}')\"", helpName, linkURL, linkParameters);

            sb2.Append(target);

            sb2.Append(">");

            if (File.Exists(htmlHelper.ViewContext.HttpContext.Server.MapPath("~" + htmlHelper.Theming().Image(string.Format("{0}.png", code)))))
            {
                sb2.Append(string.Format("<span style=\"background-image: url({0});\" class=\"Eselectorico\"> </span>", htmlHelper.Theming().Image(string.Format("{0}.png", code))));
            }

            sb2.Append(linkName);
            sb2.Append("</a>");
            if (withOuterDiv)
            {
                sb2.Append("</div>");
            }

            return sb2.ToString();
        }

        public static string TooltipLink(this HtmlHelper htmlHelper, UrlHelper urlHelper, string helpName, string linkName, int helpDelay, string actionName, string controllerName, RouteValueDictionary routeParameters)
        {
            return TooltipLink(htmlHelper, urlHelper, helpName, linkName, helpDelay, actionName, controllerName, routeParameters, string.Empty);
        }

        public static string TooltipLink(this HtmlHelper htmlHelper, UrlHelper urlHelper, string helpName,
            string linkName, int helpDelay, string actionName, string controllerName,
            RouteValueDictionary routeParameters, string code)
        {
            return TooltipLink(htmlHelper, urlHelper, helpName, linkName, helpDelay, actionName, controllerName, routeParameters, code, string.Empty);
        }

        public static string TooltipLink(this HtmlHelper htmlHelper, UrlHelper urlHelper, string helpName,
            string linkName, int helpDelay, string actionName, string controllerName,
            RouteValueDictionary routeParameters, string code, string linkTarget)
        {
            return TooltipLink(htmlHelper, urlHelper, helpName, linkName, helpDelay, actionName, controllerName, routeParameters, code, linkTarget, true);
        }

        public static string TooltipLink(this HtmlHelper htmlHelper, UrlHelper urlHelper, string helpName, string linkName, int helpDelay, string actionName, string controllerName, RouteValueDictionary routeParameters, string code, string linkTarget, bool withOuterDiv)
        {
            var sb = new StringBuilder();
            var sb2 = new StringBuilder();
            var sbOptions = new StringBuilder();
            var scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);
            var target = string.IsNullOrEmpty(linkTarget) ? string.Empty : string.Format(" target=\"{0}\"", linkTarget);
            sbOptions.Append("{");
            sbOptions.Append("track: true,delay: " + helpDelay + ",showURL: false,opacity: 1,fixPNG: true,");
            sbOptions.Append("showBody: ' - ',extraClass: 'pretty fancy',");
            sbOptions.Append("top: 45, left: 2,");
            sbOptions.Append("bodyHandler:function(){ return '" + helpName + "';}");
            sbOptions.Append("}");
            sb.AppendFormat(@"$(""#{0}"").tooltip({1});", helpName, sbOptions);

            scriptContainer.Add(sb.ToString());

            if (withOuterDiv)
            {
                sb2.Append("<div id='" + helpName + "'>");
            }

            sb2.AppendFormat(
                "<a {2} href=\"{0}\" {1}>",
                urlHelper.Action(actionName, controllerName, routeParameters),
                string.Format("onclick=\"javascript:setCookie('ProductConfig','{0}');\"", helpName), target);

            if (File.Exists(htmlHelper.ViewContext.HttpContext.Server.MapPath("~" + htmlHelper.Theming().Image(string.Format("{0}.png", code)))))
            {
                sb2.Append(string.Format("<span style=\"background-image: url({0});\" class=\"Eselectorico\"> </span>", htmlHelper.Theming().Image(string.Format("{0}.png", code))));
            }

            sb2.Append(linkName);
            sb2.Append("</a>");
            if (withOuterDiv)
            {
                sb2.Append("</div>");
            }

            return sb2.ToString();
        }
    }
}