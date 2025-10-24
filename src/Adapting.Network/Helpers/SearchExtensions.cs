using Adapting.Core.Web.Helpers;

namespace Adapting.Network.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Common.Util;
    using System.Linq;
    using System.Web;
    using Core.Membership;
    using Core.Search;
    using Microsoft.Practices.ServiceLocation;

    public static class SearchExtensions
    {
        public static string DrawOperators(this HtmlHelper helper,string name, object criteria)
        {
            var operators = new Dictionary<string, string>();

            if (name != "Metadata")
            {
                var propertyType = criteria.GetType();

                if (propertyType == typeof (DateTime))
                {
                    operators = new Dictionary<string, string>()
                                    {{"eq", "igual a"}, {"noteq", "diferente a"}, {"range", "entre"}};
                }

                if (propertyType == typeof (string))
                {
                    operators = new Dictionary<string, string>()
                                    {{"eq", "igual a"}, {"noteq", "diferente a"}, {"prefix", "contiene la/s palabra/s"}};

                }

            }

            return helper.DropDownList("operator_" + name, new SelectList(operators, "Key", "Value")).ToString();
        }

        public static string GetQueryStringParams(this HtmlHelper helper)
        {
            return helper.ViewContext.HttpContext.Request.QueryString.ToString().Sanitize();
        }

        public static bool CanEditSavedSearch(SavedSearch savedSearch)
        {
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            var currentUser = HttpContext.Current.User;
            var hasUserAllAccess = authorizationService.IsAllAccessUser(currentUser);
            var canEdit = savedSearch.User.UserName == currentUser.Identity.Name ||
                          savedSearch.EditRoles.Any(
                              role =>
                              role.Code == Role.All || role.Code == Role.Registered ||
                              HttpContext.Current.User.IsInRole(role.Code));
            return hasUserAllAccess || canEdit;
        }

        public static string GetExportListAsResultBaseUrl(this HtmlHelper helper)
        {
            return BaseUrlHelper.GetBaseUrl(HttpContext.Current);
        }
    }
}
