namespace Adapting.Document.Controllers
{
    using System.Collections.Generic;
    using Core.Web.Events;
    using Common.Attributes;
    using Common.Exceptions;
    using Core.Application;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Attributes;
    using Core.Web.Controllers;
    using Core.Web.Helpers;
    using Helpers;
    using Models;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Core.Workflow;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Criterion;
    using Network.Controllers;
    using Services;
    using System.Web.Mvc;
    using System;
    using System.Linq;
    using Domain;
    using Common.Util;
    using System.Text.RegularExpressions;
    using Adapting.Core.Metadata;
    using NHibernate;

    [Area("Document")]
    [ManagesEntity("Explore")]
    public class BrowserController : BaseController<BrowserViewModel>
    {
        public IDocumentService DocumentService { get; set; }
        public IUserService UserService { get; set; }
        public IFolderService FolderService { get; set; }
        public IClosureService ClosureService { get; set; }
        public IAuthorizationService AuthorizationService { get; set; }
        public IWorkflowService WorkflowService { get; set; }
        public IContentService ContentsService { get; set; }
        public ISessionContainer SessionContainer { get; set; }
        public IAuditService AuditService { get; set; }

        private IConfigurationService _ConfigurationService;
        private IConfigurationService ConfigurationService
        {
            get { return _ConfigurationService ?? (_ConfigurationService = ServiceLocator.Current.GetInstance<IConfigurationService>()); }
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult Explore(BrowserViewModel model)
        {
            var valueKey = HttpContext.Request.RawUrl;
            if (!string.IsNullOrEmpty(valueKey) && (valueKey.ToLower().Contains("when") || valueKey.ToLower().Contains("host_name")  || valueKey.ToLower().Contains("random") || valueKey.ToLower().Contains("select+")))
            {
                throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
            }

            model.DocumentsListInfo.SetDefaults("Title", false);
            model.SubFoldersListInfo.SetDefaults("Code", false);
            
            if (model.Item != null)
            {
                //Si va a ser un pop-up para asignar al hueco de un expediente:
                if (model.PopupHolderSelector && string.IsNullOrEmpty(model.Code))
                {
                    //Si la carpeta origen tiene el metadato de defaultFolderPopupSelected entonces el popup no se abre en la actual sino en la q diga el metadato
                    var newFolder = DocumentService.GetDefaultFolderFromFolder(model.Item);
                    if (newFolder != null)
                        model.Item = newFolder;

                }
                
                if (!model.PopupHolderSelector && !model.PopupDocumentResult)
                {
                    // Comprobamos que el usuario actual pueda ver el contenido

                    if (!AuthorizationService.CheckStaticAccess("View", this.User, model.Item))
                    {
                        AuditService.RegisterAccessDenied(this.User, model.Item, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                        throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
                    }
                }

                // Comprobamos permiso de edición (necesario para crear subcontenidos)
                model.CanEditContent = AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, model.Item);

                model.CanAddChildren = model.CanEditContent && AuthorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.User, model.Item);

                model.CanNewFolder = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Folder_New" }) && model.CanAddChildren;
                
                model.CanNewCaseFolder = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "CaseFolder_New" }) && model.CanAddChildren;
                
                model.CanNewDocument = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_New" }) && model.CanAddChildren;

                model.CanCopyDocument = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_Copy" }) && model.CanAddChildren;

                model.CanEditDocuments = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_Edit" });

                model.CanEditFolders = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Folder_Edit" });
                
                model.Roots = new List<Folder>();

                foreach (var folder in model.RootFolders)
                {
                    model.Roots.Add(folder);
                }

                //Ocultar botones de ALTA EXPEDIENTE/ ALTA DOCUMENTO/ ALTA CARPETA cuando los metadatos de la carpeta padre NO permiten ninguna creación #4387
                ViewData["NotPermitNewCaseFolder"] = model.Item.GetFieldValue("relatedCaseFolderType")?.Value?.Contains(".STOP") ?? false;
                ViewData["NotPermitNewFolder"] = model.Item.GetFieldValue("relatedSubfolderType")?.Value?.Contains(".STOP") ?? false;
                ViewData["NotPermitNewDocument"] = model.Item.GetFieldValue("relatedDocumentType")?.Value?.Contains(".STOP") ?? false;

                // Obtenemos la ruta de la carpeta, para que salga en el explorador desplegada
                model.SelectedPathFolders = FolderService.CalculateAllParentFolders(model.Item);

                model.SelectedPathFolders.Add(model.Item);

                // Eliminamos los Expedientes del explorador
                model.ExcludeFolders = f => f.GetType() == typeof(CaseFolder);

                // Obtenemos las carpetas hijas 

                var allSubFolders = model.caseFolderTypeFilter == null ? 
                    FolderService.FindAllowedChildFoldersAndCaseFolders(model.Item, this.HttpContext.User, "View") : 
                    FolderService.FindAllowedChildFoldersAndCaseFolders(model.Item, this.HttpContext.User, "View").
                    Where(x => x.EntityType.Id == model.caseFolderTypeFilter.Id || x.GetType() == typeof(Folder));
                
                if (model.ExceptionFolder!=null)
                {
                    allSubFolders = allSubFolders.Where(x => x.Id != model.ExceptionFolder.Id);
                }

                if (allSubFolders.TotalCount() > 0) model.ShowSubFoldersList = true;

                // Obtenemos los documentos hijos
                model.Documents = FolderService.FindAllowedChildDocuments(model.Item, this.HttpContext.User, "View");

                if (model.Documents.TotalCount() > 0) model.ShowDocumentList = true;

                // Filtramos solo por los documentos que son una versión activa
                model.Documents = model.Documents.Where(x => x.IsActiveVersion);

                model.Filter = BindFilter();

