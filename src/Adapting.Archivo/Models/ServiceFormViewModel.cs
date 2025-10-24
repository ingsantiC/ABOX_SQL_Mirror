
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Web.Routing;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Models;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Models
{
    using Adapting.Archivo.Helpers;
    using Adapting.Document.Domain;
    using System.Web.Mvc.Html;

    public class ServiceFormViewModel : FormViewModel<Service, Guid>
    {
        public IList<string> ResultMessages { get; set; }
        public IList<ServiceType> AllServiceTypes { get; set; }
        public Folder RootFolder { get; set; }
        public string FolderHierarchy { get; set; }
        public bool SaveAndContinue { get; set; }
        public SelectList InitialStates { get; set; }
        public ServiceDocumentStateListViewModel ServiceDocumentStateListViewModel { get; set; }
        public IList<Document> DocsAGuardar { get; set; }
        public IList<ArchiveViewerEntity> CasefoldersAGuardar { get; set; }
        public IList<Container> ContsAGuardar { get; set; }
        public string SortColumn { get; set; }
        public bool SortAscending { get; set; }
        public string ContainersCode { get; set; }
        public bool Final { get; set; }
        /// <summary>
        /// Inicio de devolución
        /// </summary>
        public int initImport { get; set; }
        /// <summary>
        /// Tamaño de devolución por lotes
        /// </summary>
        public int batchSizeImport { get; set; }


        public override bool IsNew()
        {
            return (Id == Guid.Empty && (Code == Guid.Empty.ToString() || string.IsNullOrEmpty(Code)));
        }

        public override void UpdateItem(Service item)
        {
            item.Code = this.Item.Code;
            item.FechaInicioServicio = this.Item.FechaInicioServicio;
            item.FechaFin = this.Item.FechaFin;
            item.Motivo = this.Item.Motivo;
            item.Name = Item.Name;
            item.Keywords = Item.Keywords;
            item.Autor = Item.Autor;
            item.EntityType = Item.EntityType;
            item.ServiceDocumentStates = Item.ServiceDocumentStates;
            item.WorkflowState = Item.WorkflowState;
            item.WorkflowStateDate = Item.WorkflowStateDate;
            item.IsClosed = item.IsClosed;
            item.IsArchived = item.IsArchived;

            foreach (var fieldValue in item.FieldValues)
            {
                if ((fieldValue.Field.Type == FieldType.File || fieldValue.Field.Type == FieldType.Flash || fieldValue.Field.Type == FieldType.Image || fieldValue.Field.Type == FieldType.Video) && !Item.FieldValues.Contains(fieldValue))
                {
                    Item.FieldValues.Add(fieldValue);
                }
            }

            foreach (var fieldValue in Item.FieldValues)
            {
                item.SetFieldValue(fieldValue.Field, fieldValue.Value);
            }
        }
        public override void Validate(Controller controller)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            base.Validate(controller);
            if (String.IsNullOrEmpty(Item.Name))
            {
                controller.ModelState.AddModelError("issue", controller.Resource("Archivo, emptyName"));
            }
            if (!Item.Code.Equals("RootService"))
            {
                var metadatoRecibe = Item.GetFieldValue("receiveUserOrganization");
                var usuarioRecibe = new User();
                var fieldOrg = new Organization();
                var rol = new Role();

                if (metadatoRecibe == null)
                    controller.ModelState.AddModelError("",
                                                        "Debe escoger una organización o un usuario con organizaciones");
                else
                {
                    var contenido = metadatoRecibe.Value;
                    var roles = contenido.Split(',');
                    foreach (var role in roles)
                    {
                        if (role.StartsWith("r_"))
                        {
                            rol = userService.GetRole(new Guid(role.Split('_')[1]));
                        }
                        if (role.StartsWith("u_") && usuarioRecibe.Organizations.Count <= 0)
                        {
                            usuarioRecibe = userService.GetUser(new Guid(role.Split('_')[1]));
                        }
                        if (role.StartsWith("o_"))
                        {
                            fieldOrg = userService.GetOrganization(new Guid(role.Split('_')[1]));
                        }
                    }

                    if (roles.Length <= 0 ||
                        (fieldOrg.Code == null && usuarioRecibe.Organizations.Count <= 0 && rol.Organizations.Count <= 0))
                    {
                        controller.ModelState.AddModelError(
                            "field" + metadatoRecibe.Field.Id + "_" + metadatoRecibe.Field.Schema.Id,
                            "Debe escoger una organización o un usuario o rol con organizaciones");
                    }
                }
            }

        }

        public Service ServiceItem;

        public IList<Service> ServiceItems { get; set; }
        /// <summary>
        /// Metodo para obtener el nombre de la entidad del documento cada documento que mostraremos en el listado, esto se realizara debido a que esta información es un metadato y no se puede acceder directamente.
        /// </summary>
        /// <param name="document"> docuemto a consultar la entidad</param>
        public string OrganizationName(Adapting.Document.Domain.Document document)
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            return archivoService.GetOrganizationName(document);

        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.Code }, { "SelectedTab", SelectedTab } };
        }

        public Guid GetIdContainerOrCaseFolder(ServiceContainerState service)
        {
            return service.Container != null ? service.Container.Id : service.FolderId;
        }
        public string GetCodeContainerOrCaseFolder(ServiceContainerState service)
        {
            //GetCaseFolder
            if (service.Container != null)
            {
                return service.Container.Code;
            }

            if (service.FolderId != Guid.Empty)
            {
                var caseFolder = CaseFolderHelper.GetCaseFolder(service.FolderId);

                if (caseFolder != null)
                {
                    return caseFolder.Code;
                }
            }

            return string.Empty;
        }

        public string GetNameContainerOrCaseFolder(ServiceContainerState service)
        {
            if (service.Container != null)
            {
                return service.Container.Name;
            }

            if (service.FolderId != Guid.Empty)
            {
                var caseFolder = CaseFolderHelper.GetCaseFolder(service.FolderId);

                if (caseFolder != null)
                {
                    return caseFolder.Title;
                }
            }

            return string.Empty;
        }

        public string GetNameTypeContainerOrCaseFolder(ServiceContainerState service)
        {
            if (service.Container != null)
            {
                return service.Container.EntityType.Name.ToString();
            }

            if (service.FolderId != Guid.Empty)
            {
                var caseFolder = CaseFolderHelper.GetCaseFolder(service.FolderId);
                if (caseFolder != null)
                {
                    return caseFolder.TypeTitle;
                }
            }

            return string.Empty;
        }

        public Guid GetIdTypeContainerOrCaseFolder(ServiceContainerState service)
        {
            if (service.Container != null)
            {
                return service.Container.EntityType.Id;
            }

            if (service.FolderId != Guid.Empty)
            {
                var caseFolder = CaseFolderHelper.GetCaseFolder(service.FolderId);
                if (caseFolder != null)
                {
                    return caseFolder.TypeId;
                }
            }
            return Guid.Empty;
        }

        public MvcHtmlString GetLinkCaseFolder(HtmlHelper helper, ServiceContainerState service)
        {
            if (service.FolderId != Guid.Empty)
            {
                var caseFolder = CaseFolderHelper.GetCaseFolder(service.FolderId);
                if (caseFolder != null)
                {
                    if (caseFolder.IsInactive)
                    {
                        return helper.ActionLink(caseFolder.Title, "SearchFromCasefolder", "Compress", new { code = caseFolder.Code, area = "Document" }, new { });
                    }
                    else
                    {
                        if (caseFolder.Entity.Equals("CaseFolder"))
                        {
                            return helper.ActionLink(caseFolder.Title, "CombinedContents", "CaseFolders", new { Id = caseFolder.Code, area = "Document" }, new { });
                        }
                        else
                        {
                            return helper.ActionLink(caseFolder.Title, "show", "Folders", new { Id = caseFolder.Code, area = "Document" }, new { });
                        }
                    }
                }
            }
            return MvcHtmlString.Empty;
        }
    }
}
