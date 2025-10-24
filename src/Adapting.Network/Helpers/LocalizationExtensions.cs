namespace Adapting.Network.Web.Helpers
{
    using System.Globalization;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using Common.Culture;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Microsoft.Web.Mvc;
    using MvcContrib.UI.Html;

    public static class LocalizationExtensions
    {
        /// <summary>
        /// Muestra el nombre del idioma a partir del código (ejem: "es-ES", "en-US", etc.)
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="language"></param>
        /// <returns></returns>
        public static string DisplayLanguageName(this HtmlHelper helper, string language)
        {
            return !string.IsNullOrEmpty(language) ? new CultureInfo(language).DisplayName : string.Empty;
        }

        /// <summary>
        /// <see cref="LocalizedContent(System.Web.Mvc.HtmlHelper,string,Adapting.Common.Culture.CultureString,string[],bool)"/>
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="cultures"></param>
        /// <returns></returns>
        public static MvcHtmlString LocalizedContent(this HtmlHelper helper, string name, CultureString value, string[] cultures)
        {
            return LocalizedContent(helper, name, value, cultures, false, false);
        }

        /// <summary>
        /// Crea un HtmlArea por cada idioma y lo organiza en un recuadro con pestañas, donde cada pestaña es un idioma.
        /// <example> Este ejemplo de cómo usar <c>LocalizedContent</c> desde una vista en Razor.
        ///  <code>
        ///      @Html.LocalizedContent("description",Model.Item.Description,GlobalSettings.Current.AvailableCultures)
        /// </code>
        /// </example>
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="name">Nombre del elemento, por cada idioma va a crear un HtmlArea con el siguiente formato {idioma-name} p ej: Es-es-description, donde el nombre del elemento es description y el idioma es español de España</param>
        /// <param name="value">Valor localizado, <see cref="CultureString"/>, que se pone en el HtmlArea dependiendo el idioma </param>
        /// <param name="cultures">Idiomas que se van usar</param>
        /// <param name="showImagesButton">Botón para añadir imágenes de Abox al texto.</param>
        /// <returns></returns>
        public static MvcHtmlString LocalizedContent(this HtmlHelper helper, string name, CultureString value, string[] cultures, bool showImagesButton, bool showDownloadsButton)
        {
            var sb = new StringBuilder();
            var functionsSb = new StringBuilder();
            var scriptContainer = new ScriptContainer(helper.ViewContext.HttpContext);

            var tabsSb = new StringBuilder();
            var contentsSb = new StringBuilder();

            sb.AppendFormat("<div id=\"localizationtabs-{0}\">", name);

            tabsSb.Append("<ul>");

            var defaultcultureinfo = new CultureInfo(CoreSettings.Current.Culture);

            tabsSb.AppendFormat("<li><a href=\"#tabs-{0}-{1}\">{2}</a>*</li>", name, defaultcultureinfo.Name, defaultcultureinfo.DisplayName);

            var htmlarea = new HtmlEditorFactory().GetHtmlEditor(HtmlAreaExtensions.DefaultType);

            string rootUrl = helper.ResolveUrl("~");
            if (!rootUrl.EndsWith("/"))
            {
                rootUrl += "/";
            }
            htmlarea.RootUrl = rootUrl;

            contentsSb.Append(htmlarea.GetIncludeScript());

            contentsSb.AppendFormat(
                "<div id =\"tabs-{0}-{1}\" >{2}{3}{4}</div>",
                name,
                defaultcultureinfo.Name,
                helper.HtmlAreaEditor(
                    string.Format("{0}-{1}", defaultcultureinfo.Name, name),
                    value == null ? string.Empty : value.ToString(defaultcultureinfo.Name)),
                !showImagesButton
                    ? new MvcHtmlString(string.Empty)
                    : helper.Button(string.Format("AddImage_{1}-{0}", name, defaultcultureinfo.Name), helper.Resource("Core, AddImage"),
                                    HtmlButtonType.Button, string.Empty,
                                    new
                                        {
                                            id = string.Format("AddImage_{1}-{0}", name, defaultcultureinfo.Name),
                                            Class = "addImageButton"
                                        }),
                !showDownloadsButton
                    ? new MvcHtmlString(string.Empty)
                    : helper.Button(string.Format("AddDownload_{1}-{0}", name, defaultcultureinfo.Name),
                                    helper.Resource("Core, AddFile"), HtmlButtonType.Button, string.Empty,
                                    new
                                        {
                                            id = string.Format("AddDownload_{1}-{0}", name, defaultcultureinfo.Name),
                                            Class = "addDownloadButton"
                                        }));


            foreach (string culture in cultures)
            {
                if (!culture.IsNullOrEmpty())
                {
                    var cultureInfo = new CultureInfo(culture);

                    if (cultureInfo.Name != defaultcultureinfo.Name)
                    {
                        tabsSb.AppendFormat("<li><a href=\"#tabs-{0}-{1}\">{2}</a></li>", name, cultureInfo.Name, cultureInfo.DisplayName);

                        contentsSb.AppendFormat(
                            "<div id =\"tabs-{0}-{1}\" >{2}{3}{4}</div>",
                            name,
                            cultureInfo.Name,
                            helper.HtmlAreaEditor(
                                string.Format("{0}-{1}", cultureInfo.Name, name),
                                value == null ? string.Empty : value.ToString(cultureInfo.Name)),
                            !showImagesButton
                                ? new MvcHtmlString(string.Empty)
                                : helper.Button(string.Format("AddImage_{1}-{0}", name, cultureInfo.Name),
                                                helper.Resource("Core, AddImage"), HtmlButtonType.Button, string.Empty,
                                                new
                                                    {
                                                        Class = "addImageButton",
                                                        id = string.Format("AddImage_{1}-{0}", name, cultureInfo.Name)
                                                    }),
                            !showDownloadsButton
                                ? new MvcHtmlString(string.Empty)
                                : helper.Button(string.Format("AddDownload_{1}-{0}", name, defaultcultureinfo.Name),
                                                 helper.Resource("Core, AddFile"), HtmlButtonType.Button, string.Empty,
                                                new
                                                    {
                                                        id =
                                                    string.Format("AddDownload_{1}-{0}", name, defaultcultureinfo.Name),
                                                        Class = "addDownloadButton"
                                                    }));
                    }
                }
            }

            tabsSb.Append("</ul>");

            sb.Append(tabsSb.ToString());
            sb.Append(contentsSb.ToString());

            sb.Append("</div>");

            functionsSb.Append("$(function() {");
            functionsSb.AppendFormat("$(\"#localizationtabs-{0}\").tabs();", name);
            functionsSb.Append("});");

            scriptContainer.Add(functionsSb.ToString());

            return new MvcHtmlString(sb.ToString());
        }

        public static string LocalizedContentViewMode(this HtmlHelper helper, string name, CultureString value, string[] cultures)
        {
            var sb = new StringBuilder();
            var functionsSb = new StringBuilder();
            var scriptContainer = new ScriptContainer(helper.ViewContext.HttpContext);

            var tabsSb = new StringBuilder();
            var contentsSb = new StringBuilder();

            sb.AppendFormat("<div id=\"localizationtabs-{0}\">", name);

            tabsSb.Append("<ul>");

            var defaultcultureinfo = new CultureInfo(cultures[0]);

            tabsSb.AppendFormat("<li><a href=\"#tabs-{0}-{1}\">{2}*</a></li>", name, defaultcultureinfo.Name, defaultcultureinfo.DisplayName);

            contentsSb.AppendFormat("<div id =\"tabs-{0}-{1}\" >", name, defaultcultureinfo.Name);
            contentsSb.Append(HttpUtility.HtmlDecode(value.ToString(defaultcultureinfo.Name)));
            contentsSb.Append("</div>");

            foreach (string culture in cultures)
            {
                if (!culture.IsNullOrEmpty())
                {
                    var cultureInfo = new CultureInfo(culture);

                    if (cultureInfo.Name != defaultcultureinfo.Name)
                    {
                        tabsSb.AppendFormat("<li><a href=\"#tabs-{0}-{1}\">{2}</a></li>", name, cultureInfo.Name, cultureInfo.DisplayName);

                        contentsSb.AppendFormat("<div id =\"tabs-{0}-{1}\" >", name, cultureInfo.Name);
                        contentsSb.Append(HttpUtility.HtmlDecode(value.ToString(cultureInfo.Name)));
                        contentsSb.Append("</div>");
                    }
                }

            }

            tabsSb.Append("</ul>");

            sb.Append(tabsSb);
            sb.Append(contentsSb);

            sb.Append("</div>");

            functionsSb.Append("$(function() {");
            functionsSb.AppendFormat("$(\"#localizationtabs-{0}\").tabs();", name);
            functionsSb.Append("});");

            scriptContainer.Add(functionsSb.ToString());

            return sb.ToString();
        }
    }
}
