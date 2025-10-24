namespace Adapting.Network.Web.Helpers
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Common.Culture;
    using Common.Interfaces;
    using MvcContrib;

    public static class CheckBoxListExtensions
    {
        public static string CheckBoxList(this HtmlHelper helper, string htmlName, IEnumerable values, IEnumerable selectedValues)
        {
            var sb = new StringBuilder();

            foreach (var element in values)
            {
                var isChecked = false;

                foreach (var selectedValue in selectedValues)
                {
                    if (element.Equals(selectedValue))
                    {
                        isChecked = true;
                        break;
                    }
                }

                var val =
                    (from p in element.GetType().GetProperties() where p.Name == "Id" select p).First().GetValue(
                        element, null);

                string text = string.Empty;

                var property = element.GetType().GetProperty("Name");

                if (property.PropertyType == typeof(CultureString))
                {
                    var value = property.GetValue(element, null) as CultureString;
                    if (value != null)
                    {
                        text = value.SingleString;
                    }
                }
                else
                {
                    text = (string)element.GetType().GetProperty("Name", typeof(string)).GetValue(element, null);

                }

                // Lo importante será si el valor está o no. Obviaremos todos los valores no numéricos
                // que vengan de los hidden que se insertan.
                var builder = new TagBuilder("input");
                if (isChecked)
                {
                    builder.MergeAttribute("checked", "checked");
                }
                builder.MergeAttribute("type", "checkbox");
                builder.MergeAttribute("value", val.ToString());
                builder.MergeAttribute("name", htmlName);
                builder.InnerHtml = text;

                sb.Append(string.Format("{0}&nbsp;{1}", builder.ToString(TagRenderMode.SelfClosing), text));
                sb.Append("<br/>");
            }

            return sb.ToString();
        }

        public static string CheckBoxTree<T>(this HtmlHelper helper, string htmlName, IEnumerable<T> rootValues, IEnumerable<T> selectedValues) where T : IComposite<T>
        {
            var sb = new StringBuilder();
            return CheckBoxTree<T>(helper, htmlName, rootValues, selectedValues, sb);
        }

        private static string CheckBoxTree<T>(this HtmlHelper helper, string htmlName, IEnumerable<T> rootValues, IEnumerable<T> selectedValues, StringBuilder sb) where T : IComposite<T>
        {
            sb.Append("<ul class=\"treeview\">");

            foreach (var element in rootValues)
            {
                sb.Append("<li>");

                bool isChecked = false;
                foreach (var checkedElement in selectedValues)
                {
                    if (element.Equals(checkedElement))
                    {
                        isChecked = true;
                        break;
                    }
                }

                int id = (int)element.GetType().GetProperty("Id", typeof(int)).GetValue(element, null);
                string name = (string)element.GetType().GetProperty("Name", typeof(string)).GetValue(element, null);

                string cb = helper.CheckBox(htmlName, isChecked, new { value = id }).ToString();

                sb.Append(cb);
                sb.Append(name);

                // Recursividad
                CheckBoxTree(helper, htmlName, element.Children, selectedValues, sb);

                sb.Append("</li>");
            }

            sb.Append("</ul>");

            return sb.ToString();
        }

        /// <summary>
        /// Función para pintar un listado de campos de tipo checkBox
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="elementList">Listado de elementos a pintar</param>
        /// <param name="checkedElementsList">Listado de elementos seleccionados</param>
        /// <param name="checkBoxName">Nombre de los checkBox al que le seguirá un id</param>
        /// <param name="listName">Nombre de la lista q contiene los ids</param>
        /// <returns></returns>
        [Obsolete("Usar el otro CheckboxList")]
        public static string CheckBoxList(this HtmlHelper helper, IList elementList, IList checkedElementsList, string checkBoxName, string listName)
        {
            StringBuilder sb = new StringBuilder();

            foreach (object element in elementList)
            {
                bool isChecked = false;
                foreach (object checkedElement in checkedElementsList)
                {
                    if (element == checkedElement)
                    {
                        isChecked = true;
                        break;
                    }
                }

                // Será un entero o un guid
                var id = element.GetType().GetProperty("Id").GetValue(element, null);

                string name = (string)element.GetType().GetProperty("Name", typeof(string)).GetValue(element, null);

                sb.Append(helper.CheckBox(checkBoxName + id, isChecked,
                                new Hash(value => id,
                                         onclick =>
                                         "AddElementToList('" + id + "', '" + checkBoxName + "', '" + listName + "')")));
                sb.Append(name);

                if (isChecked)
                {
                    sb.Append("<script type='text/javascript'> AddElementToList('" + id + "', '" + checkBoxName + "', '" + listName + "')</script>");

                }
                sb.Append("<br />");
            }


            return sb.ToString();
        }

        [Obsolete("Usar CheckBoxTree")]
        public static string CheckBoxOrderedList<T>(this HtmlHelper helper, IList<T> rootElements, IList<T> checkedElements, string checkBoxName, string listName) where T : IComposite<T>
        {
            var sb = new StringBuilder();
            return CheckBoxOrderedList<T>(helper, rootElements, checkedElements, checkBoxName, listName, sb);
        }

        private static string CheckBoxOrderedList<T>(this HtmlHelper helper, IList<T> rootElements, IList<T> checkedElements, string checkBoxName, string listName, StringBuilder sb) where T : IComposite<T>
        {
            sb.Append("<ul id=\"treeview\">");
            foreach (var element in rootElements)
            {
                sb.Append("<li>");
                bool isChecked = false;
                foreach (var checkedElement in checkedElements)
                {
                    if (element.Equals(checkedElement))
                    {
                        isChecked = true;
                        break;
                    }
                }

                int id = (int)element.GetType().GetProperty("Id", typeof(int)).GetValue(element, null);
                string name = (string)element.GetType().GetProperty("Name", typeof(string)).GetValue(element, null);

                sb.Append(helper.CheckBox(checkBoxName + id, isChecked,
                                new Hash(value => id,
                                         onclick =>
                                         "AddElementToList('" + id + "', '" + checkBoxName + "', '" + listName + "')")));
                sb.Append(name);

                if (isChecked)
                {
                    sb.Append("<script type='text/javascript'> AddElementToList('" + id + "', '" + checkBoxName + "', '" + listName + "')</script>");

                }
                CheckBoxOrderedList(helper, element.Children, checkedElements, checkBoxName, listName, sb);
                sb.Append("</li>");
            }
            sb.Append("</ul>");

            return sb.ToString();
        }
    }
}
