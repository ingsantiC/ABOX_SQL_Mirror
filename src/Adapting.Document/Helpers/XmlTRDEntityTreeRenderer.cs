
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Web.Mvc.Html;

namespace Adapting.Document.Helpers
{
    using Adapting.Core.Web.Extensions;
    using Adapting.Document.Domain;
    using Adapting.Document.Services;
    using Adapting.Document.Utils;
    using Adapting.Network.Web.Helpers;
    using Microsoft.Practices.ServiceLocation;

    public class XmlTRDEntityTreeRenderer : TreeRenderer<Trd, Guid>
    {
        public bool ShowCode { get; set; }

        public XmlTRDEntityTreeRenderer(HtmlHelper htmlHelper, IList<Trd> rootLocations, Func<Trd, string> locationRenderer, int level) : base(htmlHelper, rootLocations, locationRenderer, level)
        {
        }

        public XmlTRDEntityTreeRenderer(HtmlHelper htmlHelper, IList<Trd> rootLocations, Func<Trd, string> locationRenderer, int level, Func<Trd, bool> excludeLocation) : base(htmlHelper, rootLocations, locationRenderer, level, excludeLocation)
        {
        }

        public XmlTRDEntityTreeRenderer(HtmlHelper htmlHelper, IList<Trd> rootLocations, Func<Trd, string> locationRenderer, Trd excludedLocation, int level) : base(htmlHelper, rootLocations, locationRenderer, excludedLocation, level)
        {
        }

        public XmlTRDEntityTreeRenderer(HtmlHelper htmlHelper, IList<Trd> rootLocations, Func<Trd, string> locationRenderer, IList<Trd> selectedLocations, int level) : base(htmlHelper, rootLocations, locationRenderer, selectedLocations, level)
        {
        }

        // Custom
        public XmlTRDEntityTreeRenderer(HtmlHelper htmlHelper, IList<Trd> rootLocations, Func<Trd, string> locationRenderer, IList<Trd> selectedLocations, int level, bool showCode = false) : base(htmlHelper, rootLocations, locationRenderer, selectedLocations, level)
        {
            ShowCode = showCode;
        }

        public XmlTRDEntityTreeRenderer(HtmlHelper htmlHelper, IList<Trd> rootLocations, Func<Trd, string> locationRenderer, IList<Trd> selectedLocations, Func<Trd, bool> excludeLocation, int level) : base(htmlHelper, rootLocations, locationRenderer, selectedLocations, excludeLocation, level)
        {
        }

        public XmlTRDEntityTreeRenderer(IList<Trd> rootLocations, Func<Trd, string> locationRenderer, int level) : base(rootLocations, locationRenderer, level)
        {
        }

        public XmlTRDEntityTreeRenderer(HtmlHelper htmlHelper, IList<Trd> rootLocations, Func<Trd, string> locationRenderer, Trd excludedLocation, IList<Trd> notLinkedLocations, Func<Trd, string> notLinkedLocationRenderer, int level) : base(htmlHelper, rootLocations, locationRenderer, excludedLocation, notLinkedLocations, notLinkedLocationRenderer, level)
        {
        }

        public XmlTRDEntityTreeRenderer(HtmlHelper htmlHelper, IList<Trd> rootLocations, Func<Trd, string> locationRenderer, IList<Trd> notLinkedLocations, Func<Trd, string> notLinkedLocationRenderer, int level) : base(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, level)
        {
        }

        public XmlTRDEntityTreeRenderer(HtmlHelper htmlHelper, IList<Trd> rootLocations, Func<Trd, string> locationRenderer, IList<Trd> notLinkedLocations, Func<Trd, string> notLinkedLocationRenderer, Func<Trd, bool> excludeLocation, int level) : base(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, excludeLocation, level)
        {
        }

        public XmlTRDEntityTreeRenderer(HtmlHelper htmlHelper, IList<Trd> rootLocations, Func<Trd, string> locationRenderer, IList<Trd> notLinkedLocations, Func<Trd, string> notLinkedLocationRenderer, Func<Trd, bool> excludeLocation, Trd currentLocation, Func<Trd, string> currentLocationRenderer, int level) : base(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, excludeLocation, currentLocation, currentLocationRenderer, level)
        {
        }

        public override IEnumerable<Trd> OrderLocations(IEnumerable<Trd> locations)
        {
            IEnumerable<Trd> locationsOrdered = DocumentSettings.Current.OrderDocumentTypesByName ? locations.OrderBy(x => x.Name) : locations.OrderBy(x => x.Code);
            return locationsOrdered;
        }
        