                if (model.Filter != null)
                {
                    model.Filter.Validate();

                    if (ModelState.IsValid)
                    {
                        if (model.Filter.IsActive)
                        {
                            switch (model.Filter.SearchIn)
                            {
                                case "folders":
                                    allSubFolders = model.Filter.FolderFilter.Apply(allSubFolders);
                                    break;

                                default: // documents
                                    //Se coloca el parent en null porque se esta buscando desde el explorador y no tiene sentido un filtro por carpeta
                                    model.Filter.DocumentFilter.Parent = null;
                                    model.Documents = model.Filter.DocumentFilter.Apply(model.Documents);
                                    break;
                            }
                        }
                    }
                    else
                    {
                        TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                    }
                    
                    // si el filtro no esta activo, ocultamos por defecto los documentos y carpetas archivados))
                    if (!model.Filter.IsActive)
                    {
                        model.Documents = model.Documents.Where(x => !x.IsArchived);                        

                        allSubFolders = allSubFolders.Where(x => !x.IsArchived);

                        model.ExcludeFolders = f => f.GetType() == typeof(CaseFolder) || f.IsArchived;
                    }

                    //Se quitan los documentos en papelera
                    if (GlobalSettings.Current.UseRecycleBin)
                    {
                        model.Documents = model.Documents.Where(x => !x.IsRemoved);
                        allSubFolders = allSubFolders.Where(x => !x.IsRemoved);
                    }

                    if (model.RelationsPopup)
                    {
                        model.RelationTypesGroup = ContentsService.FindAllRelationsTypesGroup().Select(x => { return new { x.Id, Name = this.Resource("Document, " + x.Name) }; });
                    }

                    var totalsubfolders = allSubFolders.TotalCount();

                    if (model.Item.EntityType.OrderChildrenByDate)
                    {
                        model.SubFoldersListInfo.SortColumn = "DateModified";
                        model.SubFoldersListInfo.SortAscending = true;
                    }

                    model.SubFoldersQuery = FolderService.OrderFoldersQuery(allSubFolders,model.SubFoldersListInfo.SortColumn,
                                                                         model.SubFoldersListInfo.SortAscending);

                    model.SubFoldersPaged = model.SubFoldersQuery.AsPagination(model.SubFoldersListInfo.Page,model.SubFoldersListInfo.PageSize, totalsubfolders);
                    
                    // Comprobamos si hay que mostrar el árbol de carpetas o no
                    model.HideBrowser = false;

                    foreach (var role in DocumentSettings.Current.HideFolderBrowserToRoles.Split(','))
                    {
                        if (role.Trim() == Role.All
                            || User.IsInRole(role.Trim())
                            || (User.Identity.IsAuthenticated && role.Trim() == Role.Registered))
                        {
                            model.HideBrowser = true;
                            break;
                        }
                    }

                    if (model.PopupMultiDocumentResult)
                    {
                        if (model.SelectedDocument != null)
                        {
                            var exceptDocs = DocumentService.GetRelatedDocuments(model.SelectedDocument).Select(document => document.Id).ToList();

                            exceptDocs.Add(model.SelectedDocument.Id);

                            var excepdocsArray = exceptDocs.ToArray();
                            
                            model.Documents = model.Documents.WhereRestrictionOn(x => x.Id).Not.IsIn(excepdocsArray);
                        }

                        ApplyDocumentsOrderAndPagination(model);

                        // Browser en popup para selección múltiple de documentos
                        return View("DocumentMultipleSelector", model);
                    }

                    ApplyDocumentsOrderAndPagination(model);

                    if (model.PopupHolderSelector)
                    {
                        // Browser en popup para seleccionar un único documento
                        return View("PopupCaseFolderMultipleSelector", model);
                    }

                    if (model.PopupDocumentResult)
                    {
                        // Browser en popup para seleccionar un único documento
                        return View("DocumentSelector", model);
                    }

                    if (model.PopupMultiCaseFolderResult)
                    {
                        model.SubFolders = model.SubFoldersQuery.List<Folder>();

                        model.SubFolders = model.caseFolderTypeFilter == null ? model.SubFolders.Where(x => x.GetType() == typeof(CaseFolder)).Except(new[] { model.SelectedFolder }) : model.SubFolders.Where(x => x.GetType() == typeof(CaseFolder) && x.EntityType.Id == model.caseFolderTypeFilter.Id).Except(new[] { model.SelectedFolder });

                        var relatedCaseFolders = DocumentService.GetRelatedCaseFolders((CaseFolder)model.SelectedFolder).ToList();

                        var relatedFolders = relatedCaseFolders.Cast<Folder>().ToList();
                        model.SubFolders = model.SubFolders.Except(relatedFolders);

                        return View("PopupCaseFolderMultipleSelector", model);
                    }

                    model.Filter.CanViewArchived = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_ViewArchived" }); 

                    model.PageInfo = new PageInfo
                                         {
                                             Title = this.Resource("Document, Browser")
                                         };

                    model.SubfolderDropDownActions = GetSubFolderDropDownAction(model.Item);
                    model.SubfolderButtonActions = GetSubFolderButtonActions(model.Item.IsClosed);

                    model.DropDownActions = DocumentsController.GetDocumentsDropDownActions(this, model.Item);
                    model.ButtonActions = DocumentsController.GetDocumentsButtonActions(this, model.Item.IsClosed);

                    // Actualizamos estadísticas
                    AuditService.SaveOrUpdateStaticContentStatistic(model.Item, User.Identity.Name);
                }
                else
                {
                    throw new ResourceNotFoundException(typeof(Folder), model.Id);
                }

                FillRelatedFixedEntityTypes(model);

                if(AuthorizationService.CheckAccess(HttpContext.User, new[] { "Tag_ToLabel" }))
                {
                    model.CanLabel = true;
                }

                return View("Browser", model);
            }

