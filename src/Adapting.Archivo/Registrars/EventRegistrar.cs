using System.Collections.Generic;
using System.Linq;
using System.Web;
using Adapting.Core.Application;
using Adapting.Core.Membership;
using Adapting.Network.Services;

namespace Adapting.Archivo.Registrars
{
    using Common.Attributes;
    using Common.Configuration;
    using Common.Culture;
    using Common.Events;
    using Document.Services;
    using Document.Domain;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Services;

    [Registrar]
    public class EventRegistrar : IRegistrar
    {
        public void Register()
        {
            DocumentService.BeforeDeletingFolder += DocumentService_DeletingFolderValidation;
            DocumentService.BeforeDeletingDocument += DocumentService_DeletingDocumentValidation;
            DocumentService.BeforeDeletingCaseFolder += DocumentService_DeletingCaseFolderValidation;
            ArchivoService.BeforeDeleteContainer += ArchivoService_BeforeDeleteContainer;
            ArchivoService.ValidationDeleteContainer += ArchivoService_DeletingContianerValidation;
            UserService.BeforeDeletingOrganization += UserService_DeletingOrganizationValidation;


        }
        
        internal void DocumentService_DeletingDocumentValidation(object sender, DeleteEventArgs e)
         {
             Document document = sender as Document;
             var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
             var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();

             if (document != null)
             {
                 var currentContainer = archivoService.GetContainer(document);
                 if (currentContainer != null)
                 {
                     currentContainer = archivoService.DeleteRelationsContainer(currentContainer, new List<Document>{document}, false);
                     archivoService.SaveContainer(currentContainer,false);
                 }
                 var currentService = serviceService.GetServiceDocumentState(document.Id);
                 if(currentService!=null)
                 {
                     serviceService.DeleteServiceDocumentState(currentService);
                 }
             }
         }
         
        internal void DocumentService_DeletingFolderValidation(object sender, DeleteEventArgs e)
         {
             Folder folder = sender as Folder;
             var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
             var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();
             if (folder != null)
             {
                 foreach (var document in folder.Documents)
                 {
                     var currentContainer = archivoService.GetContainer(document);
                     if (currentContainer != null)
                     {
                         currentContainer.Documents.Remove(document);
                         archivoService.SaveContainer(currentContainer, false);
                         var emptyContainer = archivoService.DeleteRelationsContainer(currentContainer, new List<Document>{document} , true);
                         archivoService.SaveContainer(emptyContainer, true);
                        
                     }
                     var currentService = serviceService.GetServiceDocumentState(document.Id);
                     if (currentService != null)
                     {
                         serviceService.DeleteServiceDocumentState(currentService);
                     }
                    
                 }
                 var folderContainer = archivoService.GetContainer("F." + folder.Code);
                 if (folderContainer != null)
                 {
                     folderContainer = MarcarComoEliminado(folderContainer);
                     var service = serviceService.GetService(folderContainer);
                     if (service != null)
                     {
                         DeleteDocumentState(service, folderContainer);
                     }
                     folderContainer.Documents = new List<Document>();
                     foreach (var children in folderContainer.Children)
                     {
                         children.Documents = new List<Document>();
                         archivoService.SaveContainer(children, false);
                         DeleteDocumentState(service, children);
                     }
                     archivoService.SaveContainer(folderContainer, false);
                 }

                 folderContainer = archivoService.GetContainer("SF." + folder.Code);
                 if (folderContainer != null)
                 {
                     folderContainer = MarcarComoEliminado(folderContainer);
                     var service = serviceService.GetService(folderContainer);
                     if (service != null)
                     {
                         DeleteDocumentState(service, folderContainer);
                     }
                     folderContainer.Documents = new List<Document>();
                     foreach (var children in folderContainer.Children)
                     {
                         children.Documents = new List<Document>();
                         archivoService.SaveContainer(children, false);
                         DeleteDocumentState(service, children);
                     }
                     archivoService.SaveContainer(folderContainer, false);
                 }
             }
        }
        
