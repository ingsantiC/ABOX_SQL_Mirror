namespace Adapting.Network.Web.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using MvcContrib.UI.Grid;

    public class ExtendedGridRenderer<T> : HtmlTableGridRenderer<T> where T : class
    {
        private readonly IEnumerable<string> sortableColumns;
        private bool lastColumnSortable = false;

        public ExtendedGridRenderer(IEnumerable<string> sortableColumns)
        {
            this.sortableColumns = sortableColumns;
        }

        protected override void RenderHeaderCellStart(GridColumn<T> column)
        {
            string sortColumn;

            bool sorted = GetSortedAttribute(column.HeaderAttributes, out sortColumn);

            string attrs = BuildHtmlAttributes(column.HeaderAttributes);

            if (attrs.Length > 0)
            {
                attrs = " " + attrs;
            }

            if (sorted || sortableColumns.Contains(column.Name))
            {
                RenderText(string.Format("<th{0}><a href=\"{1}\">", attrs, sortColumn));
                lastColumnSortable = true;
            }
            else
            {
                RenderText(string.Format("<th{0}>", attrs));
                lastColumnSortable = false;
            }

            // TODO -- Establecer el nombre automáticamente
        }

        protected override void RenderHeaderCellEnd()
        {
            if (lastColumnSortable)
            {
                RenderText("</a></th>");
            }
            else
            {
                RenderText("</th>");
            }
        }

        /// <summary>
        /// Converts the specified attributes dictionary of key-value pairs into a string of HTML attributes. 
        /// </summary>
        /// <returns></returns>
        private static string BuildHtmlAttributes(IDictionary<string, object> attributes)
        {
            if ((attributes == null) || (attributes.Count == 0))
            {
                return string.Empty;
            }
            return string.Join(" ", attributes.Select<KeyValuePair<string, object>, string>(delegate(KeyValuePair<string, object> pair)
            {
                return string.Format("{0}=\"{1}\"", pair.Key, pair.Value);
            }).ToArray<string>());
        }

        private static bool GetSortedAttribute(IDictionary<string, object> attributes, out string sortColumn)
        {
            if (attributes.ContainsKey("sort"))
            {
                sortColumn = attributes["sort"].ToString();

                attributes.Remove("sort");

                return true;
            }

            sortColumn = string.Empty;

            return false;
        }
    }
}
