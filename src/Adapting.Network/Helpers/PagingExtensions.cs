using System;

namespace Adapting.Network.Web.Helpers
{
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using MvcContrib.Pagination;

    public static class PagingExtensions
    {
        private const string PageQueryName = "page";
        private const string PageSizeQueryName = "pageSize";

        public static MvcHtmlString ExtendedPager(this HtmlHelper helper, IPagination pagedList, bool isTop, bool filtered)
        {
            return helper.ExtendedPager(pagedList, "items", isTop, filtered);
        }

        public static MvcHtmlString ExtendedPager(this HtmlHelper helper, IPagination pagedList, string entityName, bool isTop, bool filtered)
        {
            return helper.ExtendedPager(pagedList, entityName, isTop, filtered, string.Empty);
        }

        public static MvcHtmlString ExtendedPager(this HtmlHelper helper, IPagination pagedList, string entityName, bool isTop, bool filtered, string prefix)
        {
            return helper.ExtendedPager(pagedList, entityName, isTop, filtered, false, prefix, prefix);
        }

        public static MvcHtmlString ExtendedPager(this HtmlHelper helper, IPagination pagedList, string entityName, bool isTop, bool filtered, bool isPopup, string prefix)
        {
            return helper.ExtendedPager(pagedList, entityName, isTop, filtered, isPopup, prefix, prefix);
        }

        public static string SimplePager(this HtmlHelper helper, IPagination pagedList, string entityName)
        {
            var sb = new StringBuilder();

            sb.AppendFormat("<strong>{0}-{1}</strong> {2} {3} {4}", pagedList.TotalItems == 0 ? 0 : pagedList.FirstItem, pagedList.LastItem, helper.Resource("Core, of"), pagedList.TotalItems, entityName);

            return sb.ToString();
        }


