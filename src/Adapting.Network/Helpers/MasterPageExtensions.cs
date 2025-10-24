using Adapting.Network.Utils;

namespace Adapting.Network.Web.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using System.Web.Routing;

    using Adapting.Core.Membership;

    using Common.Exceptions;
    using Core.Portal;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Core.Web.Controllers;
    using Core.Web.Helpers;
    using Microsoft.Practices.ServiceLocation;
    using Microsoft.Web.Mvc;
    using MvcContrib.UI.Html;
    using Common.Util;
    using Network.Helpers;
    using Network.Models.Portal;
    using Scheduler;
    using Adapting.Core.Contents;
    using Adapting.Core.Interfaces;
    using System.Configuration;
    using Adapting.Network.Services;
    using Adapting.Core.TempData;

    public static class MasterPageExtensions
    {

        private static IContentService contentService;
        private static IContentService ContentService { get { return contentService ?? (contentService = ServiceLocator.Current.GetInstance<IContentService>()); } }

        private static IUserService _userService;
        private static IUserService userService
        {
            get { return _userService ?? (_userService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }

        private static ITemporalDataService _tempDataService;

        private static ITemporalDataService TempDataService
        {
            get
            {
                if (_tempDataService != null)
                    return _tempDataService;
                return _tempDataService = ServiceLocator.Current.GetInstance<ITemporalDataService>();

            }
        }
        public static string PageTitle(this HtmlHelper helper)
        {
            var sb = new StringBuilder();

            var model = helper.ViewContext.Controller.ViewData.Model as BaseViewModel;

            if (model != null)
            {
                if (!string.IsNullOrWhiteSpace(model.PageInfo.Header))
                    sb.AppendFormat("<h1>{0}</h1>\n", model.PageInfo.Header);
                if (!string.IsNullOrWhiteSpace(model.PageInfo.SubHeader))
                    sb.AppendFormat("<h2>{0}</h2>\n", model.PageInfo.SubHeader);
            }
            //else
            //{
            //    throw new NullReferenceException("El controlador no contiene un ViewModel.");
            //}

            return sb.ToString();
        }

        public static MvcHtmlString SubPageTitle(this HtmlHelper helper)
        {
            var sb = new StringBuilder();

            var model = helper.ViewContext.Controller.ViewData.Model as BaseViewModel;
            var entity = helper.ViewContext.Controller.ValueProvider.GetValue("Controller").AttemptedValue;

            if (model != null)
            {
                if (entity.Contains("Documents") || entity.Contains("Document") || entity.Contains("CaseFolder") || entity.Contains("CaseFolders"))
                {
                    sb.Append(helper.Resource(string.Format("Document, {0}", entity)));
                }
                else
                {
                    sb.Append(helper.Resource(string.Format("Core, {0}", entity)));
                }

            }

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString AdminPageTitle(this HtmlHelper helper)
        {
            string joinedText = ": ";
            var sb = new StringBuilder();

            var model = helper.ViewContext.Controller.ViewData.Model as BaseViewModel;

            if (model != null)
            {
                var controller = helper.ViewContext.Controller;

                if (typeof(CommonController).IsAssignableFrom(controller.GetType()))
                {
                    var actionName = controller.ValueProvider.GetValue("Action");

                    if (actionName != null)
                    {
                        var action = actionName.AttemptedValue;
                        if (action == "Show" || action == "Edit" || action == "Save")
                        {
                            if (action == "Save")
                            {
                                action = "Edit";
                            }

                            joinedText = string.Format(": {0} ", helper.Resource(string.Format("Core, {0}", action)));
                        }

                    }
                }

                sb.Append("<h1>");
                sb.Append(string.Join(joinedText, model.PageInfo.GetTitleElements()));
                sb.Append("</h1>");
            }

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString BreadCrumb(this HtmlHelper helper)
        {
            var sb = new StringBuilder();
            var model = helper.ViewContext.Controller.ViewData.Model as BaseViewModel;

            if (model != null && model.PageInfo != null)
            {
                var links = from s in model.PageInfo.GetBreadCrumbElements()
                            select GetLinkForActionLink(helper, s);

                sb.Append(Uri.UnescapeDataString(string.Join(" &raquo; ", links.ToArray())));
            }

            return new MvcHtmlString(sb.ToString());
        }

        public static string ShowVersion(this HtmlHelper helper)
        {
            if (GlobalSettings.Current.ShowVersion)
            {
                var version = string.Format("v{0}", helper.ViewContext.HttpContext.Application["version"]);
                var date = (DateTime)helper.ViewContext.HttpContext.Application["buildDate"];
                return string.Format("{0} ({1})", version, date.ToShortDateString());
            }

            return string.Empty;
        }

        /// <summary>
        /// Muestra una pestaña por cada menu del site view actual
        /// </summary>
        /// <param name="helper">El helper actual</param>
        /// <param name="urlHelper"></param>
        /// <returns>El listado de pestañas</returns>
        public static MvcHtmlString ModuleTabs(this HtmlHelper helper, UrlHelper urlHelper)
        {
            var sb = new StringBuilder();

            var siteView = helper.ViewContext.HttpContext.Items[HttpContextKeys.SiteView] as SiteView
                ?? SiteViewHelpers.GetSiteViewFromUrl(helper.ViewContext.HttpContext);

            if (siteView == null)
            {
                throw new NullReferenceException("No se ha encontrado el SiteView.");
            }

            var settings = CoreSettings.Current;

            var menuCode = settings.MenuCode;

            sb.Append("<ul id=\"ModuleTabs\">");

            foreach (var menu in siteView.Menus.OrderBy(m => m.Position))
            {
                // Comprobamos si el usuario actual tiene permiso para ver el menú
                if (!HttpContext.Current.User.IsInRole(Role.SuperUser)
                    && !HttpContext.Current.User.IsInRole(Role.Partner)
                    && !menu.ViewRoles.Any(x => x.Code == Role.All)
                    && !menu.ViewRoles.Any(role => HttpContext.Current.User.IsInRole(role.Code))
                    ) continue;

                var itemClass = menuCode == menu.Code ? "liactivo" : string.Empty;

                sb.Append("<li class=\"" + itemClass + "\" id=\"li" + menu.Code + "\">");

                var linkType = MenuHelpers.GetMenuLinkType(menu);

                switch (linkType)
                {
                    case LinkType.WebPage:

                        // Pintamos si tiene ruta amigable
                        var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

                        var friendlyRoutes = siteService.GetFriendlyRoutes(menu.StaticContent);

                        var route =
                            friendlyRoutes.SingleOrDefault(x => x.Culture == Thread.CurrentThread.CurrentUICulture.Name);

                        if (route != null)
                        {
                            var url = PathHelpers.GenerateClientUrl(
                                helper.ViewContext.HttpContext,
                                string.Format("~/{0}/{1}", NetworkRoutes.FriendlyPrefix, route.Url));

                            url = string.Format("{0}?menucode={1}", url, menu.Code);

                            // Pintamos link del render
                            sb.AppendFormat("<div id=\"{0}\">", menu.Code);

                            sb.Append(
                                helper.TooltipLink(
                                    menu.Code, menu.Name.SingleString, url, string.Empty, 1000, string.Empty, menu.Code));

                            break;
                        }

                        // Pintamos link del render
                        sb.AppendFormat("<div id=\"{0}\">", menu.Code);

                        var dictionary = new Dictionary<string, object> { { "area", "News" }, { "Id", menu.StaticContent.Code }, { "menuCode", menu.Code } };

                        var routeValues = new RouteValueDictionary(dictionary);

                        sb.Append(
                            helper.TooltipLink(
                                urlHelper,
                                menu.Code,
                                menu.Name.SingleString,
                                1000,
                                "Render",
                                "WebPages",
                                routeValues,
                                menu.Code,
                                menu.DefaultRouteTarget));

                        sb.Append("</div>");

                        break;

                    case LinkType.External:
                        var defaultUrlExternal = menu.DefaultRoute;
                        if (defaultUrlExternal.Contains('#'))
                        {
                            var user = userService.GetUser(HttpContext.Current.User.Identity.Name);

                            if (user != null && user.Content.FieldValues != null && user.Content.FieldValues.Any())
                            {
                                foreach (var defaulrRoute in defaultUrlExternal.Split('#'))
                                {
                                    foreach (var field in user.Content.FieldValues)
                                    {
                                        if (field.Field.Code == defaulrRoute)
                                        {
                                            defaultUrlExternal = defaultUrlExternal.Replace("#" + defaulrRoute + "#", field.Value);
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                        var externalRoutes = defaultUrlExternal.Split('?');
                        var externalParam = "menuCode=" + menu.Code;

                        if (externalRoutes.Length > 1)
                        {
                            externalParam += "&" + externalRoutes[1];
                        }

                        sb.Append(
                            helper.TooltipLink(
                                menu.Code,
                                menu.Name.SingleString,
                                externalRoutes[0],
                                "?" + externalParam,
                                1000,
                                menu.DefaultRouteTarget,
                                menu.Code));

                        break;

                    case LinkType.Internal:
                        var defaultUrlInternal = menu.DefaultRoute;
                        if (defaultUrlInternal.Contains('#'))
                        {
                            var user = userService.GetUser(HttpContext.Current.User.Identity.Name);

                            if (user != null && user.Content.FieldValues != null && user.Content.FieldValues.Any())
                            {
                                foreach (var defaulrRoute in defaultUrlInternal.Split('#'))
                                {
                                    foreach (var field in user.Content.FieldValues)
                                    {
                                        if (field.Field.Code == defaulrRoute)
                                        {
                                            defaultUrlInternal = defaultUrlInternal.Replace("#" + defaulrRoute + "#", field.Value);
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                        var routes = defaultUrlInternal.Split('?');
                        var param = "menuCode=" + menu.Code;

                        if (routes.Length > 1)
                        {
                            param += "&" + routes[1];
                        }

                        var routeParameters = StringExtensions.SplitParams(param);
                        var controllerName = routes[0].Split('/')[0];
                        var actionName = routes[0].Split('/')[1];

                        if (!string.IsNullOrEmpty(menu.ModuleName))
                        {
                            routeParameters.Add("area", menu.ModuleName);
                        }

                        sb.Append(
                            helper.TooltipLink(
                                urlHelper,
                                menu.Code,
                                menu.Name.SingleString,
                                1000,
                                actionName,
                                controllerName,
                                routeParameters,
                                menu.Code,
                                menu.DefaultRouteTarget));

                        break;

                    case LinkType.NoContent:

                        var urlNoContentMenu = menu.SiteView.DefaultRoute.Split('?');
                        var urlNoContentMenuParams = string.Format("menuCode={0}", menu.Code);

                        if (urlNoContentMenu.Length > 1)
                        {
                            urlNoContentMenuParams += "&" + urlNoContentMenu[1];
                        }

                        var urlNoContentMenuParts = urlNoContentMenu[0].Split('/');

                        var module = menu.ModuleName;
                        var controller = urlNoContentMenuParts[0];
                        var action = urlNoContentMenuParts[1];

                        if (urlNoContentMenuParts.Length == 3)
                        {
                            module = urlNoContentMenuParts[0];
                            controller = urlNoContentMenuParts[1];
                            action = urlNoContentMenuParts[2];
                        }

                        var routeParams = StringExtensions.SplitParams(urlNoContentMenuParams);

                        routeParams.Add("area", module);

                        sb.Append(
                           helper.TooltipLink(
                               urlHelper,
                               menu.Code,
                               menu.Name.SingleString,
                               1000,
                               action,
                               controller,
                               routeParams,
                               menu.Code,
                               menu.DefaultRouteTarget));

                        break;
                }

                sb.Append("</li>");
            }

            sb.Append("</ul>");
            return new MvcHtmlString(sb.ToString());
        }

        /// <summary>
        /// Muestra una pestaña por cada menu del site view actual
        /// </summary>
        /// <param name="helper">El helper actual</param>
        /// <param name="urlHelper"></param>
        /// <returns>El listado de pestañas</returns>
        public static MvcHtmlString ModuleTabsSyncfusion(this HtmlHelper helper, UrlHelper urlHelper)
        {
          
            var key = GetUserKey(helper.ViewContext.HttpContext.User.Identity.Name);
            var username = string.Format("{0}_{1}", helper.ViewContext.HttpContext.User.Identity.Name, TemporalDatasUtils.Sessions.CurrentSiteView.Get().Domain);
            var tempResult = TempDataService.FindAllTemporalDatas().Where(x => x.Code.ToLower().StartsWith(key.ToLower()) && x.Username.ToLower() == username.ToLower());
            if (tempResult.Any())
            {
                var cacheMenu = TemporalDatasUtils.Sessions.MenuSession.Get(helper.ViewContext.HttpContext.User.Identity.Name);

                if (!cacheMenu.IsNullOrEmpty()) return new MvcHtmlString(cacheMenu);
            }
            

            var sb = new StringBuilder();

            var siteView = helper.ViewContext.HttpContext.Items[HttpContextKeys.SiteView] as SiteView
                ?? SiteViewHelpers.GetSiteViewFromUrl(helper.ViewContext.HttpContext);

            if (siteView == null)
            {
                throw new NullReferenceException("No se ha encontrado el SiteView.");
            }

            var settings = CoreSettings.Current;

            var menuCode = settings.MenuCode;

            sb.Append("<ul id=\"ModuleTabs\" style=\"position: absolute;\">");

            foreach (var menu in siteView.Menus.OrderBy(m => m.Position))
            {
                // Comprobamos si el usuario actual tiene permiso para ver el menú
                if (!HttpContext.Current.User.IsInRole(Role.SuperUser)
                    && !HttpContext.Current.User.IsInRole(Role.Partner)
                    && !menu.ViewRoles.Any(x => x.Code == Role.All)
                    && !menu.ViewRoles.Any(role => HttpContext.Current.User.IsInRole(role.Code))
                    ) continue;

                //var itemClass = menuCode == menu.Code ? "liactivotemp" : string.Empty;

                sb.Append("<li id=\"li" + menu.Code + "\">");

                var linkType = MenuHelpers.GetMenuLinkType(menu);

                switch (linkType)
                {
                    case LinkType.WebPage:

                        // Pintamos si tiene ruta amigable
                        var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

                        var friendlyRoutes = siteService.GetFriendlyRoutes(menu.StaticContent);

                        var route =
                            friendlyRoutes.SingleOrDefault(x => x.Culture == Thread.CurrentThread.CurrentUICulture.Name);

                        if (route != null)
                        {
                            var url = PathHelpers.GenerateClientUrl(
                                helper.ViewContext.HttpContext,
                                string.Format("~/{0}/{1}", NetworkRoutes.FriendlyPrefix, route.Url));

                            url = string.Format("{0}?menucode={1}", url, menu.Code);

                            sb.Append(
                                helper.TooltipLink(
                                    menu.Code, menu.Name.SingleString, url, string.Empty, 1000, string.Empty, menu.Code, false));

                            break;
                        }                        

                        var dictionary = new Dictionary<string, object> { { "area", "News" }, { "Id", menu.StaticContent.Code }, { "menuCode", menu.Code } };

                        var routeValues = new RouteValueDictionary(dictionary);

                        sb.Append(
                            helper.TooltipLink(
                                urlHelper,
                                menu.Code,
                                menu.Name.SingleString,
                                1000,
                                "Render",
                                "WebPages",
                                routeValues,
                                menu.Code,
                                menu.DefaultRouteTarget, false));

                        break;

                    case LinkType.External:
                        var defaultUrlExternal = menu.DefaultRoute;
                        if (defaultUrlExternal.Contains('#'))
                        {
                            var user = userService.GetUser(HttpContext.Current.User.Identity.Name);

                            if (user != null && user.Content.FieldValues != null && user.Content.FieldValues.Any())
                            {
                                foreach (var defaulrRoute in defaultUrlExternal.Split('#'))
                                {
                                    foreach (var field in user.Content.FieldValues)
                                    {
                                        if (field.Field.Code == defaulrRoute)
                                        {
                                            defaultUrlExternal = defaultUrlExternal.Replace("#" + defaulrRoute + "#", field.Value);
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                        var externalRoutes = defaultUrlExternal.Split('?');
                        var externalParam = "menuCode=" + menu.Code;

                        if (externalRoutes.Length > 1)
                        {
                            externalParam += "&" + externalRoutes[1];
                        }

                        sb.Append(
                            helper.TooltipLink(
                                menu.Code,
                                menu.Name.SingleString,
                                externalRoutes[0],
                                "?" + externalParam,
                                1000,
                                menu.DefaultRouteTarget,
                                menu.Code, false));

                        break;

                    case LinkType.Internal:
                        var defaultUrlInternal = menu.DefaultRoute;
                        if (defaultUrlInternal.Contains('#'))
                        {
                            var user = userService.GetUser(HttpContext.Current.User.Identity.Name);

                            if (user != null && user.Content.FieldValues != null && user.Content.FieldValues.Any())
                            {
                                foreach (var defaulrRoute in defaultUrlInternal.Split('#'))
                                {
                                    foreach (var field in user.Content.FieldValues)
                                    {
                                        if (field.Field.Code == defaulrRoute)
                                        {
                                            defaultUrlInternal = defaultUrlInternal.Replace("#" + defaulrRoute + "#", field.Value);
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                        var routes = defaultUrlInternal.Split('?');
                        var param = "menuCode=" + menu.Code;

                        if (routes.Length > 1)
                        {
                            param += "&" + routes[1];
                        }

                        var routeParameters = StringExtensions.SplitParams(param);
                        var controllerName = routes[0].Split('/')[0];
                        var actionName = routes[0].Split('/')[1];

                        if (!string.IsNullOrEmpty(menu.ModuleName))
                        {
                            routeParameters.Add("area", menu.ModuleName);
                        }

                        sb.Append(
                            helper.TooltipLink(
                                urlHelper,
                                menu.Code,
                                menu.Name.SingleString,
                                1000,
                                actionName,
                                controllerName,
                                routeParameters,
                                menu.Code,
                                menu.DefaultRouteTarget, false));

                        break;

                    case LinkType.NoContent:

                        var urlNoContentMenu = menu.SiteView.DefaultRoute.Split('?');
                        var urlNoContentMenuParams = string.Format("menuCode={0}", menu.Code);

                        if (urlNoContentMenu.Length > 1)
                        {
                            urlNoContentMenuParams += "&" + urlNoContentMenu[1];
                        }

                        var urlNoContentMenuParts = urlNoContentMenu[0].Split('/');

                        var module = menu.ModuleName;
                        var controller = urlNoContentMenuParts[0];
                        var action = urlNoContentMenuParts[1];

                        if (urlNoContentMenuParts.Length == 3)
                        {
                            module = urlNoContentMenuParts[0];
                            controller = urlNoContentMenuParts[1];
                            action = urlNoContentMenuParts[2];
                        }

                        var routeParams = StringExtensions.SplitParams(urlNoContentMenuParams);

                        routeParams.Add("area", module);

                        sb.Append(
                           helper.TooltipLink(
                               urlHelper,
                               menu.Code,
                               menu.Name.SingleString,
                               1000,
                               action,
                               controller,
                               routeParams,
                               menu.Code,
                               menu.DefaultRouteTarget, false));

                        break;
                }

                #region SubMenus

                var result = helper.LeftMenuSyncfusion(menu.RootEntry, false);

                if (!string.IsNullOrEmpty(result))
                {
                    sb.Append("<ul>" + result + "</ul>");
                }

                #endregion

                sb.Append("</li>");
            }

            sb.Append("</ul>");
            sb = sb.Replace("setCookie('ProductConfig'", "setCookie('LastMenuClick'");
            TemporalDatasUtils.Sessions.MenuSession.Set(helper.ViewContext.HttpContext.User.Identity.Name, sb.ToString());
            return new MvcHtmlString(sb.ToString());
        }

        private static string GetUserKey(string username)
        {
            return string.Format("menu_{0}_{1}", username, GetUniquePath());
        }

        private static string GetUniquePath()
        {
            var url = System.Web.HttpContext.Current.Request.Url;
            var result = "";

            if (GlobalSettings.Current.SiteViewMode == SiteView.PathMode)
            {
                result = url.Segments[1].Replace("/", "");
            }
            else
            {
                result = url.AbsoluteUri.Split('.')[0];
            }
            return result;
        }

        public static MvcHtmlString DrawExternalReportBox(this HtmlHelper helper, string ExternalReport = "", string staticId = null)
        {
            const string title = "ExternalReport";
            var sb = new StringBuilder();
            StaticContent staticContent = null;
            var ConfiUrl = ConfigurationManager.AppSettings["ExternalReportUrl"];

            if (!string.IsNullOrEmpty(staticId))
            {
                staticContent = ContentService.GetContent(Guid.Parse(staticId));
            }

            sb.AppendFormat("<div class=\"Cacciones\"><span id=\"Cacciones-{0}\"><a id=\"Caccionesname-{0}\">{1}</a> {2}{3}</span>", title, helper.Resource("Core," + title), "", "");

            sb.Append("<ul>");
            ExternalReport= ExternalReport.TrimEnd(';');

          var externalReport = ExternalReport.Split(';');
            foreach (var item in externalReport)
            {
                sb.AppendFormat("<li class=\"{0}\" id=\"{1}\" {2}>", "", title, "");
        
                var externalReportString = new ExternalReportStringBuilder(item);
                sb.AppendFormat("<a target=\"_blank\" href= \"{2}/{0}\" title=\"{1}\"  >", externalReportString.URL_ID, externalReportString.ALT, ConfiUrl);

                sb.Append(externalReportString.NAME);
                sb.Append("</a>");

            }
            return MvcHtmlString.Create(sb.ToString()); ;

        }
        public static MvcHtmlString DrawRelatedActionBox(this HtmlHelper helper, IList<RelatedActionsGroup> relatedActionGroups, string staticId = null, bool block = false, string LockedBy = null)
        {
           
            var scripts = string.Empty;
            StaticContent staticContent = null;

            if (!string.IsNullOrEmpty(staticId))
                staticContent = ContentService.GetContent(Guid.Parse(staticId));

            var sb = new StringBuilder();
            
            if (relatedActionGroups != null)
            {
                foreach (var group in relatedActionGroups)
                {
                    var workflowTag = helper.Resource("Document, WorkflowBoxTitle").ToLower();
                    string elements = string.Empty;
                    string msg = string.Empty;
                    string style = string.Empty;

                    const string Acciones = "Acciones";
                    const string Administrar = "Administrar";

                    if (group.Title.Sanitize() == workflowTag)
                    {
                        if (staticContent != null)
                        {
                            var workfableContent_ = staticContent as IWorkflableContent;
                            var hasWorkflow = workfableContent_.EntityType.AssociatedWorkflow;
                            elements = hasWorkflow != null ? "display:block" : "display:none";
                        }
                    }
               
                    var user_ = userService.GetUser(HttpContext.Current.User.Identity.Name).UserName.ToString();
                    msg = user_ != LockedBy?.ToString() ? "Bloqueado por " + LockedBy?.ToString() + "" : "Usted esta bloqueando este documento";
                    style = user_ != LockedBy?.ToString() ? "pointer-events: none; opacity: 0.6;" : "";

                    var linkToShowDisabledTransitions = string.Empty;
                    var linkToHideDisabledTransitions = string.Empty;

                    if (relatedActionGroups.Count == 1 && group.Title.Sanitize() == Acciones.ToLower())
                    {
                        group.HasActionHidden = false;
                    }
                    else if (relatedActionGroups.Count > 1 && group.Title.Sanitize() == Acciones.ToLower())
                    {
                        group.HasActionHidden = true;
                    }

                    if ((group.Title.Sanitize() == workflowTag || group.HasActionHidden) && group.RelatedActions != null /*&& group.RelatedActions.Any(x => x.CssClass == "deshabilitada")*/)
                    {
                        if (group.Title.Sanitize() == workflowTag)
                        {
                            if (staticContent != null)
                            {
                                DateTime stateDate;
                                var workfableContent = staticContent as IWorkflableContent;
                       
                                stateDate = workfableContent.WorkflowStateDate;
                                var global = staticContent.GlobalDate;

                                if (global != null)
                                {
                                    var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
                                    scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/GlobalDate.js"));
                                    sb.Append("<script type=\"text/javascript\">" +
                                        "globaldate('" + global + "','" + stateDate.ToLocalTime().ToString() + "')" +
                                        "</script>");
                                    sb.Append("<div id=\"date\" style=\" background-color: #64FF37;text-align: center;padding-top: 5px;height: 25px;font-size: 15px;margin-bottom: 10px;\"></div>");
                                }
                            }

                            var imageArrowDown = helper.Image("~/Content/Images/bullet_arrow_down_white.png", "Mostrar transiciones deshabilitadas");
                            var imageArrowUp = helper.Image("~/Content/Images/bullet_arrow_up_white.png", "Ocultar transiciones deshabilitadas");
                            linkToShowDisabledTransitions = string.Format("<a class=\"workflow-arrow\" href=\"#\" onclick=\"$('.deshabilitada').show();$('.workflow-arrow').toggle();\">{0}</a>", imageArrowDown);
                            linkToHideDisabledTransitions = string.Format("<a class=\"workflow-arrow\" style='display:none' href=\"#\" onclick=\"$('.deshabilitada').hide();$('.workflow-arrow').toggle();\">{0}</a>", imageArrowUp);
                        }
                        else
                        {
                            var imageArrowDown = helper.Image("~/Content/Images/bullet_arrow_down_white.png", "Mostrar más acciones");
                            var imageArrowUp = helper.Image("~/Content/Images/bullet_arrow_up_white.png", "Ocultar acciones");
                            linkToShowDisabledTransitions = string.Format("<a class=\"" + group.Title.Sanitize() + "-arrow\" href=\"#\" onclick=\"$('." + group.Title.Sanitize() + "-deshabilitada').show();$('." + group.Title.Sanitize() + "-arrow').toggle();\">{0}</a>", imageArrowDown);
                            linkToHideDisabledTransitions = string.Format("<a class=\"" + group.Title.Sanitize() + "-arrow\" style='display:none' href=\"#\" onclick=\"$('." + group.Title.Sanitize() + "-deshabilitada').hide();$('." + group.Title.Sanitize() + "-arrow').toggle();\">{0}</a>", imageArrowUp);
                        }
                    }


                    if (block == true && group.Title.Sanitize() == workflowTag)
                    {
                        sb.AppendFormat("<section title=\"{4}\"><div class=\"Cacciones\" style=\"{5} {6}\" ><span id=\"Cacciones-{0}\"><a id=\"Caccionesname-{0}\">{1}</a> {2}{3}</span>", group.Title.Sanitize(), group.Title, linkToShowDisabledTransitions, linkToHideDisabledTransitions, msg, style, elements);
                    }
                    else if (block == true && group.Title.Sanitize() == Acciones.ToLower())
                    {
                        sb.AppendFormat("<section title=\"{4}\"> <div class=\"Cacciones\" style=\"{5}\" ><span id=\"Cacciones-{0}\"><a id=\"Caccionesname-{0}\">{1}</a> {2}{3}</span>", group.Title.Sanitize(), group.Title, linkToShowDisabledTransitions, linkToHideDisabledTransitions, msg, style);
                    }
                    else if (block == true && group.Title.Sanitize() == Administrar.ToLower())
                    {
                        sb.AppendFormat("<section title=\"{4}\"><div class=\"Cacciones\" style=\"{5}\" ><span id=\"Cacciones-{0}\"><a id=\"Caccionesname-{0}\">{1}</a> {2}{3}</span>", group.Title.Sanitize(), group.Title, linkToShowDisabledTransitions, linkToHideDisabledTransitions, msg, style);
                    }
                    else
                    {
                        if (group.Title.Sanitize() == workflowTag)
                        {
                            sb.AppendFormat("<div class=\"Cacciones\" style=\"{4}\"><span id=\"Cacciones-{0}\"><a id=\"Caccionesname-{0}\">{1}</a> {2}{3}</span>", group.Title.Sanitize(), group.Title, linkToShowDisabledTransitions, linkToHideDisabledTransitions, elements);
                        }
                        else
                        {
                            sb.AppendFormat("<div class=\"Cacciones\"><span id=\"Cacciones-{0}\"><a id=\"Caccionesname-{0}\">{1}</a> {2}{3}</span>", group.Title.Sanitize(), group.Title, linkToShowDisabledTransitions, linkToHideDisabledTransitions);
                        }
            
                    }
               

                    sb.Append("<ul>");

                    if (group.RelatedActions != null)
                    {
                        foreach (var action in group.RelatedActions)
                        {
                            var displayActionTag = string.Empty;

                            if (group.Title.Sanitize() == workflowTag)
                            {
                                displayActionTag = action.CssClass == "deshabilitada" ? "style='display:none'" : "style='display:block'";
                            }
                            else
                            {
                                if (group.HasActionHidden)
                                {
                                    if (action.Hidden)
                                    {
                                        action.CssClass = group.Title.Sanitize() + "-deshabilitada";
                                        displayActionTag = "style='display:none'";
                                    }
                                    else
                                    {
                                        displayActionTag = "style='display:block'";
                                    }
                                }
                            }

                            sb.AppendFormat("<li class=\"{0}\" id=\"{1}\" {2}>", action.CssClass, "relatedAction-" + action.IconName, displayActionTag);

                            var image = string.Empty;

                            if (!string.IsNullOrEmpty(action.IconPath))
                            {
                                image = string.Format("<span style='background-image: url({0});' class='Caccionesico'> </span>",
                                        string.Format(helper.ResolveUrl("~/Content/Images/Workflow/{0}"), action.IconPath));
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(action.IconName))
                                {
                                    image = string.Format("<span style='background-image: url({0});' class='Caccionesico'> </span>",
                                            string.Format(helper.ResolveUrl("~/Content/Images/{0}.png"), action.IconName));
                                }
                            }

                            var builder2 = new TagBuilder("a")
                            {
                                InnerHtml = !string.IsNullOrEmpty(action.LinkName) ? string.Format("{0} {1}", image, HttpUtility.HtmlEncode(action.LinkName)) : string.Empty
                            };

                            builder2.InnerHtml = ReplaceCurlyBraces(builder2.InnerHtml);

                            TagBuilder builder = builder2;

                            builder.MergeAttributes(action.HtmlAttributes);
                            builder.MergeAttribute("href", action.LinkUrl);
                            if (!string.IsNullOrEmpty(action.Title))
                            {
                                builder.MergeAttribute("title", action.Title);
                            }

                            sb.AppendFormat(builder.ToString(TagRenderMode.Normal));

                            sb.Append("</li>");

                        }
                    }

                    sb.Append("</ul>");
                    sb.Append("</div>");
                    if(block == true) sb.Append("</section>");
                }
            }

            return MvcHtmlString.Create(scripts + sb.ToString());
        }

        public static string ReplaceCurlyBraces(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            return input.Replace("{", "&#123;").Replace("}", "&#125;");
        }

        [Obsolete("Usar DrawRelatedActionBox")]
        public static MvcHtmlString DrawActionBox(this HtmlHelper helper, UrlHelper urlHelper, IList<RelatedActionsGroup> relatedActionGroups)
        {
            var sb = new StringBuilder();

            if (relatedActionGroups != null)
            {
                foreach (var group in relatedActionGroups)
                {
                    sb.Append("<div class=\"Cacciones\"><span>" + group.Title + "</span>");
                    sb.Append("<ul>");

                    if (group.RelatedActions != null)
                    {
                        foreach (var action in group.RelatedActions)
                        {
                            sb.AppendFormat("<li class=\"{0}\">", action.CssClass);

                            if (!string.IsNullOrEmpty(action.LinkUrl))
                            {
                                sb.AppendFormat("<a href=\"{0}\" {1}>{2}", action.LinkUrl, action.LinkAttributes, helper.Resource(action.LinkName));
                            }
                            else
                            {
                                sb.AppendFormat("<a href=\"{0}{1}\" {2}>",
                                               urlHelper.Action(action.Action, action.Controller),
                                               action.Parameters,
                                               action.LinkAttributes);

                            }

                            if (!string.IsNullOrEmpty(action.IconName))
                            {
                                sb.AppendFormat(
                                    "<span style='background-image: url({0});' class='Caccionesico'> </span>",
                                    string.Format(helper.ResolveUrl("~/Content/Images/{0}.png"), action.IconName));
                            }

                            if (string.IsNullOrEmpty(action.LinkUrl))
                            {
                                sb.Append(helper.Resource(action.ActionName, helper.Resource(action.EntityName).ToLower()));
                            }

                            sb.Append("</a></li>");
                        }
                    }

                    sb.Append("</ul>");
                    sb.Append("</div>");
                }
            }
            return MvcHtmlString.Create(sb.ToString());
        }

        [Obsolete("Usar ListAction y RelatedAction")]
        public static MvcHtmlString DrawActionBox(this HtmlHelper helper, UrlHelper urlHelper, Dictionary<string, string> listActions, Dictionary<Dictionary<string, string>, RouteValueDictionary> relatedActions)
        {
            var listActionList = new List<ListAction>();
            var relatedActionList = new List<RelatedAction>();

            if (listActions != null && listActions.Count > 0)
            {
                foreach (var action in listActions)
                {
                    listActionList.Add(new ListAction(action.Key, action.Value));
                }
            }

            if (relatedActions != null && relatedActions.Count > 0)
            {
                foreach (var action in relatedActions)
                {
                    relatedActionList.Add(new RelatedAction(
                                              action.Key["Action"],
                                              action.Key["Entity"],
                                              action.Value["controller"].ToString(),
                                              action.Value["action"].ToString()));
                }
            }

            var actionGroups = new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = relatedActionList } };

            return helper.DrawActionBox(urlHelper, actionGroups);
        }

        public static string DrawViewActions(this HtmlHelper helper, UrlHelper urlHelper, IList<ListAction> buttonActions)
        {
            var sb = new StringBuilder();

            // Pintamos botones
            if (buttonActions != null && buttonActions.Count > 0)
            {
                foreach (var action in buttonActions)
                {
                    sb.Append(DrawButtonAction(helper, action, urlHelper));
                }
            }
            return sb.ToString();
        }

        public static MvcHtmlString DrawMultipleActions(this HtmlHelper helper, UrlHelper urlHelper, IList<ListAction> buttonActions, IList<ListAction> dropDownActions, int numItems, string className)
        {
            var sb = new StringBuilder();

            if (numItems > 0 && (buttonActions != null || dropDownActions != null))
            {
                sb.Append("<div class=\"" + className + "\">");

                // Pintamos botones
                if (buttonActions != null && buttonActions.Count > 0)
                {
                    foreach (var action in buttonActions)
                    {
                        sb.Append(DrawButtonAction(helper, action, urlHelper));
                    }
                }

                // Pintamos combo con acciones múltiples
                if (dropDownActions != null && dropDownActions.Count > 0)
                {
                    var dictionary = new Dictionary<string, string>();

                    foreach (var action in dropDownActions)
                    {
                        var urlAction = urlHelper.Action(action.Action, action.RouteValues);

                        if (!dictionary.ContainsKey(urlAction))
                        {
                            dictionary.Add(urlAction, action.ActionName);
                        }
                    }

                    sb.Append(helper.DropDownList("moreMultipleActions", new SelectList(dictionary, "key", "value"),
                                                  helper.Resource("Core, MoreActions"),
                                                  new
                                                  {
                                                      onchange =
                                                      string.Format("javascript:ExecuteAction(this.value,'{0}','{2}');{1};",
                                                                    helper.Resource("Core, NoItemSelected"),
                                                                    "$('select[id=moreMultipleActions]').val('')", helper.Resource("Core, NoMultipleSelected"))
                                                  }));
                }

                sb.Append("</div>");
            }
            return MvcHtmlString.Create(sb.ToString());
        }

        public static MvcHtmlString DrawMultipleActions(this HtmlHelper helper, UrlHelper urlHelper, IList<ListAction> buttonActions, IList<ListAction> dropDownActions, int numItems, string className, string divContainer, bool isViewContents = false)
        {
            var sb = new StringBuilder();

            if (numItems > 0 && (buttonActions != null || dropDownActions != null))
            {
                sb.Append("<div class=\"" + className + "\">");

                // Pintamos botones
                if (buttonActions != null && buttonActions.Count > 0)
                {
                    foreach (var action in buttonActions)
                    {
                        sb.Append(DrawButtonAction(helper, action, urlHelper, divContainer));
                    }
                }

                // Pintamos combo con acciones múltiples
                if (dropDownActions != null && dropDownActions.Count > 0)
                {
                    var dictionary = new Dictionary<string, string>();

                    foreach (var action in dropDownActions)
                    {
                        var urlAction = urlHelper.Action(action.Action, action.RouteValues);

                        if (!dictionary.ContainsKey(urlAction))
                        {
                            dictionary.Add(urlAction, action.ActionName);
                        }
                    }

                    if(isViewContents)
                    {
                        sb.Append(helper.DropDownList("moreMultipleActions", new SelectList(dictionary, "key", "value"),
                                                  helper.Resource("Core, MoreActions"),
                                                  new
                                                  {
                                                      onchange =
                                                  string.Format("javascript:ExecuteActionContents(this.value,'{0}','{2}');{1};",
                                                                helper.Resource("Core, NoItemSelected"),
                                                                "$('select[id=moreMultipleActions]').val('')", helper.Resource("Core, NoMultipleSelected"))
                                                  }));
                    }
                    else
                    {
                        sb.Append(helper.DropDownList("moreMultipleActions", new SelectList(dictionary, "key", "value"),
                                                  helper.Resource("Core, MoreActions"),
                                                  new
                                                  {
                                                      onchange =
                                                  string.Format("javascript:ExecuteAction(this.value,'{0}','{2}');{1};",
                                                                helper.Resource("Core, NoItemSelected"),
                                                                "$('select[id=moreMultipleActions]').val('')", helper.Resource("Core, NoMultipleSelected"))
                                                  }));
                    }
                    
                }

                sb.Append("</div>");
            }
            return MvcHtmlString.Create(sb.ToString());
        }

        private static string DrawButtonAction(HtmlHelper helper, ListAction action, UrlHelper urlHelper)
        {
            return helper.Button(action.Action + "Button", action.ActionName, HtmlButtonType.Button,
                                 !action.HasMessage
                                     ? string.Format(
                                           "javaScript:RequestActionConfirmation('{0}','{1}','{2}');",
                                           action.Message.EscapeJs('\''),
                                           urlHelper.Action(action.Action, action.RouteValues),
                                           helper.Resource("Core, NoItemSelected"))
                                     : string.Format("javaScript:ExecuteAction('{0}','{1}')",
                                                     urlHelper.Action(action.Action, action.RouteValues),
                                                     helper.Resource("Core, NoItemSelected"))).ToString();
        }

        private static string DrawButtonAction(HtmlHelper helper, ListAction action, UrlHelper urlHelper, string divContainer)
        {
            return helper.Button(action.Action + "Button", action.ActionName, HtmlButtonType.Button,
                                 !action.HasMessage
                                     ? string.Format(
                                           "javaScript:RequestActionConfirmation('{0}','{1}','{2}','{3}');",
                                           action.Message.EscapeJs('\''),
                                           urlHelper.Action(action.Action, action.RouteValues),
                                           helper.Resource("Core, NoItemSelected"), divContainer)
                                     : string.Format("javaScript:ExecuteAction('{0}','{1}')",
                                                     urlHelper.Action(action.Action, action.RouteValues),
                                                     helper.Resource("Core, NoItemSelected"))).ToString();
        }

        [Obsolete("Utilizar la misma función con un parámetro más")]
        public static MvcHtmlString DrawMultipleActions(this HtmlHelper helper, UrlHelper urlHelper, IList<ListAction> buttonActions, IList<ListAction> dropDownActions, int numItems)
        {
            return helper.DrawMultipleActions(urlHelper, buttonActions, dropDownActions, numItems, "Caccionesmultiples");
        }

        [Obsolete("Utilizar la misma función con dos parámetros más")]
        public static MvcHtmlString DrawMultipleActions(this HtmlHelper helper, UrlHelper urlHelper, IList<ListAction> buttonActions, IList<ListAction> dropDownActions)
        {
            return helper.DrawMultipleActions(urlHelper, buttonActions, dropDownActions, 1);
        }

        [Obsolete("Usar listas tipadas y no diccionarios")]
        public static MvcHtmlString DrawMultipleActions(this HtmlHelper helper, UrlHelper urlHelper, Dictionary<string, string> buttonActions, Dictionary<string, string> dropDownActions)
        {
            var buttonActionList = new List<ListAction>();
            var dropDownActionList = new List<ListAction>();

            if (buttonActions != null)
            {
                foreach (var action in buttonActions)
                {
                    buttonActionList.Add(new ListAction(action.Key, action.Value));
                }
            }

            if (dropDownActions != null)
            {
                foreach (var action in dropDownActions)
                {
                    dropDownActionList.Add(new ListAction(action.Key, action.Value));
                }
            }

            return helper.DrawMultipleActions(urlHelper, buttonActionList, dropDownActionList, 1);
        }

        public static string GetCurrentSiteViewName(this HtmlHelper helper)
        {
            var siteView = helper.ViewContext.HttpContext.Items[HttpContextKeys.SiteView] as SiteView ?? SiteViewHelpers.GetSiteViewFromUrl(helper.ViewContext.HttpContext);

            if (siteView != null)
            {
                return siteView.Name;
            }

            return string.Empty;
        }

        private static string GetLinkForActionLink(HtmlHelper helper, ListAction action)
        {
            return string.IsNullOrEmpty(action.Action) ?
                action.ActionName : helper.ActionLink(action.Action, action.ActionName, action.RouteValues).ToString();
        }

        public static MvcHtmlString EntityLogo(this HtmlHelper helper)
        {
            return EntityLogo(helper, helper.ViewContext.Controller.ValueProvider.GetValue("Controller").AttemptedValue, "Cencabezadocontenidoico");
        }

        public static MvcHtmlString EntityLogo(this HtmlHelper helper, string entity, string spanClass)
        {
            const string logoTemplate = "<span style=\"background-image: url({0})\" class=\"{1}\"></span>";

            var sb = new StringBuilder();

            var model = helper.ViewContext.Controller.ViewData.Model as BaseViewModel;

            var entityLogo = "";

            if (model != null && model.PageInfo != null)
            {
                entityLogo = model.PageInfo.EntityLogo;
            }

            var imagePath = helper.Theming().Image(string.Format("{0}_logo.png", string.IsNullOrWhiteSpace(entityLogo) ? entity : entityLogo));

            if (!System.IO.File.Exists(helper.ViewContext.HttpContext.Server.MapPath(imagePath)))
            {
                imagePath = helper.Theming().Image("generic_logo.png");
            }

            sb.Append(string.Format(logoTemplate, helper.ResolveUrl(imagePath), spanClass));

            return new MvcHtmlString(sb.ToString());
        }

        public static string MetaTitle(this HtmlHelper helper, BaseViewModel model)
        {
            if (model.PageInfo == null)
            {
                var siteView = helper.ViewContext.HttpContext.Items[HttpContextKeys.SiteView] as SiteView ?? SiteViewHelpers.GetSiteViewFromUrl(helper.ViewContext.HttpContext);

                return siteView.Name;
            }

            if (!string.IsNullOrEmpty(model.PageInfo.MetaTitle))
            {
                return model.PageInfo.MetaTitle;
            }

            return model.PageInfo.Title;
        }

        public static MvcHtmlString MetaTags(this HtmlHelper helper, BaseViewModel model)
        {
            if (model.PageInfo == null)
            {
                return MvcHtmlString.Create(string.Empty);
            }

            var sb = new StringBuilder();

            if (!string.IsNullOrEmpty(model.PageInfo.Description))
            {
                sb.AppendFormat("<meta name=\"description\" content=\"{0}\" />", model.PageInfo.Description);
            }

            if (!string.IsNullOrEmpty(model.PageInfo.Keywords))
            {
                sb.AppendFormat("<meta name=\"keywords\" content=\"{0}\" />", model.PageInfo.Keywords);
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        public static MvcHtmlString SiteViewLogo(this HtmlHelper helper, UrlHelper urlHelper)
        {
            var currentSiteView = helper.ViewContext.HttpContext.Items[HttpContextKeys.SiteView] as SiteView ?? SiteViewHelpers.GetSiteViewFromUrl(helper.ViewContext.HttpContext);

            if (currentSiteView == null)
            {
                throw new ResourceNotFoundException(typeof(SiteView), helper.ViewContext.HttpContext.Request.Url);
            }

            var menu = currentSiteView.Menus.FirstOrDefault(x => x.Code == CoreSettings.Current.MenuCode)
                       ?? currentSiteView.Menus[0];

            //Sino encuentra el menú, que coja el de por defecto (siempre que haya menú por defecto)
            if (currentSiteView.Menus.Count > 0)
            {
                menu = currentSiteView.Menus[0];
            }

            if (menu != null)
            {
                var param = "menuCode=" + menu.Code;

                if (menu.DefaultRoute != null)
                {
                    var routes = menu.DefaultRoute.Split('?');

                    if (routes.Length > 1)
                    {
                        param += "&" + routes[1];
                    }

                    var routeParameters = StringExtensions.SplitParams(param);

                    var controllerName = routes[0].Split('/')[0];
                    var actionName = routes[0].Split('/')[1];

                    // MVC2 - Se añade el código del área en las variables de la ruta
                    if (!string.IsNullOrEmpty(menu.ModuleName))
                    {
                        routeParameters.Add("area", menu.ModuleName);
                    }

                    var action = urlHelper.Action(actionName, controllerName, routeParameters);

                    return ImageActionLink(helper, action, currentSiteView);
                }

                // Si no tiene ruta por defecto el menú, puede que sea un menú sin ruta inicial
                if (MenuHelpers.GetMenuLinkType(menu) == LinkType.NoContent)
                {
                    // Vamos a la ruta por defecto del sitio web
                    var urlNoContentMenu = menu.SiteView.DefaultRoute.Split('?');
                    var urlNoContentMenuParams = string.Format("menuCode={0}", menu.Code);

                    if (urlNoContentMenu.Length > 1)
                    {
                        urlNoContentMenuParams += "&" + urlNoContentMenu[1];
                    }

                    var urlNoContentMenuParts = urlNoContentMenu[0].Split('/');

                    var module = menu.ModuleName;
                    var controller = urlNoContentMenuParts[0];
                    var action = urlNoContentMenuParts[1];

                    if (urlNoContentMenuParts.Length == 3)
                    {
                        module = urlNoContentMenuParts[0];
                        controller = urlNoContentMenuParts[1];
                        action = urlNoContentMenuParts[2];
                    }

                    var routeParams = StringExtensions.SplitParams(urlNoContentMenuParams);

                    routeParams.Add("area", module);

                    var actionDefault = urlHelper.Action(action, controller, routeParams);

                    return ImageActionLink(helper, actionDefault, currentSiteView);
                }

                if (menu.StaticContent != null)
                {
                    var action = urlHelper.Action("Render", "WebPages",
                                                  new
                                                  {
                                                      area = "News",
                                                      Id = menu.StaticContent.Code,
                                                      menuCode = menu.Code
                                                  });

                    return ImageActionLink(helper, action, currentSiteView);
                }
            }

            return null;
        }

        private static MvcHtmlString ImageActionLink(HtmlHelper helper, string action, SiteView currentSiteView)
        {
            if (currentSiteView.Logo != null)
            {
                var image =
                    helper.Image(currentSiteView.Logo.Id, currentSiteView.Logo.RepositoryName).Titled(
                        currentSiteView.Name).Render();

                return helper.ImageActionLink(action, image, new { });
            }

            return helper.ImageActionLink(action, helper.Theming().Image("elogo_ima_es.png"), "Image Link");
        }

        public static string DrawRebuildingPermissionsMessage(this HtmlHelper helper)
        {
            var sb = new StringBuilder();

            if (RebuildPermissionsControl.IsRunningProccess())
            {
                sb.Append("DrawRebuildingProcessInfo();");
                sb.Append("timerId = setInterval(DrawRebuildingProcessInfo, 30000);");
            }

            return sb.ToString();
        }
    }
}
