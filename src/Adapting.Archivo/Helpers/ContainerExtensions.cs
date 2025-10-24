using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Common.Interfaces;
using Adapting.Core.Contents;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Helpers;
using Adapting.Document.Domain;
using Adapting.Document.Services;
using Adapting.Network.Helpers.Parsers;
using Microsoft.Practices.ServiceLocation;
using Microsoft.Web.Mvc;
using MvcContrib.UI.Html;

namespace Adapting.Archivo.Helpers
{
    public static class ContainerExtensions
    {
        public static MvcHtmlString RenderContainerTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<Container> rootLocations, Func<Container, string> locationRenderer, IList<Container> selectedLocations, Func<Container, bool> excludeLocations)
        {
            return new ContainerTreeRenderer(htmlHelper, rootLocations, locationRenderer, selectedLocations, excludeLocations, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }
        public static MvcHtmlString RenderContainerTree2(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<Container> rootLocations, Func<Container, string> locationRenderer, IList<Container> selectedLocations, Func<Container, bool> excludeLocations)
        {
            return
                new MvcHtmlString(new ContainerTreeRenderer(htmlHelper, rootLocations, locationRenderer,
                                                            selectedLocations,
                                                            excludeLocations, maxLevel)
                                      .Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper,
                                              false).ToHtmlString().Replace("'", "\"").Replace('"', '\"'));
        }
        public static MvcHtmlString RenderContainerTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<Container> rootLocations, Func<Container, string> locationRenderer, IList<Container> notLinkedLocations, Func<Container, string> unlinkedLocationRenderer)
        {
            return
                new ContainerTreeRenderer(htmlHelper, rootLocations, locationRenderer, notLinkedLocations,
                                       unlinkedLocationRenderer, maxLevel)
                    .Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }
        public static MvcHtmlString RenderContainerTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<Container> rootLocations, Func<Container, string> locationRenderer, IList<Container> notLinkedLocations, Func<Container, string> unlinkedLocationRenderer, Func<Container, bool> excludedLocations)
        {
            return
                new ContainerTreeRenderer(htmlHelper, rootLocations, locationRenderer, notLinkedLocations, unlinkedLocationRenderer, excludedLocations, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }


        public static MvcHtmlString RenderContainerTree(this HtmlHelper htmlHelper, string browserName, string liClass, string ulClass, int maxLevel, IList<Container> rootLocations, Func<Container, string> locationRenderer)
        {
            return new ContainerTreeRenderer(htmlHelper, rootLocations, locationRenderer, maxLevel).Render(browserName, liClass, ulClass, string.Empty, string.Empty, htmlHelper, false);
        }

        public static MvcHtmlString SmartBrowserContainer<T>(this HtmlHelper helper, string name, T current, bool editmode) where T : class, IComposite<T>, IEntity<Guid>
        {
            return SmartBrowserContainer(helper, name, current, editmode, false);
        }

        public static MvcHtmlString SmartBrowserContainer<T>(this HtmlHelper helper, string name, T current, bool editMode, bool ajaxLoad) where T : class, IComposite<T>, IEntity<Guid>
        {
            var sb = new StringBuilder();
            // Se construyen las rutas
            var items = current == null ? new List<T>() : GetFolderList(current);
            // Se construye el HTML
            sb.Append("<ul class=\"menulist\" id=\"smartBrowser\">");
            foreach (var item in items)
            {
                var nodeInfo = GetNodeInfo(item);
                var code = item.Id.ToString();
                var currentId = code;
                var content = item as StaticContent;
                if (content != null)
                {
                    code = content.Code;
                }

                string link;
                var arrowIco = helper.Image(helper.ResolveUrl("~/Content/Images/li_back.gif"));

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
                            new StringParser().Parse(nodeInfo.Name, 25),
                            nodeInfo.Action,
                            nodeInfo.Controller,
                            content != null ? (object)new { Id = code } : new { parentId = code },
                            ajaxLoad ? new { Class = "ajaxExplore" } : null).ToString();
                    if (current != item)
                    {
                        link = string.Format("{0} {1}", link, arrowIco);
                    }
                }
                sb.AppendFormat("<li id=\"{2}\" class=\"{1}\">{0}", link, current == item ? "liactivo" : string.Empty, currentId);
            }
            sb.Append("</ul>");
            return MvcHtmlString.Create(sb.ToString());
        }
        
        public static MvcHtmlString FolderImage(this HtmlHelper helper, INode node)
        {
            return FolderImage(node);
        }

        public static MvcHtmlString FolderImage(INode node)
        {
            Container folder = node as Container;
            System.Diagnostics.Debug.WriteLine("AAAAAAA-----"+node.Name);
            if (folder != null)
            {
                var numDocuments = folder.Documents.Count;
                var result = numDocuments > 0
                    ? folder.IsClosed ? "~/Content/Images/folder_locked.png" : "~/Content/Images/contenedor_lleno.png"
                    : folder.IsClosed ? "~/Content/Images/emptyfolder_locked.png" : "~/Content/Images/contenedor_vacio.png";

                return MvcHtmlString.Create(result);
            }
            return MvcHtmlString.Empty;
        }

        public static void SaveImageType(EntityTypeBase item, HttpPostedFileBase fileStream, string suffix)
        {
            if (fileStream == null || item == null || item.Id == Guid.Empty) return;
            suffix = "_" + suffix;
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
            var baseId = item.Id + suffix;
            var image = contentService.GetFile(baseId);
            if (image != null)
            {
                contentService.DeleteFile(image.Id);
            }
            var ext = Path.GetExtension(fileStream.FileName);
            var file = new Core.Contents.File
            {
                Name = item.Id + suffix,
                Code = item.Id + suffix,
                Path = item.Id + suffix + ext,
                Size = fileStream.ContentLength,
                MimeType = fileStream.ContentType,
                RepositoryName = FileRepository.ImageTypeRepository
            };
            repositoryService.GetRepository(FileRepository.ImageTypeRepository).SaveContent(fileStream.InputStream, file);
            contentService.SaveFile(file);
        }

        public static MvcHtmlString ContainerImage(this HtmlHelper helper, IEntity<Guid> container)
        {
            if (container == null)
            {
                return MvcHtmlString.Empty;
            }
            var str1 = "folder.gif";
            if (container is CaseFolder)
            {
                str1 = "file.gif";
            }
            var str2 = new UrlHelper(helper.ViewContext.RequestContext).Content("~");
            var a = helper.Image(string.Format("{0}Content/Images/{1}", str2, str1), container.Name);
            return a;
        }

        public static MvcHtmlString ContainerImage(this HtmlHelper helper, string imageName)
        {
            var str1 = new UrlHelper(helper.ViewContext.RequestContext).Content("~");
            return helper.Image(string.Format("{0}Content/Images/{1}", str1, imageName), "");
        }

        public static MvcHtmlString ContainerSmallImage(this HtmlHelper helper, INode node)
        {
            Container folder = node as Container;
            if (folder != null)
            {
                return MvcHtmlString.Create("~/Content/Images/caja_abierta.png");
            }
            return MvcHtmlString.Empty;
        }

        public static MvcHtmlString SubcontainerImageLink(this HtmlHelper helper, INode node)
        {
            return SubcontainerImageLink(helper, node, false);
        }

        public static MvcHtmlString SubcontainerImageLink(this HtmlHelper helper, INode node, bool ajaxExplore)
        {
            //TODO:: Llamar a un service desde un helper no es buena practica, pero es una mejor de rendimiento.
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            Container container = node as Container;
            if (container != null)
            {
                var imageSuffix = ContainerType.LargeEmptyContainerImage;
                var defaultImage = ContainerType.DefaultLargeEmptyContainerImageSource;
                var estaLLeno = archivoService.EstaLleno(container);
                if(estaLLeno)
                {
                    imageSuffix = ContainerType.LargeFilledContainerImage;
                    defaultImage = ContainerType.DefaultLargeFilledContainerImageSource;
                }

                return helper.ImageActionLinkByEntity("Explore", "Containers",
                                                                      new { Id = container.Code }, ajaxExplore ? new { Class = "ajaxExplore" } : null,
                                                                      (container.EntityType != null) ? container.EntityType.Id.ToString() : string.Empty, imageSuffix,
                                                                      FileRepository.ImageTypeRepository, defaultImage,
                                                                     container.Code);
            }
            return MvcHtmlString.Create(string.Empty);
        }

        public static MvcHtmlString SubcontainerInformationLink(this HtmlHelper helper, INode node,string prefix)
        {
            return SubcontainerInformationLink(helper, node, false,prefix);
        }
        public static MvcHtmlString SubcontainerInformationLink(this HtmlHelper helper, INode node, bool ajaxExplore,string prefix)
        {
            Container container = node as Container;
            if (container != null)
            {
                return MvcHtmlString.Create(string.Format(
                    "{0} &nbsp;{1}",
                    helper.ActionLink(container.Title.SingleString, "Explore", "Containers", new { Id = container.Code, area = "Archivo" },
                                      ajaxExplore ? new { Class = "ajaxExplore",Id="line-"+prefix+"_"+container.Id} : null),
                                      ajaxExplore?null:helper.ImageActionLink(helper.ResolveUrl("~/Content/Images/folder_info.gif"),
                                           "Información contenedor", "Show", "Containers", "Información contenedor",
                                           new { Id = container.Code, area = "Archivo" }, ajaxExplore ? new { Class = "ajaxExplore" } : null)
                    ));
            }
            return MvcHtmlString.Create(string.Empty);
        }

        public static MvcHtmlString SubServiceInformationLink(this HtmlHelper helper, INode node, string prefix)
        {
            return SubServiceInformationLink(helper, node, false, prefix);
        }
        public static MvcHtmlString SubServiceInformationLink(this HtmlHelper helper, INode node, bool ajaxExplore, string prefix)
        {
            Service service = node as Service;
            if (service != null)
            {
                return MvcHtmlString.Create(string.Format(
                    "{0} &nbsp;{1}",
                    helper.ActionLink(service.Name, "List", "Services", new { Id = service.Code, area = "Archivo" },
                                      ajaxExplore ? new { Class = "ajaxExplore", Id = "line-" + prefix + "_" + service.Id } : null),
                                      ajaxExplore ? null : helper.ImageActionLink(helper.ResolveUrl("~/Content/Images/folder_info.gif"),
                                           "Información servicio", "Show", "Services", "Información servicio",
                                           new { Id = service.Code, area = "Archivo" }, ajaxExplore ? new { Class = "ajaxExplore" } : null)
                    ));
            }
            return MvcHtmlString.Create(string.Empty);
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
                    Container folder = parent as Container;
                    Container parentFolder = parent.Parent as Container;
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

           if (node is Container)
           {
                Container f = node as Container;
                nodeInfo.Name = !string.IsNullOrEmpty(f.Title.SingleString) ? f.Title.SingleString : f.Code;
                nodeInfo.Action = "Explore";
                nodeInfo.Controller = "Containers";
           }
           else if (node is EntityTypeBase)
            {
                EntityTypeBase f = node as EntityTypeBase;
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

        public static MvcHtmlString DrawCaseFolderEntityTypeInheritance(this HtmlHelper helper, ITypedNode content, string controller)
        {
            if (content == null) return MvcHtmlString.Empty;
            var result = string.Empty;
            var current = content.EntityType;
            result += helper.ActionLink(current.Name.SingleString, "Show", controller,
                                        new { Id = current.Id, area = "Document" }, null).ToHtmlString();
            current = current.Parent;
            while (current != null)
            {
                result = helper.ActionLink(current.Name.SingleString, "Show", controller,
                                            new { Id = current.Id, area = "Document" }, null).ToHtmlString() + " > " + result;
                current = current.Parent;
            }
            return MvcHtmlString.Create(result);
        }

        public static MvcHtmlString DrawContainerInheritance(this HtmlHelper helper, StaticContent content, string controller)
        {
            if (content == null) return MvcHtmlString.Empty;
            var result = string.Empty;
            var current = content;
            result += helper.ActionLink(current.Name, "Show", controller,
                                        new { Id = current.Code, area = "Archivo" }, null).ToHtmlString();
            current = (StaticContent) current.Parent;
            while (current != null)
            {
                result = helper.ActionLink(current.Name, "Show", controller,
                                            new { Id = current.Code, area = "Archivo" }, null).ToHtmlString() + " > " + result;
                current = (StaticContent) current.Parent;
            }
            return MvcHtmlString.Create(result);
        }

        public static MvcHtmlString GetSignaturaTopografica(this HtmlHelper helper, Container container)
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            return MvcHtmlString.Create(archivoService.GetSignaturaTopografica(container));
        }

        public static MvcHtmlString GetNameSoporte(this HtmlHelper helper,Guid documentId)
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var soporte = "";
            var document = documentService.GetDocument(documentId);
            if(document!=null)
            {
                var fieldSorporta = document.GetFieldValue("Sop.Defecto.P");
                if (fieldSorporta != null && fieldSorporta.Value != null && fieldSorporta.Value.Equals("true"))
                {
                    soporte = "Papel";
                }
                else
                {
                    fieldSorporta = document.GetFieldValue("Sop.Defecto.O");
                    if (fieldSorporta != null && fieldSorporta.Value!=null && fieldSorporta.Value.Equals("true"))
                    {
                        soporte = "Otro";
                    }
                }
            }
            return MvcHtmlString.Create(soporte);
        }
        public static MvcHtmlString GetInfoService(this HtmlHelper helper, Guid serviceId)
        {
            var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();
            var service = serviceService.GetService(serviceId);
            return MvcHtmlString.Create(
                string.Format("({0}/{1}) Docs", service.GetDocumentosPrestados().Count, service.ServiceDocumentStates.Count) + " " +
                string.Format("({0}/{1}) Conts", service.GetContenedoresPrestados().Count, service.ServiceContainerStates.Count));
        }
        public static MvcHtmlString GetInfoService(this HtmlHelper helper, Service service)
        {
            var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();
            return MvcHtmlString.Create(serviceService.GetInfoService(service));
        }
        public static MvcHtmlString NumLineasDeArchivo(this HtmlHelper helper, HttpPostedFileBase httpPostedFileBase)
        {
            int numLinea = 0;
            if (httpPostedFileBase != null)
            {
                if (httpPostedFileBase.ContentLength > 0)
                {
                    var rd = new StreamReader(httpPostedFileBase.InputStream);
                    try
                    {
                        while (!rd.EndOfStream)
                        {
                            rd.ReadLine();
                            numLinea++;
                        }
                    }
                    catch (Exception)
                    {
                        //Código para capturar excepción
                    }
                }
            }
            return MvcHtmlString.Create(numLinea+"");
        }
    }
}
