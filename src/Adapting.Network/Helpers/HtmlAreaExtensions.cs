using System.Configuration;
using System.Security.Policy;
using MvcContrib.UI.Html;

namespace Adapting.Network.Web.Helpers
{
    using System;
    using System.Collections;
    using System.Globalization;
    using System.Text;
    using System.Threading;
    using System.Web.Mvc;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Models;

    /// <summary>
    /// Helper para llamar y configurar un editor avanzado Html.
    /// </summary>
    public static class HtmlAreaExtensions
    {
        public static HtmlEditorType DefaultType
        {
            get
            {
                var defaultEditor = ConfigurationManager.AppSettings["HtmlEditor"];
                return Enum.TryParse(defaultEditor, true, out HtmlEditorType editor) ? editor : HtmlEditorType.TinyMce;
            }
        }
        private const int defaultRows = 10;
        private const int defaultCols = 10;

        /// <summary>
        /// Dibuja un editor de texto avanzado con la configuración por defecto. 
        /// </summary>
        /// <param name="htmlHelper"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public static MvcHtmlString HtmlAreaEditor(this HtmlHelper htmlHelper, string name)
        {
            return htmlHelper.HtmlAreaEditor(name, null, DefaultType, defaultRows, defaultCols);
        }

        /// <summary>
        /// Dibuja un editor de texto avanzado con la configuración por defecto y un texto en el contenido. 
        /// </summary>
        /// <param name="htmlHelper"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static MvcHtmlString HtmlAreaEditor(this HtmlHelper htmlHelper, string name, object value)
        {
            return htmlHelper.HtmlAreaEditor(name, value.ToString(), DefaultType, defaultRows, defaultCols);
        }

        /// <summary>
        /// Dibuja un editor de texto avanzado con la configuración del usuario. 
        /// </summary>
        /// <param name="htmlhelper"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="cols"></param>
        /// <param name="rows"></param>
        /// <returns></returns>
        public static MvcHtmlString HtmlAreaEditor(this HtmlHelper htmlhelper, string name, object value, int cols, int rows)
        {
            return htmlhelper.HtmlAreaEditor(name, value.ToString(), DefaultType, rows, cols);
        }

        /// <summary>
        /// Dibuja un editor de texto avanzado con la configuración del usuario. 
        /// </summary>
        /// <param name="htmlhelper"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public static MvcHtmlString HtmlAreaEditor(this HtmlHelper htmlhelper, string name, object value, HtmlEditorType type)
        {
            return htmlhelper.HtmlAreaEditor(name, value.ToString(), type, defaultRows, defaultCols);
        }

        /// <summary>
        /// Devuelve el html para crear un editor de texto enriquecido. 
        /// </summary>
        /// <param name="htmlHelper"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="type"></param>
        /// <param name="cols"></param>
        /// <param name="rows"></param>
        /// <returns></returns>
        public static MvcHtmlString HtmlAreaEditor(this HtmlHelper htmlHelper, string name, string value, HtmlEditorType type, int cols, int rows)
        {
            string returnHtml = null;
            string rootUrl = htmlHelper.ResolveUrl("~");
            var scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);

            if (!rootUrl.EndsWith("/"))
            {
                rootUrl += "/";
            }

            var htmlEditor = new HtmlEditorFactory().GetHtmlEditor(type);

            htmlEditor.RootUrl = rootUrl;
            htmlEditor.ElementName = name;

            if (value == null)
            {
                value = Convert.ToString(htmlHelper.ViewDataContainer.ViewData[name], CultureInfo.InvariantCulture);
            }

            if (!string.IsNullOrWhiteSpace(htmlEditor.GetScriptLocation()))
            {
                returnHtml += htmlHelper.AddScript(htmlEditor.GetScriptLocation());
            }

            returnHtml += string.Format(@"<textarea name='{0}' id='{0}' rows='{2}' cols='{3}' style='width:100%'>{1}</textarea>", name, value, rows, cols);

            scriptContainer.Add(htmlEditor.GetConfigScript());

