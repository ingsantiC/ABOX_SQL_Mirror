namespace Adapting.Network.Helpers
{
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Web.Extensions;
    using Microsoft.Web.Mvc;
    using Models.Contents;
    using Web.Helpers;

    public static class DownloadFilesExtensions
    {
        public static MvcHtmlString RenderFormDownloadFileFilter(this HtmlHelper helper, DownloadsFilter model, string baseUrl)
        {
            var sb = new StringBuilder();

            sb.AppendFormat("<form method=\"get\" action=\"{0}Core/Downloads/RenderList\">", baseUrl);

            sb.Append("<div id=\"Filtros\">");
            sb.Append("<fieldset id=\"Filtroscampos1\">");

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderEndFormArticleFilter(this HtmlHelper helper, DownloadsFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("</div>");
            sb.Append("</fieldset>");
            sb.Append("</form>");

            return new MvcHtmlString(sb.ToString());
        }


        public static MvcHtmlString RenderDownloadFilesFilter(this HtmlHelper helper, DownloadsFilter model, string baseUrl, bool render)
        {
            var sb = new StringBuilder();

            sb.Append(RenderFormDownloadFileFilter(helper, model, baseUrl));

            sb.Append(RenderDownloadFilesTableFilter(helper, model));

            sb.Append(RenderDownloadFilesButtonsFilter(helper, model, model.PageSize, model.IsActive, render));
            
            sb.Append(RenderEndFormArticleFilter(helper, model));

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderDownloadFilesTableFilter(this HtmlHelper helper, DownloadsFilter model)
        {
            var sb = new StringBuilder();
            sb.Append(helper.Hidden("pageSize", model.PageSize));

            sb.Append("<table class='grid'>");
            sb.Append("<tbody>");
            sb.Append("<tr>");
            sb.Append(RenderNameDownLoadFilesFilter(helper, model));
            sb.Append(RenderCategoriesDownLoadFilesFilter(helper, model));
            sb.Append("</tr>");

            sb.Append("</tbody>");
            sb.Append("</table>");

            return new MvcHtmlString(sb.ToString());
        }


        public static MvcHtmlString RenderDownloadFilesButtonsFilter(this HtmlHelper helper, DownloadsFilter model, int pageSize, bool isActive, bool render)
        {
            var sb = new StringBuilder();

            //sb.Append(helper.Hidden("orderBy", !string.IsNullOrEmpty(model.ListInfo.SortColumn)?string.Format("{0},{1}",model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")

            sb.Append(helper.Button("ApplyFilter", helper.Resource("Core, ApplyFilter"), HtmlButtonType.Submit, ""));

            if (isActive)
            {
                var urlHelper = new UrlHelper(helper.ViewContext.RequestContext);

                sb.Append(helper.Button("Remove",
                                        helper.Resource("Core, ResetFilter"),
                                        HtmlButtonType.Button,
                                        string.Format("location.href='{0}'", urlHelper.Action("ResetFilter", new { pageSize = pageSize, render = render }))
                                        ));
            }

            return new MvcHtmlString(sb.ToString());
        }


        public static MvcHtmlString RenderNameDownLoadFilesFilter(this HtmlHelper helper, DownloadsFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class='tcolumna1'>");
            sb.Append("<label for='filterString'>");
            sb.Append("Nombre</label>");
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append(helper.TextBox("filterString", model.FilterString));
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }
        
        public static MvcHtmlString RenderCategoriesDownLoadFilesFilter(this HtmlHelper helper, DownloadsFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class='tcolumna1'>");
            sb.Append("<label for='category'>");
            sb.AppendFormat("{0}</label>", helper.Resource("Core, Category"));
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");

            sb.Append(helper.TreeDropDownList(model.Categories, x => x.Id, x => x.Name, "category",
                                              model.Category != null ? model.Category.Id.ToString() : string.Empty,
                                              helper.Resource("News, SelectCategory")));

            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }
    }
}
