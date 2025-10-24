namespace Adapting.Core.Web.Extensions
{
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using Models;

    public static class ScriptExtensions
    {
        /// <summary>
        /// Añade un script a la página.
        /// </summary>
        /// <param name="htmlHelper">Helper.</param>
        /// <param name="urls">Urls absolutas o relativas de los scripts a incluir.</param>
        /// <returns>La etiqueta script con la ruta correcta.</returns>
        public static MvcHtmlString AddScript(this HtmlHelper htmlHelper, params string[] urls)
        {
            var tracker = new ResourceTracker(htmlHelper.ViewContext.HttpContext);
            var sb = new StringBuilder();

            foreach (var url in urls)
            {
                var absoluteUrl = url;

                if (VirtualPathUtility.IsAppRelative(url))
                {
                    absoluteUrl = VirtualPathUtility.ToAbsolute(url);
                }

                if (!tracker.Contains(absoluteUrl))
                {
                    tracker.Add(absoluteUrl);

                    sb.AppendFormat("<script type=\"text/javascript\" src=\"{0}\"></script>\r\n", absoluteUrl);
                    sb.AppendLine();
                }
            }

            return MvcHtmlString.Create(sb.ToString());
        }
    }

}