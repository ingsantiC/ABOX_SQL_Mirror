using System.Linq;
using System.Text.RegularExpressions;
using Adapting.Document.Utils;

namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Membership;
    using Core.Portal;
    using Core.Template;
    using Core.Web.Helpers;
    using Domain;
    using Common.Util;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Services;
    using NHibernate.Burrow;
    using Adapting.Common.Providers;

    public class DocumentFormViewModel : FormViewModel<Document, Guid>
    {        
        public DocumentFormViewModel()
        {
            this.UploadFileForm = new UploadFileFormViewModel();
        }

        public bool IsEnabledSigning { get; set; }
        public string UriSigning { get; set; }

        public string StringMetadataSig { get; set; }

        public bool HasRelatedDocumentType { get; set; }

        public int RootEntityTypeLevel { get; set; }

        public int ResetEntityTypeTargetLevel { get; set; }

        public EntityTypeBase EntityTypeTarget { get; set; }

        public HttpPostedFileBase PostedMainFile { get; set; }

        public SelectList AllFolders { get; internal set; }

        public File OldMainFile { get; set; }
        
        public string OldDocumentCode { get; set; }

        public DocumentRegistryMode? OldRegistryMode { get; set; }

        public DocumentMainFileType ShowViewAndEdit { get; set; }

        public bool FolderInUrl { get; set; }

        public bool CreateFromDocumentType { get; set; }

        public bool CanChangeRegistryMode { get; set; }

        public bool CanEditContent { get; set; }

        public string NewDocumentCode { get; set; }

        public DocumentRegistryMode NewDocumentMode { get; set; }

        public bool ChangeDocumentMode { get; set; }

        public bool MultipleCreate { get; set; }

        public int QuantityToCreate { get; set; }
        public int CountToCreate { get; set; }

        public bool FromDragAndDrop { get; set; }

        /// <summary>
        /// Obtiene o establece el listado de estados posibles en el alta de un documento
        /// </summary>
        public SelectList InitialStates { get; set; }

        /// <summary>
        /// Obtiene o establece los tipos documentales disponibles al editar un documento (tipos descendientes del actual)
        /// Solo se podrá cambiar un tipo descendiente para evitar conflictos con metadatos
        /// </summary>
        public SelectList DocumentTypesChildren { get; set; }

        public CaseFolderHolder CaseFolderHolder { get; set; }
        public bool Holder { get; set; }
        public Guid CaseFolderId { get; set; }
        public int CaseFolderElementId { get; set; }

        /// <summary>
        /// obtiene una url para luego cargarla post quick new
        /// </summary>
        public string GoUrl { get; set; }

        /// <summary>
        /// Obtiene/Establece los huecos de expediente que referencia el documento actual.
        /// </summary>
        /// <value>
        /// Huecos de expediente que referencian el documento actual.
        /// </value>
        public IEnumerable<CaseFolderHolder> HoldersReference { get; set; }

        public string[] Cultures { get; set; }

        public SelectList AvailableLanguages { get; set; }

        /// <summary>
        /// Obtiene o establece el identificador del adjunto principal que se ha almacenado en Temp
        /// </summary>
        public Guid FileTempId { get; set; }

        /// <summary>
        /// Obtiene o establece el identificador de los adjuntos secundarios que se han almacenado en Temp
        /// </summary>
        public List<Guid> FileTempToAnnexes;

        /// <summary>
        /// Obtiene o establece el nombre del fichero
        /// </summary>
        public string FileTempName { get; set; }

        public string DocumentVersion { get; set; }
        public int? NumberOfPages { get; set; }


        /// <summary>
        /// Indica si se viene de un alta desde formularios
        /// </summary>
        public bool IsFormNew { get; set; }

        /// <summary>
        /// Indica si el código del documento es editable en el alta (en la edición nunca)
        /// </summary>
        public bool IsCodeEditable { get; set; }

        /// <summary>
        /// Indica si el documento ha pasado por registro de E/S
        /// </summary>
        public bool IsRegistered { get; set; }

        /// <summary>
        /// Código generado por el generador de código, se utiliza para comprobar si el usuario lo ha editado
        /// </summary>
        public string GeneratedCode { get; set; }

        /// <summary>
        /// Indica si el ficher no es válido y debe volver a pedirse (necesario cuando venimos de un alta rápida)
        /// </summary>
        public bool IsInvalidFile { get; set; }

        /// <summary>
        /// Modelo para el ascx de subida de un fichero
        /// </summary>
        public UploadFileFormViewModel UploadFileForm { get; set; }

        /// <summary>
        /// Indica la jerarquía de la carpeta padre, para mostrarlo en el alt
        /// </summary>
        public string FolderHierarchy { get; set; }

        /// <summary>
        /// Indica si se ha enviado el form con Guardar y Continuar
        /// </summary>
        public bool SaveAndContinue { get; set; }

        /// <summary>
        /// Indica si se ha introducido una carpeta por parámetro, y así no coger la carpeta raíz del tipo.
        /// </summary>
        public bool CustomFolder { get; set; }
        
        /// <summary>
        /// Indica si ha cambiado el padre del documento para reconstruir la cache del contenido
        /// </summary>
        public bool HasChangeParent { get; set; }

        /// <summary>
        /// Indica la plantilla seleccionada para construir un documento (físico) a partir de sus metadatos
        /// </summary>
        public Template FormTemplateSelected { get; set; }
        
        /// <summary>
        /// Indica si la plantilla es dinámica (cargada por el usuario desde la opción de generar anexo) para construir un documento (físico) a partir de sus metadatos
        /// </summary>
        public bool IsDynamicTemplate { get; set; }

        /// <summary>
        /// Indica si se encuentra activada la funcionalidad de plantillas dinámicas en parametrización.
        /// </summary>
        public bool DynamicTemplateIsActive { get; set; }
        public bool allowMoveAnnex { get; set; }
        public File DynamicTemplateFile { get; set; }


        /// <summary>
        /// Indica si se el folder se definio por ruta
        /// </summary>
        public bool IsFolderDefined { get; set; }

        /// <summary>
        /// Obtiene/Establece un valor que define si el tipo documental es fijo (no puede ser modificado).
        /// </summary>
        /// <value>
        /// 	<c>true</c> si el tipo documental es fijo; de lo contrario, <c>false</c>.
        /// </value>
        public bool IsDocumentTypeFixed { get; set; }

        /// <summary>
        /// Propiedad que indica si el documento está siendo creado a través de la funcionalidad
        /// de creacción de documentos a partir de los metadatos y las plantillas
        /// </summary>
        public bool CreatedByForm { get; set; }

        public string PlainTextViewAndEdit { get; set; }

        public bool CanChangeDocumentTypeOnHolder { get; set; }

        public IList<SiteView> SiteViews { get; set; }
        public SiteView SiteView { get; set; }
        public string SiteViewUrl { get; set; }
        /// <summary>
        /// Indica si se está previsulaizando la página web, para abrir una nueva ventana
        /// </summary>
        public bool Preview { get; set; }

        public string UploadFileErrorMessage { get; set; }

        /// <summary>
        /// Indica si en la ficha se va a mostrar o no la lista de enlace a otros documentos.
        /// </summary>
        public bool ShowMenuOtherDocuments { get; set; }

        /// <summary>
        /// Indica si en la ficha se va a mostrar filtrada la lista de documentos del visor por tipo documental .
        /// </summary>
        public string ShowMenuFilterType { get; set; }

        /// <summary>
        /// Códigos separados por coma (,) que representan los documentos que se listarán en el ver y editar
        /// </summary>
        public string DocumentsCodeListToShow { get; set; }

        /// <summary>
        /// Documentos que se listarán en el ver y editar
        /// </summary>
        public List<Document> DocumentsListToShow { get; set; }

        /// <summary>
        /// Obtiene valor del nombre del autor del documento
        /// </summary>
        /// <value>
        /// 	Nombe del autor del documento
        /// </value>
        public string AuthorName { get; set; }

        /// <summary>
        /// campo utilizado para actializar la fecha de alta desde cambio de propiedades del documento
        /// </summary>
        /// <value>
        /// nueva fecha de alta
        /// </value>
        public DateTime? NewDateCreated { get; set; }

        /// <summary>
        /// JSON con la información de las firmas digitales del documento
        /// </summary>
        public string JsonSignInfo { get; set; }
        /// <summary>
        /// Información sobre el nivel de conformidad del fichero.
        /// </summary>
        public string ConformanceInfo { get; set; }

        /// <summary>
        /// Información sobre el tipo de extension permitida.
        /// </summary>
        public string TypeFileInvalidError { get; set; }

        public override bool IsNew()
        {
            return (this.Id == Guid.Empty && (this.Code == Guid.Empty.ToString() || string.IsNullOrEmpty(this.Code)));
        }
        public string CleanCode(string ItemCode)
        {
            var code = ItemCode;

            try
            {
                //Se quitan los espacios y se valida si contiene ","
                if (code.Replace(" ", "").Contains(','))
                {
                    code = code.Split(',')[0];
                }
            }
            catch (Exception )
            {
                return ItemCode;
            }

            return code;
        }
        public List<SelectListItem> GetClassByMode(string mode,HtmlHelper helper)
        {
            List<SelectListItem> options = new List<SelectListItem>();

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
           var listClass = documentService.GetClass().Where(x=>x.Mode== mode);
            foreach (var classItem in listClass)
            {
                if (this.Item.Class != null && this.Item.Class.Id == classItem.Id)
                {
                    options.Add(new SelectListItem { Value = classItem.Id.ToString(), Selected = true , Text = classItem.Name.ToString() + " (" + helper.Resource(string.Format("Document, {0}", classItem.Mode)) + ")" });
                }
                else
                {
                    options.Add(new SelectListItem { Value = classItem.Id.ToString(), Text = classItem.Name.ToString() + " (" + helper.Resource(string.Format("Document, {0}", classItem.Mode)) + ")" });
                }
            }
            return options;
        }
        public override void UpdateItem(Document item)
        {
            var framework = new BurrowFramework();
            var sessionFactory = framework.GetSessionFactory(typeof(Document));

            item.Description = this.Item.Description;
            item.OfficialDate = this.Item.OfficialDate;

            if (item.Folder!=this.Item.Folder)
            {
                this.HasChangeParent = true;
            }

            item.Folder = this.Item.Folder;
            item.Title = this.Item.Title;
            item.Language = this.Item.Language;
            item.Author = this.Item.Author;
            item.Code = CleanCode(this.Item.Code);
            item.Keywords = this.Item.Keywords;

            item.VersionSerieId = this.Item.VersionSerieId;
            item.VersionLabel = this.Item.VersionLabel;
            item.VersionDetail = this.Item.VersionDetail;

            item.IsActiveVersion = this.Item.IsActiveVersion;

            //Actualizamos en codigo del documento si hay un cambio en la clase
            if (item.Class != null && this.Item.Class != null)
            {
                if (item.Class.Id != this.Item.Class.Id)
                {
                    var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
                    item.Code = documentService.GenerateDocumentCode(item.EntityType, item.Folder, item.Mode, true, this.Item.Class);
                }
            }

            //guardamos class
            item.Class = this.Item.Class;

            if (this.CanChangeRegistryMode || IsNew())
            {
                this.OldRegistryMode = item.Mode;
                item.Mode = this.Item.Mode;                 
                this.OldDocumentCode = item.Code;                
            }

            if (IsNew())
            {
                // El tipo solo se edita desde una acción relacionada
                item.EntityType = this.Item.EntityType;
            }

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

            item.NoInheritPermissions = this.Item.NoInheritPermissions;

            // Metadatos (añadimos los de tipo fichero que no se han actualizado)
            foreach (var fieldValue in item.FieldValues)
            {
                if ((fieldValue.Field.Type == FieldType.File || fieldValue.Field.Type == FieldType.Flash || fieldValue.Field.Type == FieldType.Image || fieldValue.Field.Type == FieldType.Video) && !this.Item.FieldValues.Contains(fieldValue))
                {
                    this.Item.FieldValues.Add(fieldValue);
                }
            }

            foreach( var fieldValue in this.Item.FieldValues)
            {
                item.SetFieldValue(fieldValue.Field, fieldValue.Value);
            }

            //Para auditorias
            foreach (var oriFieldValue in this.Item.FieldValues)
            {
                var fv = item.FieldValues.FirstOrDefault(x => x.Field.Code == oriFieldValue.Field.Code);
                fv?.AuditWithReference(item, "Actualización de metadatos.");
            }


            try
            {
                if (IsNew())
                {
                    if (!FromDragAndDrop)
                    {
                        Random random = new Random();
                        int numeroAleatorio = random.Next(1, 1000000);
                        item.Code = $"{numeroAleatorio}_Pending";

                        using (var sessionDocument = sessionFactory.OpenSession())
                        {
                            LogError("Creando documento Random: " + item.Code);
                            sessionDocument.FlushMode = NHibernate.FlushMode.Commit;
                            using (var transactionDoc = sessionDocument.BeginTransaction())
                            {
                                sessionDocument.SaveOrUpdate(item);
                                LogError("Guardado del documento Random: " + item.Code);
                                transactionDoc.Commit();
                                LogError("Coomit documento Random: " + item.Code);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                LogError($"{e}", string.Empty);
                return;
            }

            // Solo actualizaremos el fichero si se ha adjuntado uno nuevo
            if (this.Item.MainFile != null)
            {
                this.OldMainFile = item.MainFile;
                item.MainFile = this.Item.MainFile;
            }
        }


        private void LogError(string msgError, string idCode = "")
        {
            try
            {
                var directoryApp = System.IO.Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Data"),
                $@"Logs\GenericSqlCodeGenerator\{DateTime.Now.Year.ToString("0000")}\{DateTime.Now.Month.ToString("00")}\{DateTime.Now.Day.ToString("00")}");

                if (!System.IO.Directory.Exists(directoryApp))
                    System.IO.Directory.CreateDirectory(directoryApp);

                if (!string.IsNullOrEmpty(directoryApp))
                {
                    using (var globalLog = new System.IO.StreamWriter($"{directoryApp}/GenerateTry.log", true))
                    {
                        msgError = $"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")} => {msgError}  => {idCode} \n ";
                        globalLog.WriteLine(msgError);
                    }
                }

            }
            catch (Exception e)
            {
            }
        }

        public override void Validate(Controller controller)
        {
            if (CreateFromDocumentType)
            {
                var ve = ServiceLocator.Current.GetInstance<IEntityValidator>();

                var results = ve.Validate(Item);

                CustomFieldHelper.ValidateCustomFields(this.Item,this.Item.EntityType,controller.ValueProvider,controller.ModelState,controller.User,true);
                
                results.ToModelState(controller.ModelState);
            }
            else
            {
                base.Validate(controller);    
            }
                    
                        
            if (this.IsNew())
            {
                // Comprobación del código
                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();          

                //No se puede dar de alta un documento con un tipo bloqueado
                if (Item.EntityType.IsLocked && !FromDragAndDrop)
                {
                    controller.ModelState.AddModelError("hdocumentTypeId", controller.S("BlockedType", "Document") );
                }

                if (Item.EntityType != null && (Item.EntityType as DocumentType) != null && (Item.EntityType as DocumentType).Versionable)
                {
                    ErrorResult result = documentService.ValidateVersion(Item.VersionLabel);

                    if (!result.IsSuccess)
                    {
                        controller.ModelState.AddModelError("version", controller.S(string.Format("{0}", result.Message), "Document"));
                    }
                }
            }

            // No se puede dar de alta o editar un documento en una carpeta cerrada (#892) / (#3177)
            if (Item.Folder != null && Item.Folder.IsClosed)
            {
                controller.ModelState.AddModelError("hFolderId", controller.S("ClosedFolder", "Document"));
            }

            // Comprobamos si el contenido padre permite añadir contenidos (para ello se requiere Control Total)
            if (this.IsNew() && Item.Parent != null)
            {
                var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
                if (!authorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), controller.User, Item.Parent) ||
                    !authorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), controller.User, Item.Parent))
                {
                    controller.ModelState.AddModelError("hFolderId", controller.Resource("Core, ParentTotalControlPermissionRequired"));
                }
            }

            if (!string.IsNullOrEmpty(UploadFileErrorMessage) && UploadFileErrorMessage != Guid.Empty.ToString())
            {
                controller.ModelState.AddModelError("mainFile", UploadFileErrorMessage);
            }

            if (!string.IsNullOrEmpty(TypeFileInvalidError) && TypeFileInvalidError.ToLower().Contains("invalido"))
            {
                controller.ModelState.AddModelError("mainFile", TypeFileInvalidError);
            }

            if (this.Item.MainFile != null)
            {
                var documentSettings = ServiceLocator.Current.GetInstance<IDocumentSettings>();

                bool isInvalidFile = false;

                // Validamos el tamaño del archivo
                if (this.Item.MainFile.Size > GlobalSettings.Current.MaxFileSize)
                {
                    isInvalidFile = true;
                    controller.ModelState.AddModelError("mainFile", controller.S("FileSize", "Messages"));
                }
                else
                {
                    // Validamos extensión del archivo
                    if (!Common.Validation.ValidationHelpers.IsSupportedExtension(this.Item.MainFile.Path, documentSettings.SupportedDocumentExtensions))
                    {
                        isInvalidFile = true;
                        controller.ModelState.AddModelError("mainFile", controller.S("InvalidFileFormat", "Messages"));
                    }
                }

                // Validamos nombre del fichero
                if (!this.Item.MainFile.Name.IsValidFileName())
                {
                    isInvalidFile = true;
                    controller.ModelState.AddModelError("fileName", controller.S("InvalidFileName", "Messages"));
                }

                if (isInvalidFile)
                {
                    Item.MainFile = null;
                    FileTempId = Guid.Empty;
                }
            }

            // Si estamos rellenando un expediente
            if(Holder)
            {
                var docSer = ServiceLocator.Current.GetInstance<IDocumentService>();
                var docType = docSer.GetCaseFolderElement(CaseFolderElementId).DocumentType;
                var itemDocType = (DocumentType) Item.EntityType;

                if(!itemDocType.IsEqualsOrIsChildType(docType))
                {
                    controller.ModelState.AddModelError("hDocumentTypeId", controller.Resource("Document, WrongDocumentType", docType.Name.SingleString));
                }
            }

            if (this.CreatedByForm && this.FormTemplateSelected==null)
            {
                controller.ModelState.AddModelError("template", "Debe elegir una plantilla");
            }
        }

        public override RouteValueDictionary GetFormRouteValues()
        {
            return new RouteValueDictionary { { "Id", this.Item.Code }, { "version", this.Item.VersionLabel }, { "SelectedTab", SelectedTab }, { "Preview", this.Preview }, { "siteView", SiteView != null ? this.SiteView.Id : 0 }, { "GoUrl", string.IsNullOrEmpty(this.GoUrl) ? string.Empty : this.GoUrl } };
        }

        public static string ViewTrd(Guid idTrdVersion)
        {
            var _trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>();
            var trdVersionActive = _trdVersionService.TrdVersions.Where(x => x.Id == idTrdVersion).FirstOrDefault();
            if (trdVersionActive != null)
            {
               return trdVersionActive.VersionLabel;
            }

            return string.Empty;

        }


        public static string ViewEntityTypeTrd(Guid idEntityTypeTrd)
        {
            var _documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            var entityTypeTrd = _documentService.GetDocumentType(idEntityTypeTrd);
            if (entityTypeTrd != null)
            {
                return entityTypeTrd.Name.SingleString;
            }

            return string.Empty;

        }

        public List<SelectListItem> TrdVersionlist()
        {

            var trdVersion = ServiceLocator.Current.GetInstance<ITrdVersionService>();

            List<SelectListItem> trdversionLabel = new List<SelectListItem>();



            foreach (var item in trdVersion.TrdVersions)
            {
                if (item.IsActive || ToolsTrdVersion.HasBeenActivated(item.Id))
                {

                    trdversionLabel.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.IsActive ? $"{item.VersionLabel} \U0001F7E2" : $"{item.VersionLabel}" });
                }

            }


            return trdversionLabel;

        }

    }
}