namespace Adapting.News.Helpers
{
    using System;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Web.Extensions;
    using Models;
    using Microsoft.Web.Mvc;

    public static class ArticlesExtensions
    {
        public static MvcHtmlString RenderFormArticleFilter(this HtmlHelper helper, ArticleFilter model, string baseUrl)
        {
            var sb = new StringBuilder();

            sb.AppendFormat("<form method=\"get\" action=\"{0}News/Articles/RenderList\">", baseUrl);

            sb.Append("<div id=\"Filtros\">");
            sb.Append("<fieldset id=\"Filtroscampos1\">");

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderEndFormArticleFilter(this HtmlHelper helper, ArticleFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("</div>");
            sb.Append("</fieldset>");
            sb.Append("</form>");

            return new MvcHtmlString(sb.ToString());
        }


        public static MvcHtmlString RenderArticleFilter(this HtmlHelper helper, ArticleFilter model, string baseUrl, bool render)
        {
            var sb = new StringBuilder();
            
            sb.Append(RenderFormArticleFilter(helper, model, baseUrl));

            sb.Append(helper.Hidden("pageSize", model.PageSize));

            sb.Append("<table class='grid'>");
            sb.Append("<tbody>");
            sb.Append("<tr>");
            sb.Append(RenderNameArticleFilter(helper, model));
            sb.Append(RenderEntityTypeArticleFilter(helper, model));
            sb.Append(RenderCategoriesArticleFilter(helper, model));
            sb.Append("</tr>");
            sb.AppendFormat("<tr class='trAdvancedFilter' {0}>", model.ShowFullFilter ? string.Empty : "style='display: none'");
            sb.Append(RenderStatesArticleFilter(helper, model));
            sb.Append(RenderArchivedArticleFilter(helper, model));
            sb.Append(RenderExpiredArticleFilter(helper, model));
            sb.Append("</tr>");
            sb.AppendFormat("<tr class='trAdvancedFilter' {0}>", model.ShowFullFilter ? string.Empty : "style='display: none'");
            sb.Append(RenderDateFromArticleFilter(helper, model));
            sb.Append(RenderDateToArticleFilter(helper, model));
            sb.Append("</tr>");
            sb.Append("</tbody>");
            sb.Append("</table>");

            sb.Append(RenderArticleButtonsFilter(helper, model, model.PageSize, model.IsActive, render));
            sb.Append(RenderArticleLinksFilter(helper, model, model.PageSize));

            sb.Append(RenderEndFormArticleFilter(helper, model));

            return new MvcHtmlString(sb.ToString());
        }


        public static MvcHtmlString RenderArticleButtonsFilter(this HtmlHelper helper, ArticleFilter model, int pageSize, bool isActive, bool render)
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
                                        string.Format("location.href='{0}'", urlHelper.Action("ResetFilter", new { pageSize = pageSize, render = render}))
                                        ));
            }

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderArticleLinksFilter(this HtmlHelper helper, ArticleFilter model, int pageSize)
        {
            var sb = new StringBuilder();

            var displayShowFilter = model.ShowFullFilter ? "style=\"display:none\"" : string.Empty;
            var displayHideFilter = model.ShowFullFilter ? string.Empty : "style=\"display:none\"";

            sb.AppendFormat("<a href=\"javascript:;\" id=\"showFilters\" class=\"vermas\" {1}>{0}</a>", helper.Resource("Core, MoreFilters"), displayShowFilter);
            sb.AppendFormat("<a href=\"javascript:;\" id=\"hideFilters\" class=\"vermenos\" {1}>{0}</a>", helper.Resource("Core, HideFilters"), displayHideFilter);


            return new MvcHtmlString(sb.ToString());
        }


        public static MvcHtmlString RenderArchivedArticleFilter(this HtmlHelper helper, ArticleFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class='tcolumna1'>");
            sb.Append("<label for='state'>");
            sb.AppendFormat("{0}</label>", helper.Resource("Document, ViewArchived"));
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append(helper.CheckBox("archived", model.IsArchived));
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderNameArticleFilter(this HtmlHelper helper, ArticleFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class='tcolumna1'>");
            sb.Append("<label for='filterString'>");
            sb.Append("Nombre/Código</label>");
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append(helper.TextBox("filterString", model.FilterString));
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderExpiredArticleFilter(this HtmlHelper helper, ArticleFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class='tcolumna1'>");
            sb.Append("<label for='expired'>");
            sb.AppendFormat("{0}</label>", helper.Resource("News, Expired"));
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append(helper.DropDownList("expired", model.ExpiredValues));
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderStatesArticleFilter(this HtmlHelper helper, ArticleFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class='tcolumna1'>");
            sb.Append("<label for='state'>");
            sb.Append("Estado</label>");
            sb.Append(" </td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append(helper.DropDownList("state", model.States, helper.Resource("News, SelectState")));
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderEntityTypeArticleFilter(this HtmlHelper helper, ArticleFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class='tcolumna1'>");
            sb.Append("<label for='entityType'>");
            sb.AppendFormat("{0}</label>", helper.Resource("Core, Type"));
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append(helper.DropDownList("entityType", new SelectList(model.AllTypes, "Id", "Name.SingleString", model.EntityType==null? Guid.Empty : model.EntityType.Id), helper.Resource("News, SelectEntityType")));
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderCategoriesArticleFilter(this HtmlHelper helper, ArticleFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class='tcolumna1'>");
            sb.Append("<label for='category'>");
            sb.AppendFormat("{0}</label>", helper.Resource("Core, Category"));
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append(helper.DropDownList("category", model.Categories, helper.Resource("News, SelectCategory")));
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }
        
        public static MvcHtmlString RenderDateFromArticleFilter(this HtmlHelper helper, ArticleFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class='tcolumna1'>");
            sb.Append("<label for='startDate'>");
            sb.AppendFormat("{0}&nbsp;{1}: </label>", helper.Resource("News, PublishDate"), helper.Resource("Core, From"));
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append(helper.DateTimePicker("startDate", model.StartDate, new { size = "18" }));
            sb.Append(" &nbsp;");
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderDateToArticleFilter(this HtmlHelper helper, ArticleFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class='tcolumna1'>");
            sb.Append("<label for='endDate'>");
            sb.AppendFormat("{0}&nbsp;{1}: </label>", helper.Resource("News, PublishDate"), helper.Resource("Core, To"));
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append(helper.DateTimePicker("endDate", model.EndDate, new { size = "18" }));
            sb.Append("&nbsp;");
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }
    }
}
