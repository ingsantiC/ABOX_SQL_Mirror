using Adapting.Core.Membership;

namespace Adapting.Network.Web.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Util;
    using Core.Metadata;

    public static class DropDownListExtensions
    {
        public static string TreeEntityTypeDropDownList(this HtmlHelper helper, IList<EntityTypeBase> list, string name, EntityTypeBase selectedValue, string defaultValue, object htmlAttributes)
        {
            var sb = new StringBuilder();

            if (list == null || list.Count == 0)
            {
                return string.Empty;
            }

            var selected = false;

            if (selectedValue == null)
            {
                selected = true;
            }

            var listItem = new SelectListItem { Selected = selected, Text = defaultValue, Value = string.Empty };

            sb.AppendLine(ListItemToOption(listItem));

            sb.Append(AppendChildType(list, selectedValue, 1));


            var builder = new TagBuilder("select") { InnerHtml = sb.ToString() };

            builder.GenerateId(name);
            builder.MergeAttribute("name", name);

            if (htmlAttributes != null)
            {
                builder.MergeAttributes(new RouteValueDictionary(htmlAttributes));

            }

            return builder.ToString(TagRenderMode.Normal);
        }

        private static string AppendChildType(IEnumerable<EntityTypeBase> list, EntityTypeBase selectedType, int level)
        {
            var sb = new StringBuilder();

            var prefix = string.Empty;

            for (int i = 1; i < level; i++)
            {
                prefix += "-";
            }

            foreach (var item in list)
            {
                var selected = false;

                if (selectedType != null && selectedType == item)
                {
                    selected = true;
                }

                var listItem = new SelectListItem { Selected = selected, Text = string.Format("{0} {1}", prefix, item.Name.SingleString), Value = item.Id.ToString() };

                sb.AppendLine(ListItemToOption(listItem));


                var parentPropertyInfo = item.GetType().GetProperty("Children");

                if (parentPropertyInfo != null)
                {
                    var childValue = parentPropertyInfo.GetValue(item, null) as IEnumerable;

                    if (childValue != null)
                    {
                        var childList = childValue.Cast<EntityTypeBase>().OrderBy(x => x.Name.SingleString);

                        sb.Append(AppendChildType(childList, selectedType, level + 1));
                    }
                }
            }

            return sb.ToString();
        }

        public static string TreeDropDownList<TList>(this HtmlHelper helper, IList<TList> list, Expression<Func<TList, object>> idExpression, Expression<Func<TList, object>> nameExpression, string name, string selectedValue, string defaultValue) where TList : IComposite<TList>, IEntity<Guid>
        {
            var sb = new StringBuilder();

            if (list == null || list.Count == 0)
            {
                return string.Empty;
            }

            var selected = string.Empty;

            if (string.IsNullOrEmpty(defaultValue))
            {
                selected = " selected=\"selected\"";
            }

            sb.AppendFormat("<select id=\"{0}\" name=\"{1}\">\n", name, name);
            sb.AppendFormat("<option value=\"\"{0}>{1}</option>\n", selected, defaultValue);

            var idInfo = ReflectionHelper.GetProperty(idExpression);
            var nameInfo = ReflectionHelper.GetProperty(nameExpression);

            sb.Append(AppendChildren(list, idInfo, nameInfo, selectedValue, 1));

            sb.Append("</select>");

            return sb.ToString();
        }

        private static string AppendChildren<T>(IEnumerable<T> list, PropertyInfo idInfo, PropertyInfo nameInfo, string selectedValue, int level) where T : IComposite<T>, IEntity<Guid>
        {
            var sb = new StringBuilder();

            var prefix = string.Empty;

            for (int i = 1; i < level; i++)
            {
                prefix += "-";
            }

            foreach (var item in list)
            {
                var org = item as Organization;
                if ((org != null && org.Enabled) || org == null)
                {
                    var id = idInfo.GetValue(item, null);

                    var selected = string.Empty;

                    if (id.ToString() == selectedValue)
                    {
                        selected = " selected=\"selected\"";
                    }
                    var value = nameInfo.GetValue(item, null);


                    var cultureValue = value as CultureString;
                    if (cultureValue != null)
                    {
                        value = cultureValue.SingleString;

                    }

                    sb.AppendFormat(
                        "<option value=\"{0}\"{1}>{2}</option>\n",
                        new[] {idInfo.GetValue(item, null), selected, prefix + " " + value});

                    sb.Append(AppendChildren(item.Children.OrderBy(x => x.Name), idInfo, nameInfo, selectedValue,
                                             level + 1));
                }
            }

            return sb.ToString();
        }

        internal static string ListItemToOption(SelectListItem item)
        {
            var builder2 = new TagBuilder("option")
            {
                InnerHtml = HttpUtility.HtmlEncode(item.Text)
            };

            var builder = builder2;
            if (item.Value != null)
            {
                builder.Attributes["value"] = item.Value;
            }
            if (item.Selected)
            {
                builder.Attributes["selected"] = "selected";
            }
            return builder.ToString(TagRenderMode.Normal);
        }



    }
}