            FillRelatedFixedEntityTypes(model);
            return View("Browser", model);
        }

        private static void FillRelatedFixedEntityTypes(BrowserViewModel model)
        {
            if (model == null || model.Item==null) return;

            var content = model.Item;
            
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            // Tipo documental permitido
            var documentTypeCodeFieldValue = content.GetFieldValue(BrowserViewModel.RelatedDocumentTypeFieldCode);
            if (documentTypeCodeFieldValue != null)
            {
                model.CurrentRelatedDocumentType = documentService.GetDocumentType(documentTypeCodeFieldValue.RawValue);
            }

            // Tipo documental permitido fijado
            var isDocumentTypeFixedFieldValue = content.GetFieldValue(BrowserViewModel.IsRelatedDocumentTypeFixedFieldCode);
            if (isDocumentTypeFixedFieldValue != null)
            {
                bool isDocumentTypeFixed;
                if (bool.TryParse(isDocumentTypeFixedFieldValue.RawValue, out isDocumentTypeFixed) && isDocumentTypeFixed)
                {
                    model.IsCurrentRelatedDocumentTypeFixed = true;
                }          
            }

            // Serie documental fijada
            var caseFolderTypeCodeFieldValue = content.GetFieldValue(BrowserViewModel.RelatedCaseFolderTypeFieldCode);
            if (caseFolderTypeCodeFieldValue != null)
            {
                model.CurrentRelatedCaseFolderType = documentService.GetCaseFolderType(caseFolderTypeCodeFieldValue.RawValue);
            }

            // Serie documental permitido fijado
            var isCasefolderTypeFixedFieldValue = content.GetFieldValue(BrowserViewModel.IsRelatedCaseFolderTypeFixedFieldCode);
            if (isCasefolderTypeFixedFieldValue != null)
            {
                var metadataValue = isCasefolderTypeFixedFieldValue.RawValue;
                bool isCasefolderTypeFixed;
                if ((bool.TryParse(metadataValue, out isCasefolderTypeFixed) && isCasefolderTypeFixed) || metadataValue.Equals("1"))
                {
                    model.IsCurrentRelatedCasefolderTypeFixed = true;
                }
            }

            // Modo fijado
            var documentModeFieldValue = content.GetFieldValue(Folder.DefaultDocumentModeMetadataCode);
            if (documentModeFieldValue != null)
            {
                int idListElement;
                if (int.TryParse(documentModeFieldValue.Value, out idListElement))
                {
                    var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                    var listElementMode = customFieldService.GetListElement(idListElement);
                    if (listElementMode != null)
                    {
                        var mode = DocumentRegistryMode.Normal;
                        try
                        {
                            mode =
                                (DocumentRegistryMode)
                                    Enum.Parse(typeof (DocumentRegistryMode), listElementMode.Value.SingleString.First().ToString().ToUpper() + listElementMode.Value.SingleString.Substring(1).ToLower());

                        }
                        catch (Exception)
                        {
                            // ignored
                        }
                        model.CurrentRelatedMode = mode;
                    }
                }
            }
        }

        private void ApplyDocumentsOrderAndPagination(BrowserViewModel model)
        {         
            var totalDocuments = model.Documents.TotalCount();
            model.Documents = DocumentService.OrderDocumentsBy(model.Documents,
                                                                       model.DocumentsListInfo.SortColumn,
                                                                       model.DocumentsListInfo.SortAscending);
            model.DocumentsPaged = model.Documents.AsPagination(model.DocumentsListInfo.Page, model.DocumentsListInfo.PageSize, totalDocuments);
        }

        [RequiresPermission("View")]
        public ActionResult CaseFolderExplore(CaseFolderBrowserViewModel model)
        {
            var documentSettings = Adapting.Document.DocumentSettings.Current;
            var showOfficialDate = GlobalSettings.Current.ShowOfficialDate;
          

            model.SubFoldersListInfo.SetDefaults("Code", false);

            if (model.Item != null)
            {
                if (!AuthorizationService.CheckStaticAccess("View", this.User, model.Item))
                {
                    AuditService.RegisterAccessDenied(this.User, model.Item, this.Resource("messages,UnauthorizedContentAudit", this.User.Identity.Name));
                    throw new UnauthorizedContentException(this.Resource("Messages, UnauthorizedContent"));
                }

                //Comprobamos que el expediente no este eliminado
                if (GlobalSettings.Current.UseRecycleBin && model.Item.IsRemoved)
                {
                    throw new UnauthorizedContentException(this.Resource("Messages, DeletedContent"));
                }

                // Comprobamos permiso de edición (necesario para crear subcontenidos)
                model.CanEditContent = AuthorizationService.CheckStaticAccess(ContentPermissionType.Edit.ToString(), HttpContext.User, model.Item);

                model.CanAddChildren = model.CanEditContent && AuthorizationService.CheckStaticAccess(ContentPermissionType.Delete.ToString(), HttpContext.User, model.Item);
                model.CanNewFolder = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Folder_New" }) && model.CanAddChildren;

                model.CanNewDocument = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_New" }) && model.CanAddChildren;

                model.CanNewCaseFolder = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "CaseFolder_New" }) && model.CanAddChildren;

                model.CanCopyDocument = AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_Copy" }) && model.CanAddChildren;

                model.CanChangeDocumentTypeOnHolder = documentSettings.ChangeDocTypeOnHolder;                

                model.Roots = new List<Folder>();

                foreach (var folder in model.RootFolders)
                {
                    model.Roots.Add(folder);
                }

                model.SelectedPathFolders = new List<Folder>();

                var parentFolders = FolderService.CalculateAllParentFolders(model.Item);

                if (parentFolders.Any())
                {
                    foreach (var parentFolder in parentFolders)
                    {
                        model.SelectedPathFolders.Add(parentFolder);
                    }
                }

                var firstParentFolder = parentFolders.FirstOrDefault(x => x.EntityDiscriminator.ToLower() == "folder");

                //Ocultar botones de ALTA EXPEDIENTE/ ALTA DOCUMENTO/ ALTA CARPETA cuando los metadatos de la carpeta padre NO permiten ninguna creación #4387
                ViewData["NotPermitNewCaseFolder"] = firstParentFolder.GetFieldValue("relatedCaseFolderType")?.Value?.Contains(".STOP") ?? false;
                ViewData["NotPermitNewFolder"] = firstParentFolder.GetFieldValue("relatedSubfolderType")?.Value?.Contains(".STOP") ?? false;
                ViewData["NotPermitNewDocument"] = firstParentFolder.GetFieldValue("relatedDocumentType")?.Value?.Contains(".STOP") ?? false;

                if (model.Item != null)
                {
                    if (model.GridItems == null)
                    {
                        model.GridItems = new List<ExpectedDocumentGridItem>();
                    }

                    if (model.CaseFoldersDocumentTypesHolders == null)
                    {
                        model.CaseFoldersDocumentTypesHolders = new Dictionary<Guid, string>();
                    }

                    var related = DocumentService.GetRelatedDocuments(model.SelectedDocument);

                    var caseFolderType = model.Item.EntityType as CaseFolderType;

                    foreach (var elem in caseFolderType.CaseFolderElements.OrderBy(x => x.Position))
                    {
                        if (model.PopupHolderSelector && caseFolderType.IsStorageType)
                        {
                            SetHolders(model, elem);
                            continue;
                        }

                        var holders = model.Item.CaseFolderHolders;

                        if (holders != null && holders.Any(x => x.CaseFolderElement == elem))
                        {
                            foreach (var hol in holders.Where(x => x.CaseFolderElement == elem && !x.IsRemove))
                            {
                                if (hol.Document != null)
                                {
                                    //Solo se añade el documento esperado en el grid, si usuario tiene permiso de ver el documento que contiene el documento esperado
                                    if (AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(), this.User, hol.Document))
                                    {
                                        model.GridItems.Add(new ExpectedDocumentGridItem { Holder = hol });
                                    }
                                }

                                if (model.CanChangeDocumentTypeOnHolder && !model.CaseFoldersDocumentTypesHolders.ContainsKey(hol.CaseFolderElement.DocumentType.Id))
                                {
                                    model.CaseFoldersDocumentTypesHolders.Add(hol.CaseFolderElement.DocumentType.Id, string.Format("{0} - {1}", hol.CaseFolderElement.DocumentType.Code, hol.CaseFolderElement.DocumentType.Name.SingleString));
                                }
                            }

                            if (caseFolderType.CaseFolderElements.First(x => x == elem).Cardinality == 0 || holders.Where(x => x.CaseFolderElement == elem).Count() < caseFolderType.CaseFolderElements.First(x => x == elem).Cardinality)
                            {
                                if (elem.Mandatory)
                                {
                                    var HolderCount = holders.Where(x => x.CaseFolderElement == elem).Count();

                                    for (int i = 0; i < elem.Cardinality - HolderCount; i++)
                                    {
                                        SetHolders(model, elem);
                                    }
                                }
                                else
                                {
                                    SetHolders(model, elem);
                                }
                            }
                        }
                        else
                        {
                            if (elem.Mandatory)
                            {
                                for (int i = 0; i < elem.Cardinality; i++)
                                {
                                    SetHolders(model, elem);
                                }
                            }
                            else
                            {
                                SetHolders(model, elem);
                            }
                        }
                    }

                    if (model.PopupHolderSelector) goto Jump1;

                    // Filtramos solo por los documentos que son una versión activa     

                    //Obtenermos los documentos a los que tiene permiso de ver
                    var docs = FolderService.FindAllowedChildDocuments(model.Item, this.User,
                                                                       ContentPermissionType.View.ToString());


                    var activedocs = docs.Where(x => x.IsActiveVersion);
                    //Excluimos los documentos que ya están en un hueco.
                    IQueryOver<Document, Document> result;

                    if (DocumentService.FindAllCaseFolderHoldersQueryOver() is QueryOver<CaseFolderHolder, CaseFolderHolder> cfhQuery)
                    {
                        try
                        {
                            var subQuery = cfhQuery.Where(x => x.CaseFolder == model.Item).Select(x => x.Document.Id);
                            result = activedocs.WithSubquery.WhereProperty(x => x.Id).NotIn(subQuery);
                        }
                        catch (Exception)
                        {
                            //Obtenemos los docmentos que estan dentro de un hueco para excluirlos
                            var filledexpecteddocs = model.Item.CaseFolderHolders.Where(x => x.IsFilled).Select(x => x.Document);
                            result = activedocs.WhereRestrictionOn(x => x.Id).Not.IsIn(filledexpecteddocs.Select(x => x.Id).ToArray());
                        }
                    }
                    else
                    {
                        //Obtenemos los docmentos que estan dentro de un hueco para excluirlos
                        var filledexpecteddocs = model.Item.CaseFolderHolders.Where(x => x.IsFilled).Select(x => x.Document);
                        result = activedocs.WhereRestrictionOn(x => x.Id).Not.IsIn(filledexpecteddocs.Select(x => x.Id).ToArray());
                    }

                    foreach (var document in result.List())
                    {
                        if (!(document == model.SelectedDocument || related.Contains(document)))
                        {
                            var doc = DocumentService.GetDocument(document.Id);
                            if (document.OfficialDate == null)
                            {
                               
                                document.OfficialDate = doc.OfficialDate;
                            }
                            document.FieldValues = doc.FieldValues;
                            model.GridItems.Add(new ExpectedDocumentGridItem { Document = document });
                            
                        }
                    }
                }

                Jump1:

                // Obtenemos las carpetas hijas 
                var allSubFolders = FolderService.FindAllowedChildFoldersAndCaseFolders(model.Item,
                                                                                        this.HttpContext.User, "View");

                // Se excluyen todos los expedientes
                model.ExcludeFolders = f => f.GetType() == typeof(CaseFolder);

                var canViewArchived = HttpContext.User.IsInRole(Role.Admin) ||
                HttpContext.User.IsInRole(Role.SuperUser) ||
                HttpContext.User.IsInRole(Role.Partner) ||
                AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Document_ViewArchived" });

                model.Filter = BindCaseFolderBrowserFilter();

                if (model.Filter != null)
                {
                    model.Filter.Validate();

                    if (ModelState.IsValid)
                    {
                        if (canViewArchived && model.Filter.IsActive)
                        {
                            model.GridItems = model.Filter.Apply(model.GridItems);

                            if(model.Filter.IsArchived != null && !model.Filter.IsArchived.Value)
                            {
                                model.GridItems = model.GridItems.Where(x => x.Document != null && (!x.Document.IsArchived || x.Holder != null)).ToList();

                                allSubFolders = allSubFolders.Where(x => !x.IsArchived);
                            }
                        }
                    }

                    // si el filtro no esta activo, ocultamos por defecto los documentos y carpetas archivados))
                    if (!canViewArchived || !model.Filter.IsActive)
                    {
                        model.GridItems = model.GridItems.Where(x => x.Document == null || !x.Document.IsArchived || x.Holder != null).ToList();                        

                        allSubFolders = allSubFolders.Where(x => !x.IsArchived);
                    }

                    model.Filter.CanViewArchived = canViewArchived; 
                }

                if (DocumentSettings.Current.OrderHoldersListToCreateDocumentDate)
                {
                    var grid1 = model.GridItems.Where(x => x.Document != null).OrderBy(x => x.Document.DateCreated);
                    var grid2 =
                        model.GridItems.Where(x => x.Document == null).OrderBy(
                            x => x.Holder.CaseFolderElement.Position);
                    model.GridItems = grid1.Union(grid2).ToList();
                }

                //Se quitan los documentos en papelera
                if (GlobalSettings.Current.UseRecycleBin)
                {
                    model.GridItems = model.GridItems.Where(x => x.Document == null || !x.Document.IsRemoved).ToList();
                    allSubFolders = allSubFolders.Where(x => !x.IsRemoved);
                }

                model.PageInfo = new PageInfo
                {
                    Title = this.Resource("Document, Browser")
                };

                var totalsubfolders = allSubFolders.TotalCount();

                if (model.Item.EntityType.OrderChildrenByDate)
                {
                    model.SubFoldersListInfo.SortColumn = "DateModified";
                    model.SubFoldersListInfo.SortAscending = true;
                }

                model.SubFoldersQuery = FolderService.OrderFoldersQuery(allSubFolders, model.SubFoldersListInfo.SortColumn,
                                                     model.SubFoldersListInfo.SortAscending);

                model.SubfolderDropDownActions = GetSubFolderDropDownAction(model.Item);
                model.SubfolderButtonActions = GetSubFolderButtonActions(model.Item.IsClosed);

                if(!model.PopupHolderSelector)
                {
                    model.DropDownActions = DocumentsController.GetDocumentsDropDownActions(this, model.Item);
                }
                
                model.ButtonActions = DocumentsController.GetDocumentsButtonActions(this, model.Item.IsClosed);

                model.SubFoldersPaged = model.SubFoldersQuery.AsPagination(model.SubFoldersListInfo.Page,
                                                                              model.SubFoldersListInfo.PageSize, totalsubfolders);
                if (model.SubFoldersPaged.Any()) model.ShowSubFoldersList = true;
                // Actualizamos estadísticas
                AuditService.SaveOrUpdateStaticContentStatistic(model.Item, User.Identity.Name);

                if (model.PopupHolderSelector)
                {
                    var regularExpression = string.Empty;
                    var docID = this.Request.QueryString["docId"];
                    Guid id;
                    if (Guid.TryParse(docID,out id))
                    {
                        var doc = DocumentService.GetDocument(id);
                        switch (doc.Mode)
                        {
                            case DocumentRegistryMode.In:
                                regularExpression = DocumentSettings.Current.ModeInRegularExpression;
                                break;
                            case DocumentRegistryMode.Out:
                                regularExpression = DocumentSettings.Current.ModeOutRegularExpression;
                                break;
                            case DocumentRegistryMode.Normal:
                                regularExpression = DocumentSettings.Current.ModeNormalRegularExpression;
                                break;
                        }
                    }
                    
                    if (!string.IsNullOrEmpty(regularExpression))
                    {
                        var expReg = new Regex(@"^" + regularExpression + "$");
                        var listRemove = (from cfdth in model.CaseFoldersDocumentTypesHolders let code = cfdth.Value.Split('-')[0].Trim() where !expReg.IsMatch(code) select cfdth.Key).ToList();
                        foreach (var guid in listRemove)
                        {
                            model.CaseFoldersDocumentTypesHolders.Remove(guid);
                        }

                        model.GridItems = model.GridItems.Where(x => x.isExpectedDocument && x.Document == null && expReg.IsMatch(x.Holder.CaseFolderElement.DocumentType.Code)).ToList();
                    }
                    else
                    {
                        model.GridItems = model.GridItems.Where(x => x.isExpectedDocument && x.Document == null).ToList();
                    }
                    
                    return View("CaseFolderHolderSelector", model);
                }

                if (model.PopupMultiDocumentResult || model.PopupMultiDocumentResult)
                {
                    if (model.SelectedFolder != null)
                    {
                        model.SubFoldersQuery = model.SubFoldersQuery.Where(x => x.GetType() == typeof(CaseFolder) && x.Id!=model.SelectedFolder.Id);

                        var relatedCaseFolders = DocumentService.GetRelatedCaseFolders((CaseFolder)model.SelectedFolder).ToList();

                        var relatedFolders = relatedCaseFolders.Cast<Folder>().Select(x => x.Id).ToList();

                        model.SubFoldersQuery = model.SubFoldersQuery.WhereRestrictionOn(x=>x.Id).Not.IsIn(relatedFolders);
                    }
                }

                if (model.PopupMultiDocumentResult)
                {
                    model.Filter = new CaseFolderBrowserFilter
                    {
                        ShowOnlyLinked = true,
                        HolderFilter = new CaseFolderHolderFilter { ShowOnlyLinked = true },
                        DocumentFilter = new DocumentFilter()
                    };

                    model.GridItems = model.Filter.Apply(model.GridItems);

                    return View("CaseBrowserDocumentMultipleSelector", model);
                }

                if (model.PopupMultiCaseFolderResult)
                {

                    return View("PopupCaseFolderMultipleSelector", model);
                }

                // Comprobamos si hay que mostrar el árbol de carpetas o no
                model.HideBrowser = true;

                // Restringir tipos de documentos
                var pFolder = model.Item.Parent;
                int sw = 0;

                while(sw == 0)
                {
                    var caseFolder = pFolder as CaseFolder;

                    if (caseFolder != null && caseFolder.EntityDiscriminator == "casefolder")
                    {
                        pFolder = pFolder.Parent;
                    }
                    else
                    {
                        sw = 1;
                    }
                }

                var content = pFolder;

                var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

                // Tipo documental permitido
                var documentTypeCodeFieldValue = content.GetFieldValue(BrowserViewModel.RelatedDocumentTypeFieldCode);
                if (documentTypeCodeFieldValue != null)
                {
                    model.ParentFolderCurrentRelatedDocumentType = documentService.GetDocumentType(documentTypeCodeFieldValue.RawValue);
                }

                // Tipo documental permitido fijado
                var isDocumentTypeFixedFieldValue = content.GetFieldValue(BrowserViewModel.IsRelatedDocumentTypeFixedFieldCode);
                if (isDocumentTypeFixedFieldValue != null)
                {
                    bool isDocumentTypeFixed;
                    if (bool.TryParse(isDocumentTypeFixedFieldValue.RawValue, out isDocumentTypeFixed) && isDocumentTypeFixed)
                    {
                        model.IsParentFolderCurrentRelatedDocumentTypeFixed = true;
                    }
                }

                // Serie documental fijada
                var caseFolderTypeCodeFieldValue = content.GetFieldValue(BrowserViewModel.RelatedCaseFolderTypeFieldCode);
                if (caseFolderTypeCodeFieldValue != null)
                {
                    model.ParentFolderCurrentRelatedCaseFolderType = documentService.GetCaseFolderType(caseFolderTypeCodeFieldValue.RawValue);
                }

                // Serie documental permitido fijado
                var isCasefolderTypeFixedFieldValue = content.GetFieldValue(BrowserViewModel.IsRelatedCaseFolderTypeFixedFieldCode);
                if (isCasefolderTypeFixedFieldValue != null)
                {
                    var metadataValue = isCasefolderTypeFixedFieldValue.RawValue;
                    bool isCasefolderTypeFixed;
                    if ((bool.TryParse(metadataValue, out isCasefolderTypeFixed) && isCasefolderTypeFixed) || metadataValue.Equals("1"))
                    {
                        model.IsParentFolderCurrentRelatedCasefolderTypeFixed = true;
                    }
                }

                if (documentSettings.OrderOfficialDate && showOfficialDate)
                {
                    model.GridItems = model.GridItems.Where(x => x.Document != null).OrderBy(x => x.Document.OfficialDate).ToList();
                }

                return View("CaseFolderBrowser", model);
            }

            return RedirectToAction("Explore");
        }

        private void SetHolders(CaseFolderBrowserViewModel model, CaseFolderElement elem)
        {
            var csHolder = new CaseFolderHolder
            {
                Document = null,
                CaseFolder = model.Item,
                CaseFolderElement = elem,
                IsReference = false,
                IsLabeled = false
            };

            model.GridItems.Add(new ExpectedDocumentGridItem { Holder = csHolder, HideRoles = elem.HideRoles});

            if (model.CanChangeDocumentTypeOnHolder && !model.CaseFoldersDocumentTypesHolders.ContainsKey(csHolder.CaseFolderElement.DocumentType.Id))
            {
                model.CaseFoldersDocumentTypesHolders.Add(csHolder.CaseFolderElement.DocumentType.Id, string.Format("{0} - {1}", csHolder.CaseFolderElement.DocumentType.Code, csHolder.CaseFolderElement.DocumentType.Name.SingleString));
            }
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult MyDocuments()
        {
            var username = HttpContext.User.Identity.Name;

            return RedirectToAction("Explore", new { area = "Document", id = username });
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupCaseFolderMultipleSelector(BrowserViewModel model)
        {
            model.SubFoldersListInfo.SetDefaults("Reference", false);

            model.SubFolders = FolderService.FindChildCaseFolders(model.Item);

            model.SubfolderDropDownActions = GetSubFolderDropDownAction(model.Item);
            model.SubfolderButtonActions = GetSubFolderButtonActions(model.Item.IsClosed);

            return View("PopupCaseFolderMultipleSelector", model);
        }

        [RequiresPermission("View")]
        public JsonResult GetChildContents(string root, string folderId, string showArchived)
        {
            return GetChildContentsBrowser(root, folderId, true, true, false, (showArchived == "true" ? true : false), false);
        }


        private void SetFolderPageInfo(Folder folder, int page)
        {
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            FolderTreeFilter foldertreeinfo = session.GetValue<FolderTreeFilter>("FolderTreeFilter") ?? new FolderTreeFilter();

            if (foldertreeinfo.FoldersInfo != null)
            {
                var folderInfo = foldertreeinfo.FoldersInfo.FirstOrDefault(x => x.Id == folder.Id);

                if (folderInfo != null)
                {
                    folderInfo.Page = page;
                }
                else
                {
                    var finfo = new FolderTreePageInfo { Folder = folder, Page = page, Id = folder.Id };

                    foldertreeinfo.FoldersInfo.Add(finfo);
                }
            }
            else
            {
                foldertreeinfo.FoldersInfo = new List<FolderTreePageInfo>();

                var finfo = new FolderTreePageInfo { Folder = folder, Page = page, Id = folder.Id };

                foldertreeinfo.FoldersInfo.Add(finfo);
            }

            // Almacenamos filtro en la sesión             
            session.SetValue("FolderTreeFilter", foldertreeinfo);

        }

        private IEnumerable<Folder> GetSubFolders(Folder folder, bool hasCaseFolders, int? page)
        {

            int chidcount;

            if (hasCaseFolders)
            {
                if (page.HasValue)
                {
                    SetFolderPageInfo(folder, page.Value);
                    return FolderService.FindAllowedChildFoldersAndCaseFoldersPaged(folder, this.User, "View", page.Value,
                        GlobalSettings.Current.NumSubfolderOnBrowser, out chidcount); 
                }

                return FolderService.FindAllowedChildFoldersAndCaseFolders(folder, this.User, "View").List<Folder>().OrderBy(x=>x.Code);
            }

            if (page.HasValue)
            {
                SetFolderPageInfo(folder, page.Value);

                return FolderService.FindAllowedChidFoldersPaged(folder, this.User, "View", page.Value,
                                                                 GlobalSettings.Current.NumSubfolderOnBrowser,
                                                                 out chidcount).OrderBy(x => x.Code);
            }
            return FolderService.FindAllowedChidFolders(folder, this.User, "View").List<Folder>().OrderBy(x => x.Code);
        }

        /// <summary>
        /// Se usa para obtener la carpeta padre de un expediente, y así marcarla como seleccionada en el 
        /// explorador.
        /// </summary>
        /// <param name="location"></param>
        /// <returns></returns>
        [RequiresPermission("View")]
        public JsonResult GetParentFolder(string location)
        {
            if (string.IsNullOrEmpty(location))
            {
                return Json(false);
            }

            var caseFolderCode = location.Substring(location.LastIndexOf('/') + 1);

            var caseFolder = DocumentService.GetCaseFolder(caseFolderCode);

            if (caseFolder==null)
            {
                return Json(false);
            }

            var parent = caseFolder.Parent;
           
            if (parent.GetType()==typeof(CaseFolder))
            {
                while (parent.GetType()==typeof(CaseFolder))
                {
                    parent = parent.Parent;
                }
            }

            var parentLocation = string.Format("{0}Document/Browser/Explore/{1}", BaseUrlHelper.GetBaseUrl(this.HttpContext),
                                                  parent.Code);

            return Json(parentLocation);
        }

        [RequiresPermission("View")]
        public JsonResult GetChildContentsBrowserPaged(string root, string folderId, bool browserHasCaseFolders, bool browserSpecialRenderActual, bool copyMode, bool showArchive, bool showClosedFolders, bool ispopup, int? page,string exceptionFolder)
        {
            var result = new List<object>();
            var currentfolder = new Folder();

            if (folderId.IsGuid())
            {
                currentfolder = DocumentService.GetFolder(new Guid(folderId));
            }

            var id = new Guid(root);
            
            if (id != Guid.Empty)
            {
                var folder = DocumentService.GetFolder(id);

                var subfolders = GetSubFolders(folder, browserHasCaseFolders, page);

                foreach (var childContent in subfolders)
                {

                    var childFolder = DocumentService.IsCaseFolder(childContent.Id)
                                          ? DocumentService.GetCaseFolder(childContent.Id)
                                          : childContent;

                    if(childFolder == null)continue;

                    //verificamos que no sea el folder que debe ser omitido
                    if(!string.IsNullOrEmpty(exceptionFolder) && childFolder.Id.ToString()==exceptionFolder)continue;

                    if (!(!showArchive && childFolder.IsArchived) && !(!showClosedFolders && childFolder.IsClosed))
                    {
                        int numChildren;
                        if (ispopup)
                        {
                            numChildren = ContentsService.CountChildren(childFolder, typeof(Folder)) +
                                          ContentsService.CountChildren(childFolder, typeof(CaseFolder));
                        }
                        else
                        {
                            numChildren = browserHasCaseFolders
                                              ? ContentsService.CountChildren(childFolder, typeof(Folder)) +
                                                ContentsService.CountChildren(childFolder, typeof(CaseFolder))
                                              : ContentsService.CountChildren(childFolder, typeof(Folder));
                        }

                        var isCaseFolder = childFolder.GetType() == typeof (CaseFolder);
                        var typeImage = GetImageUrlByType(childFolder.EntityType.Id.ToString(),
                            isCaseFolder ? CaseFolderType.SmallEmptyCaseFolderImage : FolderType.SmallEmptyFolderImage,
                            FileRepository.ImageTypeRepository,
                            isCaseFolder
                                ? CaseFolderType.DefaultSmallEmptyFolderImageSource
                                : FolderType.DefaultSmallEmptyFolderImageSource);

                        result.Add(new
                        {
                            text = childFolder.Name,
                            href =
                        Url.Action(
                            childFolder.GetType() == typeof(CaseFolder)
                                ? "CaseFolderExplore"
                                : "Explore", "Browser", new { Id = childFolder.Code }),
                            expanded = false,
                            hasChildren = numChildren > 0,
                            id = childFolder.Id,
                            classes =
                        string.Format("{0} {1}",
                                      childFolder.GetType() == typeof(CaseFolder) ? "file" : "folder",
                                      childFolder == currentfolder ? "selected" : ""),
                            actual =
                        browserSpecialRenderActual && (childContent == currentfolder),

                            linked =
                        !browserSpecialRenderActual || !((!copyMode && childContent == currentfolder) ||
                                                         ((childContent).IsClosed)),
                            /*imageurl = Url.Content(string.Format("~/Content/Images/{0}", childFolder.GetType() == typeof(CaseFolder) ? "file.gif" : "folder.gif")),*/
                            imageurl = typeImage,
                            code = childFolder.Code
                        }
                            );
                    }

                }
            }
            
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        private string GetImageUrlByType(string typeId, string suffix, string repository, string defaultImageSrc)
        {
            var imageCode = typeId + "_" + suffix;
            var image = ContentsService.GetFile(imageCode);
            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
            if (image != null && image.Id != Guid.Empty && repositoryService.ExistFile(repository, image.Id))
            {
                return BaseUrlHelper.GetBaseUrl(Url.RequestContext.HttpContext) + "File/GetFile/" + image.Id + "?repository=" + repository;
            }
            else
            {
                return Url.Content(defaultImageSrc);
            }
        }

        [RequiresPermission("View")]
        public JsonResult GetChildContentsBrowser(string root, string folderId, bool browserHasCaseFolders, bool browserSpecialRenderActual, bool copyMode, bool showArchive, bool ispopup)
        {
            return GetChildContentsBrowserPaged(root, folderId, browserHasCaseFolders, browserSpecialRenderActual,
                                                copyMode, showArchive,true, ispopup, null,null);
        }

        [RequiresPermission("View")]
        public JsonResult GetChildFiscalClosureBrowser(string root, string folderId, bool browserHasCaseFolders)
        {
            var result = new List<object>();

            var currentfolder = DocumentService.GetFolder(folderId);

            var notLinkedFolders = ClosureService.FindNotPossibleFiscalClosureFolders(DocumentSettings.Current.FiscalClosureDocumentStateName);

            var id = new Guid(root);

            if (id != Guid.Empty)
            {
                var folder = DocumentService.GetFolder(id);

                var subFolders = browserHasCaseFolders ? ContentsService.GetChildren(folder, typeof(CaseFolder)).Concat(ContentsService.GetChildren(folder, typeof(Folder))) : ContentsService.GetChildren(folder, typeof(Folder));

                subFolders = subFolders.OrderBy(x => x.Code);

                foreach (var childContent in subFolders)
                {

                    if (!AuthorizationService.CheckStaticAccess("View", User, childContent))
                    {
                        continue;
                    }

                    var childFolder = childContent.GetType() == typeof(CaseFolder)
                                          ? childContent as CaseFolder
                                          : childContent as Folder;

                    if (childFolder != null)
                    {
                        var numChildren = browserHasCaseFolders
                                              ? ContentsService.CountChildren(childFolder, typeof(Folder)) +
                                                ContentsService.CountChildren(childFolder, typeof(CaseFolder))
                                              : ContentsService.CountChildren(childFolder, typeof(Folder));

                        result.Add(
                            new
                                {
                                    text = childFolder.Name,
                                    href =
                                Url.Action(
                                    childFolder.GetType() == typeof(CaseFolder) ? "CaseFolderExplore" : "Explore",
                                    "Browser", new { Id = childFolder.Code }),
                                    expanded = false,
                                    hasChildren = numChildren > 0,
                                    id = childFolder.Id,
                                    classes =
                                string.Format("{0} {1}",
                                              childFolder.GetType() == typeof(CaseFolder) ? "file" : "folder",
                                              childFolder == currentfolder ? "selected" : ""),
                                    linked = !notLinkedFolders.Contains(childFolder)
                                }
                            );
                    }

                }
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }


        private CaseFolderBrowserFilter BindCaseFolderBrowserFilter()
        {
            var filter = new CaseFolderBrowserFilter();

            UpdateModel(filter);

            return filter;
        }


        [RequiresPermission("View")]
        public ActionResult ShowFiscalClosureFolders(FolderFormViewModel model)
        {
            var rootFolders = DocumentService.FindAllRootFolders();

            var folders = rootFolders.ToList();

            var unlinkedFolders = ClosureService.FindNotPossibleFiscalClosureFolders(DocumentSettings.Current.FiscalClosureDocumentStateName);

            var unlinkedNodes = unlinkedFolders.ToList();

            model.UnlinkedFolders = unlinkedNodes;
            model.RootFolders = folders;

            return View("FiscalClosureFolderSelection", model);
        }

        private BrowserFilter BindFilter()
        {
            var filter = new BrowserFilter();

            UpdateModel(filter);

            if (filter.DocumentFilter != null)
            {
                UpdateModel(filter.DocumentFilter);
                filter.DocumentFilter.AllTraslatedStates = WorkflowController.TraslateWorkflowStates(this, filter.DocumentFilter.AllStates, true);
            }

            if (filter.FolderFilter != null)
            {
                UpdateModel(filter.FolderFilter);
            }


            var states = new Dictionary<string, string>
                             {
                                 {"all", this.Resource("Core, AllStates")},
                                 {"documents", this.Resource("Document, Documents")},
                                 {"draft", this.Resource("Document, Draft")},
                                 {"record", this.Resource("Document, Record")},
                             };

            filter.States = new SelectList(states, "key", "value", filter.DocumentState);

            return filter;
        }

        private IList<ListAction> GetSubFolderButtonActions(bool isClosed)
        {
            var buttons = new List<ListAction>();

            if (!isClosed && (AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Folder_Delete" }) || AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "CaseFolder_Delete" })))
            {
                buttons.Add(new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Controller = "Folders" }));
            }

            return buttons;
        }

        private IList<ListAction> GetSubFolderDropDownAction(Folder folder)
        {
            var actions = new List<ListAction>();
            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Folder_Edit" }))
            {
                bool haveDefaultFolder = DocumentService.GetDefaultFolderFromFolder(folder) != null;

                if (AuthorizationService.CheckAccess(this.HttpContext.User, new[] {"Folder_Copy"}))
                {
                    actions.Add(new ListAction(haveDefaultFolder ? "CopyToDefault" : "CopyTo", "Copiar en...", "¿Esta seguro?", new {controller = "Folders"}));
                }

                if (AuthorizationService.CheckAccess(this.HttpContext.User, new[] { "Folder_Move" }))
                {
                    if (folder != null && !folder.IsClosed)
                    {
                        actions.Add(new ListAction(haveDefaultFolder ? "MoveToDefault" : "MoveTo", "Mover a...", "¿Esta seguro?", new { controller = "Folders" }));
                    }
                }
            }

            if (!folder.IsClosed && DocumentSettings.Current.HasRecords && !string.IsNullOrEmpty(DocumentSettings.Current.FiscalClosureDocumentStateName))
            {
                actions.Add(new ListAction("FiscalClosure", "Cierre Fiscal", "¿Esta seguro?", new { controller = "FiscalClosure" }));
            }

            if (!folder.IsClosed && AuthorizationService.CheckAccess(HttpContext.User, new[] { "Permission_Edit" }))
            {
                actions.Add(new ListAction("MultipleAssignment", this.Resource("Network, AssignPermissions"), string.Empty, new { Controller = "StaticPermissions", area = "Network" }));
                actions.Add(new ListAction("MultipleArchiveFolders", this.Resource("Core, Archive"), "¿Esta seguro?", new { controller = "Folders" }));
                actions.Add(new ListAction("MultipleUnarchiveFolders", this.Resource("Document, Unarchive"), "¿Esta seguro?", new { controller = "Folders" }));
                actions.Add(new ListAction("MultipleCloseFolders", this.Resource("Core, Close"), "¿Esta seguro?", new { controller = "Folders" }));
                actions.Add(new ListAction("MultipleOpenFolders", this.Resource("Document, UnClose"), "¿Esta seguro?", new { controller = "Folders" }));
                
            }

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "CaseFolder_Notify" }))
            {
                actions.Add(new ListAction("Notify", this.Resource("Document, Notify"), string.Empty, new { Controller = "CaseFolders", area = "Document", type = NotificationType.Notify }));
            }

            if (!folder.IsClosed && GlobalSettings.Current.ShowGoForwardOrBacKToState)
            {
                actions.Add(new ListAction("GoBacKToState", this.Resource("Core, BackToState"), new { Controller = "CaseFolders", area = "Document" }));
                actions.Add(new ListAction("GoForwardToState", this.Resource("Core, GoForwardState"), new { Controller = "CaseFolders", area = "Document" }));
            }

            // Acciones personalizadas
            ContentsService.BeforeShowListDropDownActionsEvent(typeof(Folder), new ListActionsEventArgs { Actions = actions, Controller = this });

            var contentsCollector = this.SessionContainer.GetValue<ContentsCollector>(ContentsCollectorController.CollectorName);

            if (contentsCollector != null)
            {
                var targerUrl = HttpContext.Request.RawUrl;
                actions.Add(new ListAction("AddContents", this.Resource("Core, AddToContentSelector"), new { Controller = "ContentsCollector", Area = "Network", TargetUrl = targerUrl }));
                actions.Add(new ListAction("RemoveContents", this.Resource("Core, RemoveFromContentSelector"), new { Controller = "ContentsCollector", Area = "Network", TargetUrl = targerUrl }));
            }

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] {"FiscalClosure_FiscalClosure"}))
            {
                actions.Add(new ListAction("VerifyRecordByFile", this.Resource("Core, CheckIndex"),
                    new {Controller = "Folders"}));
            }

            return actions;
        }


        [RequiresPermission("View")]
        public ActionResult ResetFilter(string itemId, string searchIn, string actionToReturn)
        {
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            if (actionToReturn == "Explore")
            {
                var sessionFilterName = typeof(BrowserFilter).Name;

                session.SetValue(sessionFilterName, null);
            }
            else
            {
                var sessionCaseFolderFilterName = typeof(CaseFolderBrowserFilter).Name;

                session.SetValue(sessionCaseFolderFilterName, null);
            }

            return RedirectToAction(actionToReturn, new { Id = itemId, searchIn = searchIn });
        }

        [RequiresPermission("View")]
        public ActionResult ResetTreeFilter()
        {
            var session = ServiceLocator.Current.GetInstance<ISessionContainer>();

            session.SetValue("FolderTreeFilter", null);

            return RedirectToAction("Explore");
        }


        [RequiresPermission("")]
        public JsonResult GetWorkflowStates(string idWorkflow, string statesWithStateName)
        {
            Guid workflowId;
            Guid.TryParse(idWorkflow, out workflowId);

            return Json(WorkflowController.GetTraslatedWorkflowStates(this, workflowId, statesWithStateName == "true"));
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupExportCsv(BrowserViewModel model)
        {
            return View("PopupExportCsv");
        }


        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupExportXml(BrowserViewModel model)
        {
            return View("PopupExportXml");
        }

    }
}
