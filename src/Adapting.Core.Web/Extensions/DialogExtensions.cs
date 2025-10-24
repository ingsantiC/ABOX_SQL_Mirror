namespace Adapting.Core.Web.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Common.Culture;
    using Common.Interfaces;
    using Models;
    using System.Web;

    public static class DialogExtensions
    {
        /// <summary>
        /// Abre en un popup un el contenido especificado en una url
        /// </summary>
        /// <param name="htmlHelper"></param>
        /// <param name="name">Nombre del popup</param>
        /// <param name="title">Título del popup</param>
        /// <param name="linkContent">Nombre del link (en caso que se quiera una imagen como link se puede pasar el html de que pinta la imagen con .ToHtmlString())</param>
        /// <param name="url">Url con el contenido a pintar en el popup</param>
        /// <returns></returns>
        public static MvcHtmlString DialogMessage(this HtmlHelper htmlHelper, string name, string title, string linkContent, string url)
        {
            var sb = new StringBuilder();
            var sbFunctions = new StringBuilder();
            var sbScript = new StringBuilder();
            var sbCreateDialog = new StringBuilder();

            var scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);

            sbScript.AppendFormat("function Load{0}Content()", name);
            sbScript.Append("{");
            sbScript.AppendFormat(@"$(""#{0}Content"").load(""{1}"");", name, url);
            sbScript.Append("}");

            sb.Append("{");
            sb.AppendFormat("modal: false, open:Load{0}Content, autoOpen: false, height: 530, width: 460, position:\"top\" ", name);
            sb.Append("}");

            sbFunctions.AppendFormat("function openDialog{0}()", name);
            sbFunctions.Append("{");
            sbFunctions.AppendFormat(@"$(""#{0}"").dialog(""open"");", name);
            sbFunctions.Append("}");

            sbCreateDialog.AppendFormat(@"$(""#{0}"").dialog({1});", name, sb);

            scriptContainer.Add(sbCreateDialog.ToString());
            scriptContainer.Add(sbFunctions.ToString());
            scriptContainer.Add(sbScript.ToString());

            return new MvcHtmlString(string.Format("<a href=\"#\" id=\"a{0}Modal\" onclick=\"openDialog{0}();\">{2}</a><div id=\"{0}\" title=\"{1}\"><div id=\"{0}Content\" style=\"width:100%;\"></div></div>", name, title, linkContent));
        }

        [Obsolete("Utilizar la misma función con un parámetro más")]
        public static MvcHtmlString DialogMessage(this HtmlHelper htmlHelper, string name, string title, string url)
        {
            return DialogMessage(htmlHelper, name, title, title, url);
        }

        public static MvcHtmlString ModalPopupWithUniqueResult<T, TId>(this HtmlHelper helper, string name, string urlToLoad, string title, T selected) where T : IEntity<TId>
        {
            return ModalPopupWithUniqueResult<T, TId>(helper, name, urlToLoad, title, selected, null, null);
        }

        public static MvcHtmlString ModalPopupWithUniqueResult<T, TId>(this HtmlHelper helper, string name, string urlToLoad, string title, T selected, string width, string height) where T : IEntity<TId>
        {
            return ModalPopupWithUniqueResult<T, TId>(helper, name, urlToLoad, title, selected, width, height, false);
        }

        public static MvcHtmlString ModalPopupWithUniqueResultWithLink<T, TId>(this HtmlHelper helper, string name, string urlToLoad, string title, T selected, string width, string height, string action) where T : IEntity<TId>
        {
            return ModalPopupWithUniqueResult<T, TId>(helper, name, urlToLoad, title, selected, width, height, false, action);
        }

        public static MvcHtmlString ModalPopupWithUniqueResult<T, TId>(this HtmlHelper helper, string name,
            string urlToLoad, string title, T selected, string width, string height, bool clearLink)
            where T : IEntity<TId>
        {
            return ModalPopupWithUniqueResult<T, TId>(helper, name, urlToLoad, title, selected, width, height, clearLink,"");
        }

        public static MvcHtmlString ModalPopupWithUniqueResult<T, TId>(this HtmlHelper helper, string name, string urlToLoad, string title, T selected, string width, string height, bool clearLink, string action) where T : IEntity<TId>
        {
            var sb = new StringBuilder();
            var sbFunctions = new StringBuilder();
            var scriptContainer = new ScriptContainer(helper.ViewContext.HttpContext);

            if (string.IsNullOrEmpty(action))
            {
                sb.AppendFormat("<label id=\"txt{0}\">{1}</label>", name, selected == null ? helper.Resource("Core, None") : selected.Name);
            }
            else
            {
                var ctr = "Browser";
                
                if (action == "CaseFolderExplore")
                {
                    ctr = "CaseFolders";
                    action = "Contents";
                }
                sb.Append(helper.ActionLink(selected.Name, action, ctr, new { id = selected.Id }, new { id = "txt" + name }));
            }
            sb.Append(helper.Hidden(name, selected != null ? selected.Id.ToString() : ""));

            sb.AppendFormat(" (<a href=\"#\" id=\"{1}-link\" onclick=\"javascript:openDialogPopup('{1}');return false;  \" >{0}</a>)", helper.Resource("Core, Edit"), name);

            if (clearLink)
            {
                sb.AppendFormat(" <a id=\"Clear{0}\" href=\"#\">(Limpiar)</a>", name);

                sbFunctions.AppendFormat("$(\"#Clear{0}\").live(\"click\", function () {{", name);

                sbFunctions.AppendFormat("var strNone = '{0}';", helper.Resource("Core,None"));

                sbFunctions.AppendFormat("$(\"#txt{0}\").text(strNone);", name);
                sbFunctions.AppendFormat("$(\"#{0}\").val(\"\");", name);

                sbFunctions.AppendFormat("return false;");
                sbFunctions.AppendFormat("}});");
            }
            sb.AppendFormat("<div id=\"Popup{0}\" title=\"{1}\"></div>", name, title);

            sbFunctions.Append("$(document).ready(function(){");

            sbFunctions.AppendFormat("$(\"#Popup{0}\").dialog(", name);
            sbFunctions.Append("{");
            sbFunctions.AppendFormat("openUrl:\"{0}\", valuecontainer:\"{1}\", dialogType:\"{2}\", width:\"{3}\", height:\"{4}\"", urlToLoad, name, DialogTypeResult.Label, width, height);
            sbFunctions.Append("});");
            sbFunctions.Append("});");
            scriptContainer.Add(sbFunctions.ToString());

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString ModalPopupWithUniqueResultWithoutLabel<T, TId>(this HtmlHelper helper, string name, string urlToLoad, string title, T selected, string width, string height) where T : IEntity<TId>
        {
            var sb = new StringBuilder();
            var sbFunctions = new StringBuilder();
            var scriptContainer = new ScriptContainer(helper.ViewContext.HttpContext);

            sb.Append(helper.Hidden(name, selected != null ? selected.Id.ToString() : ""));

            sb.AppendFormat(" (<a href=\"#\" id=\"{1}-link\" onclick=\"javascript:openDialogPopup('{1}');return false;  \" >{0}</a>)", helper.Resource("Core, Edit"), name);

            sb.AppendFormat("<div id=\"Popup{0}\" title=\"{1}\"></div>", name, title);

            sbFunctions.Append("$(document).ready(function(){");

            sbFunctions.AppendFormat("$(\"#Popup{0}\").dialog(", name);
            sbFunctions.Append("{");
            sbFunctions.AppendFormat("openUrl:\"{0}\", valuecontainer:\"{1}\", dialogType:\"{2}\", width:\"{3}\", height:\"{4}\"", urlToLoad, name, DialogTypeResult.Label, width, height);
            sbFunctions.Append("});");
            sbFunctions.Append("});");
            scriptContainer.Add(sbFunctions.ToString());

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString ModalPopup<T, TId>(this HtmlHelper helper, string name, string urlToLoad, string title, IEnumerable<T> selectedItems) where T : IEntity<TId>
        {
            return ModalPopup<T, TId>(helper, name, urlToLoad, title, selectedItems, false);
        }

        public static MvcHtmlString ModalPopup<T, TId>(this HtmlHelper helper, string name, string urlToLoad, string title, IEnumerable<T> selectedItems, bool clearLink) where T : IEntity<TId>
        {
            return ModalPopup<T, TId>(helper, name, urlToLoad, title, selectedItems, DialogTypeResult.Label, false, helper.Resource("Core, Edit"), clearLink);
        }

        public static MvcHtmlString ModalPopup<T, TId>(this HtmlHelper helper, string name, string urlToLoad, string title, IEnumerable<T> selectedItems, DialogTypeResult resulttype) where T : IEntity<TId>
        {
            return ModalPopup<T, TId>(helper, name, urlToLoad, title, selectedItems, resulttype, false);
        }

        public static MvcHtmlString ModalPopup<T, TId>(this HtmlHelper helper, string name, string urlToLoad, string title, IEnumerable<T> selectedItems, DialogTypeResult resulttype, bool clearLink) where T : IEntity<TId>
        {
            return ModalPopup<T, TId>(helper, name, urlToLoad, title, selectedItems, resulttype, false, helper.Resource("Core, Edit"), clearLink);
        }


        public static MvcHtmlString ModalPopup<T, TId>(this HtmlHelper helper, string name, string urlToLoad, string title, IEnumerable<T> selectedItems, DialogTypeResult resulttype, Func<T, string> locationRenderer) where T : IEntity<TId>
        {
            return ModalPopup<T, TId>(helper, name, urlToLoad, title, selectedItems, resulttype, locationRenderer, false);
        }

        public static MvcHtmlString ModalPopup<T, TId>(this HtmlHelper helper, string name, string urlToLoad, string title, IEnumerable<T> selectedItems, DialogTypeResult resulttype, Func<T, string> locationRenderer, bool clearLink) where T : IEntity<TId>
        {
            return ModalPopup<T, TId>(helper, name, urlToLoad, title, selectedItems, resulttype, false, helper.Resource("Core, Edit"), string.Empty, locationRenderer, clearLink);
        }

        public static MvcHtmlString ModalPopup<T, TId>(this HtmlHelper helper, string name, string urlToLoad, string title, IEnumerable<T> selectedItems, DialogTypeResult resulttype, bool openDialogMode, string linkName, bool clearLink) where T : IEntity<TId>
        {
            return ModalPopup<T, TId>(helper, name, urlToLoad, title, selectedItems, resulttype, openDialogMode, linkName, string.Empty, null, clearLink);
        }

        public static MvcHtmlString ModalPopup<T, TId>(this HtmlHelper helper, string name, string UrlToLoad, string title, IEnumerable<T> selectedItems, DialogTypeResult resulttype, bool openDialogMode, string linkName) where T : IEntity<TId>
        {
            return ModalPopup<T, TId>(helper, name, UrlToLoad, title, selectedItems, resulttype, openDialogMode, linkName, string.Empty, null, false);
        }
        
        /// <summary>
        /// Función para mostrar un popup para seleccionar elementos de un listado
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TId"></typeparam>
        /// <param name="helper"></param>
        /// <param name="name"></param>
        /// <param name="urlToLoad"></param>
        /// <param name="title"></param>
        /// <param name="selectedItems"></param>
        /// <param name="resulttype"></param>
        /// <param name="openDialogMode"></param>
        /// <param name="linkName"></param>
        /// <param name="scriptOnClose">Código javascript a ejecutar al cerrar el dialogo</param>
        /// <param name="locationRenderer"></param>
        /// <param name="clearLink"></param>
        /// <returns></returns>
        public static MvcHtmlString ModalPopup<T, TId>(this HtmlHelper helper, string name, string urlToLoad, string title, IEnumerable<T> selectedItems, DialogTypeResult resulttype, bool openDialogMode, string linkName, string scriptOnClose, Func<T, string> locationRenderer, bool clearLink) where T : IEntity<TId>
        {
            var sb = new StringBuilder();
            var sbSelectedIds = new StringBuilder();
            var sbSelectedValues = new StringBuilder();
            var sbFunctions = new StringBuilder();
            var scriptContainer = new ScriptContainer(helper.ViewContext.HttpContext);

            foreach (var item in selectedItems)
            {
                if (item != null)
                {
                    if(selectedItems.Count() == 1)
                    {
                        sbSelectedIds.AppendFormat("{0}", item.Id);
                        sbSelectedValues.AppendFormat("{0}", item.Name);
                        break;
                    }

                    sbSelectedIds.AppendFormat("{0},", item.Id);

                    if (locationRenderer == null)
                    {
                        if (resulttype == DialogTypeResult.LabelCount)
                        {
                            sbSelectedValues.AppendFormat("{0} | ", item.Name);
                        }
                        else
                        {
                            sbSelectedValues.AppendFormat("{0},", item.Name);    
                        }
                        
                    }
                    else
                    {
                        sbSelectedValues.Append(locationRenderer(item));
                    }
                }
            }

            sb.Append(helper.Hidden(name, sbSelectedIds.ToString()));

            if (openDialogMode)
            {
                sb.AppendFormat("<input type=\"button\" value=\"{0}\" onclick=\"$('#Popup{1}').dialog('open');return false; \" >",
                                linkName, name);
            }
            else
            {
                switch (resulttype)
                {
                    case DialogTypeResult.Count:
                        sb.AppendFormat("<label id=\"txt{0}\">{1}</label> ", name, selectedItems.ToList().Count == 0 ? helper.Resource("Core, None") : selectedItems.Count().ToString());
                        break;
                    case DialogTypeResult.Label:
                        if (name.StartsWith("forCompress_"))
                        {
                            sb.AppendFormat("<label id=\"txt{0}\" class=\"orgFieldLabel\">{1}</label> ", name, selectedItems.ToList().Count == 0 ? helper.Resource("Core, None") : sbSelectedValues.ToString());
                        }
                        else
                        {
                            sb.AppendFormat("<label id=\"txt{0}\">{1}</label> ", name, selectedItems.ToList().Count == 0 ? helper.Resource("Core, None") : sbSelectedValues.ToString());
                        }
                        break;
                    case DialogTypeResult.LabelCount:
                        if (selectedItems.ToList().Count == 0)
                        {
                            sb.AppendFormat("<label id=\"txt{0}\">{1}</label> ", name, helper.Resource("Core, None"));
                        }
                        else
                        {
                            sb.AppendFormat("<label id=\"txt{0}\">{1}|({2})</label> ", name, selectedItems.ToList().Count == 0 ? helper.Resource("Core, None") : sbSelectedValues.ToString(), selectedItems.Count().ToString());
                        }
                        
                        break;
                }

                // 3. Solución mas nueva
                sb.AppendFormat("(<a href=\"#\" onclick=\"javascript:openDialogPopup('{1}');return false; \" >{0}</a>)", linkName, name);
            }

            if (clearLink)
            {
                sb.AppendFormat(" <a id=\"Clear{0}\" href=\"#\">(Limpiar)</a>", name);

                sbFunctions.AppendFormat("$(\"#Clear{0}\").live(\"click\", function () {{", name);

                sbFunctions.AppendFormat("var strNone = '{0}';", helper.Resource("Core,None"));

                sbFunctions.AppendFormat("$(\"#txt{0}\").text(strNone);", name);
                sbFunctions.AppendFormat("$(\"#{0}\").val(\"\");", name);

                sbFunctions.AppendFormat("return false;");
                sbFunctions.AppendFormat("}});");
            }

            sb.AppendFormat("<div id=\"Popup{0}\" title=\"{1}\"></div>", name, title);

            sbFunctions.Append("$(document).ready(function(){");

            sbFunctions.AppendFormat("$(\"#Popup{0}\").dialog(", name);

            sbFunctions.Append("{");
            sbFunctions.AppendFormat("dialogType: '{0}',", resulttype);

            // 3. Solución mas nueva
            sbFunctions.AppendFormat("height: {0},", "600");
            sbFunctions.AppendFormat("width: {0},", "800");
            sbFunctions.AppendFormat("open: {0},", "function () {"+
                "$('#Popup" + name + "').load('" + urlToLoad + "', { selectedIds : " + string.Format("$('#{0}').val()", name) + "});" +
                "}");

            sbFunctions.AppendFormat("autoOpen: '{0}',", "");
            sbFunctions.AppendFormat("scriptOnClose: '{0}',", scriptOnClose);
            
            
            sbFunctions.Append("buttons: {" +
                                        "Cancel: function () {" + 
                                            "$(this).dialog('close');" +
                                       "},");

            sbFunctions.Append("Ok: function () {" +
                "OKFunction('" + name + "', '" + resulttype + "', '" + scriptOnClose + "', " + string.Format("$('#Popup{0}')", name) + ");" +
                "$(this).dialog('close');" +
                                   "}}");

            sbFunctions.Append("});");
            sbFunctions.Append("});");

            scriptContainer.Add(sbFunctions.ToString());

            return new MvcHtmlString(sb.ToString());
        }

        public static string LocalizationPopup(this HtmlHelper helper, string labelName, CultureInfo defaultLanguage, CultureString value, IList<CultureInfo> cultures)
        {
            var sb = new StringBuilder();

            sb.AppendFormat("<span id=\"Localization{0}\">", labelName);

            sb.AppendFormat(helper.Hidden("{0}-DefaultLanguage", defaultLanguage, new { Class = "LocalizationValue" }).ToString(),
                            labelName);
            sb.AppendFormat(helper.Hidden("{0}-LabelName", labelName, new { Class = "LocalizationValue" }).ToString(),
                            labelName);

            sb.AppendFormat(helper.TextBox("{0}-{1}", value == null ? string.Empty : value.ToString(defaultLanguage.Name),
                            new { size = 50, Class = "LocalizationValue" }).ToString(), defaultLanguage.Name, labelName);

            if (cultures.Count > 1)
            {
                sb.AppendFormat("<br/><b>{0}</b>{1}", defaultLanguage.DisplayName, helper.Resource("Core, DefaultLanguage"));

                foreach (var culture in cultures)
                {
                    if (culture.Name != defaultLanguage.Name)
                    {
                        sb.AppendFormat(
                            helper.Hidden("{0}-{1}", value == null ? string.Empty : value.ToString(culture.Name),
                                          new { Class = "LocalizationValue" }).ToString(), culture.Name, labelName);
                    }
                }
            }

            sb.AppendFormat("(<a href=\"\" onclick=\"openDialogPopupLocalization('{0}');return false;\">{1}</a>)", labelName, helper.Resource("Core, MoreLanguages"));

            sb.AppendFormat("</span>");

            sb.AppendFormat("<div id=\"popuplocalization{0}\" title=\"{1}\"></div>", labelName, helper.Resource("Core, MoreLanguages"));

            sb.Append("<script type=\"text/javascript\">");

            sb.Append("$('.ui-dialog-buttonpane button:contains(Ok)').html($(\"#accept\").val());");
            sb.Append("$('.ui-dialog-buttonpane button:contains(Cancel)').html($(\"#cancel\").val());");

            sb.AppendFormat("buildLocalizationPopup('{0}');", labelName);

            sb.Append("</script>");

            return sb.ToString();
        }

        public static MvcHtmlString SimplePopUp(this HtmlHelper helper,string labelName, object popupParameters)
        {
            return SimplePopUp(helper, labelName,null, popupParameters);
        }

        public static MvcHtmlString SimplePopUp(this HtmlHelper helper,string labelName,MvcHtmlString htmlLabelLink, object popupParameters)
        {
            if (string.IsNullOrEmpty(labelName)) labelName = "simplePopup";

            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            var scripts = helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.extensions.popups.simplepopup.js"));
            var height = GetPropValue(popupParameters, "height",100);
            var width = GetPropValue(popupParameters, "width",100);
            var urlToLoad = GetPropValue(popupParameters, "UrlToLoad", null);
            var title = GetPropValue(popupParameters, "Title", string.Empty);
            var modal = GetPropValue(popupParameters, "Modal", false);
            var okFunction = GetPropValue(popupParameters, "OkFunction", null);
            var openFunction = GetPropValue(popupParameters, "OpenFunction", null);
            var localScript = "<script type=\"text/javascript\">" +
                                        "var simplePopup=simplePopup || adapting.extensions.popups.simplepopup;" +
                                        "$(document).ready(function(){" +
                                                "simplePopup.onReady('" + labelName + "',{" +
                                                   "height:" + height + "," +
                                                   "width:" + width +","+
                                                   "title:'" + title + "'," +
                                                   "modal:"+modal.ToString().ToLower()+","+
                                                   ((openFunction==null && urlToLoad != null) ? ("urlToLoad:'" + urlToLoad + "',") : string.Empty) +
                                                   ((okFunction != null) ? ("okFunction:function(currentPopup){" + okFunction + "},") : string.Empty) +
                                                   ((openFunction != null) ? ("openFunction:" + openFunction + ",") : string.Empty) +
                                                   "okButtonLabel:'"+helper.Resource("Core, Accept")+"',"+
                                                   "cancelButtonLabel:'" + helper.Resource("Core, Cancel") +"'"+
                                                "});" +
                                        "});" +
                               "</script>";
            var labelLink = (htmlLabelLink != null) ? htmlLabelLink.ToHtmlString(): helper.Resource("Core, Edit");
            var aLink = "<a href=\"#\" id=\"" + labelName + "-link\" onclick=\"simplePopup.open('" + labelName + "');return false;\" >" + labelLink + "</a>";
            var html = (htmlLabelLink != null) ?aLink:"("+aLink+")";
            return MvcHtmlString.Create(scripts+ html + localScript);
        }



        public static object GetPropValue(object src, string propName,object defaultValue)
        {
            if (string.IsNullOrEmpty(propName)) return defaultValue;
            var property = src.GetType().GetProperties().FirstOrDefault(x => x.Name.ToLower() == propName.ToLower());
            return property == null ? defaultValue : property.GetValue(src, null);
        }
    }




    public enum DialogTypeResult
    {
        Count,
        Label,
        LabelCount
    }
}