namespace Adapting.Document.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Common.Interfaces;
    using Core.Contents;
    using Network.Web.Helpers;

    public static class TreePermissionsReportHtmlHelper
    {
        public static MvcHtmlString RenderPermissionsReportTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, IList<T> rootLocations, Func<T, string> locationRenderer, IEntity<Guid> entity) where T : IComposite<T>, IEntity<TId>
        {
            return new TreePermissionsReportRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, entity).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString RenderPermissionsReportTree<T, TId>(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, IList<T> rootLocations, Func<T, string> locationRenderer, IEntity<Guid> entity, int level) where T : IComposite<T>, IEntity<TId>
        {
            return new TreePermissionsReportRenderer<T, TId>(htmlHelper, rootLocations, locationRenderer, entity, level).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }
    }


    public class TreePermissionsReportRenderer<T, TId> : TreeRenderer<T, TId> where T : IComposite<T>, IEntity<TId>
    {
        private IEntity<Guid> entity;
        private ContentPermissionLevel permissionType = ContentPermissionLevel.None;

        public TreePermissionsReportRenderer(HtmlHelper htmlHelper, IList<T> rootLocations, Func<T, string> locationRenderer, IEntity<Guid> entity)
            : base(htmlHelper, rootLocations, locationRenderer, 2)
        {
            this.entity = entity;
        }

        public TreePermissionsReportRenderer(HtmlHelper htmlHelper, IList<T> rootLocations, Func<T, string> locationRenderer, IEntity<Guid> entity, int level)
            : base(htmlHelper, rootLocations, locationRenderer, level)
        {
            this.entity = entity;
        }

        public TreePermissionsReportRenderer(IList<T> rootLocations, Func<T, string> locationRenderer, IEntity<Guid> entity, int level)
            : base(rootLocations, locationRenderer, level)
        {
            this.entity = entity;
        }

        public TreePermissionsReportRenderer(HtmlHelper htmlHelper, IList<T> rootLocations, Func<T, string> locationRenderer, IList<T> notLinkedLocations, Func<T, string> notLinkedLocationRenderer, IEntity<Guid> entity, int level)
            : base(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, level)
        {
            this.entity = entity;
        }

        protected override void RenderLocations(string browserName, string liClass, string ulClass, string controller, string action, IEnumerable<T> locations, bool root, HtmlHelper htmlHelper, int level, bool print, bool showOnlyEnabled)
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

            if (level <= MaxLevel || print)
            {

                foreach (var location in locations)
                {
                    if (location as INode != null)
                    {
                        permissionType = AuthorizationService.GetPermissionLevel(entity, location as StaticContent);
                    }


                    if (!EqualityComparer<T>.Default.Equals(location, excludedLocation))
                    {

                        var printPath = (SelectedLocations != null && SelectedLocations.Contains(location));


                        var children = from c in location.Children
                                       where c.GetType().IsAssignableFrom(rootType)
                                       select c;

                        sb.Append(string.Format("<li id=\"{0}\" class=\"{1}\"><span class='{2}'>",
                                                location.Id,
                                                root
                                                    ? "open"
                                                    : children.Any()
                                                          ? string.Format("hasChildren {0}",
                                                                          (level < MaxLevel || printPath) ? "open" : "")
                                                          : "",
                                                permissionType));


                        var notLinked = false;
                        if (notLinkedLocations.Contains(location))
                        {
                            notLinked = true;
                        }

                        if (!string.IsNullOrEmpty(controller))
                        {
                            if (notLinked)
                            {
                                sb.Append(notLinkedLocationRenderer(location));

                            }
                            else
                            {
                                sb.Append(htmlHelper.ActionLink(locationRenderer(location), action, controller,
                                                                new { parentId = location.Id }, new { }));
                            }

                        }
                        else
                        {
                            sb.Append(notLinked ? notLinkedLocationRenderer(location) : locationRenderer(location));
                        }

                        sb.Append("</span>");

                        RenderLocations(string.Empty, liClass, ulClass, controller, action, children, false,
                                        htmlHelper, level, print, showOnlyEnabled);

                        sb.Append("</li>");

                    }
                }
            }

            sb.Append("</ul>");

            if (!root) return;

            sbFunctions.Append("$(document).ready(function() {");
            sbFunctions.AppendFormat(string.Format("$(\"#{0}\").treeview(", browserName));
            sbFunctions.Append("{ collapsed: true,persist:\"location\",toggle:function(){toggleElement($(this));}}");
            sbFunctions.Append(");");
            sbFunctions.Append("});");

            if (scriptContainer != null)
            {
                scriptContainer.Add(sbFunctions.ToString());
            }
        }
    }
}
