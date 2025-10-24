namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Domain;
    using Services;
    using Microsoft.Practices.ServiceLocation;
    using System.Web;
    using System.Text;
    using Microsoft.Web.Mvc;
    using System.Configuration;
    using Adapting.Network.Services;
    using Adapting.Core.Application;
    using System.Linq;
    using MvcContrib.Pagination;

    public class CaseFolderFormViewModel : FormViewModel<CaseFolder, Guid>
    {

        private IConfigurationService _ConfigurationService;
        private IConfigurationService ConfigurationService
        {
            get { return _ConfigurationService ?? (_ConfigurationService = ServiceLocator.Current.GetInstance<IConfigurationService>()); }
        }


        private IUserService _userService;
        private IUserService UserService { get { return this._userService ?? (this._userService = ServiceLocator.Current.GetInstance<IUserService>()); } }

        private IDocumentService _documentService;
        private IDocumentService DocumentService { get { return this._documentService ?? (this._documentService = ServiceLocator.Current.GetInstance<IDocumentService>()); } }

        private ICustomFieldService _customFieldService;
        private ICustomFieldService CustomFieldService { get { return this._customFieldService ?? (this._customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }

        public bool HasRelatedCaseFolderType { get; set; }
        public bool DownloadWithAnnexesPopUp { get; set; }
        

        public int RootEntityTypeLevel { get; set; }

        public string[] Cultures { get; set; }

        public int ResetEntityTypeTargetLevel { get; set; }

        public EntityTypeBase EntityTypeTarget { get; set; }

        /// <summary>
        /// Indica todos los tipos de expedientes que puede tener un expediente
        /// </summary>
        public IList<EntityTypeBase> AllCaseFolderTypes { get; set; }

        /// <summary>
        /// Indica si el código del documento es editable en el alta (en la edición nunca)
        /// </summary>
        public bool IsCodeEditable { get; set; }

        /// <summary>
        /// Obtiene o establece el listado de estados posibles en el alta de un expediente
        /// </summary>
        public SelectList InitialStates { get; set; }

        public Folder RootFolder { get; set; }

        public Folder CurrentParentFolder { get; set; }

        /// <summary>
        /// Indica si se ha enviado el form con Guardar y Continuar
        /// </summary>
        public bool SaveAndContinue { get; set; }

        /// <summary>
        /// Indica la jerarquía de la carpeta padre, para mostrarlo en el alt
        /// </summary>
        public string FolderHierarchy { get; set; }

        /// <summary>
        /// Código generado por el generador de código, se utiliza para comprobar si el usuario lo ha editado
        /// </summary>
        public string GeneratedCode { get; set; }

        /// <summary>
        /// Indica si ha cambiado el padre del expediente para reconstruir la cache del contenido
        /// </summary>
        public bool HasChangeParent { get; set; }

        /// <summary>
        /// Obtiene/Establece un valor que define si la serie documental es fija (no puede ser modificado).
        /// </summary>
        /// <value>
        /// 	<c>true</c> si la serie documental es fija; de lo contrario, <c>false</c>.
        /// </value>
        public bool IsCaseFolderTypeFixed { get; set; }

        /// <summary>
        /// Obtiene valor del nombre del autor del expediente
        /// </summary>
        /// <value>
        /// 	Nombe del autor del expediente
        /// </value>
        public string AuthorName { get; set; }


        /// <summary>
        /// obtiene una url para luego cargarla post quick new
        /// </summary>
        public string GoUrl { get; set; }

        /// <summary>
        /// Indica en caso de existir, el código para filtrar por holder
        /// </summary>
        public string FilterByHolder { get; set; }

        /// <summary>
        /// Id imagen en temp para cargar la portada del expedeinte
        /// </summary>
        public string ImageTempId { get; set; }

        /// <summary>
        /// Id documento a mover dentro de un expediente
        /// </summary>
        public string DocumentToMoveId { get; set; }

        /// <summary>
        /// Campo de fecha (Desde) para obtener los documentos para generar el zip del expediente.
        /// </summary>
        public DateTime? CreateZipFromDate { get; set; }

        /// <summary>
        /// Campo de fecha (Hasta) para obtener los documentos para generar el zip del expediente.
        /// </summary>
        public DateTime? CreateZipToDate { get; set; }

        /// <summary>
        /// Campo de fecha (Desde) para obtener los documentos para generar el xml del expediente.
        /// </summary>
        public DateTime? ExportToXmlFromDate { get; set; }

        /// <summary>
        /// Campo de fecha (Hasta) para obtener los documentos para generar el xml del expediente.
        /// </summary>
        public DateTime? ExportToXmlToDate { get; set; }

        /// <summary>
        /// Campo para paginar expedientes.
        /// </summary>
        public IPagination<Document> PagedItems { get; set; }

        public ListInfo ListInfo { get; set; }


        public override bool IsNew()
        {
            return (Id == Guid.Empty && (Code == Guid.Empty.ToString() || string.IsNullOrEmpty(Code)));
        }

        public MvcHtmlString GetFormat(HtmlHelper helper, UrlHelper url, Document doc)
        {
            try
            {
                if (DocumentSettings.Current.ShowDocumentFormatInCasefolderContentsView)
                {
                    if (doc != null)
                    {
                        // POR ALGÚN MOTIVO NO ESTÁ TRAYENDO LOS FieldValues
                        doc = DocumentService.GetDocument(doc.Id);

                        var paperFormat = CustomFieldService.GetFieldValueContent(doc, "Sop.Defecto.P");

                        if (paperFormat != null && bool.TryParse(paperFormat.Value, out bool _p))
                        {
                            if (_p)
                                return helper.Image(url.Content("~/Content/Images/paper.png"), helper.Resource("FORMATO PAPEL"), new { Class = "file_format", id = "p1" });
                        }
                        var electronicFormat = CustomFieldService.GetFieldValueContent(doc, "Sop.Defecto.El");

                        if (electronicFormat != null && bool.TryParse(electronicFormat.Value, out bool _e))
                        {
                            if (_e)
                                return helper.Image(url.Content("~/Content/Images/electronic.png"), helper.Resource("FORMATO ELECTRONICO"), new { Class = "file_format", id = "p2" });

                        }

                        var otherFormat = CustomFieldService.GetFieldValueContent(doc, "Sop.Defecto.O");
                        if (otherFormat != null && bool.TryParse(otherFormat.Value, out bool _o))
                        {
                            if (_o)
                                return helper.Image(url.Content("~/Content/Images/object.png"), helper.Resource("FORMATO OBJETO"), new { Class = "file_format", id = "p3" });

                        }

                        return helper.Image(url.Content("~/Content/Images/reject.png"), helper.Resource("OTRO FORMATO"), new { Class = "file_format", id = "p4" });
                    }


                }
            }
            catch (Exception)
            {

                return helper.Image(url.Content("~/Content/Images/reject.png"), helper.Resource("OTRO FORMATO"), new { Class = "file_format", id = "p4" });
            }

            return MvcHtmlString.Create(string.Empty);
        }


        public override void UpdateItem(CaseFolder item)
        {
            item.EntityType = Item.EntityType;

            if (item.Parent != Item.Parent)
            {
                this.HasChangeParent = true;
            }
            item.Parent = Item.Parent;

            item.Title = Item.Title;
            item.Author = Item.Author;
            item.Keywords = Item.Keywords;

            if (IsNew())
            {
                item.Code = Item.Code;
            }

            item.Description = Item.Description;

            if (IsNew())
            {
                // Si ha cambiado el estado, actualizo la fecha
                if (item.WorkflowState != this.Item.WorkflowState)
                {
                    item.WorkflowStateDate = DateTime.Now.ToUniversalTime();
                }

                if (!string.IsNullOrEmpty(this.Item.WorkflowState))
                {
                    item.WorkflowState = this.Item.WorkflowState;
                }
            }

            // Metadatos (añadimos los de tipo fichero que no se han actualizado)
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
            base.Validate(controller);

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            if (IsNew())
            {
                if (contentService.GetContentByCode(Item.Code) != null || string.IsNullOrEmpty(Item.Code))
                {
                    if (this.IsCodeEditable)
                    {
                        controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
                    }
                }
            }
            else
            {
                var folderService = ServiceLocator.Current.GetInstance<IFolderService>();
                if (Item.Parent != null)
                {
                    var isChildFolder = folderService.IsChildFolder(Item, Item.Parent);
                    if (isChildFolder)
                    {
                        controller.ModelState.AddModelError("parentFolder", controller.S("TargetParentFolderIsSubfolder", "Messages", new object[] { Item.Parent.Name, Item.Name }));
                    }
                }
            }


            // Comprobamos si el contenido padre permite añadir contenidos (para ello se requiere Control Total)
            if (this.IsNew() && Item.Parent != null)
            {
                var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
                if (!authorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), controller.User, Item.Parent) ||
                    !authorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), controller.User, Item.Parent))
                {
                    controller.ModelState.AddModelError("parentFolder", controller.Resource("Core, ParentTotalControlPermissionRequired"));
                }
            }

            //No se puede dar de alta un expediente con un tipo bloqueado
            if (Item.EntityType.IsLocked)
            {
                controller.ModelState.AddModelError("caseFolderType", controller.S("BlockedType", "Document"));
            }
        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.Code }, { "SelectedTab", SelectedTab } };
        }

        public Boolean IsRoleLockerdByClass(string CodeClass)
        {
            var user = UserService.GetUser(HttpContext.Current.User.Identity.Name);

            if (String.IsNullOrEmpty(CodeClass)) return false;

            var clase = DocumentService.GetClass(CodeClass);

            if (clase == null || clase.BlockedRoles == null) return false;

            var codeRoles = clase.BlockedRoles.Split(',');

            foreach (var iten in codeRoles)
            {
                var blockedRolesCode = user.Roles.FirstOrDefault(x => x.Code == iten);

                if (blockedRolesCode != null)
                {
                    return true;
                }
            }

            return false;
        }

        
        public CaseFolderBrowserViewModel CfBrowser { get; set; }

        public CompressViewModel ModelCombinedContent { get; set; }


        public static string ViewEntityTypeTrd(Guid idEntityTypeTrd)
        {
            var _documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var entityTypeTrd = _documentService.GetCaseFolderType(idEntityTypeTrd);
            if (entityTypeTrd != null)
            {
                return entityTypeTrd.Name.SingleString;
            }

            return string.Empty;

        }
    }
}
