namespace Adapting.Document.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Domain;
    using MvcContrib.UI.Grid;

    public class SubFolderGridRenderer : GridRenderer<Folder>
    {
        public SubFolderGridRenderer()
        {
        }

        public SubFolderGridRenderer(ViewEngineCollection engines)
            : base(engines)
        {
        }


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

        protected override void RenderRowStart(GridRowViewData<Folder> rowData)
        {
            IDictionary<string, object> attributes = base.GridModel.Sections.Row.Attributes(rowData);

            if (!attributes.ContainsKey("droppable") && !rowData.Item.IsClosed)
            {
                attributes["droppable"] = "contentBrowser";
            }

            if (!attributes.ContainsKey("draggable"))
            {
                attributes["draggable"] = "contentBrowser";
            }

            string str = BuildHtmlAttributes(attributes);
            if (str.Length > 0)
            {
                str = " " + str;
            }
            base.RenderText(string.Format("<div class=\"subcarpeta\"{0}>", str));
        }

        protected override void RenderRowEnd()
        {
            base.RenderText("</div>");
        }

        protected override void RenderEndCell()
        {
            base.RenderText("</div>");

        }

        protected override void RenderStartCell(GridColumn<Folder> column, GridRowViewData<Folder> rowViewData)
        {
            string str = SubFolderGridRenderer.BuildHtmlAttributes(column.Attributes(rowViewData));
            if (str.Length > 0)
            {
                str = " " + str;
            }
            base.RenderText(string.Format("<div{0}>", str));

        }



        protected override void RenderGridStart()
        {
            base.RenderText("<div id=\"Subcarpetaslistado\">");

        }

        protected override void RenderGridEnd(bool isEmpty)
        {
            base.RenderText("</div>");

        }

        protected override void RenderEmpty()
        {
            base.RenderText("<span class=\"tdempty\">" + base.GridModel.EmptyText + "</span>");
        }

        protected override void RenderBodyStart() { }

        protected override void RenderBodyEnd() { }

        protected override void RenderHeadStart() { }

        protected override void RenderHeadEnd() { }

        protected override void RenderHeaderCellEnd() { }

        protected override void RenderHeaderCellStart(GridColumn<Folder> column) { }
    }
}
