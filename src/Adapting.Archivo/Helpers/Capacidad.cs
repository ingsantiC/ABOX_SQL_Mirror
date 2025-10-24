using System;
using System.Web.Mvc;
using System.Web.Mvc.Html;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Extensions;
using Adapting.Document.Domain;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Helpers
{
    public static class Capacidad
    {
        public static string ObtenerCapacidadRestanteConts(this HtmlHelper helper, Container container)
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            return archivoService.GetCapacidadContenedoresRestante(container)+"";
        }
        public static string ObtenerCapacidadTotalContenedores(this HtmlHelper helper, EntityTypeBase entityType)
        {
            ContainerType containerType = entityType as ContainerType;
            if (containerType!=null)
            {
                return containerType.CapacityContainer.ToString();
            }
            return string.Empty;
        }
        public static string ObtenerCapacidadDocumentos(this HtmlHelper helper, EntityTypeBase entityType)
        {
            ContainerType containerType = entityType as ContainerType;
            if (containerType != null)
            {
                return containerType.CapacityDocument.ToString();
            }
            return string.Empty;
        }
        public static string NombreEnPopUp(this HtmlHelper helper, Container container, string mode)
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            return archivoService.CrearNombreEnPopUps(container, mode, true);
        }
        public static bool IsFolder(this HtmlHelper helper, Container container)
        {
           var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
           if(archivoService.GetFolder(container)!=null)
           {
               return true;
           }
           return false;
        }
        public static string GetCodeFolder(this HtmlHelper helper, Container container)
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var folder = archivoService.GetFolder(container);
            if (folder != null)
            {
                return folder.Code;
            }
            return string.Empty;
        }
        public static Folder GetFolder(this HtmlHelper helper, Container container)
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            return archivoService.GetFolder(container);
        }
        public static MvcHtmlString GetCode(this HtmlHelper helper, Container container)
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var folder = archivoService.GetFolder(container);
            if (folder != null)
            {
                if (folder is CaseFolder)
                {
                     return MvcHtmlString.Create(string.Format(
                     "{0}",
                     helper.ActionLink(container.Code, "CaseFolderExplore", "Browser",
                                        new { Id = container.Code.Substring(2), area = "Document" }, null).ToHtmlString()
                     ));
                }
                else
                {
                   return MvcHtmlString.Create(string.Format(
                         "{0}",
                         helper.ActionLink(container.Code, "Explore", "Browser",
                                        new { Id = container.Code.Substring(3), area = "Document" }, null).ToHtmlString()
                         ));
                }
            }
            return MvcHtmlString.Create(container.Code);
        }
        public static MvcHtmlString GetImageCode(this HtmlHelper helper, Container container)
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var folder = archivoService.GetFolder(container);
            if (folder != null)
            {
                if (folder is CaseFolder)
                {
                    return MvcHtmlString.Create(string.Format(
                    "{0}",
                    helper.ImageActionLink("~/Content/Images/mycasefolders_logo.png", container.Code.Substring(2), "CaseFolderExplore", "Browser", new { id = container.Code.Substring(2), area = "Document" })
                    ));
                }
                else
                {
                    return MvcHtmlString.Create(string.Format(
                          "{0}",
                         helper.ImageActionLink("~/Content/Images/myfolders_logo.png", container.Code.Substring(3), "Explore", "Browser", new { id = container.Code.Substring(3), area = "Document" })
                    ));
                }

            }
            return MvcHtmlString.Create(container.Code);
        }
        public static bool IsAvailable(this HtmlHelper helper, Guid containerId, Guid serviceId)
        {
            var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var service = serviceService.GetService(serviceId);
            var container = archivoService.GetContainer(containerId);
            if (container != null)
            {
                var scs = serviceService.GetServiceContainerState(service, container.Parent.Id);
                return scs == null;
            } 
            else
            {
                return true;
            }
        }
        public static string EstadoPrestamo(this HtmlHelper helper, Guid containerId)
        {
            var estado = "";
            var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var service = serviceService.GetService(archivoService.GetContainer(containerId));
            if(service!=null)
                estado = "<strong>  Prestado: </strong>" + helper.ActionLink(service.Code, "Show", "Services", new { Id = service.Id, area = "Archivo" }, null).ToHtmlString();

            return estado;
        }
    }
}
