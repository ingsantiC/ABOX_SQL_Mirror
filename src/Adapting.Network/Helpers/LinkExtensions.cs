namespace Adapting.Network.Web.Helpers
{
    using System;
    using System.Collections.Specialized;
    using System.Linq.Expressions;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using MvcContrib.UI.Grid;

    /// <summary>
    /// Obtenidas de http://fknet.wordpress.com/2009/03/06/ordering-in-the-mvccontrib-grid/
    /// </summary>
    public static class LinkExtensions
    {
        #region Ordering

        public static string UrlParameterOrderBy = "OrderBy";

        /// <summary>
        /// Orderables the header.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="html">The HTML.</param>
        /// <param name="headerExpr">The header expr.</param>
        /// <returns></returns>
        public static string OrderbyLink<T>(this HtmlHelper html, Expression<Func<T, string>> headerExpr) where T : class
        {
            var expression = ColumnBuilder<T>.GetMemberExpression(headerExpr);
            var headerText = expression.Member.Name;

            return OrderbyLink(html, headerText, headerText, string.Empty);
        }

        /// <summary>
        /// Orderables the header.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="html">The HTML.</param>
        /// <param name="headerText">The header text.</param>
        /// <param name="headerExpr">The header expr.</param>
        /// <returns></returns>
        public static string OrderbyLink<T>(this HtmlHelper html, string headerText, Expression<Func<T, string>> headerExpr) where T : class
        {
            var expression = ColumnBuilder<T>.GetMemberExpression(headerExpr);
            var orderByColumn = expression == null ? string.Empty : expression.Member.Name;

            return OrderbyLink(html, headerText, orderByColumn, string.Empty);
        }

        /// <summary>
        /// Orderables the header.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="html"></param>
        /// <param name="headerText"></param>
        /// <param name="headerExpr"></param>
        /// <param name="prefix"></param>
        /// <returns></returns>
        public static string OrderbyLink<T>(this HtmlHelper html, string headerText, Expression<Func<T, string>> headerExpr, string prefix) where T : class
        {
            var expression = ColumnBuilder<T>.GetMemberExpression(headerExpr);
            var orderByColumn = expression.Member.Name;

            return OrderbyLink(html, headerText, orderByColumn, prefix);
        }

        /// <summary>
        /// Orderables the header.
        /// </summary>
        /// <param name="html">The HTML.</param>
        /// <param name="headerText">The header text.</param>
        /// <returns></returns>
        public static string OrderbyLink(this HtmlHelper html, string headerText)
        {
            return OrderbyLink(html, headerText, headerText, string.Empty);
        }

        /// <summary>
        /// Orderables the header.
        /// </summary>
        /// <param name="html"></param>
        /// <param name="headerText"></param>
        /// <param name="orderByColumn"></param>
        /// <returns></returns>
        public static string OrderbyLink(this HtmlHelper html, string headerText, string orderByColumn)
        {
            return OrderbyLink(html, headerText, orderByColumn, string.Empty);
        }

        /// <summary>
        /// Orderables the header.
        /// </summary>
        /// <param name="html">The HTML.</param>
        /// <param name="headerText">The header text.</param>
        /// <param name="orderByColumn">The order by.</param>
        /// <param name="prefix"></param>
        /// <returns></returns>
        public static string OrderbyLink(this HtmlHelper html, string headerText, string orderByColumn, string prefix)
        {
            if (orderByColumn.IsNullOrEmpty())
            {
                return headerText;
            }

            bool asc = true;

            string currentOrderBy = html.ViewContext.HttpContext.Request["{0}{1}".FormatWith(prefix, UrlParameterOrderBy)];

            if (currentOrderBy.Is())
            {
                string[] orderByPair = currentOrderBy.Split(',');
                string currentOrderByProperty = orderByPair[0];
                string currentOrderByDirection = orderByPair[1];
                asc = currentOrderByDirection == "true";

                if (currentOrderByProperty == orderByColumn)
                {
                    headerText = "{0}{1}".FormatWith(headerText, asc.IsTrue() ? "▲" : "▼");
                }
            }
            return LinkExtensions.ActionLinkFromCurrentContext(
                html.ViewContext.HttpContext,
                headerText,
                "{0}{1}".FormatWith(prefix, UrlParameterOrderBy),
                "{0},{1}".FormatWith(orderByColumn, asc.IsFalse() ? "true" : "false"));
        }

        #endregion

        #region LinkExtensions

        /// <summary>
        /// Creates an anchor from the current URL replacing/adding a parameter with its value
        /// </summary>
        /// <param name="context">Contexto actual de la solicitud.</param>
        /// <param name="text">The text.</param>
        /// <param name="paramName">Name of the param.</param>
        /// <param name="paramValue">The param value.</param>
        /// <returns>Un enlace creado a partid de la URL actual.</returns>
        public static string LinkFromCurrentContext(HttpContextBase context, object text, string paramName, object paramValue)
        {
            var builder = new TagBuilder("a");

            string url = UpdateCurrentUrl(context, paramName, paramValue);

            builder.Attributes.Add("href", url);
            builder.InnerHtml = text.Is() ? text.ToString() : string.Empty;

            return builder.ToString();
        }

        /// <summary>
        /// Actions the link from current context.
        /// </summary>
        /// <param name="context">Contexto actual de la solicitud.</param>
        /// <param name="text">The text.</param>
        /// <param name="paramName">Name of the param.</param>
        /// <param name="paramValue">The param value.</param>
        /// <returns></returns>
        public static string ActionLinkFromCurrentContext(HttpContextBase context, object text, string paramName, object paramValue)
        {
            return LinkFromCurrentContext(context, text, paramName, paramValue);
        }

        /// <summary>
        /// Updates the current URL.
        /// </summary>
        /// <param name="context">Contexto actual de la solicitud.</param>
        /// <param name="paramName">Name of the param.</param>
        /// <param name="paramValue">The param value.</param>
        /// <returns>Url generada a partir del contexto actual.</returns>
        public static string UpdateCurrentUrl(HttpContextBase context, string paramName, object paramValue)
        {
            string queryString = CreateQueryString(context.Request.QueryString, paramName);
            string filePath = context.Request.FilePath;

            return string.Format("{0}?{1}={2}{3}", filePath, paramName, paramValue, queryString);
        }


        private static string CreateQueryString(NameValueCollection values, string paramToExclude)
        {
            var builder = new StringBuilder();

            foreach (string key in values.Keys)
            {
                if (key == paramToExclude) //Don't re-add any existing 'page' variable to the querystring - this will be handled in CreatePageLink.
                {
                    continue;
                }

                foreach (var value in values.GetValues(key))
                {
                    builder.AppendFormat("&{0}={1}", key, HttpUtility.UrlEncode(value));
                }
            }

            return builder.ToString();
        }

        #endregion

        #region Other Extensions

        private static string FormatWith(this string value, params object[] args)
        {
            return string.Format(value, args);
        }

        private static bool Is(this object value)
        {
            return value != null;
        }

        public static bool IsTrue(this bool value)
        {
            return value;
        }

        public static bool IsFalse(this bool value)
        {
            return !value;
        }

        public static bool IsNullOrEmpty(this string value)
        {
            return string.IsNullOrEmpty(value);
        }

        #endregion
    }


}
