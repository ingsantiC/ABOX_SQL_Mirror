using Castle.MicroKernel.Registration;
using NHibernate.Hql.Ast.ANTLR;

namespace Adapting.Network.Web.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Adapting.Core.Web.Settings;
    using Adapting.Network.Utils;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;
    
    public static class TreeRenderHtmlHelper
    {
        /// <summary>
        /// Representa una jerarquía cuyos nodos estan representados por ActionLinks
        /// </summary> 
        public static MvcHtmlString RenderTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, string controller, string action, int maxLevel, IList<T> rootLocations, Func<T, string> locationRenderer) where T : IComposite<T>, IEntity<TId>
        {
            return new TreeRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, maxLevel).Render(browserName, liClass, ulClass, controller, action, htmlHelper, false);
        }

        /// <summary>
        /// Representa una jerarquía cuyos nodos estan representados por ActionLinks
        /// </summary> 
        public static MvcHtmlString RenderTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, string controller, string action, int maxLevel, T excludedLocation, IList<T> rootLocations, Func<T, string> locationRenderer) where T : IComposite<T>, IEntity<TId>
        {
            return new TreeRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, excludedLocation, maxLevel).Render(browserName, liClass, ulClass, controller, action, htmlHelper, false);
        }

        /// <summary>
        /// Representa una jerarquía cuyos nodos estan representados por ActionLinks
        /// </summary> 
        public static MvcHtmlString RenderTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, string controller, string action, int maxLevel, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> selectedLocations) where T : IComposite<T>, IEntity<TId>
        {
            return new TreeRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, selectedLocations, maxLevel).Render(browserName, liClass, ulClass, controller, action, htmlHelper, false);
        }

        public static MvcHtmlString RenderTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, string controller, string action, int maxLevel, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> selectedLocations, bool showOnlyEnabled) where T : IComposite<T>, IEntity<TId>
        {
            return new TreeRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, selectedLocations, maxLevel).Render(browserName, liClass, ulClass, controller, action, htmlHelper, showOnlyEnabled);
        }

        public static MvcHtmlString RenderTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, string controller, string action, int maxLevel, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> selectedLocations, bool showOnlyEnabled, bool disableRoot) where T : IComposite<T>, IEntity<TId>
        {
            return new TreeRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, selectedLocations, maxLevel).Render(browserName, liClass, ulClass, controller, action, htmlHelper, showOnlyEnabled, disableRoot);
        }

        public static MvcHtmlString RenderTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> selectedLocations) where T : IComposite<T>, IEntity<TId>
        {
            return new TreeRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, selectedLocations, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString RenderTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> selectedLocations, Func<T, bool> excludeLocation) where T : IComposite<T>, IEntity<TId>
        {
            return new TreeRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, selectedLocations, excludeLocation, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        /// <summary>
        /// Representa una jerarquía cuyos nodos serán únicamente lo indicado en el parámetro locationRenderer
        /// </summary> 
        public static MvcHtmlString RenderTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<T> rootLocations, Func<T, string> locationRenderer) where T : IComposite<T>, IEntity<TId>
        {
            return new TreeRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString RenderTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> notLinkedLocations, Func<T, string> notLinkedLocationRenderer) where T : IComposite<T>, IEntity<TId>
        {
            return new TreeRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString RenderTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, T excludedLocation, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> notLinkedLocations, Func<T, string> notLinkedLocationRenderer) where T : IComposite<T>, IEntity<TId>
        {
            return new TreeRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, excludedLocation, notLinkedLocations, notLinkedLocationRenderer, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString RenderTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> notLinkedLocations, Func<T, string> notLinkedLocationRenderer, Func<T, bool> excludeLocation) where T : IComposite<T>, IEntity<TId>
        {
            return new TreeRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, excludeLocation, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString RenderTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> notLinkedLocations, Func<T, string> notLinkedLocationRenderer, Func<T, bool> excludeLocation, T currentLocation, Func<T, string> currentLocationRenderer) where T : IComposite<T>, IEntity<TId>
        {
            return new TreeRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, excludeLocation, currentLocation, currentLocationRenderer, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString RenderTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, T excludedLocation, IList<T> rootLocations, Func<T, string> locationRenderer) where T : IComposite<T>, IEntity<TId>
        {
            return new TreeRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, excludedLocation, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }
    }

    public class TreeRenderer<T, TId> where T : IComposite<T>, IEntity<TId>
    {
        private readonly int maxLevel;
        protected readonly Func<T, string> locationRenderer;
        protected readonly IList<T> rootLocations;
        protected IList<T> notLinkedLocations;
        protected readonly Func<T, string> notLinkedLocationRenderer;
        protected Func<T, bool> ExcludeLocation;
        private readonly IList<T> selectedLocations;
        protected T excludedLocation;
        protected string mode;


        protected T CurrentLocation;
        protected readonly Func<T, string> currentLocationRenderer;

        protected StringBuilder sb;
        protected StringBuilder sbFunctions;
        protected ScriptContainer scriptContainer;
        protected Type rootType;

        protected int MaxLevel { get { return maxLevel; } }

        protected IList<T> SelectedLocations { get { return selectedLocations; } }

        protected IAuthorizationService AuthorizationService { get; set; }

        public TreeRenderer(HtmlHelper htmlHelper, IList<T> rootLocations, Func<T, string> locationRenderer, int level)
        {
            this.rootLocations = rootLocations;

            this.locationRenderer = locationRenderer;

            scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);

            AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            maxLevel = level;

        }

        public TreeRenderer(HtmlHelper htmlHelper, IList<T> rootLocations, Func<T, string> locationRenderer, int level, Func<T, bool> excludeLocation)
        {
            this.rootLocations = rootLocations;

            this.locationRenderer = locationRenderer;

            scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);

            AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            maxLevel = level;

            this.ExcludeLocation = excludeLocation;
        }

        public TreeRenderer(HtmlHelper htmlHelper, IList<T> rootLocations, Func<T, string> locationRenderer, T excludedLocation, int level)
        {
            this.rootLocations = rootLocations;

            this.locationRenderer = locationRenderer;

            this.excludedLocation = excludedLocation;

            scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);

            AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            maxLevel = level;
        }

        public TreeRenderer(HtmlHelper htmlHelper, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> selectedLocations, int level)
        {
            this.rootLocations = rootLocations;

            this.locationRenderer = locationRenderer;

            this.selectedLocations = selectedLocations;

            scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);

            AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            maxLevel = level;
        }

        public TreeRenderer(HtmlHelper htmlHelper, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> selectedLocations, Func<T, bool> excludeLocation, int level)
        {
            this.rootLocations = rootLocations;

            this.locationRenderer = locationRenderer;

            this.selectedLocations = selectedLocations;

            this.ExcludeLocation = excludeLocation;

            scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);

            AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            maxLevel = level;
        }

        public TreeRenderer(IList<T> rootLocations, Func<T, string> locationRenderer, int level)
        {
            maxLevel = level;

            this.rootLocations = rootLocations;

            this.locationRenderer = locationRenderer;

            AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

        }

        public TreeRenderer(HtmlHelper htmlHelper, IList<T> rootLocations, Func<T, string> locationRenderer, T excludedLocation, IList<T> notLinkedLocations, Func<T, string> notLinkedLocationRenderer, int level)
        {
            maxLevel = level;

            this.excludedLocation = excludedLocation;

            this.rootLocations = rootLocations;

            this.locationRenderer = locationRenderer;

            this.notLinkedLocations = notLinkedLocations;

            this.notLinkedLocationRenderer = notLinkedLocationRenderer;

            scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);

            AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
        }

        public TreeRenderer(HtmlHelper htmlHelper, IList<T> rootLocations, Func<T, string> locationRenderer, T excludedLocation, IList<T> notLinkedLocations, Func<T, string> notLinkedLocationRenderer, int level, string mode)
        {
            maxLevel = level;

            this.excludedLocation = excludedLocation;

            this.rootLocations = rootLocations;

            this.locationRenderer = locationRenderer;

            this.notLinkedLocations = notLinkedLocations;

            this.notLinkedLocationRenderer = notLinkedLocationRenderer;

            scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);

            AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

            this.mode = mode;
        }

        public TreeRenderer(HtmlHelper htmlHelper, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> notLinkedLocations, Func<T, string> notLinkedLocationRenderer, int level)
        {
            maxLevel = level;

            this.rootLocations = rootLocations;

            this.locationRenderer = locationRenderer;

            this.notLinkedLocations = notLinkedLocations;

            this.notLinkedLocationRenderer = notLinkedLocationRenderer;

            scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);

            AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
        }

        public TreeRenderer(HtmlHelper htmlHelper, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> notLinkedLocations, Func<T, string> notLinkedLocationRenderer, Func<T, bool> excludeLocation, int level)
        {
            maxLevel = level;

            this.rootLocations = rootLocations;

            this.locationRenderer = locationRenderer;

            this.notLinkedLocations = notLinkedLocations;

            this.notLinkedLocationRenderer = notLinkedLocationRenderer;

            this.ExcludeLocation = excludeLocation;

            scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);

            AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
        }

        public TreeRenderer(HtmlHelper htmlHelper, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> notLinkedLocations, Func<T, string> notLinkedLocationRenderer, Func<T, bool> excludeLocation, T currentLocation, Func<T, string> currentLocationRenderer, int level)
        {
            maxLevel = level;

            this.rootLocations = rootLocations;

            this.locationRenderer = locationRenderer;

            this.notLinkedLocations = notLinkedLocations;

            this.notLinkedLocationRenderer = notLinkedLocationRenderer;

            this.ExcludeLocation = excludeLocation;

            this.CurrentLocation = currentLocation;

            this.currentLocationRenderer = currentLocationRenderer;

            scriptContainer = new ScriptContainer(htmlHelper.ViewContext.HttpContext);

            AuthorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
        }

        public virtual MvcHtmlString Render(string browserName, string liClass, string ulClass, string controller, string action, HtmlHelper htmlHelper, bool showOnlyEnabled)
        {
            return Render(browserName, liClass, ulClass, controller, action, htmlHelper, showOnlyEnabled, false);
        }

        public virtual MvcHtmlString Render(string browserName, string liClass, string ulClass, string controller, string action, HtmlHelper htmlHelper, bool showOnlyEnabled, bool disableRoot)
        {
            sb = new StringBuilder();
            sbFunctions = new StringBuilder();

            if (rootLocations.Count > 0)
            {
                rootType = rootLocations.First().GetType();
            }

            if (notLinkedLocations == null)
            {
                notLinkedLocations = new List<T>();
            }

            if (ExcludeLocation == null)
            {
                // No se excluye nada por defecto
                ExcludeLocation = c => false;
            }

            if (disableRoot)
            {
                RenderLocations(browserName, liClass, ulClass, controller, action, rootLocations, true, htmlHelper, 0, false, showOnlyEnabled, true);
            }
            else
            {
                RenderLocations(browserName, liClass, ulClass, controller, action, rootLocations, true, htmlHelper, 0, false, showOnlyEnabled);
            }

            return new MvcHtmlString(sb.ToString());
        }

        protected virtual void RenderLocations(string browserName, string liClass, string ulClass, string controller, string action, IEnumerable<T> locations, bool root, HtmlHelper htmlHelper, int level, bool print, bool showOnlyEnabled)
        {
            RenderLocations(browserName, liClass, ulClass, controller, action, locations, root, htmlHelper, level, print, showOnlyEnabled, false);
        }

        /// <summary>
        /// Recursively walks the location tree outputting it as hierarchical UL/LI elements
        /// </summary>
        protected virtual void RenderLocations(string browserName, string liClass, string ulClass, string controller, string action, IEnumerable<T> locations, bool root, HtmlHelper htmlHelper, int level, bool print, bool showOnlyEnabled, bool disableRoot)
        {

            StringBuilder result = null;

            if (root && locations != null && locations.Any() && controller.ToLower() == "organizations")
            {
                var rootOrganization = locations.First() as Organization;
                if (rootOrganization != null)
                {
                    result = TemporalDatasUtils.Sessions.TreeSession.Get(browserName + "_" + rootOrganization.Code + "_" + mode, TemporalDatasUtils.Sessions.TreeSession.OrganizationBrowser);
                }
            }


            if (result == null || result.ToString().IsNullOrEmpty())
            {
                if (locations == null)
                {
                    return;
                }

                if (!locations.Any())
                {
                    return;
                }

                sb.Append(root ? string.Format("<ul id='{0}' class='{1}'>", browserName, ulClass) : "<ul>");

                level++;

                if (level <= maxLevel || print)
                {
                    foreach (var location in locations)
                    {
                        // Compruebe que el usuario actual tiene permisos para ver el nodo
                        var allow = true;
                        if (location as INode != null)
                        {
                            allow = AuthorizationService.CheckStaticAccess("View", htmlHelper.ViewContext.HttpContext.User, location as StaticContent);
                        }

                        var excluded = ExcludeLocation(location);

                        var enabled = true;

                        if (showOnlyEnabled && location.GetType().GetProperties().Any(x => x.Name == "Enabled"))
                        {
                            var value = location.GetType().GetProperty("Enabled").GetValue(location, null);
                            bool.TryParse(value.ToString(), out enabled);
                        }

                        if (allow && !excluded && enabled)
                        {
                            // Comprobamos que el item a pintar no.C sea el seleccionado, de este modo evitamos pintar a él mismo o a alguno de sus hijos
                            if (!EqualityComparer<T>.Default.Equals(location, excludedLocation))
                            {
                                bool isCurrent = EqualityComparer<T>.Default.Equals(location, CurrentLocation);

                                bool printPath = selectedLocations != null && selectedLocations.Where(x => x.Id.Equals(location.Id)).Count() > 0;

                                IEnumerable<T> children;
                                if (controller.ToLower() == "organizations")
                                {
                                    children = location.Children.Where(c => !c.Equals(excludedLocation)).Take(GlobalSettings.Current.NumSubfolderOnBrowser + 1);
                                }
                                else
                                {
                                    children = GetChildren(location);
                                }

                                sb.Append(string.Format("<li id=\"{0}\" class=\"{1}\"><span class='{2}'>", location.Id, root ? "open" : children.Any() ? string.Format("hasChildren {0}", (level < maxLevel || printPath) ? "open" : "") : "", string.Format("{0} {1}", location.GetType().Name, isCurrent ? "selected" : string.Empty)));

                                bool noLinked = notLinkedLocations.Contains(location);

                                if (noLinked)
                                {
                                    sb.Append(notLinkedLocationRenderer(location));
                                }

                                if (isCurrent)
                                {
                                    sb.AppendFormat("<b>{0}</b>", currentLocationRenderer(location));
                                }

                                //disableRoot = si es root no se crea link
                                if (disableRoot && root && !(htmlHelper.ViewContext.HttpContext.User.IsInRole(Role.Partner) || htmlHelper.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) || htmlHelper.ViewContext.HttpContext.User.IsInRole(Role.Admin)))
                                {
                                    sb.Append(locationRenderer(location));
                                    noLinked = true;
                                }

                                if (!noLinked && !isCurrent)
                                {
                                    if (!string.IsNullOrEmpty(controller))
                                    {
                                        sb.Append(htmlHelper.ActionLink(locationRenderer(location), action, controller, new { parentId = location.Id }, new { }));
                                    }
                                    else
                                    {
                                        sb.Append(locationRenderer(location));
                                    }
                                }

                                sb.Append("</span>");
                                var childrenOrdered = OrderLocations(children);
                                RenderLocations(string.Empty, liClass, ulClass, controller, action, childrenOrdered, false, htmlHelper, level, printPath, showOnlyEnabled);
                                sb.Append("</li>");
                            }
                        }
                    }
                }

                sb.Append("</ul>");

                if (root && locations != null && locations.Any() && controller.ToLower() == "organizations")
                {
                    var rootOrganization = locations.First() as Organization;
                    if (rootOrganization != null)
                    {
                        TemporalDatasUtils.Sessions.TreeSession.Set(browserName + "_" + rootOrganization.Code + "_" + mode, sb, TemporalDatasUtils.Sessions.TreeSession.OrganizationBrowser);
                    }
                }

            }
            else
            {
                sb = result;
            }


            if (!root) return;

            sbFunctions.Append("$(document).ready(function() {");
            sbFunctions.AppendFormat(string.Format("$(\"#{0}\").treeview(", browserName));
            sbFunctions.Append("{ collapsed: true,persist:\"location\",toggle:function(){toggleElement($(this));}}");
            sbFunctions.Append(");");
            sbFunctions.Append("});");

            scriptContainer.Add(sbFunctions.ToString());
        }

        public virtual IEnumerable<T> GetChildren(T location)
        {
            var children = from c in location.Children
                           where !c.Equals(excludedLocation)
                           select c;

            return children;
        }

        public virtual IEnumerable<T> OrderLocations(IEnumerable<T> locations)
        {
            return locations.OrderBy(x => x.Name);
        }
    }
}