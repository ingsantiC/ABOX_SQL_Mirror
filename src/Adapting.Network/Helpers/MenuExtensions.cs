namespace Adapting.Network.Web.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Collections.Specialized;
    using System.Linq;
    using System.Security.Principal;
    using System.Text;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using System.Web.WebPages;
    using System.Text.RegularExpressions;

    using Core.Interfaces;
    using Adapting.Core.Web.Settings;
    using Utils;

    using Common.Attributes;
    using Core.Portal;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Providers;
    using Microsoft.Practices.ServiceLocation;
    
    

    internal static class PathHelpers
    {

        private const string _urlRewriterServerVar = "HTTP_X_ORIGINAL_URL";

        // this method can accept an app-relative path or an absolute path for contentPath
        public static string GenerateClientUrl(HttpContextBase httpContext, string contentPath)
        {
            if (String.IsNullOrEmpty(contentPath))
            {
                return contentPath;
            }

            // many of the methods we call internally can't handle query strings properly, so just strip it out for
            // the time being
            string query;
            contentPath = StripQuery(contentPath, out query);

            return GenerateClientUrlInternal(httpContext, contentPath) + query;
        }

        private static string GenerateClientUrlInternal(HttpContextBase httpContext, string contentPath)
        {
            if (String.IsNullOrEmpty(contentPath))
            {
                return contentPath;
            }

            // can't call VirtualPathUtility.IsAppRelative since it throws on some inputs
            bool isAppRelative = contentPath[0] == '~';
            if (isAppRelative)
            {
                string absoluteContentPath = VirtualPathUtility.ToAbsolute(contentPath, httpContext.Request.ApplicationPath);
                string modifiedAbsoluteContentPath = httpContext.Response.ApplyAppPathModifier(absoluteContentPath);
                return GenerateClientUrlInternal(httpContext, modifiedAbsoluteContentPath);
            }

            // we only want to manipulate the path if URL rewriting is active, else we risk breaking the generated URL
            NameValueCollection serverVars = httpContext.Request.ServerVariables;
            bool urlRewriterIsEnabled = (serverVars != null && serverVars[_urlRewriterServerVar] != null);
            if (!urlRewriterIsEnabled)
            {
                return contentPath;
            }

            // Since the rawUrl represents what the user sees in his browser, it is what we want to use as the base
            // of our absolute paths. For example, consider mysite.example.com/foo, which is internally
            // rewritten to content.example.com/mysite/foo. When we want to generate a link to ~/bar, we want to
            // base it from / instead of /foo, otherwise the user ends up seeing mysite.example.com/foo/bar,
            // which is incorrect.
            string relativeUrlToDestination = MakeRelative(httpContext.Request.Path, contentPath);
            string absoluteUrlToDestination = MakeAbsolute(httpContext.Request.RawUrl, relativeUrlToDestination);
            return absoluteUrlToDestination;
        }

        public static string MakeAbsolute(string basePath, string relativePath)
        {
            // The Combine() method can't handle query strings on the base path, so we trim it off.
            string query;
            basePath = StripQuery(basePath, out query);
            return VirtualPathUtility.Combine(basePath, relativePath);
        }

        public static string MakeRelative(string fromPath, string toPath)
        {
            string relativeUrl = VirtualPathUtility.MakeRelative(fromPath, toPath);
            if (String.IsNullOrEmpty(relativeUrl) || relativeUrl[0] == '?')
            {
                // Sometimes VirtualPathUtility.MakeRelative() will return an empty string when it meant to return '.',
                // but links to {empty string} are browser dependent. We replace it with an explicit path to force
                // consistency across browsers.
                relativeUrl = "./" + relativeUrl;
            }
            return relativeUrl;
        }

        private static string StripQuery(string path, out string query)
        {
            int queryIndex = path.IndexOf('?');
            if (queryIndex >= 0)
            {
                query = path.Substring(queryIndex);
                return path.Substring(0, queryIndex);
            }
            else
            {
                query = null;
                return path;
            }
        }

    }

    public static class MenuExtensions
    {
        public static string MenuEntryLink(this HtmlHelper helper, MenuEntry entry)
        {
            return MenuEntryLink(helper, entry, null);
        }

        public static string MenuEntryLink(this HtmlHelper helper, MenuEntry entry, IDictionary<string, object> htmlAttributes)
        {
            var sb = new StringBuilder();
            var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

            if (entry is ActionMenuEntry)
            {
                var thisEntry = entry as ActionMenuEntry;

                switch (thisEntry.LinkType)
                {
                    case MenuLinkType.External:

                        sb.Append("<a onclick=\"setCookie('LastMenuClick', '" + entry.Id + "')\" href=\"" + thisEntry.Url + "\" target=\"" + thisEntry.Target + "\">" + entry.Name.SingleString + "</a>");

                        break;
                    case MenuLinkType.WebPage:

                        if (thisEntry.StaticContent != null)
                        {
                            var routes = siteService.GetFriendlyRoutes(thisEntry.StaticContent);

                            var route = routes.SingleOrDefault(x => x.Culture == Thread.CurrentThread.CurrentUICulture.Name);

                            if (route != null)
                            {
                                var url = PathHelpers.GenerateClientUrl(helper.ViewContext.HttpContext, string.Format("~/{0}/{1}", NetworkRoutes.FriendlyPrefix, route.Url));
                                sb.Append("<a onclick=\"setCookie('LastMenuClick', '" + entry.Id + "')\" href=\"" + url + "\" >" + entry.Name.SingleString + "</a>");

                                break;
                            }
                        }

                        sb.Append(helper.ActionLink(entry.Name.SingleString, "Render", "WebPages", new { area = "News", Id = thisEntry.StaticContent.Code }, htmlAttributes));
                        break;

                    case MenuLinkType.NoAction:
                        sb.AppendFormat("<a href=\"#\" >{0}</a>",entry.Name.SingleString);
                        break;

                    default:

                        if (thisEntry.HasFriendlyUrl)
                        {
                            var entryroutes = siteService.GetFriendlyRoutes(thisEntry);

                            var entryroute = entryroutes.Where(x => x.Culture == Thread.CurrentThread.CurrentUICulture.Name).SingleOrDefault();

                            if (entryroute != null)
                            {
                                var friendlyUrl = entryroute.RouteValues;
                                var tempFriendly = StringExtensions.SplitParams(entryroute.RouteValues);
                                //los parametros que su valor este entre "#", se buscara un metadato con dicho valor en los metadatos del usuario actual
                                foreach (var parameterTemp in tempFriendly)
                                {
                                    var reg = new Regex(@"#([^#]*)#", RegexOptions.IgnoreCase);

                                    var matches = reg.Matches(parameterTemp.Value.ToString());

                                    foreach (Match match in matches)
                                    {
                                        var value = match.Value;
                                        var userService = ServiceLocator.Current.GetInstance<IUserService>();
                                        var user = userService.GetUser(HttpContext.Current.User.Identity.Name);
                                        var code = value.Replace("#", "");

                                        var fieldValue = user?.Content.GetFieldValue(code);
                                        if (fieldValue != null)
                                        {
                                            entryroute.RouteValues = friendlyUrl.Replace($"#{code}#", fieldValue.Value);
                                        }
                                    }
                                }

                                var url = PathHelpers.GenerateClientUrl(helper.ViewContext.HttpContext, string.Format("~/{0}/{1}", NetworkRoutes.FriendlyPrefix, entryroute.Url));
                                sb.AppendFormat("<a onclick=\"setCookie('LastMenuClick', '" + entry.Id + "')\" href=\"{0}\" target=\"{2}\" >{1}</a>", url, entry.Name.SingleString, entry.Target);

                                break;
                            }
                        }

                        var controllerName = thisEntry.ControllerName;
                        var actionName = thisEntry.ActionName;

                        var routeParameters = StringExtensions.SplitParams(entry.Parameters);

                        var temp = StringExtensions.SplitParams(entry.Parameters);
                        //los parametros que su valor este entre "#", se buscara un metadato con dicho valor en los metadatos del usuario actual
                        foreach (var parameterTemp in temp)
                        {
                            var reg = new Regex(@"#([^#]*)#", RegexOptions.IgnoreCase);

                            var matches = reg.Matches(parameterTemp.Value.ToString());
                            var result = parameterTemp.Value.ToString();
                            foreach (Match match in matches)
                            {
                                var value = match.Value;
                                var userService = ServiceLocator.Current.GetInstance<IUserService>();
                                var user = userService.GetUser(HttpContext.Current.User.Identity.Name);
                                var code = value.Replace("#", "");

                                var fieldValue = user?.Content.GetFieldValue(code);
                                if (fieldValue != null)
                                {
                                    result = result.Replace($"#{code}#", fieldValue.Value);
                                }
                            }

                            routeParameters[parameterTemp.Key] = result;
                        }

                        // MVC2 - Se añade el código del área en las variables de la ruta
                        if (!string.IsNullOrEmpty(thisEntry.Module))
                        {
                            // FIXME -- Esto debe solucionarse cuando TODO sea CORE
                            if (thisEntry.Module == "Core")
                            {
                                routeParameters.Add("area", "Network");
                            }
                            else
                            {
                                routeParameters.Add("area", thisEntry.Module);
                            }
                        }
                        if (htmlAttributes == null)
                        {
                            htmlAttributes = new Dictionary<string, object> { { "target", entry.Target }, { "onclick", "setCookie('LastMenuClick','" + entry.Id + "')" } };
                        }
                        else
                        {
                            htmlAttributes.Add("target", entry.Target);
                            if (!htmlAttributes.ContainsKey("onclick"))
                            {
                                htmlAttributes.Add("onclick", "setCookie('LastMenuClick','" + entry.Id + "')");
                            }
                        }

                        sb.Append(helper.ActionLink(entry.Name.SingleString, actionName, controllerName, routeParameters, htmlAttributes));

                        break;
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// Muestra el menú de la izquierda. Para cada entrada de menú se comprueban 2 cosas:
        /// <list type="number">
        /// <item><description>El usuario pertenece a un rol de los asociados a la entrada de menú</description></item>
        /// <item><description>El usuario va a tener permisos para ejecutar la acción del controlador al que apunte</description></item>
        /// </list>
        /// </summary>
        /// <param name="helper">Helper</param>
        /// <param name="entry">Entrada de menú a comprobar</param>        
        /// <returns>Un listado html con la entrada y las subentradas visibles para el usuario actual</returns>
        public static string LeftMenu(this HtmlHelper helper, MenuEntry entry)
        {
            return LeftMenu(helper, entry, true);
        }

        /// <summary>
        /// Muestra el menú de la izquierda. Para cada entrada de menú se comprueban 2 cosas:
        /// <list type="number">
        /// <item><description>El usuario pertenece a un rol de los asociados a la entrada de menú</description></item>
        /// <item><description>El usuario va a tener permisos para ejecutar la acción del controlador al que apunte</description></item>
        /// </list>
        /// </summary>
        /// <param name="helper">Helper</param>
        /// <param name="entry">Entrada de menú a comprobar</param>
        /// <param name="isNested">Indica si el menú contiene submenus</param>
        /// <returns>Un listado html con la entrada y las subentradas visibles para el usuario actual</returns>
        public static string LeftMenu(this HtmlHelper helper, MenuEntry entry, bool isNested)
        {
            var principal = helper.ViewContext.HttpContext.User;

            return LeftMenu(helper, principal, entry, isNested);
        }

        internal static string LeftMenu(HtmlHelper helper, IPrincipal user, MenuEntry rootEntry)
        {
            return LeftMenu(helper, user, rootEntry, true);
        }

        internal static string LeftMenu(HtmlHelper helper, IPrincipal user, MenuEntry rootEntry, bool isNested)
        {
            var sb = new StringBuilder();
            var cacheMenu = TemporalDatasUtils.Sessions.MenuEntrySession.Get(user.Identity.Name, rootEntry.Id);

            if (!cacheMenu.IsNullOrEmpty()) return cacheMenu;

            foreach (var entry in rootEntry.ChildEntries)
            {
                IList<Guid> allowedMenus;

                var menuCacheKey = string.Format("{0}_{1}_{2}", new[] { user.Identity.Name, rootEntry.Id.ToString(), entry.Id.ToString() });

                IList<Guid> value = null;
                HttpSessionStateBase session = null;

                session = helper.ViewContext.HttpContext.Session;

                value = session[menuCacheKey] as IList<Guid>;

                // TODO :: Esta caché no se invalida nunca... así que si cambian los permisos... pues nada))
                if (value != null)
                {
                    allowedMenus = value;
                }
                else
                {
                    allowedMenus = GetAllowedMenus(user, entry);

                    if (session != null)
                    {
                        session[menuCacheKey] = allowedMenus;
                    }
                }

                var sbChild = new StringBuilder();

                if (!allowedMenus.Contains(entry.Id))
                {
                    continue;
                }

                var isActive = CoreSettings.Current.MenuConfig != null && CoreSettings.Current.MenuConfig.Contains(entry.Id);

                if (entry.ChildEntries.Any())
                {
                    sb.Append(CreateRootEntryHtml(helper, entry, isActive, isNested));

                    sb.AppendFormat("<ul style=\"display:{0};\">", isActive ? "block" : "none");

                    foreach (var childEntry in entry.ChildEntries)
                    {
                        if (!allowedMenus.Contains(childEntry.Id))
                        {
                            continue;
                        }

                        var liClass = string.Empty;

                        if (childEntry.ChildEntries.Any())
                        {
                            sbChild.Append("<ul style=\"display:block;\">");

                            foreach (var menuEntry in childEntry.ChildEntries)
                            {
                                if (!allowedMenus.Contains(menuEntry.Id))
                                {
                                    continue;
                                }

                                var liClassMenuEntry = string.Empty;

                                // Si coincide la action y el controller y los parametros
                                if (IsActiveEntry(helper, menuEntry))
                                {
                                    liClassMenuEntry = "liactivo";
                                    liClass = "liactivo";
                                }

                                sbChild.AppendFormat("<li class=\"{0}\" id=\"{1}\">{2}</li>",
                                                     liClassMenuEntry,
                                                     menuEntry.Id, helper.MenuEntryLink(menuEntry));
                            }

                            sbChild.Append("</ul>");
                        }

                        sb.AppendFormat("<li class=\"{0}\" id=\"{1}\">{2}",
                                        liClass,
                                        "li" + childEntry.Id,
                                        helper.MenuEntryLink(childEntry));

                        sb.AppendFormat(sbChild.ToString());

                        sbChild.Remove(0, sbChild.Length);
                        sb.Append("</li>");
                    }

                    sb.Append("</ul>");
                    sb.Append("</li>");
                }
                else
                {
                    sb.Append(CreateRootEntryHtml(helper, entry, isActive, false));
                    sb.Append("</li>");
                }
            }

            TemporalDatasUtils.Sessions.MenuEntrySession.Set(user.Identity.Name, rootEntry.Id, sb.ToString());
            return sb.ToString();
        }

        internal static IList<Guid> GetAllowedMenus(IPrincipal user, MenuEntry baseEntry)
        {
            // Por defecto quitamos la validación de permisos en las entradas de menú
            return GetAllowedMenusAdvanced(user, baseEntry, false);
        }

        internal static bool IsMenuEntryVisible(IPrincipal user, MenuEntry menuEntry, bool checkPermissions)
        {
            bool isVisible = false;
            if (user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner))
            {
                isVisible = true;
            }
            else
            {
                isVisible = (user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner)
                    || menuEntry.ViewRoles.Any(x => x.Code == Role.All)
                    || UserIsInAnyRole(user, menuEntry.ViewRoles))
                    || (checkPermissions && !CheckActionPermission(user, menuEntry));

                isVisible = isVisible && !menuEntry.Active;
            }


            // Si la entrada es de tipo "Sin ruta inicial" hay que validar q alguna de sus hijas sea visible
            var actionMenuEntry = menuEntry as ActionMenuEntry;

            if (actionMenuEntry != null && actionMenuEntry.LinkType == MenuLinkType.NoAction)
            {
                isVisible = false;

                foreach (var childEntry in actionMenuEntry.ChildEntries)
                {
                    if (IsMenuEntryVisible(user, childEntry, checkPermissions))
                    {
                        isVisible = true;

                        break;
                    }
                }
            }

            return isVisible;
        }

        /// <summary>
        /// Obtiene las entradas de menú para las que el usuario actual tiene permisos
        /// </summary>
        /// <param name="user">Usuario a validar</param>
        /// <param name="baseEntry">Entrada raíz</param>
        /// <param name="checkPermissions">Indica si se validarán los permisos de si el usuario puede acceder al destino de la entrada de menú</param>
        /// <returns>Listado de entradas válidas</returns>
        internal static IList<Guid> GetAllowedMenusAdvanced(IPrincipal user, MenuEntry baseEntry, bool checkPermissions)
        {
            var allowedMenuEntries = new List<Guid>();

            if (IsMenuEntryVisible(user, baseEntry, checkPermissions))
            {
                allowedMenuEntries.Add(baseEntry.Id);
                
                foreach (var childEntry in baseEntry.ChildEntries)
                {
                    if (!IsMenuEntryVisible(user, childEntry, checkPermissions))
                    {
                        continue;
                    }
                    
                    allowedMenuEntries.Add(childEntry.Id);

                    foreach (var childChildEntry in childEntry.ChildEntries)
                    {
                        if (!IsMenuEntryVisible(user, childChildEntry, checkPermissions))
                        {
                            continue;
                        }
                        
                        allowedMenuEntries.Add(childChildEntry.Id);
                    }
                }
            }

            return allowedMenuEntries;
        }

        /// <summary>
        /// Valida si el usuario actual tiene permiso para ejecutar la acción a la que apunta la entrada de menú
        /// </summary>
        /// <param name="user">El usuario a comprobar.</param>
        /// <param name="entry">La entrada de menú a verificar.</param>
        /// <returns></returns>
        private static bool CheckActionPermission(IPrincipal user, MenuEntry entry)
        {
            if (user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner))
            {
                // En estes casos me ahorro código, ya que CheckAcces siempre va a devolver true
                return true;
            }

            var actionMenuEntry = entry as ActionMenuEntry;

            if (actionMenuEntry != null && !string.IsNullOrEmpty(actionMenuEntry.ActionName) && !string.IsNullOrEmpty(actionMenuEntry.ControllerName))
            {
                var moduleProvider = ServiceLocator.Current.GetInstance<IModuleProvider>();

                var controllerInfo = moduleProvider.GetController(actionMenuEntry.ControllerName);

                if (controllerInfo == null)
                {
                    return true;
                }

                var controllerAttributes =
                    controllerInfo.Descriptor.ControllerType.GetCustomAttributes(typeof(ManagesEntityAttribute), true);

                string managesEntityAttribute = string.Empty;

                foreach (var controllerAttribute in controllerAttributes)
                {
                    managesEntityAttribute = (controllerAttribute as ManagesEntityAttribute).EntityName;
                    break;
                }

                var actionInfo = controllerInfo.GetAction(actionMenuEntry.ActionName);

                if (actionInfo != null)
                {
                    var attrs = actionInfo.Descriptor.GetCustomAttributes(typeof(RequiresPermissionAttribute), true);

                    var arrayPermissions = new string[attrs.Length];

                    for (int i = 0; i < attrs.Length; i++)
                    {
                        arrayPermissions[i] = managesEntityAttribute + "_" +
                                              (attrs[i] as RequiresPermissionAttribute).Permissions;
                    }

                    var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

                    if (authorizationService.CheckAccess(user, arrayPermissions))
                    {
                        return true;
                    }
                }
            }
            else
            {
                // Si no es un ActionMenuEntry
                return true;
            }

            return false;
        }

        /// <summary>
        /// Comprueba si el usuario actual pertenece al rol indicado o tiene algun rol con privilegios
        /// </summary>
        /// <param name="user">El usuario</param>
        /// <param name="roleCode">Código del Rol</param>
        /// <returns>
        /// Devuelve true si el usuario pertenece a este rol o es privilegiado.
        /// </returns>
        private static bool UserIsInRole(User user, string roleCode)
        {
            return
                roleCode == Role.All || roleCode == Role.Registered ||
                user.Roles.Any(r => r.Code == roleCode || r.Code == Role.SuperUser || r.Code == Role.Partner);
        }

        /// <summary>
        /// Comprueba si el usuario actual pertenece al rol indicado o tiene algun rol con privilegios
        /// </summary>
        /// <param name="user">El usuario</param>
        /// <param name="role">Rol a comprobar</param>
        /// <returns>
        /// Devuelve true si el usuario pertenece a este rol o es privilegiado.
        /// </returns>
        private static bool UserIsInRole(IPrincipal user, Role role)
        {
            return user.IsInRole(role.Code);
        }

        private static bool UserIsInAnyRole(IPrincipal user, IEnumerable<Role> roles)
        {
            return roles.Any(role => UserIsInRole(user, role));
        }

        private static string CreateRootEntryHtml(HtmlHelper helper, MenuEntry entry, bool isActive, bool isNested)
        {
            string entryLink;

            if (isNested)
            {
                entryLink = helper.MenuEntryLink(entry,
                                                 new Dictionary<string, object>() { { "onclick", "javascript:onBeforeRedirect(\"" + entry.Id + "\");" } });
            }
            else
            {
                entryLink = helper.MenuEntryLink(entry,
                                                 new Dictionary<string, object>() { { "onclick", "javascript:onBeforeRedirect(\"" + entry.Id + "\");" }, { "class", "nodespliega" } });
            }

            var entryClass = isActive ? " class=\"liactivo\"" : string.Empty;

            if (isNested)
            {
                return string.Format(
                    "<li id=\"rootmenuEntry-{0}\"{2}>{1}<a href=\"javascript:DisplayMenu('{0}');\" class=\"despliega\">&nbsp;</a>",
                    entry.Id,
                    entryLink,
                    entryClass);
            }

            return string.Format(
                "<li id=\"rootmenuEntry-{0}\"{2}>{1}",
                entry.Id,
                entryLink,
                entryClass);
        }

        /// <summary>
        /// Indica si la ruta de la entrada de menú indicada coincide con la entrada actual
        /// </summary>        
        private static bool IsActiveEntry(HtmlHelper helper, ActionMenuEntry entry)
        {
            var currentRoute = helper.ViewContext.HttpContext.Request.RawUrl;

            var controllerName = entry.ControllerName;
            var actionName = entry.ActionName;
            
            var area = entry.Module == "Network" ? "Core" : entry.Module;

            var friendlyContent = entry.StaticContent as IHasFriendlyUrl;

            // Si la entrada de menú o el contenido de la entrada de menú tienen una url amigable
            if (entry.HasFriendlyUrl || (friendlyContent != null && friendlyContent.HasFriendlyUrl))
            {
                var siteService = ServiceLocator.Current.GetInstance<ISiteService>();

                var friendlyRoutes = entry.HasFriendlyUrl 
                    ? siteService.GetFriendlyRoutes(entry) 
                    : siteService.GetFriendlyRoutes(entry.StaticContent);

                var friendlyRoute = friendlyRoutes.SingleOrDefault(x => x.Culture == Thread.CurrentThread.CurrentUICulture.Name);

                if (friendlyRoute != null)
                {
                    return currentRoute == string.Format("/{0}/{1}", NetworkRoutes.FriendlyPrefix, friendlyRoute.Url);
                }
            }           

            var parameters = entry.Parameters;
            var id = string.Empty;

            if (!string.IsNullOrEmpty(parameters) && parameters.Contains("id="))
            {
                foreach (var parameter in parameters.Split('&'))
                {
                    var key = parameter.Split('=')[0];
                    if (key == "id")
                    {
                        id = parameter.Split('=')[1];
                        break;
                    }
                }

                parameters = parameters.Replace("id=" + id, string.Empty);
            }

            var route = string.Format("/{0}/{1}/{2}", area, controllerName, actionName);

            if (!string.IsNullOrEmpty(id))
            {
                route = string.Format("{0}/{1}", route, id);
            }

            if (!string.IsNullOrEmpty(parameters))
            {
                route = string.Format("{0}?{1}", route, parameters);
            }
            
            return currentRoute == route;
        }

        public static string LeftMenuSyncfusion(this HtmlHelper helper, MenuEntry entry, bool isNested)
        {
            var principal = helper.ViewContext.HttpContext.User;

            return LeftMenuSyncfusion(helper, principal, entry, isNested);
        }

        internal static string LeftMenuSyncfusion(HtmlHelper helper, IPrincipal user, MenuEntry rootEntry, bool isNested)
        {
            var sb = new StringBuilder();

            foreach (var entry in rootEntry.ChildEntries)
            {
                var allowedMenus = GetAllowedMenus(user, entry);

                var sbChild = new StringBuilder();

                if (!allowedMenus.Contains(entry.Id))
                {
                    continue;
                }

                var isActive = CoreSettings.Current.MenuConfig != null && CoreSettings.Current.MenuConfig.Contains(entry.Id);

                try
                {
                    sb.Append(string.Format("<li id=\"li{0}\">{1}", entry.Id, helper.MenuEntryLink(entry)));
                }
                catch (Exception)
                {
                    sb.Append(string.Format("<li id=\"li{0}\">{1}", entry.Id, "<a href=\"#\">ERROR</a>"));
                }

                if (entry.ChildEntries.Any())
                {

                    sb.AppendFormat("<ul style=\"display:{0};\">", isActive ? "block" : "none");

                    foreach (var childEntry in entry.ChildEntries)
                    {
                        if (!allowedMenus.Contains(childEntry.Id))
                        {
                            continue;
                        }

                        if (childEntry.ChildEntries.Any())
                        {
                            sbChild.Append("<ul style=\"display:block;\">");

                            foreach (var menuEntry in childEntry.ChildEntries)
                            {
                                if (!allowedMenus.Contains(menuEntry.Id))
                                {
                                    continue;
                                }
                                try
                                {
                                    sbChild.AppendFormat("<li id=\"{0}\">{1}</li>", menuEntry.Id, helper.MenuEntryLink(menuEntry));
                                }
                                catch (Exception)
                                {
                                    sbChild.AppendFormat("<li id=\"{0}\">{1}</li>", menuEntry.Id, "<a href=\"#\">ERROR</a>");
                                }
                            }

                            sbChild.Append("</ul>");
                        }

                        try
                        {
                            sb.AppendFormat("<li id=\"{0}\">{1}", "li" + childEntry.Id, helper.MenuEntryLink(childEntry));
                        }
                        catch (Exception)
                        {
                            sb.AppendFormat("<li id=\"{0}\">{1}", "li" + childEntry.Id, "<a href=\"#\">ERROR</a>");
                        }

                        sb.AppendFormat(sbChild.ToString());

                        sbChild.Remove(0, sbChild.Length);
                        sb.Append("</li>");
                    }

                    sb.Append("</ul>");
                    
                }
                sb.Append("</li>");
            }

            return sb.ToString();
        }
    }
}