        public static MvcHtmlString ExtendedPager(this HtmlHelper helper, IPagination pagedList, string entityName, bool isTop, bool filtered, bool isPopup, string listPrefix, string paginationPrefix)
        {
            var request = helper.ViewContext.HttpContext.Request;

            var sb = new StringBuilder();
            var scriptSb = new StringBuilder();
            var scriptContainer = new ScriptContainer(helper.ViewContext.HttpContext);
            var filePath = request.FilePath;
            if (filePath.Contains("#"))
            {
                filePath = filePath.Replace("#", "%23");
            }
            sb.Append("<div class=\"pagination\">");

            if (!pagedList.HasNextPage && !pagedList.HasPreviousPage)
            {
                sb.Append(SimplePager(helper, pagedList, entityName));

                if (filtered)
                {
                    sb.AppendFormat("({0})", helper.Resource("Core, Filtered"));
                }
            }
            else
            {
                var lastPageItem = pagedList.PageNumber * pagedList.PageSize > pagedList.TotalItems ? pagedList.TotalItems : pagedList.PageNumber * pagedList.PageSize;
                var firstPageItem = 1 + (pagedList.PageSize * (pagedList.PageNumber - 1));

                sb.AppendFormat("<strong>{0}-{1}</strong> {3} {2} {4}", firstPageItem, lastPageItem, pagedList.TotalItems, helper.Resource("Core, of"), entityName);

                if (filtered)
                {
                    sb.AppendFormat("({0})", helper.Resource("Core, Filtered"));
                }

                sb.Append("<span>");

                if (pagedList.HasPreviousPage)
                {
                    sb.Append(CreatePageLink(helper, 1, "|&lt;", listPrefix, paginationPrefix, isPopup, pagedList.PageSize));
                    sb.Append(CreatePageLink(helper, pagedList.PageNumber - 1, "&lt;", listPrefix, paginationPrefix, isPopup, pagedList.PageSize));
                }

                if (pagedList.TotalPages > 5)
                {
                    var minPage = pagedList.PageNumber - 2 < 1
                                      ? 1 : pagedList.PageNumber - 2;

                    var maxPage = pagedList.PageNumber + 2 > pagedList.TotalPages
                                      ? pagedList.TotalPages
                                      : pagedList.PageNumber + 2;

                    for (int i = minPage; i <= maxPage; i++)
                    {
                        sb.Append(PageLink(helper, pagedList.PageNumber, i, listPrefix, paginationPrefix, isPopup,pagedList.PageSize));
                    }
                }
                else
                {
                    for (int i = 1; i <= pagedList.TotalPages; i++)
                    {
                        sb.Append(PageLink(helper, pagedList.PageNumber, i, listPrefix, paginationPrefix, isPopup, pagedList.PageSize));
                    }
                }

                if (pagedList.HasNextPage)
                {
                    sb.Append(CreatePageLink(helper, pagedList.PageNumber + 1, ">", listPrefix, paginationPrefix, isPopup, pagedList.PageSize));
                    sb.Append(CreatePageLink(helper, pagedList.TotalPages, ">|", listPrefix, paginationPrefix, isPopup, pagedList.PageSize));
                }

                sb.Append("</span>");
            }

            if (!isTop)
            {
                sb.AppendFormat("<p>{0} ", helper.Resource("Core, Display"));

                // TODO :: buscar otra forma de rellenar el SelectList sin que sea necesario hacer un diccionario
                // new SelectList(new[] {10, 20, 30, 50, 100}, pagedList.PageSize) -> esto no funciona en IE8, no pinta los values en el select

                var dict = new Dictionary<int, int>();

                if (entityName.ToLower() != "carpetas" && entityName.ToLower() != "expedientes")
                {
                    dict = GetPaginationSizes();
                }
                else
                {
                    dict = GetFoldersPaginationSizes();
                }

                var queryString = CreateQueryString(request.QueryString, paginationPrefix).Replace("&amp;", "&");

                if (string.IsNullOrEmpty(queryString))
                {
                    queryString = CreateQueryString(request.Form, paginationPrefix);
                }

                var url = isPopup ? string.Format("{0}?{5}{1}={2}&{5}{3}='+value+'{4}", filePath, PageQueryName, 1, PageSizeQueryName, queryString.Replace("&amp;", "&"), paginationPrefix) : string.Format("{0}?{5}{1}={2}&{5}{3}='+value+'{4}", filePath, PageQueryName, 1, PageSizeQueryName, CreateQueryString(request.QueryString, paginationPrefix).Replace("&amp;", "&"), paginationPrefix);
                
                sb.Append(
                    helper.DropDownList(
                        "DwlPager",
                        new SelectList(dict, "key", "value", pagedList.PageSize),                    
                        new { onchange = string.Format("$('#pageSize').val($('#DwlPager').val());pagination('{0}','{1}');", url, listPrefix) }));

                sb.AppendFormat(" {0}</p>", helper.Resource("Core, PerPage"));

                scriptSb.AppendFormat("function Change{0}PageSize(value)", listPrefix);

                scriptSb.Append("{");
                scriptSb.AppendFormat(
                    "location.href='{0}?{1}={2}&{5}{3}='+value+'{4}';",
                    filePath,
                    PageQueryName,
                    1,
                    PageSizeQueryName,
                    queryString.Replace("&amp;", "&"),
                    listPrefix);

                scriptSb.Append("}");

                scriptContainer.Add(scriptSb.ToString());
            }

            sb.Append("</div>");

            return MvcHtmlString.Create(sb.ToString());
        }

        private static Dictionary<int, int> GetPaginationSizes()
        {
            var paginationSizes = GlobalSettings.Current.PaginationSizes;

            var dict = new Dictionary<int, int>();

            try
            {
                if (paginationSizes == null || paginationSizes.Length == 0)
                {
                    dict = new Dictionary<int, int> { { 10, 10 }, { 20, 20 }, { 50, 50 }, { 100, 100 } };
                }
                else
                {
                    foreach (var paginationSize in paginationSizes)
                    {
                        dict.Add(int.Parse(paginationSize), int.Parse(paginationSize));
                    }
                }
            }
            catch (Exception)
            {
                dict = new Dictionary<int, int> { { 10, 10 }, { 20, 20 }, { 50, 50 }, { 100, 100 } };
            }

            return dict;
        }

