namespace Adapting.Document.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using System.Text;
    using Common.Util;
    using Core.Membership;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using MvcContrib.UI.Html;
    using Core.Contents;
    using Common.Interfaces;
    using Core.Metadata;
    using Microsoft.Web.Mvc;
    using Network.Helpers.Parsers;
    using Network.Services;
    using Network.Web.Helpers;
    using Services;
    using System.Web;
    using System.Text.RegularExpressions;
    using System.Web.Routing;
    using Models;

    // TODO :: Fusionar SmartBrowser y SmartTypeBrowser
    public static class DocumentExtensions
    {
        public static MvcHtmlString DocumentTypeRenderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, EntityTypeBase excludedLocation, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer) 
        {
            if(!DocumentSettings.Current.OrderDocumentTypesByName)
            {
                locationRenderer = c => ("<a href=\"javascript:ClosePopup('" + c.Id + "','" + c.Name.SingleString.RemoveQuotes() + "');\"> " + c.Code + " - " + c.Name.SingleString + "") + "</a>";
            }

            return new DocumentTypeTreeRenderer(htmlHelper, rootLocations, locationRenderer, excludedLocation, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString DocumentTypeRenderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, EntityTypeBase excludedLocation, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, IList<EntityTypeBase> notLinkedLocations, Func<EntityTypeBase, string> notLinkedLocationRenderer) 
        {
            if (!DocumentSettings.Current.OrderDocumentTypesByName)
            {
                locationRenderer = c => ("<a href=\"javascript:ClosePopup('" + c.Id + "','" + c.Name.SingleString.RemoveQuotes() + "');\"> " + c.Code + " - " + c.Name.SingleString + "") + "</a>";
                notLinkedLocationRenderer = e => (string.Format("{0} - {1}", e.Code, e.Name.SingleString));
            }

            return new DocumentTypeTreeRenderer(htmlHelper, rootLocations, locationRenderer, excludedLocation, notLinkedLocations, notLinkedLocationRenderer, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString DocumentTypeRenderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, EntityTypeBase excludedLocation, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, IList<EntityTypeBase> notLinkedLocations, Func<EntityTypeBase, string> notLinkedLocationRenderer, string modeType)
        {
            if (!DocumentSettings.Current.OrderDocumentTypesByName)
            {
                locationRenderer = c => ("<a href=\"javascript:ClosePopup('" + c.Id + "','" + c.Name.SingleString.RemoveQuotes() + "');\"> " + c.Code + " - " + c.Name.SingleString + "") + "</a>";
                notLinkedLocationRenderer = e => (string.Format("{0} - {1}", e.Code, e.Name.SingleString));
            }

            return new DocumentTypeTreeRenderer(htmlHelper, rootLocations, locationRenderer, excludedLocation, notLinkedLocations, notLinkedLocationRenderer, maxLevel, modeType).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString DocumentTypeRenderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, string controller, string action, int maxLevel, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, IList<EntityTypeBase> selectedLocations)
        {
            return new DocumentTypeTreeRenderer(htmlHelper, rootLocations, locationRenderer, selectedLocations, maxLevel).Render(browserName, liClass, ulClass, controller, action, htmlHelper, false);
        }

        public static MvcHtmlString CaseFolderTypeRenderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, EntityTypeBase excludedLocation, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer)
        {
            if (!DocumentSettings.Current.OrderDocumentTypesByName)
            {
                locationRenderer = c => ("<a href=\"javascript:ClosePopup('" + c.Id + "','" + c.Name.SingleString.RemoveQuotes() + "');\"> " + c.Code + " - " + c.Name.SingleString + "") + "</a>";
            }

            return new CaseFolderTypeTreeRenderer(htmlHelper, rootLocations, locationRenderer, excludedLocation, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString CaseFolderTypeRenderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, EntityTypeBase excludedLocation, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, IList<EntityTypeBase> notLinkedLocations, Func<EntityTypeBase, string> notLinkedLocationRenderer)
        {
            if (!DocumentSettings.Current.OrderDocumentTypesByName)
            {
                locationRenderer = c => ("<a href=\"javascript:ClosePopup('" + c.Id + "','" + c.Name.SingleString.RemoveQuotes() + "');\"> " + c.Code + " - " + c.Name.SingleString + "") + "</a>";
                notLinkedLocationRenderer = e => (string.Format("{0} - {1}", e.Code, e.Name.SingleString));
            }

            return new CaseFolderTypeTreeRenderer(htmlHelper, rootLocations, locationRenderer, excludedLocation, notLinkedLocations, notLinkedLocationRenderer, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString CaseFolderTypeRenderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, string controller, string action, int maxLevel, IList<EntityTypeBase> rootLocations, Func<EntityTypeBase, string> locationRenderer, IList<EntityTypeBase> selectedLocations)
        {
            return new CaseFolderTypeTreeRenderer(htmlHelper, rootLocations, locationRenderer, selectedLocations, maxLevel).Render(browserName, liClass, ulClass, controller, action, htmlHelper, false);
        }

        /// <summary>
        /// Dibuja un explorador de carpetas de tipo árbol.
        /// </summary>
        /// <param name="htmlHelper">Helper</param>
        /// <param name="browserName">Nombre del elemento HTML del explorador.</param>
        /// <param name="liClass">Clase de los elementos li.</param>
        /// <param name="ulClass">Clase de los elementos ul.</param>
        /// <param name="maxLevel">Máximo nivel a mostrar en el explorador.</param>
        /// <param name="rootLocations">Ubicaciones raíz.</param>
        /// <param name="locationRenderer">Delegado encargado de dibujar los elementos.</param>
        /// <param name="selectedLocations">Listado de nodos seleccionados.</param>
        /// <param name="excludeLocations">Delegado para excluir elementos.</param>
        /// <returns>Html del árbol de carpetas.</returns>
        public static MvcHtmlString RenderFolderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, IList<Folder> selectedLocations, Func<Folder, bool> excludeLocations)
        {
            return new FolderTreeRenderer(htmlHelper, rootLocations, locationRenderer, selectedLocations,
                                          excludeLocations, maxLevel)
                .Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        /// <summary>
        /// Dibuja un explorador de carpetas de tipo árbol.
        /// </summary>
        /// <param name="htmlHelper">Helper</param>
        /// <param name="browserName">Nombre del elemento HTML del explorador.</param>
        /// <param name="liClass">Clase de los elementos li.</param>
        /// <param name="ulClass">Clase de los elementos ul.</param>
        /// <param name="maxLevel">Máximo nivel a mostrar en el explorador.</param>
        /// <param name="rootLocations">Ubicaciones raíz.</param>
        /// <param name="locationRenderer">Delegado encargado de dibujar los elementos.</param>
        /// <param name="notLinkedLocations">Elementos a mostrar sin enlace.</param>
        /// <param name="unlinkedLocationRenderer">Delegado encargado de dibujar los elementos no enlazados.</param>
        /// <returns>Html del árbol de carpetas.</returns>
        public static MvcHtmlString RenderFolderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, IList<Folder> notLinkedLocations, Func<Folder, string> unlinkedLocationRenderer)
        {
            return
                new FolderTreeRenderer(htmlHelper, rootLocations, locationRenderer, notLinkedLocations,
                                       unlinkedLocationRenderer, maxLevel)
                    .Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString RenderFolderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, IList<Folder> notLinkedLocations, Func<Folder, string> unlinkedLocationRenderer, Func<Folder, bool> excludedLocations)
        {
            return
                new FolderTreeRenderer(htmlHelper, rootLocations, locationRenderer, notLinkedLocations,
                                       unlinkedLocationRenderer, excludedLocations, maxLevel)
                    .Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString RenderFolderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, IList<Folder> notLinkedLocations, Func<Folder, string> unlinkedLocationRenderer, Func<Folder, bool> excludedLocations, Folder actualLocation, Func<Folder, string> actualLocationRenderer)
        {
            return RenderFolderTree(htmlHelper, browserName, liClass, ulClass, maxLevel, rootLocations, locationRenderer,
                                    notLinkedLocations, unlinkedLocationRenderer, excludedLocations, actualLocation,
                                    actualLocationRenderer, false);
        }

        ///<summary>
        /// Dibuja un explorador de carpetas de tipo árbol.
        /// </summary>
        /// <param name="htmlHelper">Helper</param>
        /// <param name="browserName">Nombre del elemento HTML del explorador.</param>
        /// <param name="liClass">Clase de los elementos li.</param>
        /// <param name="ulClass">Clase de los elementos ul.</param>
        /// <param name="maxLevel">Máximo nivel a mostrar en el explorador.</param>
        /// <param name="rootLocations">Ubicaciones raíz.</param>
        /// <param name="locationRenderer">Delegado encargado de dibujar los elementos.</param>
        /// <param name="notLinkedLocations">Elementos a mostrar sin enlace.</param>
        /// <param name="unlinkedLocationRenderer">Delegado encargado de dibujar los elementos no enlazados.</param>
        /// <param name="excludedLocations">Delegado para excluir elementos.</param>
        /// <param name="actualLocation">El elemento actual seleccionado.</param>
        /// <param name="actualLocationRenderer">Delegador para dibujar el elemento actual.</param>
        /// <returns>Html del árbol de carpetas.</returns>
        public static MvcHtmlString RenderFolderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, IList<Folder> notLinkedLocations, Func<Folder, string> unlinkedLocationRenderer, Func<Folder, bool> excludedLocations, Folder actualLocation, Func<Folder, string> actualLocationRenderer, bool hasCaseFolder)
        {
            return
                new FolderTreeRenderer(htmlHelper, rootLocations, locationRenderer, notLinkedLocations,
                                       unlinkedLocationRenderer, excludedLocations, actualLocation,
                                       actualLocationRenderer, maxLevel, hasCaseFolder)
                    .Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        /// <summary>
        /// Dibuja un explorador de carpetas de tipo árbol.
        /// </summary>
        /// <param name="htmlHelper">Helper</param>
        /// <param name="browserName">Nombre del elemento HTML del explorador.</param>
        /// <param name="liClass">Clase de los elementos li.</param>
        /// <param name="ulClass">Clase de los elementos ul.</param>
        /// <param name="maxLevel">Máximo nivel a mostrar en el explorador.</param>
        /// <param name="rootLocations">Ubicaciones raíz.</param>
        /// <param name="locationRenderer">Delegado encargado de dibujar los elementos.</param>
        /// <returns>Html del árbol de carpetas.</returns>
        public static MvcHtmlString RenderFolderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<Folder> rootLocations, Func<Folder, string> locationRenderer)
        {
            return new FolderTreeRenderer(htmlHelper, rootLocations, locationRenderer, maxLevel)
                .Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        /// <summary>
        /// Dibuja un explorador de carpetas de tipo árbol.
        /// </summary>
        /// <param name="htmlHelper">Helper</param>
        /// <param name="browserName">Nombre del elemento HTML del explorador.</param>
        /// <param name="liClass">Clase de los elementos li.</param>
        /// <param name="ulClass">Clase de los elementos ul.</param>
        /// <param name="maxLevel">Máximo nivel a mostrar en el explorador.</param>
        /// <param name="rootLocations">Ubicaciones raíz.</param>
        /// <param name="locationRenderer">Delegado encargado de dibujar los elementos.</param>
        /// <param name="hasCaseFolder">Indica si el explorador muestra expedientes</param>
        /// <returns>Html del árbol de carpetas.</returns>
        public static MvcHtmlString RenderFolderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, Func<Folder, bool> excludedLocations, bool hasCaseFolder)
        {
            return new FolderTreeRenderer(htmlHelper, rootLocations, locationRenderer, maxLevel, excludedLocations, hasCaseFolder)
                .Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        /// <summary>
        /// Dibuja un explorador de carpetas de tipo árbol.
        /// </summary>
        /// <param name="htmlHelper">Helper</param>
        /// <param name="browserName">Nombre del elemento HTML del explorador.</param>
        /// <param name="liClass">Clase de los elementos li.</param>
        /// <param name="ulClass">Clase de los elementos ul.</param>
        /// <param name="maxLevel">Máximo nivel a mostrar en el explorador.</param>
        /// <param name="rootLocations">Ubicaciones raíz.</param>
        /// <param name="locationRenderer">Delegado encargado de dibujar los elementos.</param>
        /// <param name="hasCaseFolder">Indica si el explorador muestra expedientes</param>
        /// <returns>Html del árbol de carpetas.</returns>
        public static MvcHtmlString RenderFolderTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<Folder> rootLocations, Func<Folder, string> locationRenderer, bool hasCaseFolder)
        {
            return new FolderTreeRenderer(htmlHelper, rootLocations, locationRenderer, maxLevel, hasCaseFolder)
                .Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString SmartBrowser(this HtmlHelper helper, string name, Folder folder, bool editMode)
        {
            return SmartBrowser(helper, name, (INode)folder, editMode, false);
        }

        public static MvcHtmlString SmartBrowser(this HtmlHelper helper, string name, Folder folder, bool editMode, bool ajaxLoad)
        {
            return SmartBrowser(helper, name, (INode)folder, editMode, ajaxLoad);
        }

        public static MvcHtmlString SmartBrowser(this HtmlHelper helper, string name, CaseFolder caseFolder, bool editMode)
        {
            return SmartBrowser(helper, name, (INode)caseFolder, editMode, false);
        }

        public static MvcHtmlString SmartBrowser<T>(this HtmlHelper helper, string name, T current, bool editmode) where T : class, IComposite<T>, IEntity<Guid>
        {
            return SmartBrowser(helper, name, current, editmode, false);
        }

        public static MvcHtmlString SmartBrowser<T>(this HtmlHelper helper, string name, T current, bool editMode, bool ajaxLoad) where T : class, IComposite<T>, IEntity<Guid>
        {
            var sb = new StringBuilder();

            // Se construyen las rutas
            var items = current == null ? new List<T>() : GetFolderList(current);

            // Se construye el HTML
            sb.Append("<ul class=\"menulist\" id=\"smartBrowser\">");

            foreach (var item in items)
            {
                var nodeInfo = GetNodeInfo(item);
                // Validamos que el nombre o propiedad Name no contenga los caracteres de la variable definida caracteresAEliminar #5501
                char[] caracteresAEliminar = { '{', '}' };
                if (ContieneCaracteres(nodeInfo.Name)) {
                    nodeInfo.Name = QuitarCaracteres(nodeInfo.Name, caracteresAEliminar);
                }

                var code = item.Id.ToString();
                var currentId = code;
                var content = item as StaticContent;
                var node = item as CaseFolder;

                if (content != null)
                {
                    code = content.Code;
                }

                var link = string.Empty;

                var arrowIco = helper.Image(helper.ResolveUrl("~/Content/Images/li_back.gif"));
                var caseFolderIco = helper.Image(helper.ResolveUrl("~/Content/Images/file.gif"), null, new { style = "width:10px" });

                if (editMode)
                {
                    link = string.Format(
                        "<a href='#'>{0}</a>{1}",
                        new StringParser().Parse(item.Name, 25),
                        arrowIco);
                }
                else
                {
                    link =
                        helper.ActionLink(
                            "{0}{1}",
                            node != null ? "Contents" : nodeInfo.Action,
                            node != null ? "CaseFolders" : nodeInfo.Controller,
                            content != null ? (object)new { Id = code } : new { parentId = code },
                            ajaxLoad ? (object)new { Class = "ajaxExplore", Title = nodeInfo.Name } : new { Title = nodeInfo.Name }
                        ).ToString();
                    link = string.Format(link, node != null ? caseFolderIco.ToString() + " " : "", new StringParser().Parse(nodeInfo.Name, 25));


                    if (current != item)
                    {
                        link = string.Format("{0} {1}", link, arrowIco);
                    }
                }
                
                sb.AppendFormat("<li id=\"{2}\" " + ((items.IndexOf(item) < items.Count - 1) ? "droppable=\"contentBrowser\" " : "") + "class=\"{1}\">{0}", link, current == item ? "liactivo" : string.Empty,currentId);
            }

            sb.Append("</ul>");

            return MvcHtmlString.Create(sb.ToString());
        }

        public static bool ContieneCaracteres(string cadena)
        {
            // Define el patrón regex para buscar cualquier caracter #5501
            Regex regex = new Regex(@"[{-}]");

            // Verifica si la cadena contiene al menos un caracter #5501
            return regex.IsMatch(cadena);
        }
        public static string QuitarCaracteres(string cadena, char[] caracteres)
        {
            //Recorremos la cadena para quitar los caracteres definidos. #5501
            foreach (char c in caracteres)
            {
                cadena = cadena.Replace(c.ToString(), "");
            }
            return cadena;
        }


        public static MvcHtmlString FolderImage(this HtmlHelper helper, INode node)
        {
            return FolderImage(node);
        }

        public static MvcHtmlString FolderImage(INode node)
        {
            if (node != null)
            {
                var folderService = ServiceLocator.Current.GetInstance<IFolderService>();
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                if (documentService.IsCaseFolder(node.Id))
                {
                    var caseFolder = documentService.GetCaseFolder(node.Id);

                    var numDocuments = folderService.CountDocuments(caseFolder);

                    var result = numDocuments > 0
                                     ? /*caseFolder.IsClosed
                                           ? "~/Content/Images/casefolder_locked.png"
                                           :*/ "~/Content/Images/casefolder.png"
                                     : /*caseFolder.IsClosed
                                           ? "~/Content/Images/emptycasefolder_locked.png"
                                           :*/ "~/Content/Images/emptycasefolder.png";

                    return MvcHtmlString.Create(result);
                }

                var folder = node as Folder;

                if (folder != null)
                {
                    var numDocuments = folderService.CountDocuments(folder);

                    var result = numDocuments > 0
                                     ? /*folder.IsClosed
                                           ? "~/Content/Images/folder_locked.png"
                                           :*/ "~/Content/Images/folder.png"
                                     : /*folder.IsClosed
                                           ? "~/Content/Images/emptyfolder_locked.png"
                                           :*/ "~/Content/Images/emptyfolder.png";

                    return MvcHtmlString.Create(result);
                }
            }
            return MvcHtmlString.Empty;
        }

        public static MvcHtmlString FolderSmallImage(this HtmlHelper helper, INode node)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();




            if (documentService.IsCaseFolder(node.Id))
            {

                return MvcHtmlString.Create("~/Content/Images/file.gif");
            }

            var folder = node as Folder;

            if (folder != null)
            {
                return MvcHtmlString.Create("~/Content/Images/folder.gif");
            }

            return MvcHtmlString.Empty;
        }

        public static MvcHtmlString SubfolderImageLink(this HtmlHelper helper, INode node)
        {
            return SubfolderImageLink(helper, node, false);
        }

        public static bool ShowFolderCheck(this HtmlHelper helper,Folder folder,bool allowSelectOnlyFolders, bool allowSelectOnlyCaseFolders,bool preventSelectClosedFolders)
        {
            if (allowSelectOnlyFolders && folder.EntityDiscriminator != Folder.EntityName)
            {
                return false;
            }
            if (allowSelectOnlyCaseFolders && folder.EntityDiscriminator != CaseFolder.EntityName)
            {
                return false;
            }
            if (preventSelectClosedFolders && folder.IsClosed)
            {
                return false;
            }
            return true;
        }

        public static MvcHtmlString DrawFolderImageByType(this HtmlHelper helper,Folder folder,string emptyImage,string defaultEmptyImage,string filledImage,string defaultFilledImage,string action,string controller, object routeValues)
        {
            if(folder==null)
            {
                return MvcHtmlString.Empty;
            }

            //TODO:: Llamar a un service desde un helper no es buena practica, pero es una mejor de rendimiento.
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var imageSuffix = emptyImage;
            var defaultImage = defaultEmptyImage;

            if (contentService.CountChildren(folder) > 0)
            {
                imageSuffix = filledImage;
                defaultImage = defaultFilledImage;
            }
            // TODO: Intentar usar FolderImage, pero sin repetir el Casting ¿Usando INode?

            return helper.ImageActionLinkByEntity(action, controller,routeValues, null,
                                                        (folder.EntityType!=null)?folder.EntityType.Id.ToString():string.Empty, imageSuffix,
                                                        FileRepository.ImageTypeRepository, defaultImage,
                                                        HttpUtility.HtmlEncode("["+folder.EntityType.Code+"]" + " " + folder.EntityType.Name.SingleString));
        }

        public static MvcHtmlString SubfolderImageLink(this HtmlHelper helper, INode node, bool ajaxExplore)
        {
            return SubfolderImageLink(helper, node, ajaxExplore, true);
        }

        public static MvcHtmlString SubfolderImageLink(this HtmlHelper helper, INode node, bool ajaxExplore, bool showLinkIfIsClose)
        {
            return SubfolderImageLink(helper, node, ajaxExplore, showLinkIfIsClose, null);
        }

        public static MvcHtmlString SubfolderImageLink(this HtmlHelper helper, INode node, bool ajaxExplore, bool showLinkIfIsClose, object routeValues)
        {
            //TODO:: Llamar a un service desde un helper no es buena practica, pero es una mejor de rendimiento.
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (documentService.IsCaseFolder(node.Id))
            {
                var caseFolder = documentService.GetCaseFolder(node.Id);
                var imageSuffix = CaseFolderType.LargeEmptyCaseFolderImage;
                var defaultImage = CaseFolderType.DefaultLargeEmptyFolderImageSource;

                if (contentService.CountChildren(caseFolder) > 0)
                {
                    imageSuffix = CaseFolderType.LargeFilledCaseFolderImage;
                    defaultImage = CaseFolderType.DefaultLargeFilledFolderImageSource;
                }
                // TODO: Intentar usar FolderImage, pero sin repetir el Casting ¿Usando INode?

                if (showLinkIfIsClose || !caseFolder.IsClosed)
                {
                    RouteValueDictionary routeValueDictionary = new RouteValueDictionary(routeValues);
                    routeValueDictionary.Add("id",caseFolder.Code);
                    var a = helper.ActionLink("[replaceMe]", "Contents", "CaseFolders", routeValueDictionary, null);
                    string url = helper.ActionLink("[replaceMe]", "Contents", "CaseFolders", routeValueDictionary, null).ToString();

                    return helper.ImageActionLinkByEntity("Contents", "CaseFolders",
                                                          routeValueDictionary,
                                                          ajaxExplore ? new {Class = "ajaxExplore"} : null,
                                                          (caseFolder.EntityType != null)
                                                              ? caseFolder.EntityType.Id.ToString()
                                                              : string.Empty, imageSuffix,
                                                          FileRepository.ImageTypeRepository, defaultImage,
                                                          helper.Encode(caseFolder.Title.SingleString));
                }
                return helper.Image(helper.ResolveUrl("~/Content/Images/casefolder.png"), helper.Resource("Document, CaseFolderClosed"));
            }

            var folder = node as Folder;

            if (folder != null)
            {
                var imageSuffix = FolderType.LargeEmptyFolderImage;
                var defaultImage = FolderType.DefaultLargeEmptyFolderImageSource;

                if (contentService.CountChildren(folder) > 0)
                {
                    imageSuffix = FolderType.LargeFilledFolderImage;
                    defaultImage = FolderType.DefaultLargeFilledFolderImageSource;
                }
                RouteValueDictionary routeValueDictionary = new RouteValueDictionary(routeValues);
                routeValueDictionary.Add("id", folder.Code); 
                return helper.ImageActionLinkByEntity("Explore", "Browser",
                                                        routeValueDictionary, ajaxExplore ? new { Class = "ajaxExplore" } : null,
                                                        (folder.EntityType != null) ? folder.EntityType.Id.ToString() : string.Empty, imageSuffix,
                                                        FileRepository.ImageTypeRepository, defaultImage,
                                                        helper.Encode(folder.Title.SingleString));
            }

            return MvcHtmlString.Create(string.Empty);
        }

        public static MvcHtmlString FolderAndCaseFolderInformation(this HtmlHelper helper, Folder folder)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (documentService.IsCaseFolder(folder.Id))
            {
                var caseFolder = documentService.GetCaseFolder(folder.Id);

                return CaseFolderInformation(helper, caseFolder);
            }

            return FolderInformation(helper,folder);
        }

        public static MvcHtmlString CaseFolderInformation(this HtmlHelper helper, Folder folder)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (documentService.IsCaseFolder(folder.Id))
            {
                var caseFolder = documentService.GetCaseFolder(folder.Id);

                return CaseFolderInformation(helper, caseFolder);
            }

            return new MvcHtmlString(string.Empty);
        }

        private static MvcHtmlString FolderInformation(this HtmlHelper helper, Folder folder)
        {
            var folderService = ServiceLocator.Current.GetInstance<IFolderService>();

            var principal = helper.ViewContext.Controller.ControllerContext.HttpContext.User;

            //Obtenermos los documentos a los que tiene permiso de ver
            var docs = folderService.FindAllowedChildDocuments(folder, principal, ContentPermissionType.View.ToString());

            var activedocs = docs.Where(x => x.IsActiveVersion);

            var r = string.Format("({0} docs.)", activedocs.TotalCount());

            return new MvcHtmlString(r);
        }

        /// <summary>
        /// Esta es la v2 la v1 se llama CaseFolderInformationV1
        /// P/M + Q
        /// P = (Documentos en holders obligatorios)
        /// M = (Suma de cardinalidad de holders obligatorios)
        /// Q = (Documentos libres) + (documentos en holders no obligatorios)
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="caseFolder"></param>
        /// <returns></returns>
        public static MvcHtmlString CaseFolderInformation(this HtmlHelper helper, CaseFolder caseFolder)
        {
            var caseFolderType = caseFolder.EntityType as CaseFolderType;

            // holders obligatorios con cardinalidad
            var m = caseFolderType.CaseFolderElements.Where(x => x.Mandatory).Sum(e => e.Cardinality);

            // Docs en holder obligatorios
            var docService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var cs = docService.GetCaseFolder(caseFolder.Id);
            var p = cs.CaseFolderHolders != null ? GlobalSettings.Current.UseRecycleBin ?
                                            cs.CaseFolderHolders.Count(x => x.Document != null && !x.Document.IsRemoved && x.CaseFolderElement.Mandatory) :
                                            cs.CaseFolderHolders.Count(x => x.Document != null && x.CaseFolderElement.Mandatory) :
                                            0;

            // Docs libres
            var fDocs = 0;

            // Documentos en holders no obligatorios
            var docnMandatory = 0;

            var archived = HttpContext.Current?.Request?.QueryString.Get("archived") == "true";

            if (cs.CaseFolderHolders != null)
            {
                docnMandatory = GlobalSettings.Current.UseRecycleBin ? 
                                    cs.CaseFolderHolders.Count(x => x.Document != null && !x.IsRemove &&  !x.Document.IsRemoved && !x.CaseFolderElement.Mandatory) :
                                    cs.CaseFolderHolders.Count(x => x.Document != null && !x.IsRemove && !x.CaseFolderElement.Mandatory);

                // Docs libres
                if (GlobalSettings.Current.UseRecycleBin)
                {
                    fDocs = !archived ?
                        cs.Documents.Count(doc => doc.IsActiveVersion && !doc.IsRemoved && !doc.IsArchived && cs.CaseFolderHolders.All(x => x.Document != null && !x.IsRemove  &&  x.Document.Code != doc.Code)) :
                        cs.Documents.Count(doc => doc.IsActiveVersion && !doc.IsRemoved && cs.CaseFolderHolders.All(x => x.Document != null && !x.IsRemove  && x.Document.Code != doc.Code));
                }
                else
                {
                    fDocs = !archived ?
                        cs.Documents.Count(doc => doc.IsActiveVersion && !doc.IsArchived && cs.CaseFolderHolders.All(x => x.Document != null && !x.IsRemove && x.Document.Code != doc.Code)) :
                        cs.Documents.Count(doc => doc.IsActiveVersion && cs.CaseFolderHolders.All(x => x.Document != null && !x.IsRemove  && x.Document.Code != doc.Code));
                }

            }
            else
            {
                // Docs libres
                fDocs = !archived ?
                        cs.Documents.Count(doc => doc.IsActiveVersion && !doc.IsArchived) :
                        cs.Documents.Count(doc => doc.IsActiveVersion);
            }

            var q = docnMandatory + fDocs;

            var format = m == 0 ? "({2} docs)" : "({0}/{1} + {2} docs)";
            var r = string.Format(format, p, m, q);
            return new MvcHtmlString(r);
        }


        /// <summary>
        /// P/M + Q
        /// P = (Documentos en holders obligatorios) + (1 por cada documento en holders no obligatorios)
        /// M = (Suma de cardinalidad de holders obligatorios) + (1 por cada holder no obligatorio)
        /// Q = (Documentos libres) + (documentos en holders no obligatorios - 1)
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="caseFolder"></param>
        /// <returns></returns>
        public static MvcHtmlString CaseFolderInformationV1(this HtmlHelper helper, CaseFolder caseFolder)
        {
            var caseFolderType = caseFolder.EntityType as CaseFolderType;

            // holders obligatorios con cardinalidad y 1 por cada holder no obligatorio
            var m = caseFolderType.CaseFolderElements.Where(x => x.Mandatory).Sum(e => e.Cardinality);
            m = m + caseFolderType.CaseFolderElements.Count(x => !x.Mandatory);

            // Docs en holder obligatorios
            var docService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var cs = docService.GetCaseFolder(caseFolder.Id);
            var p = cs.CaseFolderHolders != null ?
                                            cs.CaseFolderHolders.Count(x => x.Document != null && x.CaseFolderElement.Mandatory) :
                                            0;

            // Docs en holders no obligatorios menos 1
            var cont = 0;
            
            // Docs libres
            var fDocs = 0;

            if (cs.CaseFolderHolders != null)
            {
                // 1 por cada holder no obligatorio
                var cfeIds = cs.CaseFolderHolders.Where(x => x.Document != null && !x.CaseFolderElement.Mandatory).Select(y => y.CaseFolderElement.Id).ToList();
                var c = cfeIds.Distinct();
                p = p + c.Count();

                // Docs en holders no obligatorios menos 1
                foreach (var t in c)
                {
                    cont += cs.CaseFolderHolders.Count(x => x.CaseFolderElement.Id == t);
                    cont = cont - 1;
                }

                // Docs libres
                var d = cs.Documents.Where(doc => cs.CaseFolderHolders.All(x => x.Document != null && x.Document.Code != doc.Code));
                var a = new Dictionary<string, string>();

                var docs = d.Where(doc => !a.ContainsKey(doc.Code));

                if(GlobalSettings.Current.UseRecycleBin)
                {
                    docs = docs.Where(doc => !doc.IsRemoved);
                }

                foreach (var doc in docs)
                {
                    a.Add(doc.Code, "");
                }

                fDocs = a.Any() ? a.Count : 0;
            }
            else
            {
                // Docs libres
                fDocs =  cs.Documents.Count;
            }

            var q = cont + fDocs;

            var format = m == 0 ? "({2} docs)" : "({0}/{1} + {2} docs)";
            var r = string.Format(format, p, m, q);
            return new MvcHtmlString(r);
        }

        public static MvcHtmlString SubfolderInformationLink(this HtmlHelper helper, INode node)
        {
            return SubfolderInformationLink(helper, node, false);
        }

        public static MvcHtmlString CaseFolderRelationInformationLink(this HtmlHelper helper, UrlHelper urlHelper, INode node, bool ajaxExplore)
        {
            return CaseFolderRelationInformationLink(helper, urlHelper, node, ajaxExplore, string.Empty);
        }

        public static MvcHtmlString CaseFolderRelationInformationLink(this HtmlHelper helper, UrlHelper urlHelper, INode node, bool ajaxExplore, string prefix)
        {
            return CaseFolderRelationInformationLink(helper, urlHelper, node, ajaxExplore, prefix, false);
        }

        public static MvcHtmlString CaseFolderRelationInformationLink(this HtmlHelper helper, UrlHelper urlHelper, INode node, bool ajaxExplore, string prefix, bool exploreInformationFolder)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();


            if (documentService.IsCaseFolder(node.Id))
            {
                var caseFolder = documentService.GetCaseFolder(node.Id);
                return MvcHtmlString.Create(string.Format(
                    "{0}&nbsp;{1}{2}{3}",

                    string.Format("<a href=\"{2}\" class=\"{3}\"><span id=\"line-{4}_{0}\">{1}</span></a>", caseFolder.Id, helper.Encode(caseFolder.Title.SingleString) + " [" + caseFolder.Code + "]", urlHelper.Action("CaseFolderExplore", "Browser", new { Id = caseFolder.Code, area = "Document", popupMultiCaseFolderResult = false }), ajaxExplore ? "ajaxExplore" : null, prefix),


                    exploreInformationFolder ?
                    string.Format("<a href=\"#\"  id=\"{1}\">{0}</a>", helper.Image(helper.ResolveUrl("~/Content/Images/folder_info.gif")),caseFolder.Id).ToString() :
                helper.ImageActionLink(helper.ResolveUrl("~/Content/Images/folder_info.gif"), "Información carpeta",
                                           "Show", "CaseFolders", "Información carpeta",
                                           new { Id = caseFolder.Code, area = "Document" },
                                           ajaxExplore ? new { Class = "ajaxExplore", Id = string.Format("line-{0}_{1}", prefix, caseFolder.Id), Moredetails = "true" } : null).ToString(),
                    caseFolder.IsArchived
                        ? helper.Image(helper.ResolveUrl("~/Content/Images/archive-casefolder.gif"), "Archivada")
                        : MvcHtmlString.Empty,
                         MvcHtmlString.Empty));
            }

            return MvcHtmlString.Create(string.Empty);
        }

        public static MvcHtmlString CaseFolderRelationInformation(this HtmlHelper helper, INode node, bool ajaxExplore, string prefix)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();


            if (documentService.IsCaseFolder(node.Id))
            {
                var caseFolder = documentService.GetCaseFolder(node.Id);
                return MvcHtmlString.Create(string.Format(
                    "{0}&nbsp;{1}{2}{3}",

                    string.Format("<label class=\"{2}\"><span id=\"line-{3}_{0}\">{1}</span></a>", caseFolder.Id, caseFolder.Title.SingleString + " [" + caseFolder.Code + "]", ajaxExplore ? "ajaxExplore" : null, prefix),

                    caseFolder.IsClosed
                        ? helper.Image(helper.ResolveUrl(string.Format("~/Content/Images/closed{0}.png", (caseFolder.IsRecord) ? "Certified" : "")), "Cerrado")
                        : MvcHtmlString.Empty,
                    caseFolder.IsArchived
                        ? helper.Image(helper.ResolveUrl("~/Content/Images/archive-casefolder.gif"), "Archivada")
                        : MvcHtmlString.Empty,
                        MvcHtmlString.Empty));
            }

            return MvcHtmlString.Create(string.Empty);
        }

        [Obsolete("Usar el preferiblemente GetMainFileType")]
        public static DocumentMainFileType ShowViewAndEditButton(this HtmlHelper helper, Document document)
        {
            return GetMainFileType(helper, document);
        }

        // Tiene el valor del tipo de archivo para no ir 2 veces a la base de datos en la acción copiar link del documento.
        private static DocumentMainFileType DocumentMainFileType { get; set; }

        public static bool IsVisibleViewAndEditMode(this HtmlHelper helper, Document document)
        //public static bool IsVisibleViewAndEditMode(this HtmlHelper helper, DocumentMainFileType mainFileType)
        {
            DocumentMainFileType = GetMainFileType(helper, document);
            return DocumentMainFileType == DocumentMainFileType.Swf || DocumentMainFileType == DocumentMainFileType.Image || DocumentMainFileType == DocumentMainFileType.PlainText;
        }

        public static DocumentMainFileType GetMainFileType(this HtmlHelper helper, Document document)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            return documentService.ShowViewAndEditButton(document);
        }

        public static string GetMainFileViewLinkIfExist(this HtmlHelper helper, Document document, bool showAbsoluteUrl=false)
        {
            var mainFileType = DocumentMainFileType;
            var actionToPerfom = GetActionToPerform(mainFileType);
            
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

            var relativeUrl = urlhelper.Action(actionToPerfom, "Documents",
                                               new
                                                   {
                                                       area = "Document",
                                                       id = document.Code
                                                   });

            if(relativeUrl.StartsWith("/"))
            {
                relativeUrl = relativeUrl.Substring(1, relativeUrl.Length - 1);
            }

            var url = string.Empty;

            if (!string.IsNullOrEmpty(GlobalSettings.Current.SiteUrl))
            {
                url = string.Format("{0}://{1}/", HttpContext.Current.Request.Url.Scheme, GlobalSettings.Current.SiteUrl);
            }
            else
            {
                url = string.Format("{0}://{1}/", HttpContext.Current.Request.Url.Scheme, HttpContext.Current.Request.Url.Authority);
            }

            var urlResult = 
                (showAbsoluteUrl) ? 
                string.Format("{0}{1}", url, relativeUrl) :
                relativeUrl ;

            return urlResult;
        }

        private static string GetDocumentViewActionToPerform(HtmlHelper helper, Document document)
        {
            var mainFileType = helper.GetMainFileType(document);
            var actionToPerfom = GetActionToPerform(mainFileType);
            return actionToPerfom;
        }

        private static string GetActionToPerform(DocumentMainFileType documentMainFileType)
        {
            var actionToPerfom = string.Empty;

            switch (documentMainFileType)
            {
                case DocumentMainFileType.Swf:
                    actionToPerfom = "ViewFlash";
                    break;
                case DocumentMainFileType.Tif:
                case DocumentMainFileType.Mht:
                case DocumentMainFileType.Mail:
                case DocumentMainFileType.Pdf:
                    actionToPerfom = "ViewPdf";
                    break;
                case DocumentMainFileType.Image:
                    actionToPerfom = "ViewImg";
                    break;
                case DocumentMainFileType.PlainText:
                    actionToPerfom = "ViewPlainText";
                    break;
                case DocumentMainFileType.Document:
                    actionToPerfom = "ViewDocument";
                    break;
                case DocumentMainFileType.Multimedia:
                    actionToPerfom = "ViewMultimedia";
                    break;

                case DocumentMainFileType.Web:
                    actionToPerfom = "ViewWeb";
                    break;
            }

            return actionToPerfom;
        }

        public static MvcHtmlString SubfolderInformationLink(this HtmlHelper helper, INode node, bool ajaxExplore)
        {
            return SubfolderInformationLink(helper,node, ajaxExplore, string.Empty);
        }

        public static MvcHtmlString SubfolderInformationLink(this HtmlHelper helper, INode node, bool ajaxExplore,string prefix)
        {
            return SubfolderInformationLink(helper, node, ajaxExplore, prefix,false);
        }

        [Obsolete]
        public static MvcHtmlString SubfolderInformationLink(this HtmlHelper helper, INode node, bool ajaxExplore, string prefix, bool exploreInformationFolder)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (documentService.IsCaseFolder(node.Id))
            {
                var attributesColor = string.Empty;
                var style = string.Empty;
                dynamic dataColor = System.Web.Helpers.Json.Decode("{}");
                var caseFolder = documentService.GetCaseFolder(node.Id);
                attributesColor = helper.GetColorAssignPermissions(caseFolder);
                dataColor = System.Web.Helpers.Json.Decode(!string.IsNullOrEmpty(attributesColor) ? attributesColor : "{}");
                style = !string.IsNullOrEmpty(dataColor["style"]) ? dataColor["style"] + ";vertical-align: middle;border-radius: 16px;padding: 1px 0px 1px 1px;" : "";
                return MvcHtmlString.Create(string.Format(
                    "{0}&nbsp;{1}{2}{3}{4}",
                    helper.ActionLink(caseFolder.Title.SingleString + " [" + caseFolder.Code + "]", "Contents", "CaseFolders",
                        new { Id = caseFolder.Code, area = "Document", prefix = prefix }, ajaxExplore ? new { Class = "ajaxExplore", Id = string.Format("line-{0}_{1}", prefix, caseFolder.Id) } : null),
                    exploreInformationFolder ?
                        string.Format("<a href=\"#\"  id=\"{1}\">{0}</a>", helper.Image(helper.ResolveUrl("~/Content/Images/folder_info.gif")), caseFolder.Id).ToString() :
                        helper.ImageActionLink(helper.ResolveUrl("~/Content/Images/folder_info.gif"), "",
                            "Show", "CaseFolders", "", new { Id = caseFolder.Code, area = "Document", prefix = prefix },
                            ajaxExplore ? new { Class = "ajaxExplore", Id = caseFolder.Id , style = style } : new { Class = "", Id = caseFolder.Id, style = style }).ToString(),
                    caseFolder.IsArchived ? helper.Image(helper.ResolveUrl("~/Content/Images/archive-casefolder.gif"), "Archivada") : MvcHtmlString.Empty,
                    MvcHtmlString.Empty,
                    caseFolder.IsClosed ? helper.Image(helper.ResolveUrl(string.Format("~/Content/Images/closed{0}.png", (caseFolder.IsRecord) ? "Certified" : "")), "Cerrado", new { certified = caseFolder.IsRecord }) : MvcHtmlString.Empty));
            }

            var folder = node as Folder;

            if (folder != null)
            {
                var attributesColor = string.Empty;
                var style = string.Empty;
                dynamic dataColor = System.Web.Helpers.Json.Decode("{}");

                folder = documentService.GetFolder(node.Id);
                attributesColor = helper.GetColorAssignPermissions(folder);
                dataColor = System.Web.Helpers.Json.Decode(!string.IsNullOrEmpty(attributesColor) ? attributesColor : "{}");
                style = !string.IsNullOrEmpty(dataColor["style"]) ? dataColor["style"] + ";vertical-align: middle;border-radius: 16px;padding: 1px 0px 1px 1px;" : "";

                return MvcHtmlString.Create(string.Format(
                    "{0}&nbsp;{1}{2}{3}",
                    helper.ActionLink(folder.Title.SingleString, "Explore", "Browser", new { Id = folder.Code, area = "Document", prefix = prefix },
                                      ajaxExplore ? new { Class = "ajaxExplore",Id=string.Format("line-{0}_{1}",prefix,folder.Id) } : null),
                    exploreInformationFolder ?
                    string.Format("<a href=\"#\"  id=\"{1}\">{0}</a>", helper.Image(helper.ResolveUrl("~/Content/Images/folder_info.gif")), folder.Id).ToString() :
                    helper.ImageActionLink(helper.ResolveUrl("~/Content/Images/folder_info.gif"),"", "Show", "Folders", "",
                    new { Id = folder.Code, area = "Document", prefix = prefix }, ajaxExplore ? new { Class = "ajaxExplore", Id = folder.Id, style = style } : 
                    new { Class = "", Id = folder.Id, style = style}).ToString(),
                    folder.IsArchived ? helper.Image(helper.ResolveUrl("~/Content/Images/archive.gif"), "Archivada") : MvcHtmlString.Empty,
                    folder.IsClosed ? helper.Image(helper.ResolveUrl(string.Format("~/Content/Images/closed{0}.png", (folder.IsRecord) ? "Certified" : "")), "Cerrado", new { certified = folder.IsRecord }) : MvcHtmlString.Empty));
            }

            return MvcHtmlString.Create(string.Empty);
        }

        public static MvcHtmlString SubfolderInformationImage(this HtmlHelper helper, INode node, bool Show)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            return SubfolderInformationImage(helper, node, Show, documentService.IsCaseFolder(node.Id));
        }

        public static MvcHtmlString SubfolderInformationImage(this HtmlHelper helper, INode node, bool Show, bool isCaseFolder)
        {
            var attributesColor = string.Empty;
            var style = string.Empty;
            dynamic dataColor = System.Web.Helpers.Json.Decode("{}");

            Folder folder = node as Folder;
            attributesColor = helper.GetColorAssignPermissions(folder);
            dataColor = System.Web.Helpers.Json.Decode(!string.IsNullOrEmpty(attributesColor) ? attributesColor : "{}");
            style = !string.IsNullOrEmpty(dataColor["style"]) ? dataColor["style"] + ";vertical-align: middle;border-radius: 16px;padding: 3px 0px 0px 2px;" : "";

            if (isCaseFolder)
                return MvcHtmlString.Create(string.Format(
                    "{0}", helper.ImageActionLink(helper.ResolveUrl("~/Content/Images/folder_info.gif"), "", "Show", "CaseFolders", "",
                                           new { Id = node.Id, area = "Document" }, new { Class = "", Id = node.Id, style = style })));

           
            if (!isCaseFolder && Show)
                return MvcHtmlString.Create(string.Format(
                    "{0}", helper.ImageActionLink(helper.ResolveUrl("~/Content/Images/folder_info.gif"), "", "Show", "Folders", "",
                                           new { Id = node.Id, area = "Document" }, new { Class = "", Id = node.Id, style = style })));

            return MvcHtmlString.Create(string.Format(
                    "{0}", helper.ImageActionLink(helper.ResolveUrl("~/Content/Images/folder_info.gif"), "", "Explore", "Browser", "",
                                           new { Id = node.Id, area = "Document" }, new { Class = "", Id = node.Id, style = style })));
        }

        private class NodeInfo
        {
            public string Name;
            public string Action;
            public string Controller;
        }

        private static IList<T> GetFolderList<T>(T node) where T : IComposite<T>, IEntity<Guid>
        {
            var list = new List<T> { node };

            if (node.Parent != null)
            {
                var isRoot = false;
                var parent = node.Parent;

                while (!isRoot)
                {
                    list.Add(parent);

                    var folder = parent as Folder;
                    var parentFolder = parent.Parent as Folder;
                    if (folder == parentFolder)
                    {
                        // Protección contra bucles infinitos
                        break;
                    }

                    if (parent.Parent == null)
                    {
                        isRoot = true;
                    }
                    else
                    {
                        parent = parent.Parent;
                    }
                }
            }

            list.Reverse();

            return list;
        }

        private static NodeInfo GetNodeInfo<T>(T node) where T : IComposite<T>, IEntity<Guid>
        {
            var nodeInfo = new NodeInfo();

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();




            if (documentService.IsCaseFolder(node.Id))
            {
                var f = documentService.GetCaseFolder(node.Id);

                nodeInfo.Name = !string.IsNullOrEmpty(f.Title.SingleString) ? f.Title.SingleString : f.Code;
                nodeInfo.Action = "CaseFolderExplore";
                nodeInfo.Controller = "Browser";
            }
            else if (node is Folder)
            {
                var f = node as Folder;

                nodeInfo.Name = !string.IsNullOrEmpty(f.Title.SingleString) ? f.Title.SingleString : f.Code;
                nodeInfo.Action = "Explore";
                nodeInfo.Controller = "Browser";
            }
            else if (node is EntityTypeBase)
            {
                var f = node as EntityTypeBase;

                nodeInfo.Name = !string.IsNullOrEmpty(f.Name.ToString(Thread.CurrentThread.CurrentCulture.Name)) ? f.Name.ToString(Thread.CurrentThread.CurrentCulture.Name) : f.Code;
                nodeInfo.Action = "List";

                nodeInfo.Controller = "DocumentTypes";

                if (f.Entity == "CaseFolder")
                {
                    nodeInfo.Controller = "CaseFolderTypes";
                }
            }
            else
            {
                return null;
            }

            return nodeInfo;
        }

        public static MvcHtmlString DrawTypeImageByData(this HtmlHelper helper, string name, string controllerName, string actionName, string area, string itemId,string suffix, string imageUrl, string alt)
        {
            var unknowImage = true;
            var htmlResult = string.Empty;
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

            if(!string.IsNullOrEmpty(itemId) && itemId!=Guid.Empty.ToString())
            {
                var baseId = itemId + "_" + suffix;
                var contentsService = ServiceLocator.Current.GetInstance<IContentService>();
                var image = contentsService.GetFile(baseId);
                var baseUrl = BaseUrlHelper.GetBaseUrl(helper.ViewContext.HttpContext);
               
                if (image != null && ImageHelper.ExistsImage(FileRepository.ImageTypeRepository, image.Id))
                {
                    htmlResult += ImageHelper.GetHtmlImage(baseUrl, FileRepository.ImageTypeRepository, image, alt, "class=\"" + baseId + "\"");

                    htmlResult += ImageDeleteLink(helper, baseId, FileRepository.ImageTypeRepository, controllerName,
                                                  actionName, itemId, " " + helper.Resource("Core, Delete"),
                                                  area);
                    unknowImage = false;
                }
            }

            if(unknowImage)
            {
                var imageUrlT = urlhelper.Content(imageUrl);
                htmlResult += string.Format("<img src=\"{0}\" alt=\"{1}\" title=\"{1}\" id=\"{2}\">", imageUrlT, alt,
                                            suffix)+"</br>";
            }
            htmlResult+="<input type=\"file\" id=\""+name+"\" name=\""+name+"\" value=\"\" />";
            return MvcHtmlString.Create(htmlResult);
        }

        public static MvcHtmlString DrawTypeImage(this HtmlHelper helper, string itemId, string suffix, string imageUrl, string alt)
        {
            var unknowImage = true;
            var htmlResult = string.Empty;
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

            if (!string.IsNullOrEmpty(itemId) && itemId != Guid.Empty.ToString())
            {
                var baseId = itemId + "_" + suffix;
                var contentsService = ServiceLocator.Current.GetInstance<IContentService>();
                var image = contentsService.GetFile(baseId);
                var baseUrl = BaseUrlHelper.GetBaseUrl(helper.ViewContext.HttpContext);

                if (image != null && ImageHelper.ExistsImage(FileRepository.ImageTypeRepository, image.Id))
                {
                    htmlResult += ImageHelper.GetHtmlImage(baseUrl, FileRepository.ImageTypeRepository, image, alt, "class=\"" + baseId + "\"");
                    
                    unknowImage = false;
                }
            }

            if (unknowImage)
            {
                var imageUrlT = urlhelper.Content(imageUrl);
                htmlResult += string.Format("<img src=\"{0}\" alt=\"{1}\" title=\"{1}\" id=\"{2}\">", imageUrlT, alt, suffix);
            }
            
            return MvcHtmlString.Create(htmlResult);
        }

        public static bool ExistImageCaseFolder(string caseFolderId)
        {
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
            var folderPath = repositoryService.GetRepository(FileRepository.CoverCaseFolderRepository).RootPath;
            if (!System.IO.Directory.Exists(folderPath))
            {
                System.IO.Directory.CreateDirectory(folderPath);
                return false;
            }
            var directoryInfo = new System.IO.DirectoryInfo(folderPath);
            var files = directoryInfo.GetFiles(caseFolderId + ".*");
            if (files.Length <= 0)
            {
                return false;
            }
            return true;
        }

        public static bool IsCaseFolder(string caseFolderId)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            Guid guid = Guid.Empty;
            Guid.TryParse(caseFolderId, out guid);
            if (guid == Guid.Empty)
            {
                return false;
            }
            return documentService.IsCaseFolder(guid);
        }

        public static bool HasEntityTypeFixedImage(EntityTypeBase item,string suffix)
        {
            if (item == null) return false;

            var contentsService = ServiceLocator.Current.GetInstance<IContentService>();
            suffix = "_" + suffix;
            var baseId = item.Id + suffix;
            var image = contentsService.GetFile(baseId);
            if (image != null)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Muestra un link que apunta a una acción para borrar la imagen
        /// </summary>        
        public static string ImageDeleteLink(HtmlHelper helper, string imageCode, string repository, string controller, string action, string itemId, string linkText, string area)
        {
            var sb = new StringBuilder();
            if (ImageHelper.ExistsImage(repository, imageCode))
            {
                var onclickScript =
                    string.Format("$.post(this.href); $('.{0}').remove(); $('#deleteLink{0}').remove(); return false;",
                                  imageCode);


                var link = helper.ActionLink(linkText, action, controller,
                                             new { Id = itemId, Area = area, imageCode },
                                             new { id = "deleteLink" + imageCode, onclick = onclickScript });

                sb.Append(link + "<br/>");
            }

            return sb.ToString();
        }

        public static MvcHtmlString DrawDocumentHolderReferences(this HtmlHelper helper, string elementName, IEnumerable<CaseFolderHolder> holdersReference, Guid documentId,int maxElementsToShow=5)
        {
            if(holdersReference==null) return MvcHtmlString.Empty;
            var htmlResult=string.Empty;
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            
            var htmlResult1 = helper.Image(urlhelper.Content("~/Content/Images/document_reference.png"))+" ";
            htmlResult1 += string.Format("{0} (", holdersReference.Count());
            htmlResult += helper.SimplePopUp(elementName, MvcHtmlString.Create(htmlResult1)
                                                 , new
                                                 {
                                                     Height = 350,
                                                     Width = 300,
                                                     Title = helper.Resource("Document, ReferencedFrom"),
                                                     Modal = true,
                                                     UrlToLoad =
                                                       urlhelper.Action("ShowPopupCaseFolderHolderSelection",
                                                                        "CaseFolders", new { documentReference = documentId })
                                                 });
            var count = holdersReference.Count();
            var elements = holdersReference.Take(maxElementsToShow);
            foreach (var holder in elements)
            {
                var dateCassif = "";
                if (holder.DateClassification != null)
                    dateCassif = string.Format("{0} {1} {2}: ({3})", helper.Resource("Core, Date"), helper.Resource("Core, Of"), helper.Resource("Core, Classification"), holder.DateClassification?.ToString("dd/MM/yyyy HH:mm:ss"));

                if (holder.Id == elements.Last().Id)
                {
                    htmlResult +=
                    helper.ActionLink(
                        string.Format("{0}", holder.CaseFolder.Code),
                        "Contents", "CaseFolders", new { Id = holder.CaseFolder.Code }, new { title = dateCassif });
                }
                else
                {
                    htmlResult +=
                    helper.ActionLink(
                        string.Format("{0}", holder.CaseFolder.Code),
                        "Contents", "CaseFolders", new { Id = holder.CaseFolder.Code }, new { title = dateCassif }) + ", ";
                }
                
            }
            htmlResult += ")";
            

            htmlResult = Regex.Replace(htmlResult, ", $", "");

            return MvcHtmlString.Create(htmlResult);
        }

        public static MvcHtmlString DrawDocumentMainFileImageLink(this HtmlHelper helper, Document document)
        {
            var result = string.Empty;
            var actionToPerfom = GetDocumentViewActionToPerform(helper, document);
            if (actionToPerfom != string.Empty)
            {
                result += helper.FileImageActionLink(document.MainFile, actionToPerfom, "Documents", new { area = "Document", id = document.Code, version = document.VersionLabel }, new { rel = "external" }, false);
            }
            else
            {
                if (document.IsLocked && document.LockedBy != HttpContext.Current.User.Identity.Name &&!(HttpContext.Current.User.IsInRole(Role.Admin) ||HttpContext.Current.User.IsInRole(Role.Partner) ||HttpContext.Current.User.IsInRole(Role.SuperUser)))
                {
                    result += helper.Image(MimeHelper.MimeTypeImageSource(document.MainFile != null ? document.MainFile.MimeType : string.Empty, false),document.MainFile != null ? document.MainFile.Name : string.Empty);
                }
                else
                {
                    result += helper.FileImageActionLink(document.MainFile, "GetFile", "Documents", new {area = "Document", id = document.Code, version = document.VersionLabel}, false);
                }

            }

            return MvcHtmlString.Create(result);
        }

        public static string DrawDocumentViewActions(this HtmlHelper helper, UrlHelper urlHelper, IList<ListAction> buttonActions, Folder parentFolder)
        {
            return DrawDocumentViewActions(helper, urlHelper, buttonActions, parentFolder, string.Empty);
        }

        public static string DrawDocumentViewActions(this HtmlHelper helper, UrlHelper urlHelper, IList<ListAction> buttonActions, Folder parentFolder, string concatJsAction)
        {
            var sb = new StringBuilder();

            if (buttonActions != null && buttonActions.Count > 0)
            {
                foreach (var action in buttonActions)
                {
                    if (action.Action != "RecordToDocument" && action.Action != "DocumentToRecord")
                    {
                        sb.Append(DrawDocumentButtonAction(helper, action, urlHelper, concatJsAction));
                    }
                    else
                    {
                        if (!parentFolder.IsClosed)
                        {
                            sb.Append(DrawDocumentButtonAction(helper, action, urlHelper, concatJsAction));
                        }
                    }
                }
            }

            return sb.ToString();
        }

        private static string DrawDocumentButtonAction(HtmlHelper helper, ListAction action, UrlHelper urlHelper)
        {
            return DrawDocumentButtonAction(helper, action, urlHelper, string.Empty);
        }

        private static string DrawDocumentButtonAction(HtmlHelper helper, ListAction action, UrlHelper urlHelper, string concatJsAction)
        {
            return helper.Button(action.Action + "Button", action.ActionName, HtmlButtonType.Button,

                                 !action.HasMessage

                                     ?
                                           string.Format(
                                           "javaScript:RequestActionConfirmation{3}('{0}','{1}','{2}');",
                                           action.Message.EscapeJs('\''),
                                           urlHelper.Action(action.Action, action.RouteValues),
                                           helper.Resource("Core, NoItemSelected"), concatJsAction)
                                     :
                                           string.Format("javaScript:ExecuteAction{2}('{0}','{1}')",
                                           urlHelper.Action(action.Action, action.RouteValues),
                                           helper.Resource("Core, NoItemSelected"), concatJsAction)).ToString();
        }

        public static string GetExternalGuids(this HtmlHelper helper, IEnumerable<Guid> guids)
        {
            if(guids != null && guids.Any())
            {
                string result = string.Join(",", guids);
                return result;
            }

            return "";
        }

        public static string GetVersion(this HtmlHelper helper, DocumentFormViewModel model)
        {
            // Nuevo y tipo versionable
            if (model.IsNew() && model.Item.EntityType != null && (model.Item.EntityType as DocumentType) != null && (model.Item.EntityType as DocumentType).Versionable)
            {
                return "1.0";
            }

            // Nuevo y tipo no versionable
            if (model.IsNew() && model.Item.EntityType != null && (model.Item.EntityType as DocumentType) != null && !(model.Item.EntityType as DocumentType).Versionable)
            {
                return "";
            }

            return "";
        }

        public static string ShowVersionRow(this HtmlHelper helper, DocumentFormViewModel model)
        {
            // Nuevo y tipo versionable
            if (model.IsNew() && model.Item.EntityType != null && (model.Item.EntityType as DocumentType) != null && (model.Item.EntityType as DocumentType).Versionable)
            {
                return "";
            }

            return "display:none;";
        }

        /// <returns>Html del árbol de carpetas.</returns>
        public static MvcHtmlString RenderTreeContentsHierarchy(this HtmlHelper htmlHelper, Folder rootFolder, Folder selectedFolder, IList<Guid> folderHierarchie)
        {
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

            if (folderHierarchie == null && selectedFolder != null)
            {
                folderHierarchie = GetFolderHierarchy(rootFolder, selectedFolder);
            }

            var sb = new StringBuilder();
            if (rootFolder.Folders != null && rootFolder.Folders.Count > 0)
            {
                sb.Append("<ul>");
                foreach (var folder in rootFolder.Folders.OrderBy(x => x.Code))
                {
                    var isParent = folderHierarchie != null && folderHierarchie.Contains(folder.Id);
                    var toAppend = new MvcHtmlString("");
                    if (isParent)
                    {
                        toAppend = RenderTreeContentsHierarchy(htmlHelper, folder, selectedFolder, folderHierarchie);
                    }
                    var isSelected = selectedFolder != null && folder.Id == selectedFolder.Id;

                    sb.Append("<li " + (isParent ? "class=\"expanded\"" : "") + " id=\"" + folder.Id + "\"" + " archived=\"" + (folder.IsArchived ? "true" : "false") + "\"> ");
                    sb.Append("<a " + (isSelected ? "style=\"background-color: wheat; border: 1px inset burlywood;\"" : "") + " href=\"#\">");
                    var href = "";
                    var isCaseFolder = folder.GetType() == typeof (CaseFolder);
                    if (folder.GetType() == typeof (CaseFolder))
                    {
                        href = urlhelper.Action("Contents", "CaseFolders", new { folder.Id });
                    }
                    else
                    {
                        href = urlhelper.Action("Show", "Folders", new { folder.Id });
                    }
                    sb.Append(htmlHelper.ShowImageByEntity(folder.EntityType.Id.ToString(),
                            isCaseFolder ? CaseFolderType.SmallEmptyCaseFolderImage : FolderType.SmallEmptyFolderImage,
                            FileRepository.ImageTypeRepository,
                            isCaseFolder
                                ? CaseFolderType.DefaultSmallEmptyFolderImageSource
                                : FolderType.DefaultSmallEmptyFolderImageSource, string.Empty,
                            "width: 16px; height: 16px; vertical-align: sub; display: inline-block;'"));

                    sb.Append("</span>" + folder.Name);
                    sb.Append("</a>");

                    sb.Append("<a href=\"" + href + "\" style=\"display: inline-flex; float: right;\" target=\"_blank\">"+
                                (folder.IsClosed ? "<span style=\"background-image: url('" +
                                    htmlHelper.ResolveUrl(string.Format("~/Content/Images/closed{0}.png", (folder.IsRecord) ? "Certified" : "")) +
                                    "'); width: 10px; height: 16px;background-size: 10px;background-repeat: no-repeat;background-position: bottom;\" title=\"" + htmlHelper.Resource("Document, closed") + "\"></span>" : "") +
                                    (folder.IsArchived ? "<span style=\"background-image: url('" +
                                    htmlHelper.ResolveUrl("~/Content/Images/archive.png") +
                                    "'); width: 10px; height: 16px;background-size: 10px;background-repeat: no-repeat;background-position: bottom;\" title=\"" + htmlHelper.Resource("Document, archived") + "\"></span>" : "") +
                                    "<span style=\"background-image: url('" +
                                    htmlHelper.ResolveUrl("~/Content/Images/workflow-action.png") +
                                    "'); width: 16px; height: 16px;\" title=\"" + htmlHelper.Resource("Document, OpenEntityinNewBrowserTab", htmlHelper.Resource("Document, " + (isCaseFolder ? "Subcasefolder" : "SubFolder"))) +"\"></span>" +
                                    "</a>");
                    if (isParent)
                        sb.Append(toAppend);
                    else
                        sb.Append("<ul><li id=\"" + folder.Id + "_fake\"></li></ul>");
                    sb.Append("</li>");
                   
                }
                sb.Append("</ul>");
            }
            return MvcHtmlString.Create(sb.ToString());
        }

        private static IList<Guid> GetFolderHierarchy(Folder rootFolder, Folder selectedFolder)
        {
            var foldersHierarchy = new List<Guid>();
            if (rootFolder != null && selectedFolder.Id != Guid.Empty)
            {
                var folder = selectedFolder;
                while(folder != null && rootFolder.Id != folder.Id)
                {
                    foldersHierarchy.Add(folder.Id);
                    folder = folder.Parent;
                }
            }
            return foldersHierarchy;
        }
    }
}
