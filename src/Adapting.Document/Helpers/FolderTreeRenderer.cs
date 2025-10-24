using Adapting.Network.Utils;

namespace Adapting.Document.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Web.Extensions;
    using Core.Web.Settings;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using Network.Web.Helpers;
    using Services;

    public class FolderTreeRenderer : TreeRenderer<Folder, Guid>
    {

        /// <summary>
        /// Carpetas con un numero de subcarpetas mayor al configurado.
        /// </summary>
        private IList<Folder> LargeFolders;
        private readonly bool hasExploreCaseFolders;
        /// <summary>
        /// Dibuja un árbol de carpetas a partir de ciertos criterios.
        /// </summary>
        /// <param name="htmlHelper">Helper HTML de MVC.</param>
        /// <param name="rootLocations">Elementos raíz.</param>
        /// <param name="locationRenderer">Delegado para dibujar los nodos.</param>
        /// <param name="level">Nivel máximo.</param>
        /// <param name="hasCaseFolders">Indica si el árbol va a tener expedientes</param>
        public FolderTreeRenderer(HtmlHelper htmlHelper, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, int level, bool hasCaseFolders)
            : base(htmlHelper, rootLocations, locationRenderer, level)
        {
            this.hasExploreCaseFolders = hasCaseFolders;
        }

        /// <summary>
        /// Dibuja un árbol de carpetas a partir de ciertos criterios.
        /// </summary>
        /// <param name="htmlHelper">Helper HTML de MVC.</param>
        /// <param name="rootLocations">Elementos raíz.</param>
        /// <param name="locationRenderer">Delegado para dibujar los nodos.</param>
        /// <param name="level">Nivel máximo.</param>
        /// /// <param name="excludeLocation">Delegado para discriminar los elementos a excluir.</param>
        /// <param name="hasCaseFolders">Indica si el árbol va a tener expedientes</param>
        public FolderTreeRenderer(HtmlHelper htmlHelper, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, int level, Func<Folder, bool> excludeLocation, bool hasCaseFolders)
            : base(htmlHelper, rootLocations, locationRenderer, level, excludeLocation)
        {
            this.hasExploreCaseFolders = hasCaseFolders;
        }

        /// <summary>
        /// Dibuja un árbol de carpetas a partir de ciertos criterios.
        /// </summary>
        /// <param name="htmlHelper">Helper HTML de MVC.</param>
        /// <param name="rootLocations">Elementos raíz.</param>
        /// <param name="locationRenderer">Delegado para dibujar los nodos.</param>
        /// <param name="level">Nivel máximo.</param>
        public FolderTreeRenderer(HtmlHelper htmlHelper, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, int level)
            : base(htmlHelper, rootLocations, locationRenderer, level)
        {
        }

        /// <summary>
        /// Dibuja un árbol de carpetas a partir de ciertos criterios.
        /// </summary>
        /// <param name="htmlHelper">Helper HTML de MVC.</param>
        /// <param name="rootLocations">Elementos raíz.</param>
        /// <param name="locationRenderer">Delegado para dibujar los nodos.</param>
        /// <param name="excludedLocation">Elemento a excluir del arbol.</param>
        /// <param name="level">Nivel máximo.</param>
        public FolderTreeRenderer(HtmlHelper htmlHelper, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, Folder excludedLocation, int level)
            : base(htmlHelper, rootLocations, locationRenderer, excludedLocation, level)
        {
        }

        /// <summary>
        /// Dibuja un árbol de carpetas a partir de ciertos criterios.
        /// </summary>
        /// <param name="htmlHelper">Helper HTML de MVC.</param>
        /// <param name="rootLocations">Elementos raíz.</param>
        /// <param name="locationRenderer">Delegado para dibujar los nodos.</param>
        /// <param name="selectedLocations">Lista de elementos seleccionados.</param>
        /// <param name="level">Nivel máximo.</param>
        public FolderTreeRenderer(HtmlHelper htmlHelper, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, IList<Folder> selectedLocations, int level)
            : base(htmlHelper, rootLocations, locationRenderer, selectedLocations, level)
        {
        }

        /// <summary>
        /// Dibuja un árbol de carpetas a partir de ciertos criterios.
        /// </summary>
        /// <param name="htmlHelper">Helper HTML de MVC.</param>
        /// <param name="rootLocations">Elementos raíz.</param>
        /// <param name="locationRenderer">Delegado para dibujar los nodos.</param>
        /// <param name="selectedLocations">Lista de elementos seleccionados.</param>
        /// <param name="excludeLocation">Delegado para discriminar los elementos a excluir.</param>
        /// <param name="level">Nivel máximo.</param>
        public FolderTreeRenderer(HtmlHelper htmlHelper, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, IList<Folder> selectedLocations, Func<Folder, bool> excludeLocation, int level)
            : base(htmlHelper, rootLocations, locationRenderer, selectedLocations, excludeLocation, level)
        {
        }

        /// <summary>
        /// Dibuja un árbol de carpetas a partir de ciertos criterios.
        /// </summary>
        /// <param name="rootLocations">Elementos raíz.</param>
        /// <param name="locationRenderer">Delegado para dibujar los nodos.</param>
        /// <param name="level">Nivel máximo.</param>
        public FolderTreeRenderer(IList<Folder> rootLocations, Func<Folder, string> locationRenderer, int level)
            : base(rootLocations, locationRenderer, level)
        {
        }

        /// <summary>
        /// Dibuja un árbol de carpetas a partir de ciertos criterios.
        /// </summary>
        /// <param name="htmlHelper">Helper HTML de MVC.</param>
        /// <param name="rootLocations">Elementos raíz.</param>
        /// <param name="locationRenderer">Delegado para dibujar los nodos.</param>
        /// <param name="notLinkedLocations">Listado de nodos no enlazados.</param>
        /// <param name="notLinkedLocationRenderer">Delegado para dibujar los nodos no enlazados.</param>
        /// <param name="level">Nivel máximo.</param>
        public FolderTreeRenderer(HtmlHelper htmlHelper, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, IList<Folder> notLinkedLocations, Func<Folder, string> notLinkedLocationRenderer, int level)
            : base(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, level)
        {
        }

        /// <summary>
        /// Dibuja un árbol de carpetas a partir de ciertos criterios.
        /// </summary>
        /// <param name="htmlHelper">Helper HTML de MVC.</param>
        /// <param name="rootLocations">Elementos raíz.</param>
        /// <param name="locationRenderer">Delegado para dibujar los nodos.</param>
        /// <param name="notLinkedLocations">Listado de nodos no enlazados.</param>
        /// <param name="notLinkedLocationRenderer">Delegado para dibujar los nodos no enlazados.</param>
        /// <param name="excludeLocation">Delegado para discriminar los elementos a excluir.</param>
        /// <param name="level">Nivel máximo.</param>
        public FolderTreeRenderer(HtmlHelper htmlHelper, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, IList<Folder> notLinkedLocations, Func<Folder, string> notLinkedLocationRenderer, Func<Folder, bool> excludeLocation, int level)
            : base(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, excludeLocation, level)
        {
        }

        /// <summary>
        /// Dibuja un árbol de carpetas a partir de ciertos criterios.
        /// </summary>
        /// <param name="htmlHelper">Helper HTML de MVC.</param>
        /// <param name="rootLocations">Elementos raíz.</param>
        /// <param name="locationRenderer">Delegado para dibujar los nodos.</param>
        /// <param name="notLinkedLocations">Listado de nodos no enlazados.</param>
        /// <param name="notLinkedLocationRenderer">Delegado para dibujar los nodos no enlazados.</param>
        /// <param name="excludeLocation">Delegado para discriminar los elementos a excluir.</param>
        /// <param name="currentLocation">Elemento seleccionado.</param>
        /// <param name="currentLocationRenderer">Delegado para dibujar el elemento seleccionado.</param>
        /// <param name="level">Nivel máximo.</param>
        /// <param name="hasCaseFolders">Indica si el árbol va a mostrar expedientes</param>
        public FolderTreeRenderer(HtmlHelper htmlHelper, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, IList<Folder> notLinkedLocations, Func<Folder, string> notLinkedLocationRenderer, Func<Folder, bool> excludeLocation, Folder currentLocation, Func<Folder, string> currentLocationRenderer, int level, bool hasCaseFolders)
            : base(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, notLinkedLocationRenderer, excludeLocation, currentLocation, currentLocationRenderer, level)
        {
            this.hasExploreCaseFolders = hasCaseFolders;
        }

        public override MvcHtmlString Render(string browserName, string liClass, string ulClass, string controller, string action, HtmlHelper htmlHelper, bool showOnlyEnabled)
        {
            sb = new StringBuilder();
            sbFunctions = new StringBuilder();

            rootType = typeof(Folder);

            if (notLinkedLocations == null)
            {
                notLinkedLocations = new List<Folder>();
            }

            if (ExcludeLocation == null)
            {
                // No se excluye nada por defecto
                ExcludeLocation = c => false;
            }

            RenderLocations(browserName, liClass, ulClass, controller, action, rootLocations, true, htmlHelper, 0, false, showOnlyEnabled);

            return new MvcHtmlString(sb.ToString());
        }

        protected override void RenderLocations(string browserName, string liClass, string ulClass, string controller, string action, IEnumerable<Folder> locations, bool root, HtmlHelper htmlHelper, int level, bool print, bool showOnlyEnabled)
        {
            StringBuilder result = null;

            if (root)
            {
                var username = htmlHelper.ViewContext.Controller.ControllerContext.HttpContext.User.Identity.Name;
                result = TemporalDatasUtils.Sessions.TreeSession.Get(username, browserName, TemporalDatasUtils.Sessions.TreeSession.FolderBrowser);
                
            }

            if (result == null || result.ToString().IsNullOrEmpty())
            {
                if (locations == null || !locations.Any())
                {
                    return;
                }

                if (root)
                {
                    sb.AppendFormat("<div id=\"foldertreewrapper_{0}\" class=\"foldertreewrapper\" > ", browserName);
                }


                sb.Append(root ? string.Format("<ul id='{0}' class='{1}'>", browserName, ulClass) : "<ul>");

                level++;

                if (level <= MaxLevel || print)
                {

                    foreach (var location in locations)
                    {
                        var excluded = ExcludeLocation(location);

                        if (!excluded)
                        {
                            // Comprobamos que el item a pintar no sea el seleccionado, de este modo evitamos pintar a él mismo o a alguno de sus hijos
                            if (location != excludedLocation)
                            {
                                var current = location == CurrentLocation;

                                var printPath = SelectedLocations != null && SelectedLocations.Contains(location);

                                var folderService = ServiceLocator.Current.GetInstance<IFolderService>();

                                int folderpage = 1;

                                // Voy a ver si hay algun valor guardado en sessión para esta carpeta para mostrar los hijos paginados.
                                var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

                                var foldertreeinfo = session.GetValue<FolderTreeFilter>("FolderTreeFilter");

                                if (foldertreeinfo != null)
                                {
                                    if (foldertreeinfo.FoldersInfo != null)
                                    {
                                        var folderInfo =
                                            foldertreeinfo.FoldersInfo.FirstOrDefault(x => x.Folder.Id == location.Id);

                                        if (folderInfo != null)
                                        {
                                            folderpage = folderInfo.Page;
                                        }
                                    }
                                }

                                // Por temas de rendimiento, no consultamos si tiene hijos... siempre decimos que tiene
                                var childCount = 1;

                                var folderClass = location.GetTypeUnproxied().Name.ToLowerInvariant();

                                string liclass;

                                if (root)
                                {
                                    liclass = "open";
                                }
                                else
                                {
                                    liclass = childCount > 0
                                        ? string.Format("hasChildren {0}", (level < this.MaxLevel || printPath)
                                            ? "open"
                                            : string.Empty)
                                        : string.Empty;
                                }


                                sb.Append(string.Format("<li id=\"{0}\" class=\"{1}\"><span class='{2}'>",
                                    location.Id, liclass,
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
                                            new {parentId = location.Id}, new {}));
                                    }
                                    else
                                    {
                                        sb.Append(locationRenderer(location));
                                    }
                                }

                                sb.Append("</span>");

                                if (childCount > 0)
                                {
                                    var children = hasExploreCaseFolders
                                        ? folderService.FindAllowedChildFoldersAndCaseFoldersPaged(location,
                                            HttpContext.Current.User, "View", 1,
                                            GlobalSettings.Current.NumSubfolderOnBrowser*folderpage, out childCount)
                                        : folderService.FindAllowedChidFoldersPaged(location, HttpContext.Current.User,
                                            "View", 1, GlobalSettings.Current.NumSubfolderOnBrowser*folderpage,
                                            out childCount);

                                    // Solo si tiene subcarpeta mandamos dibujar el siguiente nivel.
                                    RenderLocations(string.Empty, liClass, ulClass, controller, action, children, false,
                                        htmlHelper, level, printPath, showOnlyEnabled);
                                }

                                var nextlevel = level + 1;

                                if (DocumentSettings.Current.IsEnabledSeeMoreOnBrowser &&
                                    (nextlevel < MaxLevel || root || printPath))
                                {
                                    // Si es una carperta raiz y tiene mas de los numero permitidos para mostrar la añadimos a la lista para q se pueda ver mas carpetas
                                    if (this.LargeFolders == null)
                                    {
                                        this.LargeFolders = new List<Folder>();
                                    }

                                    // Excluimos las carpetas de mis documentos
                                    if (!location.Code.StartsWith("_mydocs"))
                                    {
                                        this.LargeFolders.Add(location);
                                    }
                                }

                                sb.Append("</li>");
                            }
                        }
                    }
                }

                sb.Append("</ul>");

                if (!root) return;

                if (DocumentSettings.Current.IsEnabledSeeMoreOnBrowser && this.LargeFolders != null &&
                    this.LargeFolders.Count > 0)
                {
                    var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

                    var foldertreeinfo = session.GetValue<FolderTreeFilter>("FolderTreeFilter");

                    // Si tengo carpetas con muchos hijos se pone al final un menu de acciones para ver mas.
                    sb.Append("<div id=\"divMoreFolders\">  Más carpetas de : &nbsp;");

                    sb.Append("<ul class=\"ulMoreFolders\">");

                    foreach (var folder in this.LargeFolders)
                    {
                        int page = 1;

                        if (foldertreeinfo != null)
                        {
                            if (foldertreeinfo.FoldersInfo != null)
                            {
                                var folderInfo = foldertreeinfo.FoldersInfo.FirstOrDefault(x => x.Id == folder.Id);

                                if (folderInfo != null)
                                {
                                    page = folderInfo.Page;
                                }
                            }
                        }

                        sb.Append("<li class=\"liMoreFolders\">");
                        sb.AppendFormat(
                            "<a href=\"#\" onclick=\"loadMoreFolders(this); return false;\" id=\"largeFolder_{0}\" class=\"vermas\">{1}</a> &nbsp;",
                            folder.Id, folder.Title.SingleString);

                        sb.Append(htmlHelper.Hidden(string.Format("largepage_{0}", folder.Id), page));
                        sb.Append("</li>");
                    }

                    sb.Append("</ul>");
                    sb.Append("</div>");



                    if (foldertreeinfo != null)
                    {
                        sb.AppendFormat("<div>{0}</div>",
                            htmlHelper.ActionLink(htmlHelper.Resource("Core, ResetFilter"), "ResetTreeFilter",
                                "Browser", new {Area = "Document"}, new {}));
                    }
                }

                if (root)
                {
                    sb.Append("</div>");
                    var username = htmlHelper.ViewContext.Controller.ControllerContext.HttpContext.User.Identity.Name;
                    TemporalDatasUtils.Sessions.TreeSession.Set(username, browserName, sb, TemporalDatasUtils.Sessions.TreeSession.FolderBrowser);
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
