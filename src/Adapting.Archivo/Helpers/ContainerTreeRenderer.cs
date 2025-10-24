using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Network.Utils;
using Adapting.Network.Web.Helpers;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Helpers
{
    public class ContainerTreeRenderer : TreeRenderer<Container, Guid>
    {
        public ContainerTreeRenderer(HtmlHelper htmlHelper, IList<Container> rootLocations, Func<Container, string> locationRenderer, int level)
            : base(htmlHelper, rootLocations, locationRenderer, level)
        {
        }

        public ContainerTreeRenderer(HtmlHelper htmlHelper, IList<Container> rootLocations, Func<Container, string> locationRenderer, Container excludedLocation, int level)
            : base(htmlHelper, rootLocations, locationRenderer, excludedLocation, level)
        {
        }

        public ContainerTreeRenderer(HtmlHelper htmlHelper, IList<Container> rootLocations, Func<Container, string> locationRenderer, IList<Container> selectedLocations, int level)
            : base(htmlHelper, rootLocations, locationRenderer, selectedLocations, level)
        {
        }

        public ContainerTreeRenderer(HtmlHelper htmlHelper, IList<Container> rootLocations, Func<Container, string> locationRenderer, IList<Container> selectedLocations, Func<Container, bool> excludeLocation, int level)
            : base(htmlHelper, rootLocations, locationRenderer, selectedLocations, excludeLocation, level)
        {
        }

        public ContainerTreeRenderer(IList<Container> rootLocations, Func<Container, string> locationRenderer, int level)
            : base(rootLocations, locationRenderer, level)
        {
        }

        public ContainerTreeRenderer(HtmlHelper htmlHelper, IList<Container> rootLocations, Func<Container, string> locationRenderer, Container excludedLocation, IList<Container> notLinkedLocations, Func<Container, string> notLinkedLocationRenderer, int level)
            : base(htmlHelper, rootLocations, locationRenderer, excludedLocation, notLinkedLocations, notLinkedLocationRenderer, level)
        {
        }

        public ContainerTreeRenderer(HtmlHelper htmlHelper, IList<Container> rootLocations, Func<Container, string> locationRenderer, IList<Container> notLinkedLocations, Func<Container, string> notLinkedLocationRenderer, int level)
            : base(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, level)
        {
        }

        public ContainerTreeRenderer(HtmlHelper htmlHelper, IList<Container> rootLocations, Func<Container, string> locationRenderer, IList<Container> notLinkedLocations, Func<Container, string> notLinkedLocationRenderer, Func<Container, bool> excludeLocation, int level)
            : base(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, excludeLocation, level)
        {
        }

        public ContainerTreeRenderer(HtmlHelper htmlHelper, IList<Container> rootLocations, Func<Container, string> locationRenderer, IList<Container> notLinkedLocations, Func<Container, string> notLinkedLocationRenderer, Func<Container, bool> excludeLocation, Container currentLocation, Func<Container, string> currentLocationRenderer, int level)
            : base(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, excludeLocation, currentLocation, currentLocationRenderer, level)
        {
        }
        public ContainerTreeRenderer(HtmlHelper htmlHelper, IList<Container> rootLocations, Func<Container, string> locationRenderer, IList<Container> notLinkedLocations, Func<Container, string> notLinkedLocationRenderer, Func<Container, bool> excludeLocation, Container currentLocation, Func<Container, string> currentLocationRenderer, int level, bool hasCaseFolders)
            : base(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, excludeLocation, currentLocation, currentLocationRenderer, level)
        {

        }


        public override MvcHtmlString Render(string browserName, string liClass, string ulClass, string controller, string action, HtmlHelper htmlHelper, bool showOnlyEnabled)
        {
            this.sb = new StringBuilder();
            this.sbFunctions = new StringBuilder();
            this.rootType = typeof(Container);
            if (this.notLinkedLocations == null)
                this.notLinkedLocations = new List<Container>();
            if (this.ExcludeLocation == null)
                this.ExcludeLocation = (c => false);
            this.RenderLocations(browserName, liClass, ulClass, controller, action, this.rootLocations, true, htmlHelper, 0, false, false);
            return new MvcHtmlString((this.sb).ToString());
        }

        private bool _fulltree = false;
        protected override void RenderLocations(string browserName, string liClass, string ulClass, string controller, string action, IEnumerable<Container> locations, bool root, HtmlHelper htmlHelper, int level, bool print, bool showOnlyEnabled)
        {
            StringBuilder result = null;
            var originalbrowserName = browserName;
            if (root)
            {
                var username = htmlHelper.ViewContext.Controller.ControllerContext.HttpContext.User.Identity.Name;
                result = TemporalDatasUtils.Sessions.TreeSession.Get(username, browserName, TemporalDatasUtils.Sessions.TreeSession.ContainerBrowser);
            }

            if (result == null || result.ToString().IsNullOrEmpty())
            {
                var archivoservice = ServiceLocator.Current.GetInstance<IArchivoService>();
                var isFullTree = browserName.Split('#');
                if (isFullTree.Length > 1 && isFullTree[1].Equals("full"))
                {
                    browserName = isFullTree[0];
                    _fulltree = true;
                }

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
                if (level <= MaxLevel || print)
                {
                    foreach (var location in locations)
                    {
                        // Comprobamos que el item a pintar no sea el seleccionado, de este modo evitamos pintar a él mismo o a alguno de sus hijos
                        if (location != excludedLocation)
                        {
                            var printPath = (SelectedLocations != null && SelectedLocations.Contains(location));
                            var current = (location == CurrentLocation);
                            var children = !_fulltree
                                ? archivoservice.FindChildContainers(location).Where(
                                    x => !((ContainerType)x.EntityType).AllowsDocuments)
                                : archivoservice.FindChildContainers(location);
                            var folderClass = location.GetTypeUnproxied().Name.ToLowerInvariant() == "container"
                                ? "container"
                                : location.GetTypeUnproxied().Name.ToLowerInvariant();

                            sb.Append(string.Format("<li id=\"{0}\" class=\"{1}\"><span class='{2}'>",
                                location.Code,
                                root
                                    ? "open"
                                    : children.Any()
                                        ? string.Format("hasChildren {0}", (level < MaxLevel || printPath) ? "open" : "")
                                        : "",
                                string.Format("{0} {1}", folderClass,
                                    (current || printPath) && !root ? "selected" : string.Empty)));

                            var noLinked = (notLinkedLocations.Contains(location));

                            if (noLinked)
                            {
                                sb.Append(notLinkedLocationRenderer(location));
                            }

                            if (current)
                            {
                                sb.AppendFormat("<b>{0}</b>", currentLocationRenderer(location));
                            }

                            if (!noLinked && !current)
                            {
                                if (!string.IsNullOrEmpty(controller))
                                {
                                    sb.Append(htmlHelper.ActionLink(locationRenderer(location), action, controller,
                                        new { parentId = location.Code }, new { }));
                                }
                                else
                                {
                                    sb.Append(locationRenderer(location));
                                }
                            }

                            sb.Append("</span>");

                            RenderLocations(string.Empty, liClass, ulClass, controller, action, children, false,
                                htmlHelper, level, printPath, false);

                            sb.Append("</li>");
                        }
                    }
                }
                sb.Append("</ul>");
                if (root)
                {
                    var username = htmlHelper.ViewContext.Controller.ControllerContext.HttpContext.User.Identity.Name;
                    TemporalDatasUtils.Sessions.TreeSession.Set(username, originalbrowserName, sb,
                        TemporalDatasUtils.Sessions.TreeSession.ContainerBrowser);
                }
                else
                {
                    return;
                }

            }
            else
            {
                sb = result;
            }
            sbFunctions.Append("$(document).ready(function() {");
            sbFunctions.AppendFormat(string.Format("$(\"#{0}\").treeview(", browserName));
            sbFunctions.Append("{ collapsed: true,persist:\"location\",toggle:function(){toggleElement($(this));}}");
            sbFunctions.Append(");");
            sbFunctions.Append("});");
            scriptContainer.Add(sbFunctions.ToString());
        }
    }
}