        /// <summary>
        /// Recursively walks the location tree outputting it as hierarchical UL/LI elements
        /// </summary>
        protected override void RenderLocations(string browserName, string liClass, string ulClass, string controller, string action, IEnumerable<Trd> locations, bool root, HtmlHelper htmlHelper, int level, bool print, bool showOnlyEnabled)
        {
            StringBuilder result = new StringBuilder();

            if (result == null || string.IsNullOrEmpty(result.ToString()))
            {
                if (locations == null)
                {
                    return;
                }

                if (!locations.Any())
                {
                    return;
                }

                Guid versionId = locations.FirstOrDefault() != null ? locations.FirstOrDefault().TrdVersionId : Guid.Empty;

                sb.Append(root ? string.Format("<ul id='{0}' class='{1}'>", browserName, ulClass) : "<ul>");

                if (root && versionId != Guid.Empty)
                {
                    var trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>();
                    var version = trdVersionService.GetTrdVersion(versionId);

                    if (version != null)
                    {
                        string dateTimeVersion = string.Empty;
                        if (version.ActivationDate != null)
                        {
                            dateTimeVersion = version.ActivationDate?.ToString("dd/MM/yyyy");
                        }
                        else if (version.StartDateOfPeriod != null && version.EndDateOfPeriod != null)
                        {
                            dateTimeVersion = string.Format("{0} - {1}", version.StartDateOfPeriod?.ToString("dd/MM/yyyy"), version.EndDateOfPeriod?.ToString("dd/MM/yyyy"));
                        }

                        if (version.IsActive)
                        {
                            dateTimeVersion = "(" + dateTimeVersion + " " + htmlHelper.Resource("Core, Current") + ")";
                        }
                        else
                        {
                            dateTimeVersion = "(" + dateTimeVersion + ")";
                        }

                        sb.Append(string.Format("<li id=\"null\" class=\"open\"><span>V {0} {1}</span>", version.VersionLabel, dateTimeVersion));
                        sb.Append("<ul>");
                    }
                }

                level++;

                if (level <= MaxLevel || print)
                {
                    foreach (var location in locations)
                    {
                        var excluded = ExcludeLocation(location);

                        var enabled = true;

                        if (showOnlyEnabled && location.GetType().GetProperties().Any(x => x.Name == "Enabled"))
                        {
                            var value = location.GetType().GetProperty("Enabled").GetValue(location, null);
                            bool.TryParse(value.ToString(), out enabled);
                        }

                        if (!excluded && enabled)
                        {
                            // Comprobamos que el item a pintar no.C sea el seleccionado, de este modo evitamos pintar a él mismo o a alguno de sus hijos
                            if (location != excludedLocation)
                            {
                                bool isCurrent = location == CurrentLocation;

                                var printPath = SelectedLocations != null && SelectedLocations.Contains(location);

                                var children = GetChildren(location);

                                var entityTypeRefService = ServiceLocator.Current.GetInstance<IEntityTypeRefService>();
                                var entityTypeRef = entityTypeRefService.GetEntityTypeRef(location.EntityTypeRefId);

                                var className = entityTypeRef != null ? entityTypeRef.Code.ToLower() : string.Empty;

                                sb.Append(string.Format("<li id=\"{0}\" class=\"{1}\"><span class='{2}' title='{3}'>", location.Id,
                                    root
                                        ? "open"
                                        : children.Any()
                                            ? string.Format("hasChildren {0}",
                                                (level < MaxLevel || printPath) ? "open" : "")
                                            : "",
                                    string.Format("{0} {1} {2}", location.GetType().Name,
                                        isCurrent ? "selected" : string.Empty, className), location.Code));

                                bool noLinked = notLinkedLocations.Contains(location);

                                if (noLinked)
                                {
                                    sb.Append(notLinkedLocationRenderer(location));
                                }

                                if (isCurrent)
                                {
                                    sb.AppendFormat("<b>{0}</b>", currentLocationRenderer(location));
                                }

                                if (!noLinked && !isCurrent)
                                {
                                    var formatName = "[" + location.Code + "] " + locationRenderer(location);

                                    if (!string.IsNullOrEmpty(controller))
                                    {
                                        if (location.EntityRefId != null && location.EntityRefId != Guid.Empty)
                                        {
                                            var _controller = ToolsTrdVersion.GetControllerByEntityRef(entityTypeRef.Entity);

                                            sb.Append(htmlHelper.ActionLink(ShowCode ? formatName : locationRenderer(location), "Show", _controller,
                                                new { Id = location.EntityRefId }, new { }));
                                        }
                                        else
                                        {
                                            sb.Append(ShowCode ? formatName : locationRenderer(location));
                                        }
                                    }
                                    else
                                    {
                                        sb.Append(ShowCode ? formatName : locationRenderer(location));
                                    }
                                }

                                sb.Append("</span>");
                                var childrenOrdered = OrderLocations(children);
                                RenderLocations(string.Empty, liClass, ulClass, controller, action, childrenOrdered,
                                    false, htmlHelper, level, printPath, showOnlyEnabled);
                                sb.Append("</li>");
                            }
                        }
                    }
                }

                if (root)
                {
                    sb.Append("</ul>");
                    sb.Append("</li>");
                }
                sb.Append("</ul>");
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
    }
}