        internal void DocumentService_DeletingCaseFolderValidation(object sender, DeleteEventArgs e)
        {
             CaseFolder caseFolder = sender as CaseFolder;
             var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
             var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();
             if (caseFolder != null)
             {
                 foreach (var document in caseFolder.Documents)
                 {
                     var currentContainer = archivoService.GetContainer(document);
                     if (currentContainer != null)
                     {
                         currentContainer.Documents.Remove(document);
                         archivoService.SaveContainer(currentContainer, false);
                     }
                     var currentService = serviceService.GetServiceDocumentState(document.Id);
                     if (currentService != null)
                     {
                         serviceService.DeleteServiceDocumentState(currentService);
                     }
                 }
                 
                 var caseFolderContainer = archivoService.GetContainer("F." + caseFolder.Code);
                 if (caseFolderContainer != null)
                 {
                     caseFolderContainer = MarcarComoEliminado(caseFolderContainer);
                     var service = serviceService.GetService(caseFolderContainer);
                     if (service != null)
                     {
                         DeleteDocumentState(service, caseFolderContainer);
                     }
                     caseFolderContainer.Documents = new List<Document>();
                     foreach (var children in caseFolderContainer.Children)
                     {
                         children.Documents = new List<Document>();
                         archivoService.SaveContainer(children, false);
                         DeleteDocumentState(service, children);
                     }
                     archivoService.SaveContainer(caseFolderContainer, false);
                 }

                 caseFolderContainer = archivoService.GetContainer("SF." + caseFolder.Code);
                 if (caseFolderContainer != null)
                 {
                     caseFolderContainer = MarcarComoEliminado(caseFolderContainer);
                     var service = serviceService.GetService(caseFolderContainer);
                     if (service != null)
                     {
                         DeleteDocumentState(service, caseFolderContainer);
                     }
                     caseFolderContainer.Documents = new List<Document>();
                     foreach (var children in caseFolderContainer.Children)
                     {
                         children.Documents = new List<Document>();
                         archivoService.SaveContainer(children, false);
                         DeleteDocumentState(service, children);
                     }
                     archivoService.SaveContainer(caseFolderContainer, false);
                 }
             }
        }

        public Container MarcarComoEliminado(Container container)
        {
            var fieldEliminado = container.GetFieldValue("Cod.Almacen.Eliminado");
            if (fieldEliminado != null)
            {
                container.SetFieldValue(fieldEliminado.Field, "true");
                container.Name += " (Eliminado)";
                container.Title = new CultureString("es-ES", container.Title.SingleString + " (Eliminado)");
            }
            return container;
        }
        
        internal void ArchivoService_BeforeDeleteContainer(object sender, DeleteEventArgs saveEventArgs)
        {
            var auditService = ServiceLocator.Current.GetInstance<IAuditService>();
            var container = sender as Container;
            // Borrar logs (num. visitas)
            var staticContentLogs = auditService.FindAllStaticContentLogs().Where(log => log.StaticContent == container);
            foreach (var log in staticContentLogs)
            {
                auditService.DeleteStaticContentLog(log);
            }
        }

        internal void ArchivoService_DeletingContianerValidation(object sender, DeleteEventArgs e)
        {
            Container container = sender as Container;
            var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();
            if (container != null)
            {
                if(serviceService.GetService(container)!=null)
                {
                    e.Message = string.Format("{0}", HttpContext.GetGlobalResourceObject("Messages", "NotDeleteContainerService"));
                    e.Cancel = true;
                }
            }
        }
        
        internal void UserService_DeletingOrganizationValidation(object sender, DeleteEventArgs e)
        {
            Organization organization = sender as Organization;
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            if (organization != null)
            {
                archivoService.LimpiarContenedoresConOrganizacion(organization);
            }
        }

        public void DeleteDocumentState(Service service,Container container)
        {
            var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();
            var documentsServicesState = serviceService.FindAllServiceDocumentState(service, container);
            foreach (var serviceDocumentState in documentsServicesState)
            {
                serviceService.DeleteServiceDocumentState(serviceDocumentState);
            }
        }
    }
}
