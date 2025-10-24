namespace Adapting.Network.Web.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Common.Interfaces;
    using Common.Validation;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Microsoft.Web.Mvc;
    using System.Web.Routing;

    public static class ViewExtensions
    {
        public static MvcHtmlString Label(this HtmlHelper helper, object item, string propName, string text, string inputId)
        {
            var propInfo = item.GetType().GetProperty(propName);
            var sb = new StringBuilder();

            if (propInfo != null)
            {
                var attrs = propInfo.GetCustomAttributes(typeof(NHibernate.Validator.Engine.IRuleArgs), false);                

                foreach (var attr in attrs)
                {
                    if (attr is NHibernate.Validator.Constraints.NotEmptyAttribute || attr is NHibernate.Validator.Constraints.NotNullAttribute || attr is NHibernate.Validator.Constraints.NotNullNotEmptyAttribute || attr is NotEmptyCultureStringAttribute || attr is NotEmptyListAttribute)
                    {
                        text += " *";
                        break;
                    }
                }
            }

            if (!string.IsNullOrEmpty(inputId))
            {
                sb.Append("<label for=\"" + inputId + "\">" + text + "</label>");
            }
            else
            {
                sb.Append(text);
            }

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString Label(this HtmlHelper helper, object item, string propName, string text)
        {
            return Label(helper, item, propName, text, null);
        }

        public static MvcHtmlString EditViewLink<TController>(this HtmlHelper helper, Expression<Action<TController>> view, Expression<Action<TController>> edit, string linkText) where TController : Controller
        {
            var sb = new StringBuilder();

            sb.Append(helper.ActionLink(view, linkText));
            sb.Append(" (");
            sb.Append(helper.ActionLink(edit, helper.Resource("Core, Edit").ToLower()));
            sb.Append(")");

            return new MvcHtmlString(sb.ToString());
        }

        public static string EditViewLink(this HtmlHelper helper, string linkText, string viewActionName, string editActionName, string controllerName, object routeValuesView, object routeValuesEdit)
        {
            return EditViewLink(helper, linkText, viewActionName, editActionName, controllerName, routeValuesView, routeValuesEdit, true);
        }

        public static string EditViewLink(this HtmlHelper helper, string linkText, string viewActionName, string editActionName, string controllerName, object routeValues)
        {
            return EditViewLink(helper, linkText, viewActionName, editActionName, controllerName, routeValues, true);
        }

        public static string EditViewLink(this HtmlHelper helper, string linkText, string viewActionName, string editActionName, string controllerName, object routeValues, bool canEdit)
        {
            return EditViewLink(helper, linkText, viewActionName, editActionName, controllerName, routeValues,
                                routeValues, canEdit);
        }

        public static string EditViewLink(this HtmlHelper helper, string linkText, string viewActionName, string editActionName, string controllerName, object routeValuesView, object routeValuesEdit, bool canEdit)
        {
            var sb = new StringBuilder();

            sb.Append(helper.ActionLink(linkText, viewActionName, controllerName, routeValuesView, null));

            if (canEdit)
            {
                sb.Append(" (");
                sb.Append(helper.ActionLink(helper.Resource("Core, Edit").ToLower(), editActionName, controllerName, routeValuesEdit, null));
                sb.Append(")");
            }

            return sb.ToString();
        }

        public static string CheckAll(this HtmlHelper helper)
        {
            return CheckAll(helper, string.Empty);
        }

        public static string CheckAll(this HtmlHelper helper, string divId)
        {
            var tag = new TagBuilder("input");

            tag.GenerateId("toggle_check");
            tag.Attributes.Add("type", "checkbox");
            tag.Attributes.Add("name", "toggle_check");
            tag.Attributes.Add("onclick", string.Format("ToggleChecks(this.checked, '{0}')", divId));

            return tag.ToString(TagRenderMode.SelfClosing);
        }

        public static string CheckThis(this HtmlHelper helper, object value, object htmlAttributes)
        {
            return CheckThis(helper, value, true, htmlAttributes);
        }

        public static string CheckThis(this HtmlHelper helper, object value)
        {
            return CheckThis(helper, value, true, null);
        }

        public static string CheckThis(this HtmlHelper helper, object value, bool enabled, object htmlAttributes)
        {

            var values = (IDictionary<string, object>)new RouteValueDictionary(htmlAttributes);

            var tag = new TagBuilder("input");

            tag.AddCssClass("item_check");
            tag.MergeAttributes(values);
            tag.Attributes.Add("type", "checkbox");
            tag.Attributes.Add("name", "ids_check");
            tag.Attributes.Add("id", value.ToString());
            tag.Attributes.Add("value", value.ToString());
            tag.Attributes.Add("onclick", "$('#toggle_check').attr('checked')");
            if(!enabled)
                tag.Attributes.Add("disabled", null);
            return tag.ToString(TagRenderMode.SelfClosing);
        }

        public static MvcHtmlString UniqueCodeTextbox(this HtmlHelper helper, string name, string value, string validationUrl)
        {
            return UniqueCodeTextbox(helper, name, value, validationUrl, null);
        }

        public static MvcHtmlString UniqueCodeTextbox(this HtmlHelper helper, string name, string value, string validationUrl, object htmlAttributes)
        {
            return UniqueCodeTextbox(helper, name, value, validationUrl, helper.Resource("Core, InvalidCode"), htmlAttributes);
        }

        public static MvcHtmlString UniqueCodeTextbox(this HtmlHelper helper, string name, string value, string validationUrl, string errorMessage, object htmlAttributes)
        {
            var values = (IDictionary<string, object>) new RouteValueDictionary(htmlAttributes);

            values.Add("onchange",
                       string.Format("isValidCode(\'{0}\',\'{1}\',\'{2}\')", new[] { name, validationUrl, errorMessage }));

            return new MvcHtmlString(helper.TextBox(name, value, values).ToString());
        }

        public static MvcHtmlString Tabs(this HtmlHelper helper, IList<RelatedAction> tabsActions, string tabClass)
        {
            return Tabs(helper, tabsActions, tabClass, null, null);
        }


        public static MvcHtmlString Tabs(this HtmlHelper helper, IList<RelatedAction> tabsActions, string tabClass, EntityTypeBase type, IEntityBase entity)
        {
            var sb = new StringBuilder();

            if (tabsActions != null)
            {
                sb.Append("<div class='" + tabClass + "'>");
                sb.Append("<ul>");

                foreach (var tabsAction in tabsActions)
                {
                    sb.Append("<li>");

                    if (tabsAction.EntityName != null)
                    {
                        var routeParameters = StringExtensions.SplitParams(tabsAction.Parameters);
                        var linkAttributes = StringExtensions.SplitParams(tabsAction.LinkAttributes);

                        sb.Append(helper.ActionLink(helper.Resource(tabsAction.EntityName), tabsAction.Action,
                                                    tabsAction.Controller, routeParameters, linkAttributes));
                    }
                    else
                    {

                        var builder2 = new TagBuilder("a")
                        {
                            InnerHtml = !string.IsNullOrEmpty(tabsAction.LinkName) ? HttpUtility.HtmlEncode(tabsAction.LinkName) : string.Empty
                        };

                        if(helper.Resource("Core, Metadatas") == tabsAction.LinkName)
                        {
                            builder2.GenerateId("atabMetadata");
                        }


                        TagBuilder builder = builder2;

                        builder.MergeAttributes(tabsAction.HtmlAttributes);
                        builder.MergeAttribute("href", tabsAction.LinkUrl);
                        if (!tabsAction.IconName.IsNullOrEmpty())
                        {
                            if (builder2.InnerHtml.ToLower() == "workflow")
                            {
                                builder2.InnerHtml += " " + helper.Image("~\\Content\\Images\\" + tabsAction.IconName + "", new { style = "height: 11px;", title = "Contador global activo" }) + " ";
                            }
                            else if (builder2.InnerHtml.ToLower().Contains("anexos"))
                            {
                                builder2.InnerHtml += " " + helper.Image("~\\Content\\Images\\" + tabsAction.IconName + "", new { style = "height: 11px;", title = helper.Resource("Messages, NotCanEditAnnexesBecauseDocumentIsRecord") }) + " ";
                            }
                            else
                            {
                                builder2.InnerHtml += " " + helper.Image("~\\Content\\Images\\" + tabsAction.IconName + "", new { style = "height: 11px;", title = "Herencia de permisos interrumpida (puede afectar a contenidos hijos)" }) + " ";
                            }
                        }
                        sb.AppendFormat(builder.ToString(TagRenderMode.Normal));
                    }


                    sb.Append("</li>");
                }

                // Si la entidad tiene metadatos, pintamos la pestaña
                if (type != null)
                {
                    if (type.Schemas != null && type.Schemas.Count > 0)
                    {
                        // Comprobamos si hay alguna sección visible y con campos
                        bool showTabMetadata = false;

                        foreach (var section in type.Schemas)
                        {
                            if (section.Fields.Count > 0 && !section.Hidden)
                            {
                                showTabMetadata = true;
                                break;
                            }
                        }

                        if (showTabMetadata)
                        {
                            sb.Append(
                                "<li id=\"liMetadata\"><a href=\"#tabMetadata\" id=\"atabMetadata\" onclick=\"ShowTab('tabMetadata');return false;\">" +
                                helper.Resource("Core, Metadata") + "</a></li>");
                        }
                    }
                }

                if (entity !=null)
                {
                    
                        sb.Append(
                            "<li id=\"liSeoData\"><a href=\"#tabSeoData\" id=\"atabSeoData\" onclick=\"ShowTab('tabSeoData');return false;\">" +
                            helper.Resource("Core, Seo") + "</a></li>");
                    
                }


                sb.Append("</ul>");
                sb.Append("</div>");
            }

            return new MvcHtmlString(sb.ToString());
        }
    }
}
