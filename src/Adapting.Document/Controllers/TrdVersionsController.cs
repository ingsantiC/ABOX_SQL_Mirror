using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace Adapting.Document.Controllers
{
    using Adapting.Common.Attributes;
    using Adapting.Common.Culture;
    using Adapting.Common.Data;
    using Adapting.Common.Exceptions;
    using Adapting.Common.NH;
    using Adapting.Common.Providers;
    using Adapting.Common.Util;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Core.Data;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Serializers;
    using Adapting.Core.Web.ActionFilters;
    using Adapting.Core.Web.Attributes;
    using Adapting.Core.Web.Controllers;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Models;
    using Adapting.Core.Web.Settings;
    using Adapting.Core.Workflow;
    using Adapting.Document.Domain;
    using Adapting.Document.Helpers;
    using Adapting.Document.Models;
    using Adapting.Document.Serializers;
    using Adapting.Document.Services;
    using Adapting.Document.Utils;
    using Adapting.Network.Controllers;
    using Adapting.Network.Services.PdfGenerators;
    using Microsoft.Practices.ServiceLocation;
    using MvcContrib.Pagination;
    using NHibernate;
    using NHibernate.Burrow;
    using NHibernate.Criterion;
    using System.Diagnostics.Contracts;
    using System.Globalization;
    using System.IO;
    using System.Reflection;
    using System.Text.RegularExpressions;
    using System.Threading;
    using System.Web;
    using System.Web.Routing;
    using System.Xml;
    using System.Xml.Linq;
    using System.Xml.Serialization;
    using static Adapting.Document.Controllers.CompressController;

    [Area("TrdVersion")]
    [ManagesEntity("TrdVersion")]
    [HandlerSerializerNotFound("Error", Order = 1)]
    public class TrdVersionsController : CommonController
    {
        private ITrdVersionService _trdVersionService;

        private ITrdVersionService TrdVersionService
        {
            get
            {
                return _trdVersionService ??
                    (_trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>());
            }
        }

        private ITrdService _trdService;

        private ITrdService TrdService
        {
            get
            {
                return _trdService ??
                    (_trdService = ServiceLocator.Current.GetInstance<ITrdService>());
            }
        }

        private ICompressService compressService;

        private ICompressService CompressService
        {
            get
            {
                return compressService ??
                    (compressService = ServiceLocator.Current.GetInstance<ICompressService>());
            }
        }

        private IDocumentService documentService;

        private IDocumentService DocumentService
        {
            get
            {
                return documentService ??
                    (documentService = ServiceLocator.Current.GetInstance<IDocumentService>());
            }
        }
        public IContentService contentService { get; set; }
        private IContentService ContentService { get { return this.contentService ?? (this.contentService = ServiceLocator.Current.GetInstance<IContentService>()); } }
        public IRepositoryService repositoryService { get; set; }
        private IRepositoryService RepositoryService { get { return this.repositoryService ?? (this.repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>()); } }
        public IAuditService AuditService { get; set; }

        private IRepository<EventLog> _EventLogRepository;
        private IRepository<EventLog> EventLogRepository
        {
            get { return this._EventLogRepository ?? (this._EventLogRepository = ServiceLocator.Current.GetInstance<IRepository<EventLog>>()); }
        }

        private IWorkflowService workflowService;

        private IWorkflowService WorkflowService
        {
            get
            {
                return this.workflowService ??
                       (this.workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>());
            }
        }

        private IUserService userService;

        private IUserService UserService
        {
            get
            {
                return this.userService ??
                       (this.userService = ServiceLocator.Current.GetInstance<IUserService>());
            }
        }

        public FieldProvider FieldProvider { get; set; }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult List(TrdVersionsListViewModel model)
        {
            model.Items = TrdVersionService.TrdVersions.OrderByDescending(x => x.StartDateOfPeriod == null ? 0 : 1).ThenBy(x => x.StartDateOfPeriod);
            model.ButtonActions = new List<ListAction>();
            model.ButtonActions.Add(new ListAction("ActiveVersion", this.Resource("Core, ActivateVersion")));
            model.ButtonActions.Add(new ListAction("Delete", $"{this.Resource("Core, Delete")} {this.Resource("Document, version")}"));

            return View("List", model);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ActiveVersion()
        {
            TrdVersion tv = null;
            var resultDocumentId = ValueProvider.GetValue("Ids_Check");

            if (resultDocumentId != null)
            {
                var value = string.Empty;

                if (resultDocumentId.AttemptedValue.Contains(","))
                {
                    TempData[MessageType.Info] = this.Resource("Core, ItemsSelected");
                    return Redirect(HttpContext.Request.UrlReferrer.ToString());
                }
                else
                {
                    value = resultDocumentId.AttemptedValue;
                }

                tv = value.IsGuid() ? TrdVersionService.GetTrdVersion(new Guid(value)) : TrdVersionService.GetTrdVersion(value);
            }
            else
            {
                TempData[MessageType.Info] = this.Resource("Core, NoItemSelected");
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            if (tv == null)
            {
                TempData[MessageType.Info] = this.Resource("Core, NoItemSelected");
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            //if (TrdService.Trds.FirstOrDefault(x => x.TrdVersionId == tv.Id) == null)
            //{
            //    TempData[MessageType.Info] = this.Resource("Core, NotFoundTRD");
            //    return Redirect(HttpContext.Request.UrlReferrer.ToString());
            //}

            foreach (var item in TrdVersionService.TrdVersions.Where(x => x.IsActive))
            {
                item.IsActive = false;
                item.IsValid = false;
                //item.ActivationDate = null;
                item.DateModified = DateTime.Now;
                TrdVersionService.SaveOrUpdateTrdVersion(item);
            }

            tv.IsActive = true;
            tv.ActivationDate = DateTime.Now;
            tv.DateModified = DateTime.Now;
            tv.IsValid = true;
            TrdVersionService.SaveOrUpdateTrdVersion(tv);

            TempData[MessageType.Success] = "Version activada con exito";
            return RedirectToAction("List");
        }



        

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Delete()
        {
            TrdVersion tv = null;
            var resultDocumentId = ValueProvider.GetValue("Ids_Check");

            if (resultDocumentId != null)
            {
                var value = string.Empty;

                if (resultDocumentId.AttemptedValue.Contains(","))
                {
                    TempData[MessageType.Info] = this.Resource("Core, ItemsSelected");
                    return Redirect(HttpContext.Request.UrlReferrer.ToString());
                }
                else
                {
                    value = resultDocumentId.AttemptedValue;
                }

                tv = value.IsGuid() ? TrdVersionService.GetTrdVersion(new Guid(value)) : TrdVersionService.GetTrdVersion(value);
            }
            else
            {
                TempData[MessageType.Info] = this.Resource("Core, NoItemSelected");
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            if (tv == null)
            {
                TempData[MessageType.Info] = this.Resource("Core, NoItemSelected");
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }
            if (tv.XmlTrd != null) {

                var trdversion = TrdVersionService.GetTrdVersion(tv.Id);

                if (trdversion != null)
                {
                    var trds = TrdService.FindAllTrdByTrdVersion(tv.Id);

                    foreach (var trd in trds)
                    {
                        TrdService.DeleteTrd(trd);
                    }
                    trdversion.XmlTrd = null;

                    TrdVersionService.SaveOrUpdateTrdVersion(trdversion);

                    AuditService.RegisterEntityAction(EventAction.Delete, HttpContext.User, trdversion, trdversion.Id, "Eliminación de fichero de versión");
                }
            } 
            // Borrado de la Trd seleccionada ticket #25250.
            TrdVersionService.DeleteVersion(tv);
            TempData[MessageType.Success] = "Version borrada con exito";
            return RedirectToAction("List");
        }

        [IsVisible]
        [RequiresPermission("New")]
        public ActionResult New()
        {
            var model = new TrdVersionsFormViewModel();
            model.Item = new TrdVersion();

            model.ThereIsACurrentversion = TrdVersionService.TrdVersions.FirstOrDefault(x => x.IsTVD == false && x.IsValid && x.IsActive) != null;

            return View("Edit", model);
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult Show(TrdVersionsFormViewModel model)
        {
            model.Item = TrdVersionService.GetTrdVersion(model.Id);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(TrdVersionsFormViewModel), model.Id.ToString());
            }

            model.SelectedTab = string.IsNullOrEmpty(model.SelectedTab) ? "BasicData" : model.SelectedTab;
            LoadFormModelData(model);
            model.ButtonActions = GetFormActions(model);

            model.RootParents = TrdService.FindAllRootTrds(model.Id).ToList();

            if (model.SelectedTab.ToLower() == "trddata")
            {
                model.ExistsTrd = TrdService.Trds.FirstOrDefault(x => x.TrdVersionId == model.Id) != null;
            }

            AuditService.RegisterVisitTrdVersion(model.Item.Id, User.Identity.Name, model.Item);

            var allTrd = TrdVersionService.TrdPermissionQueryOver.Where(x => x.Trd == model.Item.Id);
            int countall = allTrd.RowCount();
            var allTrdPending = allTrd.Where(x => x.State == "Execute");

            int countTrdPending = allTrdPending.RowCount();
            int countPerm = countall > 0 ? (countTrdPending * 100) / countall : 0;
            model.Item.CountPermission = countPerm.ToString();
            return View("View", model);
        }

        [IsVisible]
        [RequiresPermission("Edit")]
        public ActionResult Edit(TrdVersionsFormViewModel model)
        {
            model.Item = TrdVersionService.GetTrdVersion(model.Id);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(TrdVersionsFormViewModel), model.Id.ToString());
            }

            var versionIsValid = TrdVersionService.TrdVersions.FirstOrDefault(x => x.IsTVD == false && x.IsValid && x.IsActive);

            if (versionIsValid != null && versionIsValid.Id != model.Id)
            {
                model.ThereIsACurrentversion = true;
            }

            if (model.Item.IsTVD)
            {
                model.ThereIsACurrentversion = false;
            }

            model.SelectedTab = string.IsNullOrEmpty(model.SelectedTab) ? "BasicData" : model.SelectedTab;
            LoadFormModelData(model, true);

            model.RootParents = TrdService.FindAllRootTrds(model.Id).ToList();

            if (model.SelectedTab.ToLower() == "trddata")
            {
                model.ExistsTrd = TrdService.Trds.FirstOrDefault(x => x.TrdVersionId == model.Id) != null;
            }

            return View("Edit", model);
        }

        [HttpPost]
        [RequiresPermission("Edit")]
        [ValidateInput(true)]
        public ActionResult Save(TrdVersionsFormViewModel model, TrdVersion item)
        {
            StringBuilder errormessage = new StringBuilder();

            model.Validate(this);

            TrdVersion oldVersion = item;

            if (!model.IsNew())
            {
                oldVersion = TrdVersionService.GetTrdVersion(model.Id);
                item = oldVersion;
            }

            if (ModelState.IsValid)
            {
                var versionIsValid = TrdVersionService.TrdVersions.FirstOrDefault(x => !x.IsTVD && x.IsValid && x.IsActive);

                if (versionIsValid != null && oldVersion.Id != versionIsValid.Id && !model.Item.IsTVD && model.Item.IsValid)
                {
                    model.Item.IsValid = false;
                }

                if (!string.IsNullOrEmpty(model.VersionLabel))
                {
                    var result = TrdVersionService.ValidateExistingVersion(model.VersionLabel);
                    if (model.IsNew())
                    {
                        if (!result.IsSuccess)
                        {
                            TempData[MessageType.Error] = this.Resource(string.Format("Document, {0}", result.Message));
                            return View("Edit", model);
                        }
                    }
                    if (item.VersionLabel != model.VersionLabel)
                    {
                        if (!result.IsSuccess)
                        {
                            TempData[MessageType.Error] = this.Resource(string.Format("Document, {0}", result.Message));
                            return View("Edit", model);
                        }
                    }

                    item.VersionLabel = model.VersionLabel;
                }
                else
                {
                    var nextNumberVersion = TrdVersionService.GetNextVersionLabel(model.MajorVersion);
                    var result = TrdVersionService.ValidateExistingVersion(nextNumberVersion);

                    if (!result.IsSuccess)
                    {
                        TempData[MessageType.Error] = this.Resource(string.Format("Document, {0}", result.Message));

                        return View("Edit", model);
                    }

                    item.VersionLabel = nextNumberVersion;
                }

                if (model.IsNew())
                {
                    item.Name = model.Item.Name;
                    item.Description = model.Item.Description;
                    item.Author = model.Item.Author;
                    item.IsValid = model.Item.IsValid;
                    item.IsTVD = model.Item.IsTVD;
                    item.IsHidden = model.Item.IsHidden;
                    item.CreatedBy = model.Item.CreatedBy;
                    item.ValidatedBy = model.Item.ValidatedBy;
                    item.ApprovedBy = model.Item.ApprovedBy;
                    item.StartDateOfPeriod = model.Item.StartDateOfPeriod;
                    item.EndDateOfPeriod = model.Item.EndDateOfPeriod;
                    item.DateCreated = DateTime.Now.ToUniversalTime();
                }
                else
                {
                    model.UpdateItem(item);
                }

                item.LoadingInputTrd = model.Item.LoadingInputTrd;
                item.DateModified = DateTime.Now.ToUniversalTime();

                TrdVersionService.SaveOrUpdateTrdVersion(item);

                if (!TempData.Any())
                {
                    TempData[MessageType.Success] = model.IsNew()
                                          ? this.Resource("Messages, NewOK")
                                          : this.Resource("Messages, EditOK");
                }

                return RedirectToAction(nameof(List));
            }

            //agregamos los errores de la lista
            if (this.ModelState.Any())
            {
                foreach (var state in this.ModelState.Where(x => x.Value.Errors.Any()))
                {
                    foreach (var error in state.Value.Errors)
                    {
                        errormessage.Append("<br>" + error.ErrorMessage);
                    }
                }
            }

            model.SelectedTab = string.IsNullOrEmpty(model.SelectedTab) ? "BasicData" : model.SelectedTab;

            TempData[MessageType.Error] = this.Resource("Messages, WrongDatas") + (string.IsNullOrWhiteSpace(errormessage.ToString()) ? "" : " : " + errormessage.ToString());

            return View("Edit", model);
        }

        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult ShowTrdTree(TrdVersionsFormViewModel model)
        {
            var search = string.IsNullOrEmpty(Request.QueryString["search"]) ? "" : Request.QueryString["search"].ToLower();
            var versionId = Request.QueryString["selectTrdversion"];           
            if (Guid.TryParse(versionId, out Guid _versionId))
            {
                if (search != "")
                {
                    model.RootParents = TrdService.FindAllRootTrds(_versionId).Where(x => x.Name.ToLower().Contains(search) || x.Code.ToLower().Contains(search)).ToList();
                }
                else
                {
                    model.RootParents = TrdService.FindAllRootTrds(_versionId).ToList();
                }
                //   

            }

            return View("TrdTree", model);
        }

        [RequiresPermission("View")]
        [IsVisible]
        public ActionResult TrdVersionHistory(TrdVersionsFormViewModel model)
        {
            model.Item = TrdVersionService.GetTrdVersion(model.Id);

            if (model.Item == null)
            {
                throw new ResourceNotFoundException(typeof(TrdVersionsFormViewModel), model.Id.ToString());
            }

            model.UsersNumber = 0;
            model.VisitsNumber = AuditService.CountTrdVersionTimesVisited(model.Item.Id);

            model.SelectedTab = string.IsNullOrEmpty(model.SelectedTab) ? "BasicData" : model.SelectedTab;
            LoadFormModelData(model);
            model.Events = AuditService.FindAllEventLogEntries().Where(x => x.TargetId == model.Id).OrderByDescending(x =>x.Date).ToList();

            model.ButtonActions = GetFormActions(model);

            return View("ViewHistory", model);
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult GetTrd(Guid trdId)
        {
            Trd trd = null;
            if (trdId != Guid.Empty)
            {
                trd = TrdService.GetTrd(trdId);
            }

            int totalNumOfContentsInactive = 0;
            int totalNumOfContentsActive = 0;
            string entity = "";
            string labelActive = "";
            string labelInactive = "";
            string titleButton = "";
            string urlAction = "";
            bool canDeleted = false;

            if (trd != null)
            {
                urlAction = this.Url.Action("DeleteTrd", "TrdVersions");

                entity = trd.EntityTypeRef?.Entity;
                
                switch (entity.ToLower())
                {
                    case "casefoldertype":
                        totalNumOfContentsInactive = CompressService.FindAllFoldersCompressedQueryOver().Where(x => x.TrdId == trd.Id).RowCount();
                        totalNumOfContentsActive = DocumentService.FindAllCaseFolders().Where(x => x.EntityType.Id == trd.EntityRefId).Count();
                        labelActive = string.Format("{0} ({1})", this.Resource("Document, NumCaseFolders"), this.Resource("Core, Active"));
                        labelInactive = string.Format("{0} ({1})", this.Resource("Document, NumCaseFolders"), this.Resource("Core, Inactive"));
                        titleButton = string.Format("{0} {1}", this.Resource("Core, Delete"), this.Resource("Core, CasefolderType"));
                        break;
                    case "documenttype":
                        totalNumOfContentsInactive = CompressService.FindAllFoldersCompressedQueryOver().Where(x => x.TrdId == trd.Id).RowCount();
                        totalNumOfContentsActive = DocumentService.FindAllDocuments().Where(x => x.EntityType.Id == trd.EntityRefId).Count();
                        labelActive = string.Format("{0} ({1})", this.Resource("Document, NumDocs"), this.Resource("Core, Active"));
                        labelInactive = string.Format("{0} ({1})", this.Resource("Document, NumDocs"), this.Resource("Core, Inactive"));
                        titleButton = string.Format("{0} {1}", this.Resource("Core, Delete"), this.Resource("Document, DoucumentType"));
                        break;
                }
                
                canDeleted = totalNumOfContentsInactive == 0 && totalNumOfContentsActive == 0;
            }


            return Json(new { 
                    Id = trd?.Id, Title = trd?.Name, Code = trd?.Code,
                    AG = trd?.AG, AC = trd?.AC, F = trd?.F, EL = trd?.EL,
                    CT = trd?.CT, E = trd?.E, S = trd?.S, MD = trd?.MD, Proced = trd?.Proced,
                    totalActive = totalNumOfContentsActive, totalInactive = totalNumOfContentsInactive, canDeleted = canDeleted,
                    titleButton = titleButton, labelActive = labelActive, labelInactive = labelInactive, urlAction = urlAction }, JsonRequestBehavior.AllowGet);
        }

        [IsVisible]
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Delete")]
        public ActionResult DeleteTrd(Guid trdId)
        {
            var trd = TrdService.GetTrd(trdId);

            if (trd == null)
            {
                return Json(new { status = false, message = "" });
            }

            var entity = trd.EntityTypeRef.Entity;
            int numActivo = 0;
            int numInactivo = 0;
            bool isCaseFolderType = false;
            var nameEntity = "";

            switch (entity.ToLower())
            {
                case "casefoldertype":
                    numInactivo = CompressService.FindAllFoldersCompressedQueryOver().Where(x => x.TrdId == trd.Id).RowCount();
                    numActivo = DocumentService.FindAllCaseFolders().Where(x => x.EntityType.Id == trd.EntityRefId).Count();
                    nameEntity = this.Resource("Core, CasefolderType");
                    isCaseFolderType = true;
                    break;
                case "documenttype":
                    numInactivo = CompressService.FindAllFoldersCompressedQueryOver().Where(x => x.TrdId == trd.Id).RowCount();
                    numActivo = DocumentService.FindAllDocuments().Where(x => x.EntityType.Id == trd.EntityRefId).Count();
                    nameEntity = this.Resource("Document, DocumentType");
                    isCaseFolderType = false;
                    break;
            }

            
            if (numActivo >= 1 && numInactivo >= 1)
            {
                if (isCaseFolderType)
                    return Json(new { status = false, message = "No se ha podido borrar: Se deben borrar todos los Expedientes asociados a la subserie" });
                else
                    return Json(new { status = false, message = "No se ha podido borrar: Se deben borrar todos los Documentos asociados al tipo documental" });
            }
           
            if (trd.Children.Any())
            {
                return Json(new { status = false, message = "No se ha podido borrar: Se deben borrar todos los tipos documentales asociados a la subserie" });
            }

            if (trd.EntityCompressRefId != Guid.Empty && trd.EntityRefId != Guid.Empty)
            {
                return Json(new { status = false, message = "No se ha podido borrar: La " + nameEntity + " se encuentra activa" });
            }
            

            TrdService.DeleteTrd(trd);

            AuditService.RegisterEntityAction(EventAction.Delete, HttpContext.User, trd, trd.Id, string.Format("Se ha eliminado la entidad {0} ({1})", trd.Name, trd.Code));


            return Json(new { status = true, message = string.Empty });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        public ActionResult Import(TrdVersionsFormViewModel model)
        {
            try
            {
                model.ResultMessages = new List<string>();

                MemoryStream saveTrd = new MemoryStream();

                if (model.Xml != null && model.Xml.Length > 0)
                {

                    var importProvider = ServiceLocator.Current.GetInstance<ImportProvider>();
                    var serializer = importProvider.GetImporter(typeof(Trd));

                    var importResult = serializer.Deserialize(model.Xml, model.Overwrite, model.Id.ToString(), model.InitImport,
                            model.BatchSizeImport);

                    var htmlMessage = "";
                    if (importResult.ImportMessages.Any())
                    {
                        htmlMessage = string.Join("", importResult.ImportMessages);
                    }

                    var result = new
                    {
                        state = importResult.IsValid,
                        initial = model.InitImport + model.BatchSizeImport,
                        batchSizeValue = model.BatchSizeImport,
                        importResult.final,
                        message = htmlMessage
                    };

                    // Liberación de memoria si es necesario
                    model.Xml.Dispose();
                    model.Xml = null;
                    importResult = null;

                    // Forzar recolección de basura solo si es estrictamente necesario
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();

                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { state = false, final = true }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception e)
            {
                return new HttpStatusCodeResult(28, e.StackTrace);
            }
        }


        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        public ActionResult Validate(TrdVersionsFormViewModel model)
        {
            try
            {
                model.ResultMessages = new List<string>();

                MemoryStream saveTrd = new MemoryStream();

                if (model.Xml != null && model.Xml.Length > 0)
                {

                    var importProvider = ServiceLocator.Current.GetInstance<ImportProvider>();
                    var serializer = importProvider.GetImporter(typeof(Trd));

                    var importResult = serializer.Deserialize(model.Xml, model.Overwrite, model.Id.ToString(), model.InitImport,
                            model.BatchSizeImport, true);

                    var htmlMessage = "";
                    if (importResult.ImportMessages.Any())
                    {
                        htmlMessage = string.Join("", importResult.ImportMessages);
                    }

                    var result = new
                    {
                        state = importResult.IsValid,
                        initial = model.InitImport + model.BatchSizeImport,
                        batchSizeValue = model.BatchSizeImport,
                        importResult.final,
                        message = htmlMessage
                    };

                    // Liberación de memoria si es necesario
                    model.Xml.Dispose();
                    model.Xml = null;
                    importResult = null;

                    // Forzar recolección de basura solo si es estrictamente necesario
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();

                    return Json(result, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { state = false, final = true }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception e)
            {
                return new HttpStatusCodeResult(28, e.StackTrace);
            }
        }


        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult GetChildTrdsBrowser(string root, string trdId, bool hasExcludedTrds, bool? showTrdsCodeInTree, bool notShowDocType=false)
        {
            var result = new List<object>();
            
            Guid currentTypeId;

            Trd currenttype = Guid.TryParse(trdId, out currentTypeId) ? TrdService.GetTrd(currentTypeId) : null;

            var id = new Guid(root);

            if (id != Guid.Empty)
            {
                var trd = TrdService.GetTrd(id);

                var subTrd = TrdService.FindAllTrdByParent(trd);

                IEnumerable<Trd> childTrds;

                if (DocumentSettings.Current.OrderDocumentTypesByName)
                {
                    childTrds = subTrd.OrderBy(x => x.Name);
                }
                else
                {
                    childTrds = subTrd.OrderBy(x => x.Code);
                }

                var entityTypeRefService = ServiceLocator.Current.GetInstance<IEntityTypeRefService>();

                if (notShowDocType)
                {
                   var entityTypeRef = entityTypeRefService.GetEntityTypeRef("documenttype");

                    childTrds = childTrds.Where(x => x.EntityTypeRefId != entityTypeRef?.Id);
                }

                foreach (var childTrd in childTrds)
                {
                    if (!(hasExcludedTrds && childTrd.Id == currenttype.Id))
                    {
                        var numChildren = childTrd.Children.Count;

                        string text = string.Empty;


                        if (DocumentSettings.Current.OrderDocumentTypesByName)
                        {
                            text = childTrd.Name +
                                   ((showTrdsCodeInTree.HasValue && showTrdsCodeInTree.Value)
                                        ? " - " + childTrd.Code + ""
                                        : string.Empty);
                        }
                        else
                        {
                            text = ((showTrdsCodeInTree.HasValue && showTrdsCodeInTree.Value)
                                        ? "" + childTrd.Code + " - "
                                        : string.Empty) +
                                   childTrd.Name;
                        }

                        
                        text = "[" + childTrd.Code + "] " + text;
                        
                        var entityTypeRef = entityTypeRefService.GetEntityTypeRef(childTrd.EntityTypeRefId);

                        var className = entityTypeRef != null ? entityTypeRef.Code.ToLower() : string.Empty;

                        var href = string.Empty;
                        var linked = false;

                        if (childTrd.EntityRefId != null && childTrd.EntityRefId != Guid.Empty)
                        {
                            linked = true;
                            href = Url.Action("Show", ToolsTrdVersion.GetControllerByEntityRef(entityTypeRef.Entity), new { Id = childTrd.EntityRefId, area = entityTypeRef.Entity.ToLower() == "organization" ? "Network" : "Document" });
                        }
                        else
                        {
                            linked = true;
                            href = Url.Action("Show", "Folders", new { Id = childTrd.Code });
                        }

                        result.Add(new
                            {
                                text = text,
                                href = href,
                                expanded = false,
                                hasChildren = numChildren > 0,
                                id = childTrd.Id,
                                classes = 
                                   string.Format("Trd {0} {1} {2}", className, "tipodoc",
                                                 childTrd == currenttype ? "selected" : ""),
                                linked = linked
                            }
                        );
                    }
                }
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [IsVisible]
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Delete")]
        public ActionResult DeleteAllTrd(Guid versionId)
        {
            var trdversion = TrdVersionService.GetTrdVersion(versionId);

            if (trdversion != null)
            {
                var trds = TrdService.FindAllTrdByTrdVersion(versionId);

                foreach (var trd in trds)
                {
                    TrdService.DeleteTrd(trd);
                }
                trdversion.XmlTrd = null;
                trdversion.LoadingInputTrd = false;

                var files = contentService.FindAllFiles().Where(x => x.Code == trdversion.VersionLabel);
                foreach (var filePhysical in files)
                {
                    var repository = repositoryService.GetRepository(filePhysical.RepositoryName);
                    repository.RemoveContent(filePhysical.Path);
                }

                TrdVersionService.SaveOrUpdateTrdVersion(trdversion);

                AuditService.RegisterEntityAction(EventAction.Delete, HttpContext.User, trdversion, trdversion.Id, "Eliminación de fichero de versión");

                return Json(new { status = true });
            }

            return Json(new { status = false, msg = "La version no exite" });
        }

        [IsVisible]
        [RequiresPermission("View")]
        public MvcHtmlString ShowTree(Guid versionId)
        {
            var version = TrdVersionService.GetTrdVersion(versionId);

            if (version != null)
            {
                var helper = GetHtmlHelper(this);

                var roots = TrdService.FindAllRootTrds(versionId).ToList();
                return helper.XmlTRDEntityTree("browser", "tipodoc", "filetree treeview-famfamfam", "TrdVersions", "List", GlobalSettings.Current.ExplorerMaxLevel, roots, c => c.Name, null);
            }

            return MvcHtmlString.Empty;
        }

        [IsVisible]
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        public ActionResult RebuildTree(Guid versionId)
        {
            var trdVersion = TrdVersionService.GetTrdVersion(versionId);
            if (trdVersion != null)
            {
                var trds = TrdService.FindAllTrdByTrdVersion(versionId);

                var orderTrds = ToolsTrdVersion.TrdEntityOrderByParent(trds.ToList());

                foreach(var item in trds)
                {
                    if (!string.IsNullOrEmpty(item.ParentCode))
                    {
                        var parent = trds.FirstOrDefault(x => x.Code == item.ParentCode);

                        if (parent == null || item.Parent?.Code != parent.Code)
                        {
                            parent.Children.Add(item);
                            item.Parent = parent;

                            TrdService.SaveOrUpdateTrd(item);
                            TrdService.SaveOrUpdateTrd(item.Parent);
                        }
                    }
                }

                AuditService.RegisterEntityAction(EventAction.Update, HttpContext.User, trdVersion, trdVersion.Id, "Se recalcula la TRD");
                return Json(true);
            }

            return Json(false);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        public ActionResult CanImport(Guid versionId)
        {
            if (TrdService.Trds.FirstOrDefault(x => x.TrdVersionId == versionId) != null) return Json(new { status = false });

            if (HttpContext.User.IsInRole(Role.Partner))
            {
                return Json(new { status = true });
            }

            return Json(new
            {
                status = (AuthorizationService.CheckAccess(HttpContext.User, new[] { "TrdVersion_New" }) &&
                AuthorizationService.CheckAccess(HttpContext.User, new[] { "TrdVersion_Edit" }))
            });
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermission("Download")]
        public FileResult DownloadFileTrd(Guid versionId)
        {
            var trdVersion = TrdVersionService.GetTrdVersion(versionId);
            
            if (trdVersion != null && !string.IsNullOrEmpty(trdVersion.XmlTrd))
            {

                // Crear un documento XML bien formateado
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.LoadXml(trdVersion.XmlTrd);

                // Crear un MemoryStream para guardar el archivo XML
                MemoryStream memoryStream = new MemoryStream();
                XmlWriterSettings settings = new XmlWriterSettings
                {
                    Encoding = Encoding.UTF8,
                    Indent = true,
                    IndentChars = "    ", // Opcional: puedes ajustar la cantidad de espacios para indentar
                    NewLineChars = "\r\n" // Puedes ajustar los caracteres de nueva línea según sea necesario
                };

                // Escribir el XML en el MemoryStream
                using (XmlWriter xmlWriter = XmlWriter.Create(memoryStream, settings))
                {
                    xmlDocument.Save(xmlWriter);
                }

                // Volver al principio del MemoryStream
                memoryStream.Seek(0, SeekOrigin.Begin);
                var filename = string.Format("{0}-v{1}.xml", trdVersion.Name, trdVersion.VersionLabel);
                return File(memoryStream, "application/xml", filename);
            }

            return null;
        }

        private IList<ListAction> GetFormActions(TrdVersionsFormViewModel model)
        {
            var actions = new List<ListAction>();

            actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));

            return actions;
        }

        private void LoadFormModelData(TrdVersionsFormViewModel model, bool isEdit = false)
        {
            model.LeftTabsActions = GetFormLeftTabs(model, isEdit);
            model.RigthTabsActions = GetFormRightTabs(model);
        }

        private IList<RelatedAction> GetFormLeftTabs(TrdVersionsFormViewModel model, bool isEdit = false)
        {
            var selectedTab = model.SelectedTab;

            var listRelateAction  = new List<RelatedAction>
            {
                            new RelatedAction(this.Resource("Core, BasicData"), isEdit ? this.Url.Action("Edit","TrdVersions",new { Id = model.Item.Id, SelectedTab = "BasicData" }) : this.Url.Action("Show","TrdVersions",new { Id = model.Item.Id, SelectedTab = "BasicData" }), new { Class = string.Format("{0}", selectedTab == "BasicData" ? "selected" : string.Empty) }, string.Empty),
                            new RelatedAction("TRD", isEdit ? this.Url.Action("Edit","TrdVersions",new { Id = model.Item.Id, SelectedTab = "TrdData" }) : this.Url.Action("Show","TrdVersions",new { Id = model.Item.Id, SelectedTab = "TrdData" }), new { Class = string.Format("{0}", selectedTab == "TrdData" ? "selected" : string.Empty) }, string.Empty),
                            new RelatedAction("Valores iniciales TRD", isEdit ? this.Url.Action("Edit","TrdVersions", new { Id = model.Item.Id, SelectedTab = "ValueInitialTrd" }) : this.Url.Action("Show","TrdVersions",new { Id = model.Item.Id, SelectedTab = "ValueInitialTrd" }), new { Class = string.Format("{0}", selectedTab == "ValueInitialTrd" ? "selected" : string.Empty) }, string.Empty)
                          
            };

            if (!isEdit)
            {
                if (model.Item.IsActive)
                {
                    listRelateAction.Add(new RelatedAction("Recalculo TRD",  this.Url.Action("Show", "TrdVersions", new { Id = model.Item.Id, SelectedTab = "TrdPermissionModule" }), new { Class = string.Format("{0}", selectedTab == "TrdPermissionModule" ? "selected" : string.Empty) }, string.Empty));
                }
            }
           

            return listRelateAction;
        }

        private IList<RelatedAction> GetFormRightTabs(TrdVersionsFormViewModel model)
        {
            var selectedTab = model.SelectedTab.ToLower();

            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Document, History"),this.Url.Action("TrdVersionHistory","TrdVersions",new { Id = model.Item.Id, SelectedTab = "eventlog" }), new { Class = string.Format("{0}", selectedTab == "eventlog" ? "selected" : string.Empty) }, string.Empty),
                      };
        }

        public static HtmlHelper GetHtmlHelper(Controller controller)
        {
            var viewContext = new ViewContext(controller.ControllerContext, new FakeView(), controller.ViewData, controller.TempData, TextWriter.Null);
            return new HtmlHelper(viewContext, new ViewPage());
        }

        #region  versionamiento de valores iniciales

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        public ActionResult Upload(TrdVersionsFormViewModel model)
        {
            var redireccion = HttpContext.Request.UrlReferrer;
            try
            {
                TrdVersion item = TrdVersionService.GetTrdVersion(model.Id);
                if (item == null)
                {
                    TempData[MessageType.Error] = "No existe contexto de la Trdversion en el cual se ejecuta la acción";
                    return Redirect(string.Format("{0}", redireccion));
                }

                bool upload = false;
                string msjValidate = string.Empty;
                (item, upload) = UploadValueInitial(item, model, ref msjValidate);

                if (!upload)
                {
                    TempData[MessageType.Error] = msjValidate;
                    return Redirect(string.Format("{0}", redireccion));
                }

                item.DateModifiedToEdit = DateTime.Now.ToUniversalTime();
                item.XmlTrdInitialDescription = model.Item.XmlTrdInitialDescription;
                TrdVersionService.SaveOrUpdateTrdVersion(item);
                model.Item = item;

                TempData[MessageType.Success] = model.IsNew()
                                                  ? this.Resource("Messages, NewOK")
                                                  : this.Resource("Messages, EditOK");


                return Redirect(string.Format("{0}", redireccion));
            }
            catch (Exception)
            {
                return Redirect(string.Format("{0}", redireccion));
            }
        }

        [IsVisible]
        [RequiresPermission("Edit")]
        public Tuple<TrdVersion, bool> UploadValueInitial(TrdVersion item, TrdVersionsFormViewModel model, ref string msjValidate)
        {
            bool upload = false;
            var NameFile = model.XmlFileNameValueInitial;
            if (model.XmlFile == null || model.XmlFile.Length == 0)
            {
                if (string.IsNullOrEmpty(model.XmlValueInitialEdit))
                {
                    msjValidate = "No se ha cargado el archivo de configuración.";
                    return new Tuple<TrdVersion, bool>(item, upload);
                }

            }

            if (model.XmlFile != null && !model.XmlFileNameValueInitial.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
            {
                msjValidate = "Archivo con extensión no válida. (Debe ser .xml)";
                return new Tuple<TrdVersion, bool>(item, upload);
            }

            XDocument docInitalValue = null;

            // Leer y procesar el archivo XML
            try
            {
                if (!string.IsNullOrEmpty(model.XmlValueInitialEdit))
                {
                    byte[] byteArray = Encoding.UTF8.GetBytes(model.XmlValueInitialEdit);
                    if (model.XmlFile == null)
                    {
                        model.XmlFile = new MemoryStream(byteArray);
                    }

                }

                using (var reader = new StreamReader(model.XmlFile))
                {
                    var xmlContent = reader.ReadToEnd();

                    // Validar la estructura del XML
                    if (!IsValidXml(xmlContent, ref msjValidate))
                    {
                        msjValidate = "El archivo XML no tiene una estructura válida.";
                        return new Tuple<TrdVersion, bool>(item, false);
                    }

                    docInitalValue = XDocument.Parse(xmlContent);
                }
            }
            catch (Exception e)
            {
                msjValidate = $"Error al procesar el archivo XML: {e.Message}";
                return new Tuple<TrdVersion, bool>(item, false);
            }

            // Procesar cada sección del XML: casefolder, document, folder, service
            ProcessXmlSection(docInitalValue, "Casefolder", ref upload, item, ref msjValidate);
            if (!upload)
                return new Tuple<TrdVersion, bool>(item, upload);

            ProcessXmlSection(docInitalValue, "Document", ref upload, item, ref msjValidate);
            if (!upload)
                return new Tuple<TrdVersion, bool>(item, upload);

            ProcessXmlSection(docInitalValue, "Folder", ref upload, item, ref msjValidate);
            if (!upload)
                return new Tuple<TrdVersion, bool>(item, upload);

            ProcessXmlSection(docInitalValue, "Service", ref upload, item, ref msjValidate);
            if (!upload)
                return new Tuple<TrdVersion, bool>(item, upload);

            item.XmlTrdInitialValue = docInitalValue.Root.ToString();

            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.LoadXml(item.XmlTrdInitialValue);

            // Crear un MemoryStream para guardar el archivo XML
            MemoryStream memoryStream = new MemoryStream();
            XmlWriterSettings settings = new XmlWriterSettings
            {
                Encoding = Encoding.UTF8,
                Indent = true,
                IndentChars = "    ", // Opcional: puedes ajustar la cantidad de espacios para indentar
                NewLineChars = "\r\n" // Puedes ajustar los caracteres de nueva línea según sea necesario
            };

            using (XmlWriter xmlWriter = XmlWriter.Create(memoryStream, settings)) // Escribir el XML en el MemoryStream
            {
                xmlDocument.Save(xmlWriter);
            }

            memoryStream.Seek(0, SeekOrigin.Begin);  // Volver al principio del MemoryStream
                                                     //event log 
            string moduleName = "TrdVersion";
            var target = typeof(TrdVersion);
            string targetName = "Valores iniciales";
            // Obtiene el peso del archivo en bytes
            long fileSizeInBytes = memoryStream.Length;
            var fileSizeInKB = fileSizeInBytes / 1024;
            NameFile = NameFile ?? "ValoresInicialesOnline.xml";
            object[] parameters = new object[] { moduleName, NameFile, fileSizeInKB, HttpContext.User.Identity.Name };

            Contract.Assert(parameters != null);

            // Get IP
            var currentIP = "127.0.0.1"; // Localhost, if not hosted

            if (System.Web.Hosting.HostingEnvironment.IsHosted)
            {
                currentIP = System.Web.HttpContext.Current.Request.UserHostAddress;
            }

            var logEntry = new EventLog
            {
                UserName = item.Author,
                Action = EventAction.Update,
                Date = DateTime.Now.ToUniversalTime(),
                Ip = currentIP,
                Target = AuditListener.GetTargetByType(target),
                TargetName = targetName,
                TargetId = item.Id,
                Description = string.Format("Importación de entidad ({0}) - Nombre del fichero: {1} - Tamaño del fichero:  {2}kb - Autor: {3}", parameters),
                Module = moduleName,
                Parameters = parameters.Length > 0 ? new XmlData(parameters) : new XmlData(string.Empty)
            };

            var eventLog = EventLogRepository.SaveOrUpdate(logEntry);

            var pathtrd = "TrdFile/";
            var file = new Adapting.Core.Contents.File
            {
                Code = eventLog.Id.ToString(),
                Size = memoryStream.Length,
                Name = NameFile,
                MimeType = MimeHelper.MimeType(NameFile),
                Path = pathtrd + eventLog.Id + "_ImportFileValueInitial.xml",
                RepositoryName = FileRepository.ImportRepository
            };

            RepositoryService.GetRepository(FileRepository.ImportRepository).SaveContent(memoryStream, file);
            // Guardamos en BD
            contentService.SaveFile(file, true);

            return new Tuple<TrdVersion, bool>(item, upload);
        }

        // Función para procesar una sección específica del XML
        private void ProcessXmlSection(XDocument xmlDoc, string entityName, ref bool upload, TrdVersion item, ref string msjValidate)
        {
            string xmlContent = GetInnerXml(xmlDoc, entityName.ToLower(), ref msjValidate, ref upload);

            if (string.IsNullOrEmpty(xmlContent))
                return;

            string structureLabel = $"<trd>{xmlContent}</trd>";

            var trdValue = TrdVersionService.TrdValues.FirstOrDefault(x => x.TrdVersion == item && x.Entity.ToLower() == entityName.ToLower());
            if (trdValue == null)
            {
                // Creación de objeto y guardado en la tabla
                TrdValues trdEntity = new TrdValues()
                {
                    DateCreated = DateTime.Now.ToUniversalTime(),
                    DateModified = DateTime.Now.ToUniversalTime(),
                    Entity = entityName,
                    TrdVersion = item,
                    XmlTrd = structureLabel
                };

                TrdVersionService.SaveOrUpdateTrdValue(trdEntity);
            }
            else
            {
                // Actualización del objeto existente
                trdValue.DateModified = DateTime.Now.ToUniversalTime();
                trdValue.XmlTrd = structureLabel;
                TrdVersionService.SaveOrUpdateTrdValue(trdValue);
            }

            upload = true;
        }

        // Función para validar la estructura del XML
        private bool IsValidXml(string xmlContent, ref string msjValidate)
        {
            try
            {
                XDocument.Load(new StringReader(xmlContent));
                return true;
            }
            catch (Exception e)
            {
                msjValidate = $"Error al validar el XML: {e.Message}";
                return false;
            }
        }

        // Función para obtener el contenido de una etiqueta específica como string
        private string GetInnerXml(XDocument xmlDoc, string tagName, ref string msjValidate, ref bool upload)
        {
            try
            {
                var trdElement = xmlDoc.Element("trd");
                if (trdElement == null)
                {
                    msjValidate = "El elemento <trd> no se encontró en el XML.";
                    upload = false;
                    return string.Empty;
                }

                var element = trdElement.Element(tagName);
                if (element == null)
                {
                    msjValidate = $"El elemento {tagName.ToLower()} no se encontró en el XML.";
                    upload = false;
                    return string.Empty;
                }

                return element.ToString();
            }
            catch
            {
                return string.Empty;
            }
        }

        [IsVisible]
        [RequiresPermission("Download")]
        public ActionResult Download(string idItem)
        {
            var redireccion = HttpContext.Request.UrlReferrer;
            try
            {
                Guid.TryParse(idItem, out Guid id);
                TrdVersion item = TrdVersionService.GetTrdVersion(id);
                if (item == null)
                {
                    TempData[MessageType.Error] = "No existe contexto de la Trdversion en el cual se ejecuta la acción.";
                    return Redirect(string.Format("{0}", redireccion));
                }

                string valueXml = item.XmlTrdInitialValue;
                if (string.IsNullOrEmpty(valueXml))
                {
                    TempData[MessageType.Error] = "La versión de Trd no tiene cargado archivo de valores iniciales.";
                    return Redirect(string.Format("{0}", redireccion));
                }

                // Crear un documento XML bien formateado
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.LoadXml(valueXml);

                // Crear un MemoryStream para guardar el archivo XML
                MemoryStream memoryStream = new MemoryStream();
                XmlWriterSettings settings = new XmlWriterSettings
                {
                    Encoding = Encoding.UTF8,
                    Indent = true,
                    IndentChars = "    ", // Opcional: puedes ajustar la cantidad de espacios para indentar
                    NewLineChars = "\r\n" // Puedes ajustar los caracteres de nueva línea según sea necesario
                };

                // Escribir el XML en el MemoryStream
                using (XmlWriter xmlWriter = XmlWriter.Create(memoryStream, settings))
                {
                    xmlDocument.Save(xmlWriter);
                }

                // Volver al principio del MemoryStream
                memoryStream.Seek(0, SeekOrigin.Begin);

                // Retornar el archivo para descargar con el codigo de version trd + extensión.
                return File(memoryStream, "application/xml","Trd del "+ item.VersionLabel + ".xml");
            }
            catch (Exception e)
            {
                TempData[MessageType.Error] = e.Message;

            }

            return Redirect(string.Format("{0}", redireccion));
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs("POST", "GET")]
        public ActionResult OutXml(string idTrdVersion)
        {
            StringBuilder sb = new StringBuilder();
            try
            {

                Guid.TryParse(idTrdVersion, out Guid id);
                TrdVersion item = TrdVersionService.GetTrdVersion(id);
                if (item == null)
                {
                    TempData[MessageType.Error] = "No existe contexto de la Trdversion en el cual se ejecuta la acción.";
                    return Json(sb.Append(string.Empty));
                }

                string valueXml = item.XmlTrdInitialValue;
                if (string.IsNullOrEmpty(valueXml))
                {
                    TempData[MessageType.Error] = "La versión de Trd no tiene cargado archivo de valores iniciales.";
                    return Json(sb.Append(string.Empty));
                }

                return Json(valueXml);

            }
            catch (Exception e)
            {
                TempData[MessageType.Error] = e.Message;
            }

            return Json(sb.Append(string.Empty));
        }

        #endregion


        #region Importacion New Module
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        public ActionResult ValidateImport(TrdVersionsFormViewModel model)
        {

            if (model.XmlImport != null && model.XmlImport.Length > 0)
            {
                if (string.IsNullOrEmpty(model.Entity))
                    return Json(new { state = false, final = true }, JsonRequestBehavior.AllowGet);

                if (model.Entity.ToLower() == "folder")
                {
                    var importProvider = ServiceLocator.Current.GetInstance<ImportProvider>();
                    var serializer = importProvider.GetImporter(typeof(Trd));

                    var importResult = serializer.AdvancedImportDeserialize(model.XmlImport, model.Overwrite, model.Entity.ToLower(),  model.InitImport, model.BatchSizeImport, string.Empty, string.Empty);

                    var htmlMessage = "";
                    if (importResult.ImportMessages.Any())
                    {
                        htmlMessage = string.Join("", importResult.ImportMessages);
                    }

                    var result = new
                    {
                        state = importResult.IsValid,
                        initial = model.InitImport + model.BatchSizeImport,
                        batchSizeValue = model.BatchSizeImport,
                        importResult.final,
                        message = htmlMessage,
                        entity = importResult.LastImportId,
                        entityReal = importResult.LastId

                    };

                    return Json(result, JsonRequestBehavior.AllowGet);
                }

                if (model.Entity.ToLower() == "casefolder")
                {
                    var importProvider = ServiceLocator.Current.GetInstance<ImportProvider>();
                    var serializer = importProvider.GetImporter(typeof(Trd));

                    var importResult = serializer.AdvancedImportDeserialize(model.XmlImport, model.Overwrite, model.Entity.ToLower(), model.InitImport, model.BatchSizeImport, string.Empty, string.Empty);

                    var htmlMessage = "";
                    if (importResult.ImportMessages.Any())
                    {
                        htmlMessage = string.Join("", importResult.ImportMessages);
                    }

                    var result = new
                    {
                        state = importResult.IsValid,
                        initial = model.InitImport + model.BatchSizeImport,
                        batchSizeValue = model.BatchSizeImport,
                        importResult.final,
                        message = htmlMessage,
                        entity = importResult.LastImportId,
                        entityReal = importResult.LastId

                    };

                    return Json(result, JsonRequestBehavior.AllowGet);
                }


                if (model.Entity.ToLower() == "document")
                {
                    var importProvider = ServiceLocator.Current.GetInstance<ImportProvider>();
                    var serializer = importProvider.GetImporter(typeof(Trd));

                    var importResult = serializer.AdvancedImportDeserialize(model.XmlImport, model.Overwrite, model.Entity.ToLower(), model.InitImport, model.BatchSizeImport, string.Empty, string.Empty);

                    var htmlMessage = "";
                    if (importResult.ImportMessages.Any())
                    {
                        htmlMessage = string.Join("", importResult.ImportMessages);
                    }

                    var result = new
                    {
                        state = importResult.IsValid,
                        initial = model.InitImport + model.BatchSizeImport,
                        batchSizeValue = model.BatchSizeImport,
                        importResult.final,
                        message = htmlMessage,
                        entity = importResult.LastImportId,
                        entityReal = importResult.LastId

                    };

                    return Json(result, JsonRequestBehavior.AllowGet);
                }

            }
            else
            {
                return Json(new { state = false, final = true }, JsonRequestBehavior.AllowGet);
            }

            return Json(new GenericRequestResponse(true), JsonRequestBehavior.AllowGet);
        }


        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        public ActionResult ImportModulePermission(TrdVersionsFormViewModel model)
        {

            if (model.XmlImport != null && model.XmlImport.Length > 0)
            {
                if (string.IsNullOrEmpty(model.Entity))
                    return Json(new { state = false, final = true }, JsonRequestBehavior.AllowGet);

                if (model.Entity.ToLower() == "folder")
                {
                    var importProvider = ServiceLocator.Current.GetInstance<ImportProvider>();
                    var serializer = importProvider.GetImporter(typeof(Trd));

                    var importResult = serializer.AdvancedImportDeserialize(model.XmlImport, true, model.Entity.ToLower(), model.InitImport, model.BatchSizeImport, string.Empty, string.Empty);

                    var htmlMessage = "";
                    if (importResult.ImportMessages.Any())
                    {
                        htmlMessage = string.Join("", importResult.ImportMessages);
                    }

                    var result = new
                    {
                        state = importResult.IsValid,
                        initial = model.InitImport + model.BatchSizeImport,
                        batchSizeValue = model.BatchSizeImport,
                        importResult.final,
                        message = htmlMessage,
                        entity = importResult.LastImportId,
                        entityReal = importResult.LastId

                    };

                    return Json(result, JsonRequestBehavior.AllowGet);
                }

                if (model.Entity.ToLower() == "casefolder")
                {
                    var importProvider = ServiceLocator.Current.GetInstance<ImportProvider>();
                    var serializer = importProvider.GetImporter(typeof(Trd));

                    var importResult = serializer.AdvancedImportDeserialize(model.XmlImport, true, model.Entity.ToLower(), model.InitImport, model.BatchSizeImport, string.Empty, string.Empty);

                    var htmlMessage = "";
                    if (importResult.ImportMessages.Any())
                    {
                        htmlMessage = string.Join("", importResult.ImportMessages);
                    }

                    var result = new
                    {
                        state = importResult.IsValid,
                        initial = model.InitImport + model.BatchSizeImport,
                        batchSizeValue = model.BatchSizeImport,
                        importResult.final,
                        message = htmlMessage,
                        entity = importResult.LastImportId,
                        entityReal = importResult.LastId

                    };

                    return Json(result, JsonRequestBehavior.AllowGet);
                }


                if (model.Entity.ToLower() == "document")
                {
                    var importProvider = ServiceLocator.Current.GetInstance<ImportProvider>();
                    var serializer = importProvider.GetImporter(typeof(Trd));

                    var importResult = serializer.AdvancedImportDeserialize(model.XmlImport, true, model.Entity.ToLower(), model.InitImport, model.BatchSizeImport, model.XmlFileNameImport, string.Empty);

                    var htmlMessage = "";
                    if (importResult.ImportMessages.Any())
                    {
                        htmlMessage = string.Join("", importResult.ImportMessages);
                    }

                    var result = new
                    {
                        state = importResult.IsValid,
                        initial = model.InitImport + model.BatchSizeImport,
                        batchSizeValue = model.BatchSizeImport,
                        importResult.final,
                        message = htmlMessage,
                        entity = importResult.LastImportId,
                        entityReal = importResult.LastId

                    };

                    return Json(result, JsonRequestBehavior.AllowGet);
                }

            }
            else
            {
                return Json(new { state = false, final = true }, JsonRequestBehavior.AllowGet);
            }

            return Json(new GenericRequestResponse(true), JsonRequestBehavior.AllowGet);
        }

        #endregion


        //TrdPermissionModule modo Manual
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        public ActionResult TrdPermissionManual(TrdVersionsFormViewModel model)
        {
            var redireccion = HttpContext.Request.UrlReferrer;
            try
            {
                TrdVersion item = TrdVersionService.GetTrdVersion(model.Id);
                if (item == null)
                {
                    TempData[MessageType.Error] = "No existe contexto de la Trdversion en el cual se ejecuta la acción";
                    return Redirect(string.Format("{0}", redireccion));
                }

                model.Item = item;

                var trdVersionActive = TrdVersionService.TrdVersions.Where(x => x.IsActive).FirstOrDefault();

                if (trdVersionActive == null)
                {
                    TempData[MessageType.Error] = "No existe TrdVersion activa";
                    return Redirect(string.Format("{0}", redireccion));
                }

                var routeValues = model.GetListRouteValues();

                routeValues.Add("Id", model.Item.Id);
                routeValues.Add("SelectedTab", model.SelectedTab);
                routeValues.Add("Source", model.Source);
                routeValues.Add("Destiny", model.Destiny);
                routeValues.Add("ModeImport", model.ModeImport);
                routeValues.Add("RecalculateValueInitial", model.RecalculateValueInitial);
                routeValues.Add("EntityType", model.EntityType);

                bool validate = false;
                string msjValidate = string.Empty;
                bool changeParent = true;
                bool changeEntityType = false;
                CaseFolderType cfType = null;
                validate = ValidateTrdModulePermissionManual(trdVersionActive, model, ref msjValidate, ref changeParent, ref cfType);

                if (!validate)
                {
                    TempData[MessageType.Error] = msjValidate;
                    return RedirectToAction("Show", routeValues);
                }

                var source = ContentService.GetContentByCode(model.Source);
                var destiny = ContentService.GetContentByCode(model.Destiny);
                var oldParent = source.Parent;

                var propertiesSource = source.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                var entityNameSource = GetPropertyValue(propertiesSource, source, "EntityDiscriminator");


                var propertiesDestiny = destiny.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                var entityNameDestiny = GetPropertyValue(propertiesDestiny, destiny, "EntityDiscriminator");

                var propertiesOldParent = oldParent.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                var entityNameOldParent = GetPropertyValue(propertiesDestiny, destiny, "EntityDiscriminator");
                

                bool isClasificated = true;
                string msjClasificated = string.Empty;

                switch (entityNameSource.ToString().ToLower())
                {
                    case "folder":
                        var folder = DocumentService.GetFolder(source.Id);
                        var folderParent = DocumentService.GetFolder(destiny.Id);

                        if (changeParent)
                             folder.Parent = folderParent;

                        FolderType fType = DocumentService.GetFolderType(model.EntityType);
                        if (fType != null)
                        {
                            if (fType != folder.EntityType)
                            {
                                changeEntityType = true;
                                var oldSchemas = GetAllSchemasType(folder.EntityType);
                                fType.RecalculeTrd = true;
                                Thread.Sleep(3000);
                                DocumentService.ChangeFolderType(folder, fType, this);
                                var newSchemas = GetAllSchemasType(fType);
                                AssingSchemas(folder, oldSchemas, newSchemas, trdVersionActive, oldParent as StaticContent, entityNameOldParent.ToString());
                            }
                        }

                        folder.TrdVersionId = folderParent.TrdVersionId;
                        if (model.RecalculateValueInitial)
                            DocumentService.SaveFolder(folder, false);

                        break;
                    case "casefolder":

                        var caseFolder = DocumentService.GetCaseFolder(source.Id);
                        caseFolder.TrdEntityType = caseFolder.EntityType.Id;
                        switch (entityNameDestiny.ToString().ToLower())
                        {
                            case "folder":
                                var parentFolder = DocumentService.GetFolder(destiny.Id);
                                if (changeParent)
                                     caseFolder.Parent = parentFolder;

                                caseFolder.TrdVersionId = parentFolder.TrdVersionId;

                                //if (cfType != null)
                                //{
                                //    if (cfType != caseFolder.EntityType)
                                //    {
                                //        caseFolder.Documents.Each(x => x.NotRecalculatePermission = true);

                                //        if (changeParent)
                                //            DocumentService.MoveDocumentToCaseFolder(caseFolder, caseFolder.Documents, "[code]", true);
                                //    }
                                //}

                             break;

                            case "casefolder":
                                var parentCaseFolder = DocumentService.GetCaseFolder(destiny.Id);
                                if (changeParent)
                                    caseFolder.Parent = parentCaseFolder;

                                caseFolder.TrdVersionId = parentCaseFolder.TrdVersionId;

                                //if (cfType != null)
                                //{
                                //    if (cfType != caseFolder.EntityType)
                                //    {
                                //        caseFolder.Documents.Each(x => x.NotRecalculatePermission = true);
                                //        if (changeParent)
                                //            DocumentService.MoveDocumentToCaseFolder(caseFolder, caseFolder.Documents, "[code]", true);
                                //    }
                                //}

                          
                             break;

                        }

                 
                        if (cfType != null)
                        {
                            if (cfType != caseFolder.EntityType)
                            {
                                changeEntityType = true;

                                var oldSchemas = GetAllSchemasType(caseFolder.EntityType);
                                cfType.RecalculeTrd = true;
                                Thread.Sleep(3000);
                                DocumentService.ChangeCaseFolderType(caseFolder, cfType, this);
                                var newSchemas = GetAllSchemasType(cfType);
                                AssingSchemas(caseFolder, oldSchemas, newSchemas, trdVersionActive, oldParent as StaticContent, entityNameOldParent.ToString());
                            }
                        }

                        if (model.RecalculateValueInitial)
                            DocumentService.SaveCaseFolder(caseFolder, false);

                        break;
                    case "document":
                        var document = DocumentService.GetDocument(source.Id);
                        document.TrdEntityType = document.EntityType.Id;
                        document.NotRecalculatePermission = true;
                        // Crea una lista de documentos y añade el documento
                        List<Document> listDocument = new List<Document>();
                        listDocument.Add(document);

                        // Ahora, listDocument es una colección que implementa IEnumerable<Document>
                        IEnumerable<Document> enumerableDocuments = listDocument;
                        switch (entityNameDestiny.ToString().ToLower())
                        {
                            case "folder":
                                var parentFolder = DocumentService.GetFolder(destiny.Id);
                                document.TrdVersionId = parentFolder.TrdVersionId;

                                if (changeParent)
                                      DocumentService.MoveDocumentToFolder(parentFolder, enumerableDocuments, "[code]");
                                break;

                            case "casefolder":
                                var parentCaseFolder = DocumentService.GetCaseFolder(destiny.Id);
                                document.TrdVersionId = parentCaseFolder.TrdVersionId;

                                bool existCaseFolderElement = false;
                                var caseFolderElement = DocumentService.GetCaseFolderElement(!string.IsNullOrEmpty(model.EntityType) ? model.EntityType : document.EntityType.Code);
                                if (caseFolderElement != null) existCaseFolderElement = true;

                                if (existCaseFolderElement)
                                {
                                    var holder = parentCaseFolder.CaseFolderHolders.Where(x => x.CaseFolderElement == caseFolderElement).FirstOrDefault();
                                    if (holder != null || parentCaseFolder.EntityType.Id == caseFolderElement.CaseFolderType.Id)
                                    {
                                        var csHolder = new CaseFolderHolder
                                        {
                                            Document = null,
                                            CaseFolder = parentCaseFolder,
                                            CaseFolderElement = caseFolderElement,
                                            IsReference = false,
                                            IsLabeled = false
                                        };

                                        DocumentService.MoveToCaseFolderHolder(document, csHolder, csHolder.CaseFolder, false);
                                    }
                                    else
                                        existCaseFolderElement = false;

                                }

                                if (!existCaseFolderElement)
                                {
                                    if (changeParent)
                                    {
                                        DocumentService.MoveDocumentToCaseFolder(parentCaseFolder, enumerableDocuments, "[code]");
                                        isClasificated = false;
                                        msjClasificated = "Pero sin clasificarse debido a que no existe caseFolderElement para esta entidad.";
                                    }
                                }
                                break;

                        }

                        DocumentType docType = DocumentService.GetDocumentType(model.EntityType);
                        if (docType != null)
                        {
                            if (docType != document.EntityType)
                            {
                                changeEntityType = true;
                                var oldSchemas = GetAllSchemasType(document.EntityType);
                                ChangeDocumentType(document, docType);
                                var newSchemas = GetAllSchemasType(docType);
                                AssingSchemas(document, oldSchemas, newSchemas, trdVersionActive, oldParent as StaticContent, entityNameOldParent.ToString());
                            }
                        }


                        if (model.RecalculateValueInitial)
                        {
                            DocumentService.SaveDocument(document, false);
                        }

                        break;
                }


                TrdPermission trdPermission = new TrdPermission()
                {
                    Code = source.Code,
                    State = "Pending",
                    DateCreated = DateTime.Now.ToUniversalTime(),
                    Entity = entityNameSource.ToString().ToLower() == "folder" ? "Folder" : entityNameSource.ToString().ToLower() == "casefolder" ? "CaseFolder" : "Document",
                    ContentId = source.Id,
                    RecalculatePermission = true,
                    Trd = trdVersionActive.Id
                };

                TrdVersionService.SaveOrUpdateTrdPermission(trdPermission);

                var currentIP = "127.0.0.1"; // Localhost, if not hosted
                var target = typeof(TrdVersion);
                if (System.Web.Hosting.HostingEnvironment.IsHosted)
                {
                    currentIP = System.Web.HttpContext.Current.Request.UserHostAddress;
                }


                Dictionary<string, KeyValuePair<object, object>> changes = new Dictionary<string, KeyValuePair<object, object>>();
                // Parent 
                if (changeParent)
                {
                    string property = "Parent";
                    KeyValuePair<object, object> oldAndNewParent = new KeyValuePair<object, object>(oldParent, destiny);
                    changes.Add(property, oldAndNewParent);
                }
               

                string propertyValueInitial = "RecalculateValueInitial";
                if (model.RecalculateValueInitial)
                {
                    bool oldValue = false;
                    object objectOldValue = oldValue;
                    bool newValue = true;
                    object objectNewValue = newValue;
                    KeyValuePair<object, object> oldAndNewRecalculate = new KeyValuePair<object, object>(objectOldValue, objectNewValue);
                    changes.Add(propertyValueInitial, oldAndNewRecalculate);
                }
                else
                {
                    bool oldValue = true;
                    object objectOldValue = oldValue;
                    bool newValue = false;
                    object objectNewValue = newValue;
                    KeyValuePair<object, object> oldAndNewRecalculate = new KeyValuePair<object, object>(objectOldValue, objectNewValue);
                    changes.Add(propertyValueInitial, oldAndNewRecalculate);
                }


                var fullName = trdVersionActive.GetType().FullName;
                if (trdVersionActive.ToString() == "Adapting.Document.Domain.TrdVersion")
                {
                    fullName = "Versión de TRD/TVD";
                }

                EventLog eventLog = new EventLog()
                {
                    Action = EventAction.Move,
                    Ip = currentIP,
                    Date = DateTime.Now.ToUniversalTime(),
                    Description =  $"Movimiento de una entidad a otra: {source.Code}",
                    TargetId  = trdVersionActive.Id,
                    Target = GetTargetByEntity(trdVersionActive),
                    TargetName = fullName,
                    Module = "TRD",
                    Parameters = new EventData(changes),
                    UserName = HttpContext.User.Identity.Name
                };

                EventLogRepository.SaveOrUpdate(eventLog);

                msjValidate =  changeParent ? $"Entidad {source.Code} movida exitosamente hacia: {destiny.Code}." : $"Entidad procesada {source.Code} exitosamente";
                msjValidate += changeEntityType ?  string.Format("con cambio en entityType{0}.", entityNameSource.ToString().ToLower() == "casefolder" ? cfType.Code : model.EntityType) : ".";
                msjValidate += isClasificated ? string.Empty : msjClasificated;
                msjValidate += model.RecalculateValueInitial ? " Con recalculo de metadatos de valores iniciales" : " Sin recalculo de metadatos de valores iniciales";

                TempData[MessageType.Success] = msjValidate;
  
                return RedirectToAction("Show", routeValues);
            }
            catch (Exception e)
            {
                TempData[MessageType.Error] = e.Message;
                return Redirect(string.Format("{0}", redireccion));
            }
        }

        public static string GetTargetByEntity(object entity)
        {
            string assenblyQualifiedName = string.Empty;
            if (entity != null)
            {
                assenblyQualifiedName = GetTargetByType(entity.GetType());
            }
            return assenblyQualifiedName;
        }

        public static string GetTargetByType(Type type)
        {
            string assenblyQualifiedName = string.Empty;
            if (type != null)
            {
                assenblyQualifiedName = type.AssemblyQualifiedName;
                if (!string.IsNullOrEmpty(assenblyQualifiedName))
                {
                    string[] parts = assenblyQualifiedName.Split(',');
                    if (parts.Length > 1)
                    {
                        assenblyQualifiedName = string.Format("{0}, {1}", parts[0], parts[1]);
                    }
                }
            }
            return assenblyQualifiedName;
        }


        public bool ValidateTrdModulePermissionManual(TrdVersion item, TrdVersionsFormViewModel model, ref string msjValidate, ref bool changeParent, ref CaseFolderType cfType)
        {
            bool validate = true;

            if (string.IsNullOrEmpty(model.Source))
            {
                msjValidate = "El campo Source no puede ir vacio";
                return false;
            }

            if (string.IsNullOrEmpty(model.Destiny))
            {
                msjValidate = "El campo Destiny no puede ir vacio";
                return false;
            }

            if (model.Source  == model.Destiny)
            {
                msjValidate = "No se puede mover entidades con el mismo codigo";
                return false;
            }

            var source = ContentService.GetContentByCode(model.Source);
            if (source == null)
            {
                msjValidate = "El codigo proporcionado en el origen no pertenece a un StatiContent";
                return false;
            }


            var destiny = ContentService.GetContentByCode(model.Destiny);
            if (destiny == null)
            {
                msjValidate = "El codigo proporcionado en el destino no pertenece a un StatiContent";
                return false;
            }

            if (destiny.TrdVersionId != item.Id)
            {
                var trdVersionActiveDestiny = TrdVersionService.GetTrdVersion(destiny.TrdVersionId);
                if (trdVersionActiveDestiny != null)
                {
                    msjValidate = $"La entidad destino su version de Trd no corresponde a la version actual, version Trd {trdVersionActiveDestiny.VersionLabel}";
                }
                else
                {
                    msjValidate = $"La entidad destino su version no tiene asignada version de Trd";
                }
               
                return false;
            }



           

            var propertiesSource = source.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var entityNameSource = GetPropertyValue(propertiesSource, source, "EntityDiscriminator");


            if (entityNameSource == null)
            {
                msjValidate = "No existe entidad definida para el origen";
                return false;
            }

            
            var propertiesDestiny = destiny.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var entityNameDestiny = GetPropertyValue(propertiesDestiny, destiny, "EntityDiscriminator");


            if (entityNameDestiny == null)
            {
                msjValidate = "No existe entidad definida para el destino";
                return false;
            }


            if (source.Parent == destiny)
            {
                changeParent = false;
            }


            switch (entityNameSource.ToString().ToLower())
            {
                case "folder":
                    if (entityNameDestiny.ToString().ToLower() != "folder")
                    {
                        msjValidate = "Solo se puede mover una carpeta hacia otra carpeta";
                        return false;
                    }


                    var sourceFolder = DocumentService.GetFolder(source.Id);

                    if (sourceFolder.IsClosed)
                    {
                        msjValidate = $"No se puede mover una carpeta cerrada, codigo {sourceFolder.Code}";
                        return false;
                    }

                    if (sourceFolder.IsArchived)
                    {
                        msjValidate = $"No se puede mover una carpeta archivada, codigo {sourceFolder.Code}";
                        return false;
                    }

                    var destinyFolder = DocumentService.GetFolder(destiny.Id);

                    if (destinyFolder.IsClosed)
                    {
                        msjValidate = $"No se puede mover hacia una carpeta cerrada, codigo {destinyFolder.Code}";
                        return false;
                    }

                    if (destinyFolder.IsArchived)
                    {
                        msjValidate = $"No se puede mover hacia una carpeta archivada, codigo {destinyFolder.Code}";
                        return false;
                    }

                    break;
                case "casefolder":

                    if (entityNameDestiny.ToString().ToLower() == "document")
                    {
                        msjValidate = "No se puede mover un expediente hacia un documento";
                        return false;
                    }


                    var sourceCaseFolder = DocumentService.GetCaseFolder(source.Id);

                    if (sourceCaseFolder.IsClosed)
                    {
                        msjValidate = $"No se puede mover un expediente cerrado, codigo {sourceCaseFolder.Code}";
                        return false;
                    }

                    if (sourceCaseFolder.IsArchived)
                    {
                        msjValidate = $"No se puede mover un expediente cerrrado, codigo {sourceCaseFolder.Code}";
                        return false;
                    }


                    switch (entityNameDestiny.ToString().ToLower())
                    {
                        case "folder":
                            var folderDestiny = DocumentService.GetFolder(destiny.Id);

                            if (folderDestiny.IsClosed)
                            {
                                msjValidate = $"No se puede mover una carpeta cerrada, codigo {folderDestiny.Code}";
                                return false;
                            }

                            if (folderDestiny.IsArchived)
                            {
                                msjValidate = $"No se puede mover una carpeta archivada, codigo {folderDestiny.Code}";
                                return false;
                            }

                            break;
                        case "casefolder":

                            var destinyCaseFolder = DocumentService.GetCaseFolder(destiny.Id);

                            if (destinyCaseFolder.IsClosed)
                            {
                                msjValidate = $"No se puede mover una carpeta cerrada, codigo {destinyCaseFolder.Code}";
                                return false;
                            }

                            if (destinyCaseFolder.IsArchived)
                            {
                                msjValidate = $"No se puede mover una carpeta archivada, codigo {destinyCaseFolder.Code}";
                                return false;
                            }
                            break;
                    }


                    //ValidacionEntityType

                    if (!model.RecalculateValueInitial)
                    {
                        if (string.IsNullOrEmpty(model.EntityType))
                        {
                            msjValidate = "Es necesario indicar la serie documental";
                            return false;
                        }
                        else
                        {
                            cfType = DocumentService.GetCaseFolderType(model.EntityType);
                            if (cfType == null)
                            {
                                msjValidate = $"El codigo proporcionado {model.EntityType} no corresponde a una serie documental";
                                return false;
                            }

                        }
                    }
                    else
                    {
                        if (entityNameDestiny.ToString().ToLower() == "folder")
                        {
                            cfType = DocumentService.GetCaseFolderType(model.Destiny);
                            if (cfType == null)
                            {
                                msjValidate = $"El codigo proporcionado {model.Destiny} no corresponde a una serie documental";
                                return false;
                            }
                            else
                            {
                                if (cfType == null)
                                {
                                    if (string.IsNullOrEmpty(model.EntityType))
                                    {
                                        msjValidate = "Es necesario indicar la serie documental";
                                        return false;
                                    }
                                    else
                                    {
                                        cfType = DocumentService.GetCaseFolderType(model.EntityType);
                                        if (cfType == null)
                                        {
                                            msjValidate = $"El codigo proporcionado {model.EntityType} no corresponde a una serie documental";
                                            return false;
                                        }
                                    }
                                }
                               
                                
                            }
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(model.EntityType))
                            {
                                msjValidate = "Es necesario indicar la serie documental";
                                return false;
                            }
                            else
                            {
                                cfType = DocumentService.GetCaseFolderType(model.EntityType);
                                if (cfType == null)
                                {
                                    msjValidate = $"El codigo proporcionado {model.EntityType} no corresponde a una serie documental";
                                    return false;
                                }
                            }

                        }
                    }
                  
                    break;
                case "document":
                    if (entityNameDestiny.ToString().ToLower() == "document")
                    {
                        msjValidate = "No se puede mover un documento hacia un documento";
                        return false;
                    }

                    var sourceDocument = DocumentService.GetDocument(source.Id);

                    if (sourceDocument.WorkflowState == "Published" || sourceDocument.WorkflowState == "Rejected")
                    {
                        msjValidate = "No se puede mover un documento con estado publicado o rechazado";
                        return false;
                    }

                    switch (entityNameDestiny.ToString().ToLower())
                    {
                        case "folder":
                            var folderParent = DocumentService.GetFolder(destiny.Id);

                            if (folderParent.IsClosed)
                            {
                                msjValidate = $"No se puede mover una carpeta cerrada, codigo {folderParent.Code}";
                                return false;
                            }

                            if (folderParent.IsArchived)
                            {
                                msjValidate = $"No se puede mover una carpeta archivada, codigo {folderParent.Code}";
                                return false;
                            }

                            break;
                        case "casefolder":

                            var caseFolderParent = DocumentService.GetCaseFolder(destiny.Id);

                            if (caseFolderParent.IsClosed)
                            {
                                msjValidate = $"No se puede mover una carpeta cerrada, codigo {caseFolderParent.Code}";
                                return false;
                            }

                            if (caseFolderParent.IsArchived)
                            {
                                msjValidate = $"No se puede mover una carpeta archivada, codigo {caseFolderParent.Code}";
                                return false;
                            }
                            break;
                    }

                    if (!string.IsNullOrEmpty(model.EntityType))
                    {
                        DocumentType docType = DocumentService.GetDocumentType(model.EntityType);
                        if (docType == null)
                        {
                            msjValidate = $"El codigo proporcionado {model.EntityType} no corresponde a un tipo documental";
                            return false;
                        }

                    }

                    break;
                default:
                    msjValidate = "El entidad origen no corresponde a un folder, casefolder o documento";
                    return false;

            }

            return validate;
        }

        private object GetPropertyValue(PropertyInfo[] properties, object item, string propertyName)
        {
            var property = properties.FirstOrDefault(x => x.Name == propertyName);

            if (property != null)
            {
                return property.GetValue(item, null);
            }

            return null;
        }

        [RequiresPermission("View")]
        public virtual ActionResult ExportHistoryToPdf(string id)
        {
            if (id.IsGuid())
            {
                var trdVersion = TrdVersionService.GetTrdVersion(new Guid(id));

                if (trdVersion != null)
                {
                    return new PdfStaticContentGenerator(AuditService, contentService, trdVersion, this);
                }
            }

            return RedirectToAction("Show", "TrdVersions", new { Id = id, area = "Trd" });
        }


        public void AssingSchemas(StaticContent item, IEnumerable<Schema> oldSchemas, IEnumerable<Schema> newSchemas, TrdVersion trdVersion, StaticContent oldParent, string entityNameDestiny)
        {
            var uniqueItems = new List<Schema>();
            var schemaRepository = ServiceLocator.Current.GetInstance<IRepository<Schema>>();
            TextWriter writer = new StringWriter();

            var helper =
                new HtmlHelper(
                    new ViewContext(this.ControllerContext,
                                    new WebFormView(this.ControllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());


            foreach (var old in oldSchemas)
            {
                if (!newSchemas.Contains(old))
                {
                    uniqueItems.Add(old);
                }
            }

            var propertiesSource = item.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var entity = GetPropertyValue(propertiesSource, item, "EntityDiscriminator").ToString();
            string codeSchema = string.Format("{0}.Trd.Schema.{1}", entity.ToLower() == "document" ? "Doc" : entity.ToLower() == "casefolder" ? "Exp" : "Fol", trdVersion.VersionLabel);
            Schema schemaTrd = CustomFieldService.FindAllSchemas().Where(x => x.Code == codeSchema).FirstOrDefault();
            // Expresión regular para encontrar un GUID
            string pattern = @"\b([a-f0-9]{8}-[a-f0-9]{4}-[a-f0-9]{4}-[a-f0-9]{4}-[a-f0-9]{12})\b";

            if (schemaTrd == null)
            {
                if (uniqueItems.Any())
                {
                    var section = new Schema
                    {
                        Code = string.Format("{0}.Trd.Schema.{1}", entity.ToLower() == "document" ? "Doc" : entity.ToLower() == "casefolder" ? "Exp" : "Fol", trdVersion.VersionLabel),
                        Name = new CultureString("es", $"TRD Metadatos [{trdVersion.VersionLabel}]"),
                        Entity = entity,
                        Position = 100,
                        NumbersColumns = "1"
                    };

                    schemaRepository.SaveOrUpdate(section);
         
                    switch (entity.ToLower())
                    {
                        case "casefolder":
                            var cf = item as CaseFolder;
                            if (cf.Schemas.Where(x => x.Code == codeSchema).FirstOrDefault() == null)
                            {
                                cf.Schemas.Add(section);
                            }

                            foreach (var sc in uniqueItems)
                            {
                                foreach (var field in sc.Fields)
                                {
                                    string valueMetadataMirror = string.Empty;
                                    var fieldCopy = CustomFieldService.GetField($"{field.Code}.{trdVersion.VersionLabel}");
                                    if (fieldCopy == null)
                                    {
                                        if (field.Type.ToString().ToLower() == "mirrorfield")
                                        {
                                            fieldCopy = (Field)Activator.CreateInstance(FieldProvider.GetFieldType("String"));
                                            fieldCopy = CreateCloneMirrorField(fieldCopy, field, trdVersion);
                                        }
                                        else
                                        {
                                            fieldCopy = field.Clone() as Field;
                                            fieldCopy.Name = new CultureString(CultureInfo.CurrentUICulture.Name, $"[{fieldCopy.Schema.Name.SingleString}] -> {fieldCopy.Name.SingleString}");
                                            fieldCopy.Code = $"{fieldCopy.Code}.{trdVersion.VersionLabel}";

                                        }

                                        fieldCopy.Schema = section;
                                        fieldCopy.Featured = false;
                                        fieldCopy.Compulsory = false;
                                        fieldCopy.Compressible = false;


                                        foreach (var roles in field.ViewRoles)
                                        {
                                            if (roles == null) continue;
                                            fieldCopy.ViewRoles.Add(roles);

                                        }

                                        CustomFieldService.SaveField(fieldCopy);
                                    }

                                    FieldValue fv = cf.GetFieldValue(field.Code);
                                    if (field.Type.ToString().ToLower() == "mirrorfield")
                                    {
                                        var old = entityNameDestiny == "casefolder" ? oldParent as CaseFolder : oldParent as Folder;
                                        if (fv != null)
                                        {
                                            var value = fv.Field.ViewValue(helper, fv?.RawValue, cf);

                                            if (value == MvcHtmlString.Empty)
                                            {
                                                CaseFolder copyCf = cf.Clone() as CaseFolder;
                                                copyCf.Parent = old;
                                                value = fv.Field.ViewValue(helper, fv?.RawValue, copyCf);
                                            }

                                            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                                            Match match = regex.Match(value != MvcHtmlString.Empty ? value.ToString() : string.Empty);

                                            // Verificar si se encontró un GUID
                                            if (match.Success)
                                            {
                                                valueMetadataMirror = match.Value;
                                            }
                                            else
                                            {
                                                valueMetadataMirror = value != MvcHtmlString.Empty ? Regex.Replace(value.ToString(), "<.*?>", string.Empty) : string.Empty;
                                            }
                                        }
                                    }
                                    cf.FieldValues.Add(new FieldValue { Field = fieldCopy, Value = !string.IsNullOrEmpty(valueMetadataMirror) ? valueMetadataMirror : fv?.RawValue });
                                }
                            }

                            break;

                        case "folder":
                            var fol = item as Folder;
                            if (fol.Schemas.Where(x => x.Code == codeSchema).FirstOrDefault() == null)
                            {
                                fol.Schemas.Add(section);
                            }

                            foreach (var sc in uniqueItems)
                            {
                                foreach (var field in sc.Fields)
                                {
                                    string valueMetadataMirror = string.Empty;
                                    var fieldCopy = CustomFieldService.GetField($"{field.Code}.{trdVersion.VersionLabel}");
                                    if (fieldCopy == null)
                                    {
                                        if (field.Type.ToString().ToLower() == "mirrorfield")
                                        {
                                            fieldCopy = (Field)Activator.CreateInstance(FieldProvider.GetFieldType("String"));
                                            fieldCopy = CreateCloneMirrorField(fieldCopy, field, trdVersion);
                                        }
                                        else
                                        {
                                            fieldCopy = field.Clone() as Field;
                                            fieldCopy.Name = new CultureString(CultureInfo.CurrentUICulture.Name, $"[{fieldCopy.Schema.Name.SingleString}] -> {fieldCopy.Name.SingleString}");
                                            fieldCopy.Code = $"{fieldCopy.Code}.{trdVersion.VersionLabel}";

                                        }

                                        fieldCopy.Schema = section;
                                        fieldCopy.Featured = false;
                                        fieldCopy.Compulsory = false;
                                        fieldCopy.Compressible = false;


                                        foreach (var roles in field.ViewRoles)
                                        {
                                            if (roles == null) continue;
                                            fieldCopy.ViewRoles.Add(roles);

                                        }

                                        CustomFieldService.SaveField(fieldCopy);
                                    }

                                    FieldValue fv = fol.GetFieldValue(field.Code);
                                    if (field.Type.ToString().ToLower() == "mirrorfield")
                                    {
                                        var old = entityNameDestiny == "casefolder" ? oldParent as CaseFolder : oldParent as Folder;
                                        if (fv != null)
                                        {
                                            var value = fv.Field.ViewValue(helper, fv?.RawValue, fol);

                                            if (value == MvcHtmlString.Empty)
                                            {
                                                Folder copyFol = fol.Clone() as Folder;
                                                copyFol.Parent = old;
                                                value = fv.Field.ViewValue(helper, fv?.RawValue, copyFol);
                                            }

                                            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                                            Match match = regex.Match(value != MvcHtmlString.Empty ? value.ToString() : string.Empty);

                                            // Verificar si se encontró un GUID
                                            if (match.Success)
                                            {
                                                valueMetadataMirror = match.Value;
                                            }
                                            else
                                            {
                                                valueMetadataMirror = value != MvcHtmlString.Empty ? Regex.Replace(value.ToString(), "<.*?>", string.Empty) : string.Empty;
                                            }
                                        }
                                    }

                                    fol.FieldValues.Add(new FieldValue { Field = fieldCopy, Value = !string.IsNullOrEmpty(valueMetadataMirror) ? valueMetadataMirror : fv?.RawValue });
                                }
                            }
                            break;

                        case "document":
                            var doc = item as Domain.Document;
                            if (doc.Schemas.Where(x => x.Code == codeSchema).FirstOrDefault() == null)
                            {
                                doc.Schemas.Add(section);
                            }
                            foreach (var sc in uniqueItems)
                            {
                                foreach (var field in sc.Fields)
                                {
                                    string valueMetadataMirror = string.Empty;
                                    var fieldCopy = CustomFieldService.GetField($"{field.Code}.{trdVersion.VersionLabel}");
                                    if (fieldCopy == null)
                                    {
                                        if (field.Type.ToString().ToLower() == "mirrorfield")
                                        {
                                            fieldCopy = (Field)Activator.CreateInstance(FieldProvider.GetFieldType("String"));
                                            fieldCopy = CreateCloneMirrorField(fieldCopy, field, trdVersion);
                                        }
                                        else
                                        {
                                            fieldCopy = field.Clone() as Field;
                                            fieldCopy.Name = new CultureString(CultureInfo.CurrentUICulture.Name, $"[{fieldCopy.Schema.Name.SingleString}] -> {fieldCopy.Name.SingleString}");
                                            fieldCopy.Code = $"{fieldCopy.Code}.{trdVersion.VersionLabel}";

                                        }

                                        fieldCopy.Schema = section;
                                        fieldCopy.Featured = false;
                                        fieldCopy.Compulsory = false;
                                        fieldCopy.Compressible = false;


                                        foreach (var roles in field.ViewRoles)
                                        {
                                            if (roles == null) continue;
                                            fieldCopy.ViewRoles.Add(roles);

                                        }

                                        CustomFieldService.SaveField(fieldCopy);

                                    }

                                    FieldValue fv = doc.GetFieldValue(field.Code);
                                    if (field.Type.ToString().ToLower() == "mirrorfield")
                                    {
                                        var old = entityNameDestiny == "casefolder" ? oldParent as CaseFolder : oldParent as Folder;
                                        if (fv != null)
                                        {
                                            var value = fv.Field.ViewValue(helper, fv?.RawValue, doc);

                                            if (value == MvcHtmlString.Empty)
                                            {
                                                Document copyDoc = doc.Clone() as Document;
                                                copyDoc.Parent = old;
                                                value = fv.Field.ViewValue(helper, fv?.RawValue, copyDoc);
                                            }

                                            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                                            Match match = regex.Match(value != null ? value.ToString() : string.Empty);

                                            // Verificar si se encontró un GUID
                                            if (match.Success)
                                            {
                                                valueMetadataMirror = match.Value;
                                            }
                                            else
                                            {
                                                valueMetadataMirror = value != MvcHtmlString.Empty ? Regex.Replace(value.ToString(), "<.*?>", string.Empty) : string.Empty;
                                            }
                                        }
                                    }

                                    doc.FieldValues.Add(new FieldValue { Field = fieldCopy, Value = !string.IsNullOrEmpty(valueMetadataMirror) ? valueMetadataMirror : fv?.RawValue });
                                }
                            }

                            break;
                    }
                }
            }
            else
            {
                if (uniqueItems.Any())
                {
                    switch (entity.ToLower())
                    {
                        case "casefolder":
                            var cf = item as CaseFolder;

                            if (cf.Schemas.Where(x => x.Code == codeSchema).FirstOrDefault() == null)
                            {
                                cf.Schemas.Add(schemaTrd);
                            }
                    
                            foreach (var sc in uniqueItems)
                            {
                                foreach (var field in sc.Fields)
                                {
                                    string valueMetadataMirror = string.Empty;
                                    var fieldCopy = CustomFieldService.GetField($"{field.Code}.{trdVersion.VersionLabel}");
                                    if (fieldCopy == null)
                                    {
                                        if (field.Type.ToString().ToLower() == "mirrorfield")
                                        {
                                            fieldCopy = (Field)Activator.CreateInstance(FieldProvider.GetFieldType("String"));
                                            fieldCopy = CreateCloneMirrorField(fieldCopy, field, trdVersion);
                                        }
                                        else
                                        {
                                            fieldCopy = field.Clone() as Field;
                                            fieldCopy.Name = new CultureString(CultureInfo.CurrentUICulture.Name, $"[{fieldCopy.Schema.Name.SingleString}] -> {fieldCopy.Name.SingleString}");
                                            fieldCopy.Code = $"{fieldCopy.Code}.{trdVersion.VersionLabel}";

                                        }

                                        fieldCopy.Schema = schemaTrd;
                                        fieldCopy.Featured = false;
                                        fieldCopy.Compulsory = false;
                                        fieldCopy.Compressible = false;


                                        foreach (var roles in field.ViewRoles)
                                        {
                                            if (roles == null) continue;
                                            fieldCopy.ViewRoles.Add(roles);

                                        }

                                        CustomFieldService.SaveField(fieldCopy);
                                    }

                                    FieldValue fv = cf.GetFieldValue(field.Code);
                                    if (field.Type.ToString().ToLower() == "mirrorfield")
                                    {
                                        var old = entityNameDestiny == "casefolder" ? oldParent as CaseFolder : oldParent as Folder;
                                        if (fv != null)
                                        {
                                            var value = fv.Field.ViewValue(helper, fv?.RawValue, cf);

                                            if (value == MvcHtmlString.Empty)
                                            {
                                                CaseFolder copyCf = cf.Clone() as CaseFolder;
                                                copyCf.Parent = old;
                                                value = fv.Field.ViewValue(helper, fv?.RawValue, copyCf);
                                            }

                                            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                                            Match match = regex.Match(value != MvcHtmlString.Empty ? value.ToString() : string.Empty);

                                            // Verificar si se encontró un GUID
                                            if (match.Success)
                                            {
                                                valueMetadataMirror = match.Value;
                                            }
                                            else
                                            {
                                                valueMetadataMirror = value != MvcHtmlString.Empty ? Regex.Replace(value.ToString(), "<.*?>", string.Empty) : string.Empty;
                                            }
                                        }
                                    }

                                    cf.FieldValues.Add(new FieldValue { Field = fieldCopy, Value = !string.IsNullOrEmpty(valueMetadataMirror) ? valueMetadataMirror : fv?.RawValue });
                                }
                            }

                            break;

                        case "folder":
                            var fol = item as Folder;

                            if (fol.Schemas.Where(x => x.Code == codeSchema).FirstOrDefault() == null)
                            {
                                fol.Schemas.Add(schemaTrd);
                            }

                            foreach (var sc in uniqueItems)
                            {
                                foreach (var field in sc.Fields)
                                {
                                    string valueMetadataMirror = string.Empty;
                                    var fieldCopy = CustomFieldService.GetField($"{field.Code}.{trdVersion.VersionLabel}");
                                    if (fieldCopy == null)
                                    {
                                        if (field.Type.ToString().ToLower() == "mirrorfield")
                                        {
                                            fieldCopy = (Field)Activator.CreateInstance(FieldProvider.GetFieldType("String"));
                                            fieldCopy = CreateCloneMirrorField(fieldCopy, field, trdVersion);
                                        }
                                        else
                                        {
                                            fieldCopy = field.Clone() as Field;
                                            fieldCopy.Name = new CultureString(CultureInfo.CurrentUICulture.Name, $"[{fieldCopy.Schema.Name.SingleString}] -> {fieldCopy.Name.SingleString}");
                                            fieldCopy.Code = $"{fieldCopy.Code}.{trdVersion.VersionLabel}";

                                        }

                                        fieldCopy.Schema = schemaTrd;
                                        fieldCopy.Featured = false;
                                        fieldCopy.Compulsory = false;
                                        fieldCopy.Compressible = false;


                                        foreach (var roles in field.ViewRoles)
                                        {
                                            if (roles == null) continue;
                                            fieldCopy.ViewRoles.Add(roles);

                                        }

                                        CustomFieldService.SaveField(fieldCopy);
                                    }

                                    FieldValue fv = fol.GetFieldValue(field.Code);
                                    if (field.Type.ToString().ToLower() == "mirrorfield")
                                    {
                                        var old = entityNameDestiny == "casefolder" ? oldParent as CaseFolder : oldParent as Folder;
                                        if (fv != null)
                                        {
                                            var value = fv.Field.ViewValue(helper, fv?.RawValue, fol);

                                            if (value == MvcHtmlString.Empty)
                                            {
                                                Folder copyFol = fol.Clone() as Folder;
                                                copyFol.Parent = old;
                                                value = fv.Field.ViewValue(helper, fv?.RawValue, copyFol);
                                            }

                                            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                                            Match match = regex.Match(value != MvcHtmlString.Empty ? value.ToString() : string.Empty);

                                            // Verificar si se encontró un GUID
                                            if (match.Success)
                                            {
                                                valueMetadataMirror = match.Value;
                                            }
                                            else
                                            {
                                                valueMetadataMirror = value != MvcHtmlString.Empty ? Regex.Replace(value.ToString(), "<.*?>", string.Empty) : string.Empty;
                                            }
                                        }
                                    }
                                    fol.FieldValues.Add(new FieldValue { Field = fieldCopy, Value = !string.IsNullOrEmpty(valueMetadataMirror) ? valueMetadataMirror : fv?.RawValue });
                                }
                            }

                            break;

                        case "document":
                            var doc = item as Domain.Document;

                            if (doc.Schemas.Where(x => x.Code == codeSchema).FirstOrDefault() == null)
                            {
                                doc.Schemas.Add(schemaTrd);
                            }

                            foreach (var sc in uniqueItems)
                            {
                                foreach (var field in sc.Fields)
                                {
                                    string valueMetadataMirror = string.Empty;
                                    var fieldCopy = CustomFieldService.GetField($"{field.Code}.{trdVersion.VersionLabel}");
                                    if (fieldCopy == null)
                                    {
                                        if (field.Type.ToString().ToLower() == "mirrorfield")
                                        {
                                            fieldCopy = (Field)Activator.CreateInstance(FieldProvider.GetFieldType("String"));
                                            fieldCopy = CreateCloneMirrorField(fieldCopy, field, trdVersion);
                                        }
                                        else
                                        {
                                            fieldCopy = field.Clone() as Field;
                                            fieldCopy.Name = new CultureString(CultureInfo.CurrentUICulture.Name, $"[{fieldCopy.Schema.Name.SingleString}] -> {fieldCopy.Name.SingleString}");
                                            fieldCopy.Code = $"{fieldCopy.Code}.{trdVersion.VersionLabel}";

                                        }

                                        fieldCopy.Schema = schemaTrd;
                                        fieldCopy.Featured = false;
                                        fieldCopy.Compulsory = false;
                                        fieldCopy.Compressible = false;


                                        foreach (var roles in field.ViewRoles)
                                        {
                                            if (roles == null) continue;
                                            fieldCopy.ViewRoles.Add(roles);

                                        }

                                        CustomFieldService.SaveField(fieldCopy);
                                    }

                                    FieldValue fv = doc.GetFieldValue(field.Code);
                                    if (field.Type.ToString().ToLower() == "mirrorfield")
                                    {
                                        var old = entityNameDestiny == "casefolder" ? oldParent as CaseFolder : oldParent as Folder;
                                        if (fv != null)
                                        {
                                            var value = fv.Field.ViewValue(helper, fv?.RawValue, doc);

                                            if (value == MvcHtmlString.Empty)
                                            {
                                                Document copyDoc = doc.Clone() as Document;
                                                copyDoc.Parent = old;
                                                value = fv.Field.ViewValue(helper, fv?.RawValue, copyDoc);
                                            }

                                            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                                            Match match = regex.Match(value != MvcHtmlString.Empty ? value.ToString() : string.Empty);

                                            // Verificar si se encontró un GUID
                                            if (match.Success)
                                            {
                                                valueMetadataMirror = match.Value;
                                            }
                                            else
                                            {
                                                valueMetadataMirror = value != MvcHtmlString.Empty ? Regex.Replace(value.ToString(), "<.*?>", string.Empty) : string.Empty;
                                            }
                                        }
                                    }
                                    doc.FieldValues.Add(new FieldValue { Field = fieldCopy, Value = !string.IsNullOrEmpty(valueMetadataMirror) ? valueMetadataMirror : fv?.RawValue });
                                }
                            }
                            break;
                    }
                }
            }

        }

        public Field CreateCloneMirrorField(Field copy, Field source, TrdVersion trdVersion)
        {
            copy.Name = new CultureString(CultureInfo.CurrentUICulture.Name, $"[{source.Schema.Name.SingleString}] -> {source.Name.SingleString}");
            copy.Code = $"{source.Code}.{trdVersion.VersionLabel}";
            copy.DefaultValue = source.DefaultValue;
            copy.Description = source.Description;
            copy.MasterList = source.MasterList;
            copy.MaxValue = source.MaxValue;
            copy.MinValue = source.MinValue;
            copy.ShowChildLists = source.ShowChildLists;

            return copy;
        }

        public string ChangeDocumentType(Document document, DocumentType documentType)
        {
            var errores = "";
            try
            {
                var allDocumentVersions = documentService.GetAllDocumentVersions(document.Code);
                var result = new ChangeEntityTypeResult { IsSuccess = true };


                foreach (var doc in allDocumentVersions)
                {
                    doc.EntityType = documentType;
                    var oldDocumentTypeName = doc.EntityType.Name;
                    var isAnotherWorkflow = documentType.AssociatedWorkflowId != doc.WorkflowId;

                    if (DocumentSettings.Current.HasRecords)
                    {
                        // Marcamos un documento como record si el tipo acepta records y el documento tiene anexo
                        if (documentType.Record && doc.MainFile != null)
                        {
                            documentService.DocumentToRecord(doc);
                        }

                        //Si el nuevo tipo no acepta records y el documento es un record, se tiene q convertir el record a documentos
                        if (!documentType.Record && doc.IsRecord)
                        {
                            documentService.RecordToDocument(doc);
                        }
                    }

                    var existState = WorkflowService.GetAllStates(documentType.AssociatedWorkflow).Any(x => x.StateName == doc.WorkflowState);

                    // Si el workflow del nuevo tipo es diferente, ejecutamos acciones
                    if (isAnotherWorkflow && !existState)
                    {
                        var initialState = WorkflowService.GetAllPossibleInitialStates(doc).FirstOrDefault();

                        if (initialState != null)
                        {
                            doc.WorkflowState = initialState.StateName;
                        }

                        var context = new WorkflowContextBase(doc.WorkflowState, string.Empty, HttpContext.User)
                        {
                            Comments = new CultureString("es-ES", "Nuevo workflow"),
                            Content = doc
                        };

                        var contextResult = WorkflowService.OnCreateItemWithWorkflow(doc, context);

                        if (contextResult.IsExceptionThrown)
                        {
                            result.IsSuccess = false;
                            result.Message = string.Format("{0} V. {1}: Ha habido un error al ejecutar alguna acción o guarda del worklfow al cambiar el tipo: {2}",
                                    doc.Code, doc.VersionLabel, contextResult.Exception);

                            errores += result.Message + " - ";
                        }

                        if (contextResult.IsSuccess && !string.IsNullOrEmpty(contextResult.Message))
                        {
                            result.IsSuccess = true;
                            result.Message = contextResult.Message;
                        }
                    }

                    Thread.Sleep(3000);
                    doc.DateModified = DateTime.Now.ToUniversalTime();
                    documentService.SaveDocument(doc, false, false);

                    if (result.IsSuccess)
                    {
                        var userName = HttpContext != null ? HttpContext.User.Identity.Name : string.Empty;

                        if (isAnotherWorkflow)
                        {
                            // borramos logs del workflow
                            foreach (var log in workflowService.FindWorkflowLogs(document))
                            {
                                if (log.CurrentState != doc.WorkflowState)
                                    workflowService.DeleteWorkflowLog(log);
                            }
                        }

                        //// Guardamos manualmente el log de auditoría
                        //var eventLog = new Core.Application.EventLog
                        //{
                        //    Action = EventAction.Update,
                        //    Date = DateTime.Now.ToUniversalTime(),
                        //    Ip = System.Web.Hosting.HostingEnvironment.IsHosted && HttpContext != null ? HttpContext.Request.UserHostAddress : "127.0.0.1",
                        //    Target = doc.GetType().FullName,
                        //    TargetName = doc.Name,
                        //    TargetId = doc.Id,
                        //    Module = "document",
                        //    UserName = userName,
                        //    Description = string.Empty,
                        //    Parameters = new XmlData(string.Format("<data><item><name>DocumentType</name><type>Adapting.Document.Domain.DocumentType</type><value>{0}</value><oldValue>{1}</oldValue></item></data>",
                        //                doc.EntityType.Name.SingleString, oldDocumentTypeName.SingleString))
                        //};

                        //documentService.SaveEventLog(eventLog);
                    }
                }
                //Si el documento está en un hueco, sacarlo porque ahora los tipos no coincidirán.
                var cf = document.Parent as CaseFolder;
                if (cf != null)
                {
                    var holder = DocumentService.GetCaseFolderHolderByDocumentAndCaseFolder(document, cf);
                    if (holder != null && !holder.CaseFolderElement.DocumentType.Equals(document.EntityType))
                    {
                        cf.CaseFolderHolders.Remove(holder);
                        documentService.SaveCaseFolder(cf, false);
                        documentService.DeleteCaseFolderHolder(holder);
                    }
                }
            }
            catch (Exception e)
            {
                return $"Message ---\n{e.Message}</br>" +
                                    $"\nStackTrace ---\n{e.StackTrace}";
            }

            return errores;
        }

        private static IEnumerable<Schema> GetAllSchemasType(EntityTypeBase type)
        {
            var schemaList = new List<Schema>();

            if (type != null)
            {
                var propInfo = type.GetType().GetProperty("Parent");

                if (propInfo != null)
                {
                    var parent = propInfo.GetValue(type, null);
                    if (parent != null)
                    {
                        schemaList.AddRange(GetAllSchemasType((EntityTypeBase)parent));
                    }
                }

                schemaList.AddRange(type.Schemas);
            }

            return schemaList.OrderBy(x => x.Position);
        }

        private static HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }

        [RequiresPermission("View")]
        public JsonResult CompareXmlTrd(string xmlCurrent, string xmlCompare)
        {
            try
            {
                if (string.IsNullOrEmpty(xmlCompare))
                    return Json(new { success = false, message = "Debe seleccionar una versión" });
                if (string.IsNullOrEmpty(xmlCurrent))
                    return Json(new { success = false, message = "El valor no puede ser nulo: ID-TRD" });

                var messages = new List<string>();
                Guid idCurrent = Guid.Parse(xmlCurrent);
                Guid idTrdSelect = Guid.Parse(xmlCompare);

                var trdversion = TrdVersionService.GetTrdVersion(idCurrent);
                var trdVersionSelect = TrdVersionService.GetTrdVersion(idTrdSelect);
                var trdVersionLabel = trdVersionSelect.VersionLabel;

                string xmlSelect = GetXmlById(xmlCompare);
                XmlSerializer serializer = new XmlSerializer(typeof(Root));
                Root root;

                using (StringReader reader = new StringReader(xmlSelect))
                {
                    root = (Root)serializer.Deserialize(reader);
                }

                if (trdversion != null)
                {
                    var trds = TrdService.FindAllTrdByTrdVersion(idCurrent);
                    var trdsSelect = TrdService.FindAllTrdByTrdVersion(idTrdSelect);
                    // Get a set of all codes in the entity list from the deserialized XML
                    var entityCodes = new HashSet<string>(trds.Select(e => e.Code));
                    var entityNew = new HashSet<string>(trdsSelect.Select(e => e.Code));
                    foreach (var entity in root.Entities.EntityList)
                    {
                        // Check if the current entity exists in trds
                        Trd currentEntity = trds.FirstOrDefault(e => e.Code == entity.Code);
                        if (currentEntity != null)
                        {
                            // Compare attributes if the entity is found
                            CompareAttributes(entity, currentEntity, messages, trdVersionLabel);
                        }
                        else
                        {
                            // Check for similar entities or notify that the entity is missing
                            var similarEntity = trds.FirstOrDefault(e =>
                                e.Name == entity.Name && e.Parent.ToString() == entity.Parent && e.EntityTypeRef.ToString() == entity.Type);

                            if (similarEntity != null)
                            {
                                messages.Add($"Se encontró una entidad similar pero con diferente código.");
                                CompareAttributes(entity, similarEntity, messages, trdVersionLabel);
                            }
                           
                        }
                    }

                    foreach (var Entity in trds)
                    {
                        if (!entityNew.Contains(Entity.Code))
                        {
                            if (Entity.Parent != null)
                            {

                                messages.Add($"<strong>TRD-Actual:</strong> {Entity.EntityTypeRef.Code} --> No existe en la trd seleccionada");
                                messages.Add($"TRD-Actual: {Entity.Code} --> No existe en la trd seleccionada");
                                messages.Add($"TRD-Actual: {Entity.Name} --> No existe en la trd seleccionada");
                                messages.Add($"TRD-Actual: {Entity.Parent.Code} --> No existe en la trd seleccionada");

                            }
                            else
                            {
                                messages.Add($"<strong>TRD-Actual:</strong> {Entity.EntityTypeRef.Code} --> No existe en la trd seleccionada");
                                messages.Add($"TRD-Actual: {Entity.Code} --> No existe en la trd seleccionada");
                                messages.Add($"TRD-Actual: {Entity.Name} --> No existe en la trd seleccionada");


                            }
                        }
                    }

                    // Find all entities in trds that aren't in the XML entity list
                    foreach (var selectEntity in trdsSelect)
                    {
                        if (!entityCodes.Contains(selectEntity.Code))
                        {
                            if (selectEntity.Parent != null)
                            {

                                messages.Add($"<strong>TRD-Actual:</strong> No existe en la trd actual -> {selectEntity.EntityTypeRef.Code}");
                                messages.Add($"TRD-Actual: No existe en la trd actual -> {selectEntity.Code}");
                                messages.Add($"TRD-Actual: No existe en la trd actual -> {selectEntity.Name}");
                                messages.Add($"TRD-Actual: No existe en la trd actual -> {selectEntity.Parent.Code}");
                            }
                            else
                            {
                                messages.Add($"<strong>TRD-Actual:</strong> No existe en la trd actual -> {selectEntity.EntityTypeRef.Code}");
                                messages.Add($"TRD-Actual: No existe en la trd actual -> {selectEntity.Code}");
                                messages.Add($"TRD-Actual: No existe en la trd actual -> {selectEntity.Name}");
                            }

                        }
                    }
                }

                return Json(new { success = true, result = messages });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ocurrió un error: " + ex.Message });
            }
        }
        // Método para obtener el XML en base al ID (simulación)
        private string GetXmlById(string xmlId)
        {
            // Aquí deberías obtener el XML desde la base de datos o alguna fuente según el ID
            Guid id = Guid.Parse(xmlId);
            var trdVersion = TrdVersionService.GetTrdVersion(id);
            if (trdVersion.XmlTrd != null)
            {
                return trdVersion.XmlTrd;
            }
            return xmlId = $"La Version: {trdVersion.VersionLabel} de trd, no contiene un xml de valores iniciales.";

        }
        static void CompareAttributes(Entity entity, Trd currentEntity, List<string> messages, string trdVersionLabel)
        {
            if (currentEntity.Parent != null && !string.IsNullOrEmpty(entity.Parent))
            {
                if ((currentEntity.EntityTypeRef.Code != entity.Type.ToLower() || currentEntity.Code != entity.Code || currentEntity.Name != entity.Name || currentEntity.Parent.Code != entity.Parent))
                {
                    messages.Add($"<strong>TRD-Actual:</strong> {currentEntity.EntityTypeRef.Code} -> <strong>TRD-Version {trdVersionLabel}:</strong> {entity.Type}");
                    messages.Add($"TRD-Actual: {currentEntity.Code} -> TRD-Version {trdVersionLabel}: {entity.Code}");
                    messages.Add($"TRD-Actual: {currentEntity.Name} -> TRD-Version {trdVersionLabel}: {entity.Name}");
                    messages.Add($"TRD-Actual: {currentEntity.Parent.Code} -> TRD-Version {trdVersionLabel}: {entity.Parent}");
                }
            }
            else
            {

                if (currentEntity.EntityTypeRef.Code != entity.Type.ToLower() || currentEntity.Code != entity.Code || currentEntity.Name != entity.Name)
                {
                    messages.Add($"<strong>TRD-Actual:</strong> {currentEntity.EntityTypeRef.Code} -> <strong>TRD-Version {trdVersionLabel}:</strong> {entity.Type}");
                    messages.Add($"TRD-Actual: {currentEntity.Code} -> TRD-Version {trdVersionLabel}: {entity.Code}");
                    messages.Add($"TRD-Actual: {currentEntity.Name} -> TRD-Version {trdVersionLabel}: {entity.Name}");

                }

            }

        }

        [RequiresPermission("View")]
        public JsonResult CompareXmlValueInitialTrd(string CurrentId, string selectVersion)
        {
            try
            {
                if (string.IsNullOrEmpty(selectVersion)) return Json(new { success = false, message = "Debe selecionar una version" });
                if (string.IsNullOrEmpty(CurrentId)) return Json(new { success = false, message = "el valor no puede ser nulo: ID-TRD" });
                var messages = new List<string>();
                var differencesXml = new List<string>();

                var selectXml = GetXmlValue(selectVersion);
                var xmlinitial = GetXmlValue(CurrentId);
                //string XmlInitialcurrent = HttpUtility.HtmlDecode(xmlinitial);
                TrdValueInitial xmlActual = DeserializeXml(xmlinitial);
                TrdValueInitial xmlEsperado = DeserializeXml(selectXml);
                // sesion casefolders
                foreach (var metadataCurrent in xmlActual.CaseFolder.MetadataList)
                {
                    string entityName = "CaseFolder";
                    var metadataSelect = xmlEsperado.CaseFolder.MetadataList.FirstOrDefault(e => e.Code == metadataCurrent.Code);

                    if (metadataSelect != null)
                    {

                        CompareAtributtes(metadataSelect, metadataCurrent, messages, entityName);


                    }
                    else
                    {
                        messages.Add($"<Strong>Entidad:</Strong> CaseFolder/Metadata code='{metadataCurrent.Code}' Type='{metadataCurrent.Type}' --> No existe en el version Seleccionada");
                        foreach (var typeCode in metadataCurrent.TypeCodes)
                        {
                            messages.Add($"Actual: Type code='{typeCode.Code}' Value='{typeCode.Value}' --> No existe en el version Seleccionada");

                        }
                        if (!string.IsNullOrEmpty(metadataCurrent.LastDefaultValue) && string.IsNullOrEmpty(metadataSelect?.LastDefaultValue))
                        {
                            messages.Add($"Actual: lastDefaultValue Value='{metadataCurrent.LastDefaultValue}' -->  No existe en el version Seleccionada");
                        }

                    }
                }
                foreach (var metadataSelect2 in xmlEsperado.CaseFolder.MetadataList)
                {
                    string entityName = "CaseFolder";
                    var metadataCurrent2 = xmlActual.CaseFolder.MetadataList.FirstOrDefault(e => e.Code == metadataSelect2.Code);
                    if (metadataCurrent2 == null)
                    {

                        diffcompare(metadataSelect2, metadataCurrent2, messages, entityName);

                    }
                }

                //sesion documentos
                foreach (var metadataCurrent in xmlActual.Document.MetadataList)
                {
                    string entityName = "Document";
                    var metadataSelect = xmlEsperado.Document.MetadataList.FirstOrDefault(e => e.Code == metadataCurrent.Code);

                    if (metadataSelect != null)
                    {
                        CompareAtributtes(metadataSelect, metadataCurrent, messages, entityName);
                    }
                    else
                    {
                        messages.Add($"<Strong>Entidad:</Strong> {entityName}/Metadata code='{metadataCurrent.Code}' Type='{metadataCurrent.Type}' --> No existe en el version Seleccionada");
                        foreach (var typeCode in metadataCurrent.TypeCodes)
                        {
                            messages.Add($"Actual: Type code='{typeCode.Code}' Value='{typeCode.Value}' --> No existe en el version Seleccionada");

                        }
                        if (!string.IsNullOrEmpty(metadataCurrent.LastDefaultValue) && string.IsNullOrEmpty(metadataSelect?.LastDefaultValue))
                        {
                            messages.Add($"Actual: lastDefaultValue Value='{metadataCurrent.LastDefaultValue}' --> No existe en el version Seleccionada");
                        }
                    }
                }
                foreach (var metadataSelect2 in xmlEsperado.Document.MetadataList)
                {
                    string entityName = "Documento";
                    var metadataCurrent2 = xmlActual.Document.MetadataList.FirstOrDefault(e => e.Code == metadataSelect2.Code);
                    if (metadataCurrent2 == null)
                    {

                        diffcompare(metadataSelect2, metadataCurrent2, messages, entityName);

                    }
                }

                // sesion folder
                foreach (var metadataCurrent in xmlActual.Folder.MetadataList)
                {
                    string entityName = "Folder";
                    var metadataSelect = xmlEsperado.Folder.MetadataList.FirstOrDefault(e => e.Code == metadataCurrent.Code);

                    if (metadataSelect != null)
                    {
                        CompareAtributtesFolders(metadataSelect, metadataCurrent, messages, entityName);
                    }
                    else
                    {
                        messages.Add($"<Strong>Entidad:</Strong> {entityName}/Metadata code='{metadataCurrent.Code}' Type='{metadataCurrent.Type}' --> No existe en el version Seleccionada");
                        foreach (var typeCode in metadataCurrent.FolderCodes)
                        {
                            messages.Add($"Actual: Type code='{typeCode.Code}' Value='{typeCode.Value}' --> No existe en el version Seleccionada");

                        }
                        if (!string.IsNullOrEmpty(metadataCurrent.LastDefaultValue) && string.IsNullOrEmpty(metadataSelect?.LastDefaultValue))
                        {
                            messages.Add($"Actual: lastDefaultValue Value='{metadataCurrent.LastDefaultValue}'--> No existe en el version Seleccionada");
                        }
                    }
                }
                foreach (var metadataSelect2 in xmlEsperado.Folder.MetadataList)
                {
                    string entityName = "Folder";
                    var metadataCurrent2 = xmlActual.Folder.MetadataList.FirstOrDefault(e => e.Code == metadataSelect2.Code);
                    if (metadataCurrent2 == null)
                    {

                        diffcompare(metadataSelect2, metadataCurrent2, messages, entityName);

                    }
                }

                //sesion service
                foreach (var metadataCurrent in xmlActual.Service.MetadataList)
                {
                    string entityName = "Service";
                    var metadataSelect = xmlEsperado.Service.MetadataList.FirstOrDefault(e => e.Code == metadataCurrent.Code);

                    if (metadataSelect != null)
                    {
                        CompareAtributtes(metadataSelect, metadataCurrent, messages, entityName);
                    }
                    else
                    {
                        messages.Add($"<Strong>Entidad:</Strong> {entityName}/Metadata code='{metadataCurrent.Code}' Type='{metadataCurrent.Type}' --> No existe en el version Seleccionada");
                        foreach (var typeCode in metadataCurrent.TypeCodes)
                        {
                            messages.Add($"Actual: Type code='{typeCode.Code}' Value='{typeCode.Value}' --> No existe en el version Seleccionada");

                        }
                        if (!string.IsNullOrEmpty(metadataCurrent.LastDefaultValue) && string.IsNullOrEmpty(metadataSelect?.LastDefaultValue))
                        {
                            messages.Add($"Actual: lastDefaultValue Value='{metadataCurrent.LastDefaultValue}' --> No existe en el version Seleccionada'");
                        }
                    }
                }
                foreach (var metadataSelect2 in xmlEsperado.Service.MetadataList)
                {
                    string entityName = "Service";
                    var metadataCurrent2 = xmlActual.Service.MetadataList.FirstOrDefault(e => e.Code == metadataSelect2.Code);
                    if (metadataCurrent2 == null)
                    {

                        diffcompare(metadataSelect2, metadataCurrent2, messages, entityName);

                    }
                }
                return Json(new { success = true, result = messages });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Ocurrió un error: " + ex.Message });
            }

        }
        private string GetXmlValue(string xmlId)
        {
            // Aquí deberías obtener el XML desde la base de datos o alguna fuente según el ID
            Guid id = Guid.Parse(xmlId);
            var trdVersion = TrdVersionService.GetTrdVersion(id);
            if (trdVersion.XmlTrdInitialValue != null)
            {
                return trdVersion.XmlTrdInitialValue;
            }
            return xmlId = $"La Version: {trdVersion.VersionLabel} de trd, no contiene un xml de valores iniciales.";
        }
        public static TrdValueInitial DeserializeXml(string xml)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(TrdValueInitial));
            using (StringReader reader = new StringReader(xml))
            {

                return (TrdValueInitial)serializer.Deserialize(reader);
            }
        }

        private void CompareAtributtes(MetadataValueInitial metadataSelect, MetadataValueInitial metadataCurrent, List<string> messages, string entityName)
        {
            string message = ($"<Strong>Entidad:</Strong> {entityName}/Metadata code='{metadataCurrent.Code}' Type='{metadataCurrent.Type}' -->   {entityName}/Metadata code='{metadataSelect.Code}' Type='{metadataSelect.Type}'");
            if (metadataCurrent.Code != metadataSelect.Code || metadataCurrent.Type != metadataSelect.Type)
            {
                messages.Add($"<Strong>Entidad:</Strong> {entityName}/Metadata code='{metadataCurrent.Code}' Type='{metadataCurrent.Type}' -->   {entityName}/Metadata code='{metadataSelect.Code}' Type='{metadataSelect.Type}'");
                // buscamos en los atributos hijos
                foreach (var typeCodeCurrent in metadataCurrent.TypeCodes)
                {
                    var typeSelect = metadataSelect.TypeCodes.FirstOrDefault(e => e.Code == typeCodeCurrent.Code);

                    if (typeCodeCurrent.Code != typeSelect.Code || typeCodeCurrent.Value != typeSelect.Value)
                    {
                        if (!messages.Contains(message))
                        {
                            messages.Add(message);
                        }
                        messages.Add($"Actual: Type code='{typeCodeCurrent.Code}' Value='{typeCodeCurrent.Value}' -->  Type code='{typeSelect.Code}' value='{typeSelect.Value}'");
                    }
                }
                foreach (var typeSelect in metadataSelect.TypeCodes)
                {
                    var typeCodeCurrent = metadataCurrent.TypeCodes.FirstOrDefault(e => e.Code == typeSelect.Code);
                    if (typeCodeCurrent == null)
                    {
                        if (!messages.Contains(message))
                        {
                            messages.Add(message);
                        }
                        messages.Add($"Actual: No existe en el version actual -->  Type code='{typeSelect.Code}' value='{typeSelect.Value}'");
                    } 
                }
            }
            else
            { 
                // buscamos en los atributos hijos
                foreach (var typeCodeCurrent in metadataCurrent.TypeCodes)
                {
                    var typeSelect = metadataSelect.TypeCodes.FirstOrDefault(e => e.Code == typeCodeCurrent.Code);
                    if (typeSelect != null)
                    {
                        if (typeCodeCurrent.Code != typeSelect.Code || typeCodeCurrent.Value != typeSelect.Value)
                        {
                            if (!messages.Contains(message))
                            {
                                messages.Add(message);
                            }
                            messages.Add($"Actual: Type code='{typeCodeCurrent.Code}' Value='{typeCodeCurrent.Value}' -->  Type code='{typeSelect.Code}' value='{typeSelect.Value}'");
                        }
                    }
                    else
                    {
                        if (!messages.Contains(message))
                        {
                            messages.Add(message);
                        }
                        messages.Add($"Actual: Type code='{typeCodeCurrent.Code}' Value='{typeCodeCurrent.Value}' --> No existe en el version Seleccionada");
                    }
                }
                foreach (var typeSelect in metadataSelect.TypeCodes)
                {
                    var typeCodeCurrent = metadataCurrent.TypeCodes.FirstOrDefault(e => e.Code == typeSelect.Code);
                    if (typeCodeCurrent == null)
                    {
                        if (!messages.Contains(message))
                        {
                            messages.Add(message);
                        }
                        messages.Add($"Actual: No existe en el version actual -->  Type code='{typeSelect.Code}' value='{typeSelect.Value}'");
                    }
                }
            }
            if (!string.IsNullOrEmpty(metadataCurrent.LastDefaultValue) && !string.IsNullOrEmpty(metadataSelect.LastDefaultValue))
            {
                if (metadataCurrent.LastDefaultValue != metadataSelect.LastDefaultValue)
                {
                    if (!messages.Contains(message))
                    {
                        messages.Add(message);
                    }
                    messages.Add($"Actual: lastDefaultValue Value='{metadataCurrent.LastDefaultValue}' --> lastDefaultValue Value='{metadataSelect.LastDefaultValue}'");
                }

            }
            if (!string.IsNullOrEmpty(metadataCurrent.LastDefaultValue) && string.IsNullOrEmpty(metadataSelect.LastDefaultValue))
            {
                if (!messages.Contains(message))
                {
                    messages.Add(message);
                }
                messages.Add($"Actual: lastDefaultValue Value='{metadataCurrent.LastDefaultValue}' --> No existe en el version Seleccionada");
            }
            if (string.IsNullOrEmpty(metadataCurrent.LastDefaultValue) && !string.IsNullOrEmpty(metadataSelect.LastDefaultValue))
            {
                if (!messages.Contains(message))
                {
                    messages.Add(message);
                }
                messages.Add($"Actual: No existe en el version actual --> lastDefaultValue Value='{metadataSelect.LastDefaultValue}'");
            }
        }

        private void diffcompare(MetadataValueInitial metadataSelect, MetadataValueInitial metadataCurrent, List<string> messages, string entityName)
        {
            var message = "";
            if (entityName.ToLower() == "folder") {
                 message = ($"<Strong>Entidad:</Strong> No existe en el version actual -->  {entityName}/Metadata code='{metadataSelect.Code}' Type='{metadataSelect.Type}'");

                // buscamos en los atributos hijos
                foreach (var typeSelect in metadataSelect.FolderCodes)
                {
                    if (!messages.Contains(message))
                    {
                        messages.Add(message);
                    }
                    messages.Add($"Actual: No existe en el version actual -->  Type code='{typeSelect.Code}' value='{typeSelect.Value}'");
                }
            }
            else {
                if(metadataSelect.Code == null)
                {
                    message = ($"Actual:  No existe en el version actual -->  {entityName}/'");
                }
                else {
                    message = ($"<Strong>Entidad:</Strong> No existe en el version actual -->  {entityName}/Metadata code='{metadataSelect.Code}' Type='{metadataSelect.Type}'");
                }
                

                // buscamos en los atributos hijos
                foreach (var typeSelect in metadataSelect.TypeCodes)
                {
                    if (!messages.Contains(message))
                    {
                        messages.Add(message);
                    }
                    messages.Add($"Actual: No existe en el version actual -->  Type code='{typeSelect.Code}' value='{typeSelect.Value}'");
                }
            }
                  
            if (string.IsNullOrEmpty(metadataCurrent?.LastDefaultValue) && !string.IsNullOrEmpty(metadataSelect?.LastDefaultValue))
            {
                messages.Add($"Actual: No existe en el version actual --> lastDefaultValue Value='{metadataSelect.LastDefaultValue}'");
            }
        }

        private void CompareAtributtesFolders(MetadataValueInitial metadataSelect, MetadataValueInitial metadataCurrent, List<string> messages, string entityName)
        {
            string message = ($"<Strong>Entidad:</Strong> {entityName}/Metadata code='{metadataCurrent.Code}' Type='{metadataCurrent.Type}' -->   {entityName}/Metadata code='{metadataSelect.Code}' Type='{metadataSelect.Type}'");
            if (metadataCurrent.Code != metadataSelect.Code || metadataCurrent.Type != metadataSelect.Type)
            {
                messages.Add($"<Strong>Entidad:</Strong> {entityName}/Metadata code='{metadataCurrent.Code}' Type='{metadataCurrent.Type}' -->   {entityName}/Metadata code='{metadataSelect.Code}' Type='{metadataSelect.Type}'");
                // buscamos en los atributos hijos
                foreach (var FolderCodeCurrent in metadataCurrent.FolderCodes)
                {
                    var FolderSelect = metadataSelect.FolderCodes.FirstOrDefault(e => e.Code == FolderCodeCurrent.Code);

                    if (FolderCodeCurrent.Code != FolderSelect.Code || FolderCodeCurrent.Value != FolderSelect.Value)
                    {
                        messages.Add($"Actual: Folder code='{FolderCodeCurrent.Code}' Value='{FolderCodeCurrent.Value}' -->  Folder code='{FolderSelect.Code}' value='{FolderSelect.Value}'");
                    }
                }
                foreach (var typeSelect in metadataSelect.FolderCodes)
                {
                    var typeCodeCurrent = metadataCurrent.FolderCodes.FirstOrDefault(e => e.Code == typeSelect.Code);
                    if (typeCodeCurrent == null)
                    {
                        messages.Add($"Actual: No existe en el version actual -->  Type code='{typeSelect.Code}' value='{typeSelect.Value}'");
                    }
                }
            }
            else
            {
               
                // buscamos en los atributos hijos
                foreach (var FolderCodeCurrent in metadataCurrent.FolderCodes)
                {
                    var FolderSelect = metadataSelect.FolderCodes.FirstOrDefault(e => e.Code == FolderCodeCurrent.Code);
                    if (FolderSelect != null)
                    {
                        if (FolderCodeCurrent.Code != FolderSelect.Code || FolderCodeCurrent.Value != FolderSelect.Value)
                        {
                            if (!messages.Contains(message))
                            {
                                messages.Add(message);
                            }
                            messages.Add($"Actual: Type code='{FolderCodeCurrent.Code}' Value='{FolderCodeCurrent.Value}' -->  Type code='{FolderSelect.Code}' value='{FolderSelect.Value}'");
                        }
                    }
                    else
                    {
                        if (!messages.Contains(message))
                        {
                            messages.Add(message);
                        }
                        messages.Add($"Actual: Type code='{FolderCodeCurrent.Code}' Value='{FolderCodeCurrent.Value}' --> No existe en el version Seleccionada");
                    }
                }
                foreach (var typeSelect in metadataSelect.FolderCodes)
                {
                    var typeCodeCurrent = metadataCurrent.FolderCodes.FirstOrDefault(e => e.Code == typeSelect.Code);
                    if (typeCodeCurrent == null)
                    {
                        if (!messages.Contains(message))
                        {
                            messages.Add(message);
                        }
                        messages.Add($"Actual: No existe en el version actual-->  Type code='{typeSelect.Code}' value='{typeSelect.Value}'");
                    }
                }
            }
            if (!string.IsNullOrEmpty(metadataCurrent.LastDefaultValue) || !string.IsNullOrEmpty(metadataSelect.LastDefaultValue))
            {
                if (metadataCurrent.LastDefaultValue != metadataSelect.LastDefaultValue)
                {
                    if (!messages.Contains(message))
                    {
                        messages.Add(message);
                    }
                    messages.Add($"Actual: lastDefaultValue Value='{metadataCurrent.LastDefaultValue}' --> lastDefaultValue Value='{metadataSelect.LastDefaultValue}'");
                }

            }
            if (!string.IsNullOrEmpty(metadataCurrent.LastDefaultValue) && string.IsNullOrEmpty(metadataSelect.LastDefaultValue))
            {
                if (!messages.Contains(message))
                {
                    messages.Add(message);
                }
                messages.Add($"Actual: lastDefaultValue Value='{metadataCurrent.LastDefaultValue}' --> No existe en el version Seleccionada");
            }
            if (string.IsNullOrEmpty(metadataCurrent.LastDefaultValue) && !string.IsNullOrEmpty(metadataSelect.LastDefaultValue))
            {
                if (!messages.Contains(message))
                {
                    messages.Add(message);
                }
                messages.Add($"No existe en el xml de trd actual -->  lastDefaultValue Value='{metadataSelect.LastDefaultValue}'");
            }
        }
        [RequiresPermission("View")]
        public ActionResult ActualizarLista(string selectedEntity, string states)
        {      
           if (states.ToLower() == "true")
            {
                Guid.TryParse(selectedEntity, out Guid idWorkflow);
                var ListOptionsStates = GetTraslatedWorkflowStates(this, idWorkflow, true);//ReportWorkflowStatelist(selectedEntity);

                var htmlState = "<select name='WorkFlowState' id='WorkFlowState' class='form-control'>";
                foreach (var item in ListOptionsStates)
                {
                    htmlState += $"<option value='{item.Key}'>{item.Value}</option>";
                }
                htmlState += "</select>";
                return Json(new { success = true, data = htmlState });
           }

            var ListOptionsWorkflow = ReportWorkflowlist(selectedEntity);
           
            var html = "<select name='EntityWorkflow' id='EntityWorkflow' class='form-control'>";
            foreach (var item in ListOptionsWorkflow)
            {
                html += $"<option value='{item.Value}'>{item.Text}</option>";
            }
            html += "</select>";
            return Json(new { success = true, data = html });
            
        }



        public static List<SelectListItem> ReportWorkflowlist(string selectedEntity)
        {
            
            List<SelectListItem> allWorkflows = new List<SelectListItem>();
            
            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
            allWorkflows.Add(new SelectListItem { Value = "", Text = "Seleccione un Workflow" });
            if (string.IsNullOrEmpty(selectedEntity)) { return allWorkflows; }
            if (workflowService != null)
            {
                if (selectedEntity.ToLower() == "document")
                {
                    var all = workflowService.FindAllWorkflowsAvailableWorkflowsByEntity("Document");
                    foreach (var item in all)
                    {
                        allWorkflows.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.Name.ToString() });

                    }
                }
                else
                {
                    var all = workflowService.FindAllWorkflowsAvailableWorkflowsByEntity("CaseFolder");
                    foreach (var item in all)
                    {
                        allWorkflows.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.Name.ToString() });

                    }
                }

            }

            return allWorkflows;
        }
        public static List<SelectListItem> ReportWorkflowStatelist(string id)
        {
            var trdVersionController = DependencyResolver.Current.GetService<TrdVersionsController>();
            List<SelectListItem> allStates = new List<SelectListItem>();

            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
            allStates.Add(new SelectListItem { Value = "", Text = "Seleccione un Estado" });
            if (string.IsNullOrEmpty(id)) { return allStates; }
            Guid.TryParse(id, out Guid idWorkflow);
            var workflow = workflowService.GetWorkflow(idWorkflow);
            if (workflowService != null)
            {
                var all = workflowService.GetAllStates(workflow);
               
                foreach (var item in all)
                    {
                        allStates.Add(new SelectListItem { Value = item.StateName, Text = item.StateName });

                    }
            }

            return allStates;
        }

        internal  IDictionary<string, string> GetTraslatedWorkflowStates(Controller controller, Guid idWorkflow, bool statesWithStateName)
        {
            var result = new Dictionary<string, string>();

            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();

            var workflow = workflowService.GetWorkflow(idWorkflow);

            var states = workflowService.GetAllStates(workflow).Where(x => x.StateName != Workflow.BeforeCreateState);

            foreach (var state in states)
            {
                result.Add(state.StateName, string.Format("{0} {1}", controller.Resource(state.GetStateName()).SanitizeWorkflow(), statesWithStateName ? "[" + state.StateName + "]" : ""));
            }

            return result;
        }

        [RequiresPermission("Download")]
        public FileResult TrdPermisionCsv()
        {
            try
            {
                var id = Request.QueryString["id"];
                Guid.TryParse(id, out Guid idtrd);
                var versiontrd = TrdVersionService.GetTrdVersion(idtrd);
                if (versiontrd == null) return File(new byte[0], "application/octet-stream", "TrdPermisionReport.bk");
                var allTrd = TrdVersionService.TrdPermissionQueryOver.Where(x => x.Trd == idtrd).List();
                if (allTrd == null) return File(new byte[0], "application/octet-stream", "TrdPermisionReport.bk");
                StringBuilder csvContent = new StringBuilder();
                csvContent.AppendLine("Id; Código; Estado recalculo; Fecha Creación; Entidad; Versión TRD"); 
                foreach (var trd in allTrd)
                {
                    csvContent.AppendLine($"{trd.Id}; {trd.Code}; {trd.State}; {trd.DateCreated}; {trd.Entity}; {versiontrd.VersionLabel}");
                }

                // Agregar BOM (Byte Order Mark) para UTF-8
                var bom = new byte[] { 0xEF, 0xBB, 0xBF };
                var csvBytes = new UTF8Encoding(false).GetBytes(csvContent.ToString()); // false evita agregar BOM automáticamente

                // Concatenar el BOM y el contenido CSV
                var resultBytes = bom.Concat(csvBytes).ToArray();

                // Retornar el archivo con la cabecera adecuada
                return File(resultBytes, "text/csv", "TrdPermisionReport_" + versiontrd.VersionLabel + ".csv");
            }
            catch (Exception)
            {
                return File(new byte[0], "application/octet-stream", "TrdPermisionReport.bk");
            }
           
            
        }

       

        #region Reportes
        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowPopupReport(TrdVersionsFormViewModel model)
        {
            return View("PopupReport", model);
        }



        [RequiresPermission("Download")]
        public FileResult ReportToByDates(TrdVersionsFormViewModel model)
        {
            // Validación temprana de parámetros
            if (model == null || string.IsNullOrEmpty(model.EntitySelected) ||
               string.IsNullOrEmpty(model.TrdVersionSelected) || string.IsNullOrEmpty(model.Format))
            {
                return File(new byte[0], "application/octet-stream", "TrdVersionReport.bk");
            }

            if (model.Id == Guid.Empty)
            {
                // Expresión regular para encontrar un GUID
                string pattern = @"\b([a-f0-9]{8}-[a-f0-9]{4}-[a-f0-9]{4}-[a-f0-9]{4}-[a-f0-9]{12})\b";
                var url = HttpContext.Request.UrlReferrer;
                Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                Match match = regex.Match(url.ToString());

                // Verificar si se encontró un GUID
                if (match.Success)
                {
                    Guid.TryParse(match.Value, out Guid guidTrdVersion);
                    model.Id = guidTrdVersion;
                }
            }

            Guid.TryParse(model.TrdVersionSelected, out Guid idTrdVersion);
            TrdVersion trdVersion = TrdVersionService.GetTrdVersion(idTrdVersion);
            if (trdVersion == null) return File(new byte[0], "application/octet-stream", "TrdVersionReport.bk");

            try
            {
                DateTime? fromDate = model.InitialDateReport.HasValue ? model.InitialDateReport : null;
                DateTime? toDate = model.EndDateReport.HasValue ? model.EndDateReport : null;
                string content = string.Empty;
                switch (model.EntitySelected.ToLower())
                {
                    case "document":
                        content = GenerateDocument(fromDate, toDate, model, trdVersion);
                        break;
                    case "casefolder":
                        content = GenerateCaseFolder(fromDate, toDate, model, trdVersion);
                        break;
                    case "folder":
                        content = GenerateFolder(fromDate, toDate, model, trdVersion);
                        break;
                    default:
                        if (model.Format.ToLower() == "csv")
                            return File(new byte[0], "text/csv", "TrdVersionReport_" + trdVersion.VersionLabel + ".csv");
                        else
                            return File(new byte[0], "application/xml", "TrdVersionReport_" + trdVersion.VersionLabel + ".xml");

                }

                if (model.Format.ToLower() == "csv")
                {
                    var fileStream = new FileStream(content, FileMode.Open, FileAccess.Read, FileShare.Read, 8192, FileOptions.DeleteOnClose);
                    return File(fileStream, "text/csv", $"TrdVersionReport_{trdVersion.VersionLabel}.csv");
                }
                else
                {
                    var fileStream = new FileStream(content, FileMode.Open, FileAccess.Read, FileShare.Read, 8192, FileOptions.DeleteOnClose);
                    return File(fileStream, "application/xml", "TrdVersionReport_" + trdVersion.VersionLabel + ".xml");
                }
            
                
            }
            catch (Exception ex)
            {
                return File(new byte[0], "application/octet-stream", "TrdVersionReport.bk");
            }
        }

        private string GenerateDocument(DateTime? fromDate, DateTime? toDate, TrdVersionsFormViewModel model, TrdVersion trdVersion)
        {
            IQueryOver<Document, Document> documentsQuery = DocumentService.FindAllDocumentsQueryOver().Where(x => x.TrdVersionId == trdVersion.Id && !x.IsRemoved && !x.IsRecord).WhereRestrictionOn(x => x.WorkflowState).Not.IsLike("Published", MatchMode.End).WhereRestrictionOn(x => x.WorkflowState).Not.IsLike("Rejected", MatchMode.End);

            if (fromDate.HasValue)
            {
                DateTime datefrom = model.InitialDateReport.Value.ToUniversalTime();
                documentsQuery = documentsQuery.Where(x => x.DateCreated >= datefrom);
            }

            if (toDate.HasValue)
            {
                DateTime date = model.EndDateReport.Value.ToUniversalTime();
                documentsQuery = documentsQuery.Where(x => x.DateCreated <= date);
            }

            return model.Format.ToLower() == "xml" ? BuildDocumentsXml(documentsQuery) : BuildDocumentsCsv(documentsQuery);
        }

        private string GenerateCaseFolder(DateTime? fromDate, DateTime? toDate, TrdVersionsFormViewModel model, TrdVersion trdVersion)
        {
            var caseFoldersQuery = DocumentService.FindAllCaseFoldersQueryOver().Where(x => x.TrdVersionId == trdVersion.Id && !x.IsRecord && (!x.IsClosed || !x.IsArchived)).WhereRestrictionOn(x => x.WorkflowState).Not.IsLike("Published", MatchMode.End);

            if (fromDate.HasValue)
            {
                DateTime datefrom = model.InitialDateReport.Value.ToUniversalTime();
                caseFoldersQuery = caseFoldersQuery.Where(x => x.DateCreated >= datefrom);
            }

            if (toDate.HasValue)
            {
                DateTime date = model.EndDateReport.Value.ToUniversalTime();
                caseFoldersQuery = caseFoldersQuery.Where(x => x.DateCreated <= date);
            }

            return model.Format.ToLower() == "xml" ? BuildCaseFoldersXml(caseFoldersQuery) : BuildCaseFoldersCsv(caseFoldersQuery);
        }

        private string GenerateFolder(DateTime? fromDate, DateTime? toDate, TrdVersionsFormViewModel model, TrdVersion trdVersion)
        {

            var foldersQuery = DocumentService.FindAllFoldersQO().Where(x => x.TrdVersionId != trdVersion.Id && (!x.IsClosed || !x.IsArchived) && x.GetType() == typeof(Folder));

            if (fromDate.HasValue)
            {
                DateTime datefrom = model.InitialDateReport.Value.ToUniversalTime();
                foldersQuery = foldersQuery.Where(x => x.DateCreated >= datefrom);
            }

            if (toDate.HasValue)
            {
                DateTime date = model.EndDateReport.Value.ToUniversalTime();
                foldersQuery = foldersQuery.Where(x => x.DateCreated <= date);
            }

            return model.Format.ToLower() == "xml" ? BuildFoldersXml(foldersQuery) : BuildFoldersCsv(foldersQuery);
        }


        internal string BuildDocumentsCsv(IQueryOver<Document, Document> documentsQuery)
        {
            string tempFile = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Temp"), $"TrdExport_{Guid.NewGuid():N}.csv");

            using (var fileStream = new FileStream(tempFile, FileMode.Create, FileAccess.Write, FileShare.None, 8192))
            using (var writer = new StreamWriter(fileStream, new UTF8Encoding(true)))
            {
                writer.WriteLine($"{this.Resource("Document, Code")};{this.Resource("Document, Title")};{this.Resource("Core, WorkflowState")};{this.Resource("Document, DateCreated")};{this.Resource("Document, DateModified")};{this.Resource("Document, DocumentType")};{this.Resource("Document, ParentFolder")}");

                // Aquí, en vez de usar paginación, usamos IEnumerable para recorrer sin cargar todo en memoria
                foreach (var doc in documentsQuery.Future<Document>())
                {
                    writer.WriteLine($"{doc.Code};{Escape(doc.Name)};{doc.WorkflowState};{doc.DateCreated.ToLocalTime():yyyy-MM-dd HH:mm:ss};{doc.DateModified.ToLocalTime():yyyy-MM-dd HH:mm:ss};{doc.EntityType?.Code};{doc.Folder?.Code}");
                }
            }

            return tempFile;
        }

        private string Escape(string input) =>
            input?.Replace(";", "").Replace("\r", "").Replace("\n", "").Replace("“", "").Replace("”", "").Replace("\"", "") ?? "";

        internal string BuildCaseFoldersCsv(IQueryOver<CaseFolder, CaseFolder> caseFoldersQuery)
        {

            string tempFile = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Temp"), $"TrdExport_{Guid.NewGuid():N}.csv");

            using (var fileStream = new FileStream(tempFile, FileMode.Create, FileAccess.Write, FileShare.None, 8192))
            using (var writer = new StreamWriter(fileStream, new UTF8Encoding(true)))
            {
                writer.WriteLine($"{this.Resource("Document, Code")};{this.Resource("Core, Name")};{this.Resource("Core, WorkflowState")};{this.Resource("Document, DateCreated")};{this.Resource("Document, DateModified")};{this.Resource("Document, CaseFolderType")};{this.Resource("Document, ParentFolder")}");

                // Aquí, en vez de usar paginación, usamos IEnumerable para recorrer sin cargar todo en memoria
                foreach (var cf in caseFoldersQuery.Future<CaseFolder>())
                {
                    writer.WriteLine($"{cf.Code};{Escape(cf.Name)};{cf.WorkflowState};{cf.DateCreated.ToLocalTime():yyyy-MM-dd HH:mm:ss};{cf.DateModified.ToLocalTime():yyyy-MM-dd HH:mm:ss};{cf.EntityType?.Code};{cf.Folder?.Code}");
                }
            }

            return tempFile;

           
        }

        internal string BuildFoldersCsv(IQueryOver<Folder, Folder> foldersQuery)
        {
            string tempFile = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Temp"), $"TrdExport_{Guid.NewGuid():N}.csv");

            using (var fileStream = new FileStream(tempFile, FileMode.Create, FileAccess.Write, FileShare.None, 8192))
            using (var writer = new StreamWriter(fileStream, new UTF8Encoding(true)))
            {
                writer.WriteLine($"{this.Resource("Document, Code")};{this.Resource("Core, Name")};{this.Resource("Document, Closed")};{this.Resource("Document, Archived")};{this.Resource("Document, DateCreated")};{this.Resource("Document, DateModified")};{this.Resource("Document, FolderType")};{this.Resource("Document, ParentFolder")}");

                // Aquí, en vez de usar paginación, usamos IEnumerable para recorrer sin cargar todo en memoria
                foreach (var fol in foldersQuery.Future<Folder>())
                {
                    writer.WriteLine($"{fol.Code};{Escape(fol.Name)};{fol.IsClosed};{fol.IsArchived};{fol.DateCreated.ToLocalTime():yyyy-MM-dd HH:mm:ss};{fol.DateModified.ToLocalTime():yyyy-MM-dd HH:mm:ss};{fol.EntityType?.Code};{fol.Parent?.Code}");
                }
            }

            return tempFile;

        }

        internal string BuildDocumentsXml(IQueryOver<Document, Document> documentsQuery)
        {
            string tempFile = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Temp"), $"TrdExport_{Guid.NewGuid():N}.xml");

            using (var fileStream = new FileStream(tempFile, FileMode.Create, FileAccess.Write, FileShare.None, 8192))
            using (var writer = new StreamWriter(fileStream, new UTF8Encoding(true)))
            {
                writer.WriteLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
                writer.WriteLine("<Documents>");

                foreach (var doc in documentsQuery.Future<Document>())
                {
                    writer.WriteLine("  <Document>");
                    writer.WriteLine($"    <Code>{doc.Code}</Code>");
                    writer.WriteLine($"    <Title>{EscapeXml(doc.Name)}</Title>");
                    writer.WriteLine($"    <WorkflowState>{EscapeXml(doc.WorkflowState)}</WorkflowState>");
                    writer.WriteLine($"    <DateCreated>{doc.DateCreated.ToLocalTime():yyyy-MM-dd HH:mm:ss}</DateCreated>");
                    writer.WriteLine($"    <DateModified>{doc.DateModified.ToLocalTime():yyyy-MM-dd HH:mm:ss}</DateModified>");
                    writer.WriteLine($"    <EntityType>{doc.EntityType?.Code}</EntityType>");
                    writer.WriteLine($"    <Parent>{doc.Folder?.Code}</Parent>");
                    writer.WriteLine("  </Document>");
                }

                writer.WriteLine("</Documents>");
            }

            return tempFile;
        }


        internal string BuildCaseFoldersXml(IQueryOver<CaseFolder, CaseFolder> caseFoldersQuery)
        {
            string tempFile = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Temp"), $"CaseFoldersExport_{Guid.NewGuid():N}.xml");

            using (var fileStream = new FileStream(tempFile, FileMode.Create, FileAccess.Write, FileShare.None, 8192))
            using (var writer = new StreamWriter(fileStream, new UTF8Encoding(true)))
            {
                writer.WriteLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
                writer.WriteLine("<CaseFolders>");

                foreach (var cf in caseFoldersQuery.Future<CaseFolder>())
                {
                    writer.WriteLine("  <CaseFolder>");
                    writer.WriteLine($"    <Code>{cf.Code}</Code>");
                    writer.WriteLine($"    <Title>{EscapeXml(cf.Name)}</Title>");
                    writer.WriteLine($"    <WorkflowState>{EscapeXml(cf.WorkflowState)}</WorkflowState>");
                    writer.WriteLine($"    <DateCreated>{cf.DateCreated.ToLocalTime():yyyy-MM-dd HH:mm:ss}</DateCreated>");
                    writer.WriteLine($"    <DateModified>{cf.DateModified.ToLocalTime():yyyy-MM-dd HH:mm:ss}</DateModified>");
                    writer.WriteLine($"    <EntityType>{cf.EntityType?.Code}</EntityType>");
                    writer.WriteLine($"    <Parent>{cf.Folder?.Code}</Parent>");
                    writer.WriteLine("  </CaseFolder>");
                }

                writer.WriteLine("</CaseFolders>");
            }

            return tempFile;
        }


        internal string BuildFoldersXml(IQueryOver<Folder, Folder> foldersQuery)
        {
            string tempFile = Path.Combine(FileRepositoryRegistry.GetFullRepositoryPath("Temp"), $"FoldersExport_{Guid.NewGuid():N}.xml");

            using (var fileStream = new FileStream(tempFile, FileMode.Create, FileAccess.Write, FileShare.None, 8192))
            using (var writer = new StreamWriter(fileStream, new UTF8Encoding(true)))
            {
                writer.WriteLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
                writer.WriteLine("<Folders>");

                foreach (var fol in foldersQuery.Future<Folder>())
                {
                    writer.WriteLine("  <Folder>");
                    writer.WriteLine($"    <Code>{fol.Code}</Code>");
                    writer.WriteLine($"    <Title>{EscapeXml(fol.Name)}</Title>");
                    writer.WriteLine($"    <IsClosed>{fol.IsClosed}</IsClosed>");
                    writer.WriteLine($"    <IsArchived>{fol.IsArchived}</IsArchived>");
                    writer.WriteLine($"    <DateCreated>{fol.DateCreated.ToLocalTime():yyyy-MM-dd HH:mm:ss}</DateCreated>");
                    writer.WriteLine($"    <DateModified>{fol.DateModified.ToLocalTime():yyyy-MM-dd HH:mm:ss}</DateModified>");
                    writer.WriteLine($"    <EntityType>{fol.EntityType?.Code}</EntityType>");
                    writer.WriteLine($"    <Parent>{fol.Parent?.Code}</Parent>");
                    writer.WriteLine("  </Folder>");
                }

                writer.WriteLine("</Folders>");
            }

            return tempFile;
        }

        private string EscapeXml(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            return input
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&apos;")
                .Replace("\r", "")
                .Replace("\n", "")
                .Trim();
        }


        #endregion



        #region TrdDataValidate

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        public ActionResult ValidateTrdDataImport(TrdVersionsFormViewModel model)
        {
            List<string> listEntitys = new List<string>();

            listEntitys.Add("organization");
            listEntitys.Add("folder");
            listEntitys.Add("casefoldertype");
            listEntitys.Add("documenttype");
            listEntitys.Add("casefolderelement");

            if (model.TrdDataXmlImport != null && model.TrdDataXmlImport.Length > 0)
            {
                //try
                //{
                //    byte[] xmlBytes = ConvertStreamToByteArray(model.TrdDataXmlImport);

                //    string xmlContent = System.Text.Encoding.UTF8.GetString(xmlBytes);
                //    XDocument xmlDoc = XDocument.Parse(xmlContent);

                //    // Convertir la lista de entidades a minúsculas y hacer la comparación insensible a mayúsculas y minúsculas
                //    var missingEntities = listEntitys.Where(entity =>
                //        !xmlDoc.Descendants().Any(element =>
                //            element.Name.LocalName.Equals(entity, StringComparison.OrdinalIgnoreCase)
                //        )
                //    ).ToList();

                //    // Si hay entidades faltantes, retornar el mensaje correspondiente
                //    if (missingEntities.Any())
                //    {
                //        return Json(new
                //        {
                //            state = false,
                //            message = $"Las siguientes entidades no están presentes en el XML: {string.Join(", ", missingEntities)}.",
                //            final = true
                //        }, JsonRequestBehavior.AllowGet);
                //    }

                //    model.TrdDataXmlImport.Position = 0;

                //}
                //catch (Exception e)
                //{
                //    return Json(new
                //    {
                //        state = false,
                //        message = $"Error al procesar el XML: {e.Message}",
                //        final = true
                //    }, JsonRequestBehavior.AllowGet);
                //}

                int.TryParse(model.InitialEntitySelected, out int number);
                model.InitImport = number == 0 ? model.InitImport : number;

                foreach (var item in listEntitys)
                {
                    string entity = string.IsNullOrEmpty(model.Entity) ? item : model.Entity;
                    if (!string.IsNullOrEmpty(model.SelectInitialEntitySelected))
                    {
                        entity = model.SelectInitialEntitySelected;
                    }

                    switch (entity.ToLower())
                    {
                        case "organization":

                            var importProviderOrganization = ServiceLocator.Current.GetInstance<ImportProvider>();
                            var serializerOrganization = importProviderOrganization.GetImporter(typeof(Organization));
                            var importResultOrganization = serializerOrganization.Deserialize(model.TrdDataXmlImport, model.Overwrite, string.Empty, model.InitImport, model.BatchSizeImport, true);

                            var messageOrganization = string.Format("<p><strong> Entidad 1 : Validación de {0}</strong></p>", this.Resource("Core, Organization"));
                            importResultOrganization.ImportMessages.Insert(0, messageOrganization);

                            bool validateMsjErrorOrg = false;
                            var htmlMessageFinalOrganization = "";
                            if (importResultOrganization.ImportMessages.Any())
                            {

                                string codigo = string.Empty;
                                string msj = importResultOrganization.ImportMessages.Where(x => x.Contains("se le ha indicado una organización padre que no existe en abox")).FirstOrDefault();
                                if (!string.IsNullOrEmpty(msj))
                                {
                                    string pattern = @"\(([^()]*[a-zA-Z][^()]*)\)"; // Expresión regular corregida
                                    Match match = Regex.Match(msj, pattern);

                                    if (match.Success)
                                    {
                                        codigo = match.Groups[1].Value;
                                    }

                                    if (!string.IsNullOrEmpty(codigo))
                                    {
                                        model.TrdDataXmlImport.Position = 0;
                                        using (var readerOrg = XmlReader.Create(model.TrdDataXmlImport))
                                        {
                                            var serializerOrg = new XmlSerializer(typeof(XmlOrganizationsSerializer));
                                            var orgSerialized = serializerOrg.Deserialize(readerOrg) as XmlOrganizationsSerializer;

                                            if (orgSerialized?.Organizations.Any() == true)
                                            {
                                                validateMsjErrorOrg = orgSerialized.Organizations.Any(x => x.Code == codigo || x.NewCode == codigo);
                                            }
                                        }
                                    }
                                }

                                htmlMessageFinalOrganization = string.Join("", importResultOrganization.ImportMessages);
                            }
                            else
                                htmlMessageFinalOrganization = "Entidad organizacion validada exitosamente, se procede a validar la siguiente entidad";

                            var resultOrganization = new
                            {
                                state = validateMsjErrorOrg ? true :  importResultOrganization.IsValid && importResultOrganization.IsSuccess,
                                initial = !importResultOrganization.final ? model.InitImport + model.BatchSizeImport : 1,
                                batchSizeValue = model.BatchSizeImport,
                                final = importResultOrganization.final,
                                message = htmlMessageFinalOrganization,
                                entityImport = !importResultOrganization.final ? "organization" : "folder"

                            };


                            model.TrdDataXmlImport.Dispose();
                            model.TrdDataXmlImport = null;
                            importResultOrganization = null;

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            GC.Collect();

                            return Json(resultOrganization, JsonRequestBehavior.AllowGet);

                        case "folder":

                            var importProviderFolder = ServiceLocator.Current.GetInstance<ImportProvider>();
                            var serializerFolder = importProviderFolder.GetImporter(typeof(Folder));
                            var importResultFolder = serializerFolder.Deserialize(model.TrdDataXmlImport, model.Overwrite, string.Empty, model.InitImport, model.BatchSizeImport, true);

                            var messageFolder = string.Format("<p><strong> Entidad 2 : Validación de {0}</strong></p>", this.Resource("Document, Folder"));
                            importResultFolder.ImportMessages.Insert(0, messageFolder);

                            bool validateMsjErrorFolder = false;
                            var htmlMessageFinalFolder = "";
                            if (importResultFolder.ImportMessages.Any())
                            {

                                string codigo = string.Empty;
                                string msj = importResultFolder.ImportMessages.Where(x => x.Contains("No existe ninguna carpeta con código")).FirstOrDefault();
                                if (!string.IsNullOrEmpty(msj))
                                {
                                    string pattern = @"código\s([a-zA-Z0-9\-]+(?:\.[a-zA-Z0-9\-]+)*)";
                                    Match match = Regex.Match(msj, pattern);

                                    if (match.Success)
                                    {
                                        codigo = match.Groups[1].Value;
                                    }

                                    if (!string.IsNullOrEmpty(codigo))
                                    {
                                        model.TrdDataXmlImport.Position = 0;
                                        using (var readerFolder = XmlReader.Create(model.TrdDataXmlImport))
                                        {
                                            var serializerFol = new XmlSerializer(typeof(XmlFoldersSerializer));
                                            var folderSerialized = serializerFol.Deserialize(readerFolder) as XmlFoldersSerializer;

                                            if (folderSerialized?.Folders.Any() == true)
                                            {
                                                validateMsjErrorFolder = folderSerialized.Folders.Any(x => x.Code == codigo || x.NewCode == codigo);
                                            }
                                        }
                                    }
                                }

                                htmlMessageFinalFolder = string.Join("", importResultFolder.ImportMessages);
                            }
                            else
                                htmlMessageFinalFolder = "Entidad Folder validada exitosamente, se procede a validar la siguiente entidad";

                            var resultFolder = new
                            {
                                state = validateMsjErrorFolder ? true : importResultFolder.IsValid && importResultFolder.IsSuccess,
                                initial = !importResultFolder.final ? model.InitImport + model.BatchSizeImport : 1,
                                batchSizeValue = model.BatchSizeImport,
                                final = importResultFolder.final,
                                message = htmlMessageFinalFolder,
                                entityImport = !importResultFolder.final ? "folder" : "casefoldertype"

                            };


                            model.TrdDataXmlImport.Dispose();
                            model.TrdDataXmlImport = null;
                            importResultOrganization = null;

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            GC.Collect();


                            return Json(resultFolder, JsonRequestBehavior.AllowGet);

                        case "casefoldertype":

                            var importProviderCaseFolderType = ServiceLocator.Current.GetInstance<ImportProvider>();
                            var serializerCaseFolderType = importProviderCaseFolderType.GetImporter(typeof(CaseFolderType));
                            var importResultCaseFolderType = serializerCaseFolderType.Deserialize(model.TrdDataXmlImport, model.Overwrite, string.Empty, model.InitImport, model.BatchSizeImport, true);

                            var messageCasefolderType = string.Format("<p><strong> Entidad 3 : Validación de {0}</strong></p>", this.Resource("Document, CaseFolderType"));
                            importResultCaseFolderType.ImportMessages.Insert(0, messageCasefolderType);

                            bool validateMsjErrorCfType = false;

                            var htmlMessageFinalCaseFolderType = "";
                            if (importResultCaseFolderType.ImportMessages.Any())
                            {
                                string codigo = string.Empty;
                                string msj = importResultCaseFolderType.ImportMessages.Where(x => x.Contains("No existe ningúna serie documental con código")).FirstOrDefault();
                                string pattern = @"código\s([a-zA-Z0-9\-]+(?:\.[a-zA-Z0-9\-]+)*)";
                                if (!string.IsNullOrEmpty(msj))
                                {
                                    Match match = Regex.Match(msj, pattern);

                                    if (match.Success)
                                    {
                                        codigo = match.Groups[1].Value;

                                    }

                                    if (!string.IsNullOrEmpty(codigo))
                                    {
                                        model.TrdDataXmlImport.Position = 0;
                                        using (var reader = XmlReader.Create(model.TrdDataXmlImport))
                                        {
                                            var serializer = new XmlSerializer(typeof(XmlCaseFolderTypesSerializer));
                                            var cfTypeSerialized = serializer.Deserialize(reader) as XmlCaseFolderTypesSerializer;

                                            if (cfTypeSerialized?.CaseFolderTypes.Any() == true)
                                            {
                                                validateMsjErrorCfType = cfTypeSerialized.CaseFolderTypes.Any(x => x.Code == codigo || x.NewCode == codigo);
                                            }
                                        }

                                    }
                                }

                                if (!validateMsjErrorCfType)
                                {
                                    string msjAux = importResultCaseFolderType.ImportMessages.Where(x => x.Contains("No existe ninguna carpeta con código")).FirstOrDefault();
                                    if (!string.IsNullOrEmpty(msjAux))
                                    {
                                        Match match = Regex.Match(msjAux, pattern);

                                        if (match.Success)
                                        {
                                            codigo = match.Groups[1].Value;

                                        }

                                        if (!string.IsNullOrEmpty(codigo))
                                        {
                                            model.TrdDataXmlImport.Position = 0;
                                            using (var readerAuxFolder = XmlReader.Create(model.TrdDataXmlImport))
                                            {
                                                var serializerAuxFolder = new XmlSerializer(typeof(XmlFoldersSerializer));
                                                var auxFolderSerialized = serializerAuxFolder.Deserialize(readerAuxFolder) as XmlFoldersSerializer;

                                                if (auxFolderSerialized?.Folders.Any() == true)
                                                {
                                                    validateMsjErrorCfType = auxFolderSerialized.Folders.Any(x => x.Code == codigo || x.NewCode == codigo);
                                                }
                                            }
                                        }
                                    }
                                   
                                }

                                htmlMessageFinalCaseFolderType = string.Join("", importResultCaseFolderType.ImportMessages);
                            }
                            else
                                htmlMessageFinalCaseFolderType = "Entidad CaseFolderType validada exitosamente, se procede a validar la siguiente entidad";

                            var resultCaseFolderType = new
                            {
                                state = validateMsjErrorCfType ? true : importResultCaseFolderType.IsValid && importResultCaseFolderType.IsSuccess,
                                initial = !importResultCaseFolderType.final ? model.InitImport + model.BatchSizeImport : 1,
                                batchSizeValue = model.BatchSizeImport,
                                final =  importResultCaseFolderType.final,
                                message = htmlMessageFinalCaseFolderType,
                                entityImport = !importResultCaseFolderType.final ? "casefoldertype" : "documenttype"

                            };

                            model.TrdDataXmlImport.Dispose();
                            model.TrdDataXmlImport = null;
                            importResultOrganization = null;

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            GC.Collect();

                            return Json(resultCaseFolderType, JsonRequestBehavior.AllowGet);

                        case "documenttype":

                            var importProviderDocumentType = ServiceLocator.Current.GetInstance<ImportProvider>();
                            var serializerDocumentType = importProviderDocumentType.GetImporter(typeof(DocumentType));
                            var importResultDocumentType = serializerDocumentType.Deserialize(model.TrdDataXmlImport, model.Overwrite, string.Empty, model.InitImport, model.BatchSizeImport, true);

                            var messageDocumentType = string.Format("<p><strong> Entidad 4 : Validación de {0}</strong></p>", this.Resource("Document, DocumentType"));
                            importResultDocumentType.ImportMessages.Insert(0, messageDocumentType);

                            bool validateMsjErrorDocumentType = false;
                            var htmlMessageFinalDocumentType = "";
                            if (importResultDocumentType.ImportMessages.Any())
                            {
                                string codigo = string.Empty;
                                string msj = importResultDocumentType.ImportMessages.Where(x => x.Contains("No existe ningún tipo documental con código")).FirstOrDefault();
                                string pattern = @"código\s([a-zA-Z0-9\-]+(?:\.[a-zA-Z0-9\-]+)*)";
                                if (!string.IsNullOrEmpty(msj))
                                {
                                    Match match = Regex.Match(msj, pattern);

                                    if (match.Success)
                                    {
                                        codigo = match.Groups[1].Value;

                                    }

                                    if (!string.IsNullOrEmpty(codigo))
                                    {
                                        model.TrdDataXmlImport.Position = 0;
                                        using (var readerDocType = XmlReader.Create(model.TrdDataXmlImport))
                                        {
                                            var serializerDocType = new XmlSerializer(typeof(XmlDocumentTypesSerializer));
                                            var docTypeSerialized = serializerDocType.Deserialize(readerDocType) as XmlDocumentTypesSerializer;

                                            if (docTypeSerialized?.DocumentTypes.Any() == true)
                                            {
                                                validateMsjErrorDocumentType = docTypeSerialized.DocumentTypes.Any(x => x.Code == codigo || x.NewCode == codigo);
                                            }
                                        }
                                    }
                                }


                                if (!validateMsjErrorDocumentType)
                                {
                                    string msjAux = importResultDocumentType.ImportMessages.Where(x => x.Contains("No existe ninguna carpeta con código")).FirstOrDefault();
                                    if (!string.IsNullOrEmpty(msjAux))
                                    {
                                        Match match = Regex.Match(msjAux, pattern);

                                        if (match.Success)
                                        {
                                            codigo = match.Groups[1].Value;

                                        }

                                        if (!string.IsNullOrEmpty(codigo))
                                        {
                                            model.TrdDataXmlImport.Position = 0;
                                            using (var readerAuxFolder = XmlReader.Create(model.TrdDataXmlImport))
                                            {
                                                var serializerAuxFolder = new XmlSerializer(typeof(XmlFoldersSerializer));
                                                var auxFolderSerialized = serializerAuxFolder.Deserialize(readerAuxFolder) as XmlFoldersSerializer;

                                                if (auxFolderSerialized?.Folders.Any() == true)
                                                {
                                                    validateMsjErrorDocumentType = auxFolderSerialized.Folders.Any(x => x.Code == codigo || x.NewCode == codigo);
                                                }
                                            }
                                        }
                                    }

                                }

                                htmlMessageFinalDocumentType = string.Join("", importResultDocumentType.ImportMessages);
                            }
                            else
                                htmlMessageFinalDocumentType = "Entidad DocumentType validada exitosamente, se procede a validar la siguiente entidad";

                            var resultDocumentType = new
                            {
                                state = validateMsjErrorDocumentType ? true : importResultDocumentType.IsValid && importResultDocumentType.IsSuccess,
                                initial = !importResultDocumentType.final ? model.InitImport + model.BatchSizeImport : 1,
                                batchSizeValue = model.BatchSizeImport,
                                final = importResultDocumentType.final,
                                message = htmlMessageFinalDocumentType,
                                entityImport = !importResultDocumentType.final ? "documenttype" : "casefolderelement"

                            };

                            model.TrdDataXmlImport.Dispose();
                            model.TrdDataXmlImport = null;
                            importResultOrganization = null;

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            GC.Collect();

                            return Json(resultDocumentType, JsonRequestBehavior.AllowGet);
                        case "casefolderelement":

                            var importProviderCaseFolderElement = ServiceLocator.Current.GetInstance<ImportProvider>();
                            var serializerCaseFolderElement = importProviderCaseFolderElement.GetImporter(typeof(CaseFolderElement));
                            var importResultCaseFolderElement = serializerCaseFolderElement.Deserialize(model.TrdDataXmlImport, model.Overwrite, string.Empty, model.InitImport, model.BatchSizeImport, true);


                            var messageHolder = string.Format("<p><strong> Entidad 5 : Validación de {0}</strong></p>", this.Resource("Document, CaseFolderElement"));
                            importResultCaseFolderElement.ImportMessages.Insert(0, messageHolder);
                            bool validateMsjErrorCfHolder = false;
                            var htmlMessageFinalCaseFolderElement = "";
                            if (importResultCaseFolderElement.ImportMessages.Any())
                            {
                                string codigo = string.Empty;
                                string msj = importResultCaseFolderElement.ImportMessages.Where(x => x.Contains("No existe la serie documental")).FirstOrDefault();
                                string pattern = @"documental\s([a-zA-Z0-9\-]+(?:\.[a-zA-Z0-9\-]+)*)";
                                if (!string.IsNullOrEmpty(msj))
                                {
                                 
                                    Match match = Regex.Match(msj, pattern);

                                    if (match.Success)
                                    {
                                        codigo = match.Groups[1].Value;

                                    }

                                    if (!string.IsNullOrEmpty(codigo))
                                    {
                                        model.TrdDataXmlImport.Position = 0;
                                        using (var reader = XmlReader.Create(model.TrdDataXmlImport))
                                        {
                                            var serializer = new XmlSerializer(typeof(XmlCaseFolderTypesSerializer));
                                            var cTypeSerialized = serializer.Deserialize(reader) as XmlCaseFolderTypesSerializer;

                                            if (cTypeSerialized?.CaseFolderTypes.Any() == true)
                                            {
                                                validateMsjErrorCfHolder = cTypeSerialized.CaseFolderTypes.Any(x => x.Code == codigo || x.NewCode == codigo);
                                            }
                                        }
                                    }
                                }


                                if (!validateMsjErrorCfHolder)
                                {

                                    string msjAux = importResultCaseFolderElement.ImportMessages.Where(x => x.Contains("No existe la serie documental")).FirstOrDefault();
                                    if (!string.IsNullOrEmpty(msjAux))
                                    {
                                        Match match = Regex.Match(msjAux, pattern);

                                        if (match.Success)
                                        {
                                            codigo = match.Groups[1].Value;

                                        }

                                        if (!string.IsNullOrEmpty(codigo))
                                        {
                                            model.TrdDataXmlImport.Position = 0;
                                            using (var readerAuxDocumentType = XmlReader.Create(model.TrdDataXmlImport))
                                            {
                                                var serializerAuxDocType = new XmlSerializer(typeof(XmlDocumentTypesSerializer));
                                                var auxDocTypeSerialized = serializerAuxDocType.Deserialize(readerAuxDocumentType) as XmlDocumentTypesSerializer;

                                                if (auxDocTypeSerialized?.DocumentTypes.Any() == true)
                                                {
                                                    validateMsjErrorCfHolder = auxDocTypeSerialized.DocumentTypes.Any(x => x.Code == codigo || x.NewCode == codigo);
                                                }
                                            }
                                        }
                                    }

                                }
                                htmlMessageFinalCaseFolderElement = string.Join("", importResultCaseFolderElement.ImportMessages);
                            }
                            else
                                htmlMessageFinalCaseFolderElement = "Entidad CaseFolderElement validada exitosamente, se procede a validar la siguiente entidad";

                            var resultCaseFolderElement = new
                            {
                                state = validateMsjErrorCfHolder ? true : importResultCaseFolderElement.IsValid && importResultCaseFolderElement.IsSuccess,
                                initial = !importResultCaseFolderElement.final ? model.InitImport + model.BatchSizeImport : 1,
                                batchSizeValue = model.BatchSizeImport,
                                final =  importResultCaseFolderElement.final,
                                message = htmlMessageFinalCaseFolderElement,
                                entityImport = !importResultCaseFolderElement.final ? "casefolderelement" : ""

                            };

                            model.TrdDataXmlImport.Dispose();
                            model.TrdDataXmlImport = null;
                            importResultOrganization = null;

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            GC.Collect();

                            return Json(resultCaseFolderElement, JsonRequestBehavior.AllowGet);
                    }

                }

            }
            else
            {
                return Json(new { state = false, final = true }, JsonRequestBehavior.AllowGet);
            }

            return Json(new GenericRequestResponse(true), JsonRequestBehavior.AllowGet);
        }

        public byte[] ConvertStreamToByteArray(Stream inputStream)
        {
            using (MemoryStream memoryStream = new MemoryStream())
            {
                // Copiar el contenido del Stream al MemoryStream
                inputStream.CopyTo(memoryStream);

                // Devolver el contenido del MemoryStream como un array de bytes
                return memoryStream.ToArray();
            }
        }


        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Edit")]
        [RequiresPermission("New")]
        public ActionResult ImportTrdDataModule(TrdVersionsFormViewModel model)
        {
            var ojc = HttpContext.Request;
            if (model.TrdDataXmlImport != null && model.TrdDataXmlImport.Length > 0)
            {
                List<string> listEntitys = new List<string>();

                listEntitys.Add("organization");
                listEntitys.Add("folder");
                listEntitys.Add("casefoldertype");
                listEntitys.Add("documenttype");
                listEntitys.Add("casefolderelement");

                int.TryParse(model.InitialEntitySelected, out int number);
                model.InitImport = number == 0 ? model.InitImport : number;

                foreach (var item in listEntitys)
                {
                    string entity = string.IsNullOrEmpty(model.Entity) ? item : model.Entity;
                    if (!string.IsNullOrEmpty(model.SelectInitialEntitySelected))
                    {
                        entity = model.SelectInitialEntitySelected;
                    }

                    switch (entity.ToLower())
                    {
                        case "organization":
                            var importProviderOrganization = ServiceLocator.Current.GetInstance<ImportProvider>();
                            var serializerOrganization = importProviderOrganization.GetImporter(typeof(Organization));
                            var importResultOrganization = serializerOrganization.Deserialize(model.TrdDataXmlImport, model.Overwrite, string.Empty, model.InitImport, model.BatchSizeImport);

                            var messageOrganization = string.Format("<p><strong> Entidad 1 : Importación de {0}</strong></p>", this.Resource("Core, Organization"));
                            importResultOrganization.ImportMessages.Insert(0, messageOrganization);

                            var htmlMessageFinalOrganization = "";
                            if (importResultOrganization.ImportMessages.Any())
                            {
                                htmlMessageFinalOrganization = string.Join("", importResultOrganization.ImportMessages);
                            }
                            else
                                htmlMessageFinalOrganization = "Entidad organizacion importada exitosamente, se procede a importar la siguiente entidad";

                            var resultOrganization = new
                            {
                                state = importResultOrganization.IsValid && importResultOrganization.IsSuccess,
                                initial = !importResultOrganization.final ? model.InitImport + model.BatchSizeImport : 1,
                                batchSizeValue = model.BatchSizeImport,
                                final = importResultOrganization.final,
                                message = htmlMessageFinalOrganization,
                                entityImport = !importResultOrganization.final ? "organization" : "folder"

                            };

                            model.TrdDataXmlImport.Dispose();
                            model.TrdDataXmlImport = null;
                            importResultOrganization = null;

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            GC.Collect();

                            return Json(resultOrganization, JsonRequestBehavior.AllowGet);

                        case "folder":
                            var importProviderFolder = ServiceLocator.Current.GetInstance<ImportProvider>();
                            var serializerFolder = importProviderFolder.GetImporter(typeof(Folder));
                            var importResultFolder = serializerFolder.Deserialize(model.TrdDataXmlImport, model.Overwrite, string.Empty, model.InitImport, model.BatchSizeImport);


                            var messageFolder = string.Format("<p><strong> Entidad 2 : Importación de {0}</strong></p>", this.Resource("Document, Folder"));
                            importResultFolder.ImportMessages.Insert(0, messageFolder);

                            var htmlMessageFinalFolder = "";
                            if (importResultFolder.ImportMessages.Any())
                            {
                                htmlMessageFinalFolder = string.Join("", importResultFolder.ImportMessages);
                            }
                            else
                                htmlMessageFinalFolder = "Entidad Folder importada exitosamente, se procede a importar la siguiente entidad";

                            var resultFolder = new
                            {
                                state = importResultFolder.IsValid && importResultFolder.IsSuccess,
                                initial = !importResultFolder.final ? model.InitImport + model.BatchSizeImport : 1,
                                batchSizeValue = model.BatchSizeImport,
                                final = importResultFolder.final,
                                message = htmlMessageFinalFolder,
                                entityImport = !importResultFolder.final ? "folder" : "casefoldertype"

                            };

                            model.TrdDataXmlImport.Dispose();
                            model.TrdDataXmlImport = null;
                            importResultOrganization = null;

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            GC.Collect();

                            return Json(resultFolder, JsonRequestBehavior.AllowGet);

                        
                        case "casefoldertype":
                            var importProviderCaseFolderType = ServiceLocator.Current.GetInstance<ImportProvider>();
                            var serializerCaseFolderType = importProviderCaseFolderType.GetImporter(typeof(CaseFolderType));
                            var importResultCaseFolderType = serializerCaseFolderType.Deserialize(model.TrdDataXmlImport, model.Overwrite, string.Empty, model.InitImport, model.BatchSizeImport);

                            var messageCasefolderType = string.Format("<p><strong> Entidad 3 : Importación de {0}</strong></p>", this.Resource("Document, CaseFolderType"));
                            importResultCaseFolderType.ImportMessages.Insert(0, messageCasefolderType);

                            var htmlMessageFinalCaseFolderType = "";
                            if (importResultCaseFolderType.ImportMessages.Any())
                            {
                                htmlMessageFinalCaseFolderType = string.Join("", importResultCaseFolderType.ImportMessages);
                            }
                            else
                                htmlMessageFinalCaseFolderType = "Entidad CaseFolderType importada exitosamente, se procede a importar la siguiente entidad";

                            var resultCaseFolderType = new
                            {
                                state = importResultCaseFolderType.IsValid && importResultCaseFolderType.IsSuccess,
                                initial = !importResultCaseFolderType.final ? model.InitImport + model.BatchSizeImport : 1,
                                batchSizeValue = model.BatchSizeImport,
                                final = importResultCaseFolderType.final,
                                message = htmlMessageFinalCaseFolderType,
                                entityImport = !importResultCaseFolderType.final ? "casefoldertype" : "documenttype"

                            };

                            model.TrdDataXmlImport.Dispose();
                            model.TrdDataXmlImport = null;
                            importResultOrganization = null;

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            GC.Collect();

                            return Json(resultCaseFolderType, JsonRequestBehavior.AllowGet);

                        case "documenttype":
                            var importProviderDocumentType = ServiceLocator.Current.GetInstance<ImportProvider>();
                            var serializerDocumentType = importProviderDocumentType.GetImporter(typeof(DocumentType));
                            var importResultDocumentType = serializerDocumentType.Deserialize(model.TrdDataXmlImport, model.Overwrite, string.Empty, model.InitImport, model.BatchSizeImport);

                            var messageDocumentType = string.Format("<p><strong> Entidad 4 : Importación de {0}</strong></p>", this.Resource("Document, DocumentType"));
                            importResultDocumentType.ImportMessages.Insert(0, messageDocumentType);

                            var htmlMessageFinalDocumentType = "";
                            if (importResultDocumentType.ImportMessages.Any())
                            {
                                htmlMessageFinalDocumentType = string.Join("", importResultDocumentType.ImportMessages);
                            }
                            else
                                htmlMessageFinalFolder = "Entidad DocumentType importada exitosamente, se procede a importar la siguiente entidad";

                            var resultDocumentType = new
                            {
                                state = importResultDocumentType.IsValid && importResultDocumentType.IsSuccess,
                                initial = !importResultDocumentType.final ? model.InitImport + model.BatchSizeImport : 1,
                                batchSizeValue = model.BatchSizeImport,
                                final = importResultDocumentType.final,
                                message = htmlMessageFinalDocumentType,
                                entityImport = !importResultDocumentType.final ? "documenttype" : "casefolderelement"

                            };

                            model.TrdDataXmlImport.Dispose();
                            model.TrdDataXmlImport = null;
                            importResultOrganization = null;

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            GC.Collect();

                            return Json(resultDocumentType, JsonRequestBehavior.AllowGet);

                        case "casefolderelement":
                            var importProviderHolder = ServiceLocator.Current.GetInstance<ImportProvider>();
                            var serializerHolder = importProviderHolder.GetImporter(typeof(CaseFolderElement));
                            var importResultHolder = serializerHolder.Deserialize(model.TrdDataXmlImport, model.Overwrite, string.Empty, model.InitImport, model.BatchSizeImport);

                            var entityImport = !importResultHolder.final ? "holders" : "";

                            if (importResultHolder.final && string.IsNullOrEmpty(entityImport))
                            {
                                if (model.Id != Guid.Empty)
                                {
                                    var trdVersion = TrdVersionService.GetTrdVersion(model.Id);
                                    model.TrdDataXmlImport.Position = 0;
                                    byte[] xmlBytes = ConvertStreamToByteArray(model.TrdDataXmlImport);
                                    string xmlContent = System.Text.Encoding.UTF8.GetString(xmlBytes);
                                    var xmlTrdData = XDocument.Parse(xmlContent);

                                    // Crear el nuevo XML con la estructura deseada
                                    XDocument newXml = new XDocument(
                                        new XDeclaration("1.0", "UTF-8", "yes"), // Cabecera XML
                                        new XElement("root",
                                            new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"), // Namespace xsi
                                            new XElement("entities")  // Aquí se crea la etiqueta <entities>
                                        )
                                    );

                                    foreach (var element in xmlTrdData.Descendants("entities").Elements().Where(e => e.Name.LocalName == "folder" || e.Name.LocalName == "documenttype"))
                                    {
                                        string entityType = string.Empty;
                                        string parent = string.Empty;

                                        var trdVersionLabel = element.Element("TrdVersion")?.Value ?? string.Empty;

                                        if (trdVersion.VersionLabel.ToLower() != trdVersionLabel.ToLower()) continue;

                                        if (element.Name.LocalName.ToLower() == "folder")
                                        {
                                            var entityTypexml = element.Element("EntityType")?.Value ?? "Unknown"; // Obtenemos el valor de EntityType

                                            entityTypexml = entityTypexml.RemoveAccents().ToLower();


                                            switch (entityTypexml)
                                            {
                                                case "seccion":
                                                    entityType = "sede";
                                                    break;
                                                case "subseccion":
                                                    entityType = "dependency";
                                                    break;
                                                case "serie":
                                                    entityType = "serie";
                                                    break;
                                                case "subserie":
                                                    entityType = "subserie";
                                                    break;
                                                case "fondo":
                                                    entityType = "sede";
                                                    break;
                                                default:
                                                    entityType = "subserie";
                                                    break;
                                            }

                                            parent = element.Element("Parent")?.Value ?? string.Empty;

                                        }
                                        else if (element.Name.LocalName.ToLower() == "documenttype")
                                        {
                                            string parentCode = element.Element("Parent")?.Value ?? string.Empty;
                                            //var docType = DocumentService.GetDocumentType(parentCode);
                                            //if (docType == null)
                                            //    continue;
                                            entityType = "documenttype";
                                            parent = element.Element("Parent")?.Value ?? string.Empty;
                                        }


                                        var name = element.Element("Name")?.Value ?? string.Empty;
                                        var newCode = element.Element("NewCode")?.Value ?? string.Empty;
                                        string code =  element.Element("Code")?.Value ?? string.Empty;



                                        string codeValid = newCode;
                                        if (string.IsNullOrEmpty(codeValid))
                                            codeValid = code;

                                        if (string.IsNullOrEmpty(codeValid)) continue;

                                        var items = newXml.Descendants("entities").Elements().Where(e => e.Name.LocalName == "entity");

                                        if (items.Any())
                                        {
                                            bool codeExists = items.Descendants("code").Any(c => c.Value == codeValid);
                                            if (codeExists)
                                                continue;
                                        }
                                        


                                        var entityElement = new XElement("entity",
                                                new XElement("type", entityType)
                                            );

                                        // Agregar etiquetas solo si no están vacías
                                        if (!string.IsNullOrEmpty(name))
                                        {
                                            entityElement.Add(new XElement("name", name));
                                        }

                                        if (!string.IsNullOrEmpty(newCode))
                                        {
                                            entityElement.Add(new XElement("code", newCode));
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrEmpty(code))
                                            {
                                                entityElement.Add(new XElement("code", code));
                                            }
                                        }

                                        if (!string.IsNullOrEmpty(parent))
                                        {
                                            entityElement.Add(new XElement("parent", parent));
                                        }

                                        newXml.Root.Element("entities").Add(entityElement);

                                    }

                                    XmlDocument xmlDocument = new XmlDocument();
                                    xmlDocument.LoadXml(newXml.ToString());

                                    // Crear un MemoryStream para guardar el archivo XML
                                    MemoryStream memoryStream = new MemoryStream();
                                    XmlWriterSettings settings = new XmlWriterSettings
                                    {
                                        Encoding = Encoding.UTF8,
                                        Indent = true,
                                        IndentChars = "    ",
                                        NewLineChars = "\r\n"
                                    };

                                    using (XmlWriter xmlWriter = XmlWriter.Create(memoryStream, settings))
                                    {
                                        xmlDocument.Save(xmlWriter);
                                    }

                                    memoryStream.Seek(0, SeekOrigin.Begin);

                                    //Ordenamiento de Trd

                                    var serializer = new XmlSerializer(typeof(XmlTRDRootSerializer));

                                    var reader = XmlReader.Create(memoryStream);
                                    XmlTRDRootSerializer trdSerialized = null;
                                    try
                                    {
                                        trdSerialized = serializer.Deserialize(reader) as XmlTRDRootSerializer;
                                    }
                                    finally
                                    {
                                        reader.Close();
                                    }

                                    var entities = ToolsTrdVersion.TrdEntityOrderByParent(trdSerialized.Entities.Value.ToList());


                                    // Crear el nuevo XML con la estructura deseada
                                    XDocument orderedXml = new XDocument(
                                        new XDeclaration("1.0", "UTF-8", "yes"),
                                        new XElement("root",
                                            new XAttribute(XNamespace.Xmlns + "xsi", "http://www.w3.org/2001/XMLSchema-instance"),
                                            new XElement("entities")
                                        )
                                    );

                                    // Recorrer la lista ordenada
                                    foreach (var entityOut in entities)
                                    {
                                        var entityElement = new XElement("entity",
                                            new XElement("type", entityOut.Type)
                                        );

                                        entityElement.Add(new XElement("name", entityOut.Name));

                                        entityElement.Add(new XElement("code", entityOut.Code));

                                        entityElement.Add(new XElement("parent", entityOut.Parent));

                                        orderedXml.Root.Element("entities").Add(entityElement);
                                    }

                                    MemoryStream outputMemoryStream = new MemoryStream();
                                    XmlWriterSettings settingsOut = new XmlWriterSettings
                                    {
                                        Encoding = Encoding.UTF8,
                                        Indent = true,
                                        IndentChars = "    ",
                                        NewLineChars = "\r\n"
                                    };

                                    using (XmlWriter xmlWriter = XmlWriter.Create(outputMemoryStream, settingsOut))
                                    {
                                        orderedXml.Save(xmlWriter);
                                    }

                                    outputMemoryStream.Seek(0, SeekOrigin.Begin);


                                    string moduleName = "TRD";

                                    var fullName = trdVersion.GetType().FullName;
                                    if (trdVersion.ToString() == "Adapting.Document.Domain.TrdVersion")
                                    {
                                        fullName = "Versión de TRD/TVD";
                                    }

                                    var currentIP = "127.0.0.1"; // Localhost, if not hosted

                                    if (System.Web.Hosting.HostingEnvironment.IsHosted)
                                    {
                                        currentIP = System.Web.HttpContext.Current.Request.UserHostAddress;
                                    }

                                    var logEntry = new EventLog
                                    {
                                        UserName = trdVersion.Author,
                                        Action = EventAction.ImportTrdData,
                                        Date = DateTime.Now.ToUniversalTime(),
                                        Ip = currentIP,
                                        Target = AuditListener.GetTargetByType(typeof(TrdVersion)),
                                        TargetName = fullName,
                                        TargetId = trdVersion.Id,
                                        Description = string.Format("Importación de entidad ({0}) - Nombre del fichero: {1} - Tamaño del fichero:  {2} - Autor: {3}", moduleName, "InsumoTrdData.xml", FormatFileSize(outputMemoryStream.Length), HttpContext.User.Identity.Name),
                                        Module = moduleName,
                                        Parameters = new EventData(new Dictionary<string, KeyValuePair<object, object>>())
                                    };

                                    var eventLog = EventLogRepository.SaveOrUpdate(logEntry);


                                    var files = contentService.FindAllFiles().Where(x => x.Code == trdVersion.VersionLabel);
                                    foreach (var filePhysical in files)
                                    {
                                        var repository = repositoryService.GetRepository(filePhysical.RepositoryName);
                                        repository.RemoveContent(filePhysical.Path);
                                    }


                                    var pathtrd = $"TrdFile/{trdVersion.Id}/";
                                    var file = new Adapting.Core.Contents.File
                                    {
                                        Code = trdVersion.VersionLabel,
                                        Size = outputMemoryStream.Length,
                                        Name = "InsumoTrdData.xml",
                                        MimeType = MimeHelper.MimeType("InsumoTrdData.xml"),
                                        Path = pathtrd + eventLog.Id + "_InsumoTrdData.xml",
                                        RepositoryName = FileRepository.ImportRepository

                                    };

                                    RepositoryService.GetRepository(FileRepository.ImportRepository).SaveContent(outputMemoryStream, file);

                                    contentService.SaveFile(file, true);


                                    if (eventLog != null)
                                    {
                                        var message = string.Format("Importación de entidad ({0}) - Nombre del fichero: InsumoTrdData.xml - Tamaño del fichero:  {1} - Autor: {2} -  <a href='{3}'>Ir a la Auditoria</a> - <a href='{4}'>Cargar nodo independiente</a>", moduleName, memoryStream.Length, HttpContext.User.Identity.Name, Geturl() + eventLog.Id, HttpContext.Request.UrlReferrer);
                                        importResultHolder.ImportMessages.Add(message);
                                    }

                                    trdVersion.LoadingInputTrd = true;
                                    TrdVersionService.SaveOrUpdateTrdVersion(trdVersion);
                                }
                            }


                            var messageHolder = string.Format("<p><strong> Entidad 5 : Importación de {0}</strong></p>", this.Resource("Document, CaseFolderElement"));
                            importResultHolder.ImportMessages.Insert(0, messageHolder);

                            var htmlMessageFinalHolder = "";
                            if (importResultHolder.ImportMessages.Any())
                            {
                                htmlMessageFinalHolder = string.Join("", importResultHolder.ImportMessages);
                            }
                            else
                                htmlMessageFinalHolder = "Entidad CaseFolderElement importada exitosamente, se procede a importar la siguiente entidad";

                            var resultHolder = new
                            {
                                state = importResultHolder.IsValid && importResultHolder.IsSuccess,
                                initial = !importResultHolder.final ? model.InitImport + model.BatchSizeImport : 1,
                                batchSizeValue = model.BatchSizeImport,
                                final = importResultHolder.final,
                                message = htmlMessageFinalHolder,
                                entityImport = !importResultHolder.final ? "casefolderelement" : ""

                            };

                            model.TrdDataXmlImport.Dispose();
                            model.TrdDataXmlImport = null;
                            importResultOrganization = null;

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            GC.Collect();

                            return Json(resultHolder, JsonRequestBehavior.AllowGet);
                    }

                }


                return Json(new { state = false, final = true }, JsonRequestBehavior.AllowGet);

            }
            else
            {
                return Json(new { state = false, final = true }, JsonRequestBehavior.AllowGet);
            }
        }


        public string Geturl()
        {
            var url = HttpContext.Request.Url.ToString();
            var NewUrl = url.Split('/');
            NewUrl[NewUrl.Length - 3] = "Core";
            NewUrl[NewUrl.Length - 2] = "EventLog";
            NewUrl[NewUrl.Length - 1] = "Show";
            var last = string.Empty;
            foreach (var e in NewUrl)
            {
                last += string.Format($"{e}/");
            }

            return last;

        }

        private string FormatFileSize(long bytes)
        {
            const int unit = 1024;
            if (bytes < unit) { return $"{bytes} B"; }

            var exp = (int)(Math.Log(bytes) / Math.Log(unit));
            return $"{bytes / Math.Pow(unit, exp):F2} {("KMGTPE")[exp - 1]}B";
        }


        [RequiresPermission("Download")]
        public FileResult TrdDataInput()
        {
            try
            {
                var id = Request.QueryString["id"];
                Guid.TryParse(id, out Guid trdVersionId);
                TrdVersion trdVersion = TrdVersionService.GetTrdVersion(trdVersionId);
                if (trdVersion == null)
                    return File(new byte[0], "application/xml", "TrdDataInput.xml");

                var file = contentService.FindAllFiles().Where(x=> x.Code == trdVersion.VersionLabel).OrderByDescending(x=>x.DateCreated).FirstOrDefault();

                if (file == null)
                    return File(new byte[0], "application/xml", "TrdDataInput.xml");


                var filePath = GetFilePath(file.Path);

                // Leer el archivo XML
                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

                // Devolver el archivo como resultado
                return File(fileBytes, "application/xml", "TrdDataInput.xml");
            }
            catch (Exception)
            {
                return File(new byte[0], "application/xml", "TrdDataInput.xml");
            }


        }
        private string GetFilePath(string path)
        {
            var rep = RepositoryService.GetRepository(FileRepository.ImportRepository);
            return rep.GetFullPath(path);
        }


        [IsVisible]
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("Delete")]
        public ActionResult DeleteInputTrd(Guid versionId)
        {
            var trdversion = TrdVersionService.GetTrdVersion(versionId);

            if (trdversion != null)
            {
                var files = contentService.FindAllFiles().Where(x => x.Code == trdversion.VersionLabel);
                foreach (var file in files)
                {
                    var repository = repositoryService.GetRepository(file.RepositoryName);
                    repository.RemoveContent(file.Path);
                }
                
                trdversion.LoadingInputTrd = false;

                TrdVersionService.SaveOrUpdateTrdVersion(trdversion);

                AuditService.RegisterEntityAction(EventAction.Delete, HttpContext.User, trdversion, trdversion.Id, "Eliminación de fichero de insumo TrdData");

                return Json(new { status = true });
            }

            return Json(new { status = false, msg = "La version no exite" });
        }

        #endregion
    }
}
