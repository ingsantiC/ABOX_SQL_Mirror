namespace Adapting.Document.Helpers
{
    using System.Web.Mvc;
    using Domain;
    using MvcContrib.UI.Grid;
    using System.Collections.Generic;
    using System.Linq;

    public class SubCaseFolderGridRenderer : GridRenderer<CaseFolder>
    {
        public SubCaseFolderGridRenderer()
        {
        }

        public SubCaseFolderGridRenderer(ViewEngineCollection engines)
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

        protected override void RenderRowStart(GridRowViewData<CaseFolder> rowData)
        {
            base.RenderText("<div class=\"subcarpeta\">");
        }

        protected override void RenderRowEnd()
        {
            base.RenderText("</div>");
        }

        protected override void RenderEndCell()
        {
            base.RenderText("</div>");

        }

        protected override void RenderStartCell(GridColumn<CaseFolder> column, GridRowViewData<CaseFolder> rowViewData)
        {
            string str = BuildHtmlAttributes(column.Attributes(rowViewData));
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

        protected override void RenderHeaderCellStart(GridColumn<CaseFolder> column) { }
    }
}