            return new MvcHtmlString(returnHtml);
        }
    }

    public interface IHtmlEditor
    {
        string RootUrl { get; set; }
        string ElementName { get; set; }
        string GetIncludeScript();
        string GetScriptLocation();
        string GetConfigScript();
        [Obsolete("TinyMCE ya no lo utiliza")]
        string GetInitScript();
    }

    public class HtmlEditorFactory
    {
        public IHtmlEditor GetHtmlEditor(HtmlEditorType type)
        {
            IHtmlEditor htmlEditor;

            switch (type)
            {
                case HtmlEditorType.TinyMce:
                    {
                        htmlEditor = new TinyMce();
                        break;
                    }
                case HtmlEditorType.FckEditor:
                    {
                        htmlEditor = new FckEditor();
                        break;
                    }
                case HtmlEditorType.ClassicCkEditor5:
                    {
                        htmlEditor = new ClassicCkEditor5();
                        break;
                    }
                case HtmlEditorType.CkEditor4:
                {
                    htmlEditor = new CkEditor4();
                    break;
                }
                default:
                    {
                        htmlEditor = new TinyMce();
                        break;
                    }
            }

            return htmlEditor;
        }
    }

    public class FckEditor : IHtmlEditor
    {
        private const string javascriptLocation = "Content/FckEditor/editor/fckeditor.js";

        public string RootUrl { get; set; }
        public string ElementName { get; set; }

        public string GetScriptLocation()
        {
            return this.RootUrl + javascriptLocation;
        }

        public string GetIncludeScript()
        {
            return string.Format(@"<script type=""text/javascript"" src=""{0}""></script>", this.RootUrl + javascriptLocation);
        }

        public string GetConfigScript()
        {
            return string.Empty;
        }

        public string GetInitScript()
        {
            return string.Format(@"var oFCKeditor = new FCKeditor('{0}') ;
                                    oFCKeditor.BasePath    = '{1}' ;
                                    oFCKeditor.Config[ 'AutoDetectLanguage' ] = true ;
                                    oFCKeditor.Config[ 'DefaultLanguage' ] = 'en' ;
                                    
                                    oFCKeditor.ReplaceTextarea() ;", this.ElementName, this.RootUrl + "Content/FckEditor/");
        }
    }

    public class TinyMce : IHtmlEditor
    {
        private const string javascriptLocation = "Content/TinyMce/tiny_mce.js";
        private const string javascriptBaseLocation = "Content/TinyMce/";

        public string ElementName { get; set; }
        public string RootUrl { get; set; }

        public string GetScriptLocation()
        {
            return this.RootUrl + javascriptLocation;
        }

        public string GetIncludeScript()
        {
            return string.Format(@"<script type=""text/javascript"" src=""{0}""></script>", this.RootUrl + javascriptLocation);
        }

        public string GetConfigScript()
        {

            var path = string.Format("{0}{1}tiny_Config.js", AppDomain.CurrentDomain.BaseDirectory,
                javascriptBaseLocation);

            if (!System.IO.File.Exists(path))
            {
                return string.Empty;
            }

            var configScript = @"var descriptionChange = false;
                                 function myCustomOnChangeHandler() { descriptionChange = true; }
                                 window.addEventListener(""beforeunload"", function (e) {
                                                               var toReturn = null;
                                                               var s = ""You have unsaved changes. Really leave?"";
                                                               if (typeof formSubmitted !== 'undefined' && !formSubmitted && descriptionChange) {
                                                                      toReturn = s;
                                                               }
                                                               if (toReturn != null) {
                                                                      (e || window.event).returnValue = null;
                                                                      return null;
                                                               }
                                                         });";

            configScript += System.IO.File.ReadAllText(path);

            bool convertUrls = GlobalSettings.Current.SiteViewMode != "path";

            // Habrá un id para cada idioma...
            configScript = configScript.Replace("[replace-element-name]", ElementName);
            configScript = configScript.Replace("[replace-language]", Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName);
            configScript = configScript.Replace("[replace-convert_urls]", convertUrls.ToString(CultureInfo.InvariantCulture).ToLower());
            configScript = configScript.Replace("[replace-function-onchange]", "myCustomOnChangeHandler");

            return configScript;
        }

        public string GetInitScript()
        {
            return string.Empty;
        }
    }

    public class ClassicCkEditor5 : IHtmlEditor
    {
        private const string javascriptLocation = "Content/FckEditor/ckEditor5/Classic/ckeditor.js";
        private const string javascriptBaseLocation = "Content/FckEditor/ckEditor5/Classic/";

        public string ElementName { get; set; }
        public string RootUrl { get; set; }

        public string GetScriptLocation()
        {
            return string.Empty;
        }

        public string GetIncludeScript()
        {
            return string.Format(@"<script type=""text/javascript"" src=""{0}""></script>", this.RootUrl + javascriptLocation);
        }

        public string GetConfigScript()
        {
            return GetInitScript();
        }

        public string GetInitScript()
        {
            return $@"var descriptionChange = false;
                      ClassicEditor.create(document.querySelector('#{this.ElementName}') )
                                            .then( editor => {{
                                                        editor.model.document.on( 'change:data', ( evt, data ) => {{
                                                        descriptionChange = true;
                                                    }} );
                                            }} )
                                            .catch( error => {{
                                                    console.error( error );
                                            }});
                      window.addEventListener(""beforeunload"", function (e) {{
                                            var toReturn = null;
                                            var s = ""You have unsaved changes. Really leave?"";
                                            if (typeof formSubmitted !== 'undefined' && !formSubmitted && descriptionChange) {{
                                                toReturn = s;
                                            }}
                                            if (toReturn != null) {{
                                                (e || window.event).returnValue = null;
                                                return null;
                                            }}
                      }});";
        }
    }

    public class CkEditor4 : IHtmlEditor
    {
        private const string javascriptLocation = "Content/FckEditor/ckEditor4/ckeditor.js";
        private const string javascriptBaseLocation = "Content/FckEditor/ckEditor4/";

        public string ElementName { get; set; }
        public string RootUrl { get; set; }

        public string GetScriptLocation()
        {
            return string.Empty;
        }

        public string GetIncludeScript()
        {
            return string.Format(@"<script type=""text/javascript"" src=""{0}""></script>", this.RootUrl + javascriptLocation);
        }

        public string GetConfigScript()
        {
            return GetInitScript();
        }

        public string GetInitScript()
        {
            return $@"var descriptionChange = false;
                      CKEDITOR.replace( '{this.ElementName}').on( 'change', function( evt ) {{ descriptionChange = true; }});
                      window.addEventListener(""beforeunload"", function (e) {{
                                                                                    var toReturn = null;
                                                                                    var s = ""You have unsaved changes. Really leave?"";
                                                                                    if (typeof formSubmitted !== 'undefined' && !formSubmitted && descriptionChange) {{
                                                                                        toReturn = s;
                                                                                    }}
                                                                                    if (toReturn != null) {{
                                                                                        (e || window.event).returnValue = null;
                                                                                        return null;
                                                                                    }}
                                                                             }});";
        }
    }

    /// <summary>
    /// Listado de los tipo de editores y sus configuraciones disponibles.
    /// </summary>
    public enum HtmlEditorType
    {
        TinyMce,
        FckEditor,
        ClassicCkEditor5,
        CkEditor4
    }
}
