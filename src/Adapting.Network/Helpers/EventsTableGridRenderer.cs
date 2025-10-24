namespace Adapting.Network.Helpers
{
    using System.Web.Mvc;
    using MvcContrib.UI.Grid;
    using System.Web.Mvc.Html;
    using Core.Web.Extensions;

    public class EventsTableGridRenderer<T> : HtmlTableGridRenderer<T> where T : class
    {
        private HtmlHelper helper;
        private string caption;
        private object parameters;

        public EventsTableGridRenderer(HtmlHelper helper, string caption, object parameters)
        {
            this.helper = helper;
            this.caption = caption;
            this.parameters = parameters;
        }
        protected override void RenderBodyEnd()
        {
            base.RenderBodyEnd();
            
            RenderText(string.Format("<tfoot><div class=\"vermasacciones\">{0}</div></tfoot>", helper.ActionLink(helper.Resource("Core, SeeMore"), "List", "EventLog", parameters, new { Class = "vermas" })));
        }


        protected override void RenderGridStart()
        {
            base.RenderGridStart();

            RenderText(string.Format("<caption>{0}</caption>", caption));
        }

        protected override void RenderHeaderCellStart(GridColumn<T> column)
        {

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