        private static Dictionary<int, int> GetFoldersPaginationSizes()
        {
            var paginationSizes = GlobalSettings.Current.FoldersPaginationSizes;

            var dict = new Dictionary<int, int>();

            try
            {
                if (paginationSizes == null || paginationSizes.Length == 0)
                {
                    dict = new Dictionary<int, int> { { 10, 10 }, { 20, 20 }, { 50, 50 }, { 100, 100 } };
                }
                else
                {
                    foreach (var paginationSize in paginationSizes)
                    {
                        dict.Add(int.Parse(paginationSize), int.Parse(paginationSize));
                    }
                }
            }
            catch (Exception)
            {
                dict = new Dictionary<int, int> { { 10, 10 }, { 20, 20 }, { 50, 50 }, { 100, 100 } };
            }

            return dict;
        }

        public static string NumericPager(this HtmlHelper helper, IPagination pagination)
        {
            return NumericPager(helper, pagination, string.Empty,false);
        }

        public static string NumericPager(this HtmlHelper helper, IPagination pagination, string prefix, bool isPopup)
        {
            return NumericPager(helper, pagination, string.Empty, string.Empty, false);
        }


        public static string NumericPager(this HtmlHelper helper, IPagination pagination, string listPrefix, string paginationPrefix, bool isPopup)
        {
            ////string link = LinkBuilder.BuildUrlFromExpression(helper.ViewContext, action);

            var sb = new StringBuilder();

            sb.AppendFormat(
                "{0} de {1}",
                string.Format("{0}-{1}", pagination.FirstItem, pagination.LastItem),
                pagination.TotalItems);

            sb.Append("&nbsp;&nbsp;");

            if (pagination.HasPreviousPage)
            {
                sb.Append(CreatePageLink(helper, pagination.PageNumber - 1, "< Anterior",listPrefix, paginationPrefix, isPopup, pagination.PageSize));
            }
            else
            {
                sb.Append("< Anterior");
            }

            sb.Append("&nbsp;&nbsp;");

            var isFirst = true;

            for (int i = 1; i <= pagination.TotalPages; i++)
            {
                if (!isFirst)
                {
                    sb.Append(" | ");
                }

                if (pagination.PageNumber != i)
                {
                    sb.AppendFormat(CreatePageLink(helper, i, i.ToString(), listPrefix, paginationPrefix, isPopup, pagination.PageSize));
                }
                else
                {
                    sb.AppendFormat("<b>{0}</b>", i);
                }

                isFirst = false;
            }

            sb.Append("&nbsp;&nbsp;");

            if (pagination.HasNextPage)
            {
                sb.Append(CreatePageLink(helper, pagination.PageNumber + 1, "Siguiente >", listPrefix, paginationPrefix, isPopup, pagination.PageSize));
            }
            else
            {
                sb.Append("Siguiente >");
            }

            return sb.ToString();
        }

