namespace Adapting.Network.Helpers
{
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Web.Extensions;
    using MvcContrib.UI.Grid;

    public class TasksTableGridRenderer<T> : HtmlTableGridRenderer<T> where T : class
    {
        private HtmlHelper helper;
        private string caption;
        private object parameters;

        public TasksTableGridRenderer(HtmlHelper helper, string caption, object parameters)
        {
            this.helper = helper;
            this.caption = caption;
            this.parameters = parameters;
        }

        protected override void RenderBodyEnd()
        {
           
        
        }


        protected override void RenderGridStart()
        {
            base.RenderGridStart();

            RenderText(string.Format("<caption>{0}</caption>", caption));
        }

        protected override void RenderHeaderCellStart(GridColumn<T> column)
        {
            base.RenderHeaderCellStart(column);
        }

        protected override void RenderHeaderCellEnd()
        {

        }

        protected override void RenderEmpty()
        {
            RenderText("<tr><td>" + GridModel.EmptyText + "</td></tr>");
        }

    }
}
