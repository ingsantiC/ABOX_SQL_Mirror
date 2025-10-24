namespace Adapting.Document.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Metadata;
    using Network.Web.Helpers;
    using Network.Utils;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Web.Mvc.Html;
    using Domain;


    public class DocumentTypeTreeRenderer : TreeRenderer<EntityTypeBase, Guid>
    {
        public DocumentTypeTreeRenderer(HtmlHelper htmlHelper, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, int level) : base(htmlHelper, rootLocations, locationRenderer, level)
        {
        }

        public DocumentTypeTreeRenderer(HtmlHelper htmlHelper, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, int level, Func<EntityTypeBase, bool> excludeLocation) : base(htmlHelper, rootLocations, locationRenderer, level, excludeLocation)
        {
        }

        public DocumentTypeTreeRenderer(HtmlHelper htmlHelper, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, EntityTypeBase excludedLocation, int level) : base(htmlHelper, rootLocations, locationRenderer, excludedLocation, level)
        {
        }

        public DocumentTypeTreeRenderer(HtmlHelper htmlHelper, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, IList<EntityTypeBase> selectedLocations, int level) : base(htmlHelper, rootLocations, locationRenderer, selectedLocations, level)
        {
        }

        public DocumentTypeTreeRenderer(HtmlHelper htmlHelper, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, IList<EntityTypeBase> selectedLocations, Func<EntityTypeBase, bool> excludeLocation, int level) : base(htmlHelper, rootLocations, locationRenderer, selectedLocations, excludeLocation, level)
        {
        }

        public DocumentTypeTreeRenderer(IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, int level) : base(rootLocations, locationRenderer, level)
        {
        }

        public DocumentTypeTreeRenderer(HtmlHelper htmlHelper, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, EntityTypeBase excludedLocation, IList<EntityTypeBase> notLinkedLocations, Func<EntityTypeBase, string> notLinkedLocationRenderer, int level) : base(htmlHelper, rootLocations, locationRenderer, excludedLocation, notLinkedLocations, notLinkedLocationRenderer, level)
        {
        }

        public DocumentTypeTreeRenderer(HtmlHelper htmlHelper, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, EntityTypeBase excludedLocation, IList<EntityTypeBase> notLinkedLocations, Func<EntityTypeBase, string> notLinkedLocationRenderer, int level, string modeType)
            : base(htmlHelper, rootLocations, locationRenderer, excludedLocation, notLinkedLocations, notLinkedLocationRenderer, level, modeType)
        {
        }

        public DocumentTypeTreeRenderer(HtmlHelper htmlHelper, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, IList<EntityTypeBase> notLinkedLocations, Func<EntityTypeBase, string> notLinkedLocationRenderer, int level) : base(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, level)
        {
        }

        public DocumentTypeTreeRenderer(HtmlHelper htmlHelper, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, IList<EntityTypeBase> notLinkedLocations, Func<EntityTypeBase, string> notLinkedLocationRenderer, Func<EntityTypeBase, bool> excludeLocation, int level) : base(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, excludeLocation, level)
        {
        }

        public DocumentTypeTreeRenderer(HtmlHelper htmlHelper, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, IList<EntityTypeBase> notLinkedLocations, Func<EntityTypeBase, string> notLinkedLocationRenderer, Func<EntityTypeBase, bool> excludeLocation, EntityTypeBase currentLocation, Func<EntityTypeBase, string> currentLocationRenderer, int level) : base(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, excludeLocation, currentLocation, currentLocationRenderer, level)
        {
        }
        
        public override IEnumerable<EntityTypeBase> OrderLocations(IEnumerable<EntityTypeBase> locations)
        {
            IEnumerable<EntityTypeBase> locationsOrdered = DocumentSettings.Current.OrderDocumentTypesByName ? locations.OrderBy(x => x.Name) : locations.OrderBy(x => x.Code);
            return locationsOrdered;
        }

        public override MvcHtmlString Render(string browserName, string liClass, string ulClass, string controller, string action, HtmlHelper htmlHelper, bool showOnlyEnabled)
        {
            sb = new StringBuilder();
            sbFunctions = new StringBuilder();

            rootType = typeof(EntityTypeBase);

            if (notLinkedLocations == null)
            {
                notLinkedLocations = new List<EntityTypeBase>();
            }

            if (ExcludeLocation == null)
            {
                // No se excluye nada por defecto
                ExcludeLocation = c => false;
            }

            RenderLocations(browserName, liClass, ulClass, controller, action, rootLocations, true, htmlHelper, 0, false, showOnlyEnabled);

            return new MvcHtmlString(sb.ToString());
        }

        /// <summary>
        /// Recursively walks the location tree outputting it as hierarchical UL/LI elements
        /// </summary>
        protected override void RenderLocations(string browserName, string liClass, string ulClass, string controller, string action, IEnumerable<EntityTypeBase> locations, bool root, HtmlHelper htmlHelper, int level, bool print, bool showOnlyEnabled)
        {
            StringBuilder result = null;

            if (root && locations != null && locations.Any())
            {
                var rootCode = locations.First().Code;
                result = TemporalDatasUtils.Sessions.TreeSession.Get(browserName + "_" + rootCode + "_" + mode, TemporalDatasUtils.Sessions.TreeSession.DocumentTypes);
            }

            if (result == null || result.ToString().IsNullOrEmpty())
            {

                var regularExpression = "";
                switch (mode)
                {
                    case "In":
                        regularExpression = DocumentSettings.Current.ModeInRegularExpression;
                        break;
                    case "Out":
                        regularExpression = DocumentSettings.Current.ModeOutRegularExpression;
                        break;
                    case "Normal":
                        regularExpression = DocumentSettings.Current.ModeNormalRegularExpression;
                        break;
                }
                var expReg = new Regex(@"^" + regularExpression + "$");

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
                    foreach (var location in locations.Where(x => !x.Inactive))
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

                                var docType = location as DocumentType;
                                if (children.Any() || string.IsNullOrEmpty(regularExpression) ||
                                    expReg.IsMatch(docType.Code))
                                {
                                    sb.Append(string.Format("<li id=\"{0}\" class=\"{1}\"><span class='{2}'>",
                                        location.Id,
                                        root
                                            ? "open"
                                            : children.Any()
                                                ? string.Format("hasChildren {0}",
                                                    (level < MaxLevel || printPath) ? "open" : "")
                                                : "",
                                        string.Format("{0} {1}", location.GetType().Name,
                                            isCurrent ? "selected" : string.Empty)));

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
                                        if (!string.IsNullOrEmpty(controller))
                                        {
                                            sb.Append(htmlHelper.ActionLink(locationRenderer(location), action,
                                                controller, new {parentId = location.Id}, new {}));
                                        }
                                        else
                                        {
                                            sb.Append(locationRenderer(location));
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
                }

                sb.Append("</ul>");

                if (root && locations != null && locations.Any())
                {
                    var rootCode = locations.First().Code;
                    TemporalDatasUtils.Sessions.TreeSession.Set(browserName + "_" + rootCode + "_" + mode, sb, TemporalDatasUtils.Sessions.TreeSession.DocumentTypes);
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
    }
}