        /// <summary>
        /// Basado en http://blog.wekeroad.com/blog/asp-net-mvc-avoiding-tag-soup/
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="urlFormat"></param>
        /// <param name="currentPage">Página actual</param>
        /// <param name="pageSize">Tamaño del paginador</param>
        /// <param name="recordCount">Total de elementos</param>
        /// <returns></returns>
        public static string NumericPager(this HtmlHelper helper, string urlFormat, int currentPage, int pageSize, int recordCount)
        {
            const string linkFormat = "<a href=\"{0}\">{1}</a>";
            var isFirst = true;

            var sb = new StringBuilder();

            int totalPages = recordCount / pageSize;

            if ((recordCount % pageSize) > 0)
            {
                totalPages++;
            }

            int firstRecord = ((currentPage - 1) * pageSize) + 1;
            int lastRecord = (currentPage == totalPages) ? recordCount : (firstRecord + pageSize - 1);

            sb.AppendFormat("{0} de {1}", string.Format("{0}-{1}", firstRecord, lastRecord), recordCount);

            sb.Append("&nbsp;&nbsp;");

            if (currentPage == 1)
            {
                sb.Append("< Anterior");
            }
            else
            {
                sb.Append(helper.RouteLink("< Anterior", new { page = 1, pageSize = pageSize }, null));
            }

            sb.Append("&nbsp;&nbsp;");

            for (int i = 1; i < totalPages + 1; i++)
            {
                if (!isFirst)
                {
                    sb.Append(" | ");
                }

                string pageLink = i.ToString();

                if (currentPage != i)
                {
                    sb.AppendFormat(linkFormat, string.Format(urlFormat, i, pageSize), pageLink);
                }
                else
                {
                    sb.AppendFormat("<b>{0}</b>", pageLink);
                }

                isFirst = false;
            }

            sb.Append("&nbsp;&nbsp;");

            if (currentPage == totalPages)
            {
                sb.Append("Siguiente >");
            }
            else
            {
                sb.Append(helper.RouteLink("Siguiente >", new { page = totalPages, pageSize = pageSize }, null));
            }

            return sb.ToString();
        }

        private static string PageLink(HtmlHelper helper, int pageNumber, int i, string listPrefix, string paginationPrefix, bool isPopup, int pageSize)
        {
            return i == pageNumber ? string.Format("<b>{0}</b>", pageNumber) : CreatePageLink(helper, i, i.ToString(), listPrefix, paginationPrefix, isPopup, pageSize);
        }

        private static string CreatePageLink(HtmlHelper helper, int pageNumber, string text, string listPrefix, string paginationPrefix, bool isPopup, int pageSize)
        {
            HttpContextBase context = helper.ViewContext.HttpContext;
            
            string queryString = CreateQueryString(context.Request.QueryString, paginationPrefix);
            string filePath = context.Request.FilePath;
            if (filePath.Contains("#"))
            {
                filePath = filePath.Replace("#", "%23");
            }

            if (isPopup)
            {
                if (string.IsNullOrEmpty(queryString))
                {
                    queryString = CreateQueryString(context.Request.Form, paginationPrefix);
                }

                return string.Format(
                "<a href=\"#\" onclick=\"pageNumber(\'{0}?{5}{1}={2}{3}&{5}{7}={6}\',\'{8}\',event)\" class=\"prefixListContent_{8}\">{4}</a>",
                new object[] { filePath, PageQueryName, pageNumber, queryString, text, paginationPrefix, pageSize, PageSizeQueryName, listPrefix});

            }

            return string.Format(
                "<a href=\"#\" onclick=\"pageNumber(\'{0}?{5}{1}={2}{3}&{5}{7}={6}\',\'{8}\',event)\" class=\"prefixListContent_{8}\">{4}</a>",
                new object[] { filePath, PageQueryName, pageNumber, queryString, text, paginationPrefix, pageSize, PageSizeQueryName, listPrefix});
        }

        private static string CreateQueryString(NameValueCollection values, string prefix)
        {
            var builder = new StringBuilder();

            foreach (string key in values.Keys)
            {
                // Don't re-add any existing 'page' variable to the querystring - this will be handled in CreatePageLink.
                if (key == string.Format("{0}page", prefix) || key == string.Format("{0}pageSize", prefix) || key=="page" || key=="pageSize")
                {
                    continue;
                }

                foreach (var value in values.GetValues(key))
                {
                    builder.AppendFormat("&amp;{0}={1}", key, HttpUtility.UrlEncode(value));
                }
            }

            return builder.ToString();
        }
    }
}