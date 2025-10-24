using System.Globalization;
using System.Threading;
using System.Web.Routing;
using Adapting.Common.Culture;
using Adapting.Common.Exceptions;
using Adapting.Common.Lucene;
using Adapting.Core.Metadata;
using Adapting.Core.Template;
using Adapting.Core.Web.Attributes;
using Adapting.Core.Web.Settings;
using Adapting.Core.Web.Helpers;
using Adapting.Core.Workflow;
using Adapting.Document.Helpers;
using Adapting.Network.Services;
using Lucene.Net.Index;
using Lucene.Net.Search;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Domain;
    using Models;
    using Services;

    [Area("Document")]
    [ManagesEntity("RequestForm")]
    public class RequestFormController : CommonController<RequestForm, Guid, RequestFormListViewModel, RequestFormViewModel>
    {
        public IRequestFormService RequestFormService { get; set; }

        public IDocumentService DocumentService { get; set; }

        public IContentService ContentService { get; set; }

        public IUserService UserService { get; set; }

        public IWorkflowService WorkflowService { get; set; }

        public ICustomFieldService CustomFieldService { get; set; }

        protected override void OnList(RequestFormListViewModel model)
        {
            UpdateModel(model);
            model.ListInfo.SetDefaults("Name", false);

            model.QueryItems = RequestFormService.FindAllRequestForm();
        }

        protected override IViewFilter<RequestForm> BindFilter()
        {
            return null;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(RequestFormListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(RequestFormListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override RequestForm LoadItem(RequestFormViewModel model)
        {
            if (model.Id == Guid.Empty)
            {
                var rf = RequestFormService.GetRequestForm(model.Code);
                if (rf != null)
                {
                    model.Id = rf.Id;
                }
                return rf;
            }
            else
            {
                return RequestFormService.GetRequestForm(model.Id);
            }
        }

        protected override void LoadFormModelData(RequestFormViewModel model)
        {
            
        }

        protected override void OnNew(RequestFormViewModel model)
        {
            var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();

            var allTemplates = templateService.FindAllTemplatesByEntityAndType(TemplateEntity.RequestForm, TemplateType.Content).OrderBy(x => x.Name);

            model.AllTemplates = new SelectList(allTemplates, "Id", "Name", model.Item.Template != null ? model.Item.Template.Id : Guid.Empty);
        }

        protected override void OnEdit(RequestFormViewModel model)
        {
            var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();

            var allTemplates = templateService.FindAllTemplatesByEntityAndType(TemplateEntity.RequestForm, TemplateType.Content).OrderBy(x => x.Name);

            model.AllTemplates = new SelectList(allTemplates, "Id", "Name", model.Item.Template != null ? model.Item.Template.Id : Guid.Empty);
        }

        protected override void OnSave(RequestFormViewModel model, RequestForm item)
        {
            //Por prevensión, se quitan los espacios
            item.Code = item.Code.Replace(" ", "");

            RequestFormService.SaveRequestForm(item);
        }

        protected override void OnDelete(RequestFormViewModel model, RequestForm item)
        {
            RequestFormService.DeleteRequestForm(item);
        }

        protected override void OnShow(RequestFormViewModel model)
        {
            
        }

        protected override IList<ListAction> GetFormActions(RequestFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner) || AuthorizationService.CheckAccess(HttpContext.User, new[] { "RequestForm_Edit" }))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
            }

            return actions;
        }

        protected override ListAction GetCancelAction(RequestFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, BackTo", this.Resource("Core, List").ToLower()), new { controller = "RequestForm" });
        }

        protected override IList<RelatedAction> GetFormRightTabs(RequestFormViewModel model)
        {
            return GetFormRightTabs(model, "BasicData");
        }

        protected IList<RelatedAction> GetFormRightTabs(RequestFormViewModel model, string selectedTab)
        {

            var tabs = new List<RelatedAction>();

            if (!model.IsNew())
            {
                tabs.Add(new RelatedAction(this.Resource("Core, Design"),
                                            this.Url.Action("Design", "RequestForm", new { Id = model.Item.Id }),
                                            new { Class = string.Format("{0}", selectedTab == "RequestFormDesign" ? "selected" : string.Empty) }, string.Empty));
            }

            return tabs;
        }

        protected override IList<RelatedAction> GetFormLeftTabs(RequestFormViewModel model)
        {
            return GetFormLeftTabs(model, "BasicData");
        }

        private IList<RelatedAction> GetFormLeftTabs(RequestFormViewModel model, string selectedTab)
        {
            return new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","RequestForm",new {Id=model.Item.Id}),
                                          new {Class= string.Format("tabgrande {0}", selectedTab == "BasicData" ? "selected" : string.Empty)},string.Empty)
                                      };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(RequestFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvaliable(string code)
        {
            return Json(!RequestFormService.ExistsRequestForm(code));
        }

        [RequiresPermission("View")]
        public ActionResult Design(RequestFormViewModel model)
        {
            model.Item = LoadItem(model);

            model.LeftTabsActions = GetFormLeftTabs(model, "RequestFormDesign");
            model.RigthTabsActions = GetFormRightTabs(model, "RequestFormDesign");

            model.RelatedActions = GetFormRelatedActions(model);
            model.PageInfo = GetPageInfo(model);

            return View("Design", model);
        }

        [RequiresPermission("View")]
        public ActionResult Render(RequestFormViewModel model)
        {
            model.Item = LoadItem(model);
            model.PageInfo = GetPageInfo(model);
            
			//Info para subir el archivo
            model.UploadFileForm = model.UploadFileForm ?? new UploadFileFormViewModel();
            model.UploadFileForm.MaxFileSize = GlobalSettings.Current.MaxFileSize;
            model.UploadFileForm.SupportedExtensions =
                DocumentSettings.Current.SupportedDocumentExtensions.Select(x => "." + x).ToString(",");
            model.UploadFileForm.MaxFiles = 99;
            model.UploadFileForm.CanDelete = true;

			model.DocumentCreatedId = (TempData["documentId"] != null) ? TempData["documentId"].ToString() : "";

            return View("Render", model);
        }

        [RequiresPermission("")]
        public ActionResult RenderAnonymus(RequestFormViewModel model)
        {
            model.Item = LoadItem(model);
            
            model.Body = RequestFormService.RenderRequestForm(model.Item, BaseUrlHelper.GetBaseUrl(HttpContext), this);

            model.PageInfo = new PageInfo { Title = string.IsNullOrEmpty(model.Item.Name) ? string.Empty : model.Item.Name };
            
            return View("RenderWithoutUser", model);
        }
        
       [RequiresPermission("")]
        public ActionResult SearchRequestFormAnonymus(RequestFormViewModel model)
        {
            var templateService = ServiceLocator.Current.GetInstance<ITemplateService>();

            var template = templateService.GetTemplate(model.Id);

            model.Body = RequestFormService.RenderSearchRequestForm(template, BaseUrlHelper.GetBaseUrl(HttpContext), this);

            model.PageInfo = new PageInfo { Title = "Buscador PQRS" };

            return View("RenderSearchRequestForm", model);
        }

        [RequiresPermission("")]
        public ActionResult RenderResultSearch(RequestFormViewModel model)
        {
            const string sv = "svField{0}";
            const string sf = "sfField{0}";
            const string type = "sfType{0}";
            var index = 1;
            var codeKey = string.Format(sf, index);
            var valueKey = string.Format(sv, index);
            var typeKey = string.Format(type, index);
            
            var result = new BooleanQuery();
            var aux = new BooleanQuery();
            while (ValueProvider.GetValue(codeKey) != null)
            {
                switch (ValueProvider.GetValue(typeKey).AttemptedValue.ToLower())
                {
                    case "int":
                        int min ;
                        int? intSearch = 0;
                        if (int.TryParse(ValueProvider.GetValue(valueKey).AttemptedValue, out min))
                        {
                            intSearch = min;
                        }

                        Query fieldQuery = SearchUtils.GetIntQuery(intSearch, null, OperatorSearchType.Equal, ValueProvider.GetValue(codeKey).AttemptedValue, string.Empty);
                        aux.Add(fieldQuery, BooleanClause.Occur.MUST);
                        break;
                    default:
                        aux.Add(new TermQuery(new Term(ValueProvider.GetValue(codeKey).AttemptedValue, ValueProvider.GetValue(valueKey).AttemptedValue)), BooleanClause.Occur.MUST);
                        break;
                }
                
                index++;
                codeKey = string.Format(sf, index);
                valueKey = string.Format(sv, index);
                typeKey = string.Format(type, index);
            }
            result.Add(aux,BooleanClause.Occur.MUST);
            Query query = result;

            var searchService = ServiceLocator.Current.GetInstance<ISearchService>();

            var resultSearch = searchService.Search<Document>(query);

            var document = resultSearch.FirstOrDefault();

            if (document != null)
            {
                return RedirectToAction("RenderAnonymus", "Documents", new { Id = document.Id });      
            }
            TempData[MessageType.Warning] = this.Resource("Document, NotFoundRequestForm");
            return RedirectToAction("SearchRequestFormAnonymus", new {id = model.Id});
        }

        [RequiresPermission("")]
        public ActionResult CreateDocument(RequestFormViewModel model)
        {
            model.Item = LoadItem(model);
            
            if (!string.IsNullOrWhiteSpace(model.EntityTypeCode))
            {
                var docType = DocumentService.GetDocumentType(new Guid(model.EntityTypeCode));
                if (docType != null)
                {
                    const DocumentRegistryMode mode = DocumentRegistryMode.Normal;
                    var user = new UserPrincipal(model.Item.DefaultUser);

                    var document = new Document();
                    
                    document.Code = DocumentService.GenerateDocumentCode(docType, docType.DefaultFolder, mode, true);

                    document.Mode = mode;

                    document.Title = new CultureString(Thread.CurrentThread.CurrentCulture.ToString(), string.Format("{0} {1}", docType.Name.SingleString, DateTime.Now.ToLocalTime()));

                    document.Name = string.Format("{0} {1}", docType.Name.SingleString, DateTime.Now.ToLocalTime());
                    
                    document.Description =
                new CultureString(Thread.CurrentThread.CurrentCulture.ToString(),
                    string.Format("Este documento ha sido creado automáticamente a partir del formulario externo con código: {0}.",
                    model.Item.Code));
                    
                    document.Author = user.Identity.Name;
                    
                    document.EntityType = docType;

                    if (document.EntityType.AssociatedWorkflowId != Guid.Empty)
                    {
                        document.EntityType.Workflow = WorkflowService.GetWorkflow(document.EntityType.AssociatedWorkflowId);
                    }
                    document.WorkflowStateDate = DateTime.Now;

                    document.VersionSerieId = Guid.NewGuid();
                    document.VersionLabel = "1.0";
                    document.VersionDetail = "Original document";
                    document.IsActiveVersion = true;

                    DocumentService.SaveAboxStep1Document(document, false);

                    //Record
                    if (DocumentSettings.Current.HasRecords && ((DocumentType)document.EntityType).Record && document.MainFile != null)
                    {
                        document.IsRecord = true;
                        document.RecordDateCreated = DateTime.Now.ToUniversalTime();
                        document.RecordAuthor = document.Author;
                        document.RecordDateHashChecked = DateTime.Now.ToUniversalTime();
                    }

                    //Aquí se añade el anexo Principal en caso que se necesite

                    DocumentService.SaveAboxStep2Document(document);

                    //Capture Data
                    var deviceCode = model.Item.Code;
                    DocumentService.SetCaptureValues(document, deviceCode, DocumentCaptureMetadata.FormNewName);
                    DocumentService.SetRegistryCaptureValues(document, deviceCode, document.Code);

                    //RequestForm Data
                    SetRequestFormValues(document, model.Item);

                    if (document.EntityType.AssociatedWorkflowId != Guid.Empty)
                    {
                        if (document.WorkflowId != Guid.Empty)
                        {
                            if (string.IsNullOrEmpty(document.WorkflowState))
                            {
                                var initialState = WorkflowService.GetAllPossibleInitialStates(document).FirstOrDefault();
                                if (initialState != null)
                                {
                                    document.WorkflowState = initialState.StateName;
                                }
                            }

                            var context = new WorkflowContextBase()
                            {
                                Content = document,
                                User = user,
                                Comments = new CultureString(CultureInfo.CurrentUICulture.Name, this.Resource("Document, WorkflowInit"))
                            };

                            WorkflowService.OnCreateItemWithWorkflow(document, context);
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(model.DocumentIdToRelation))
                    {
                        var target = DocumentService.GetDocument(new Guid(model.DocumentIdToRelation));
                        if (target != null)
                        {

                            var relation = new ContentRelation { Source = document, Target = target };
                            if (!document.HasRelations)
                            {
                                document.HasRelations = true;
                            }
                            ContentService.SaveContentRelation(relation);

                            var relation2 = new ContentRelation { Source = target, Target = document };
                            if (!target.HasRelations)
                            {
                                target.HasRelations = true;
                                DocumentService.SaveDocument(target, false);
                            }
                            ContentService.SaveContentRelation(relation2);
                        }
                    }

                    DocumentService.SaveDocument(document, true);
                    TempData["documentId"] = document.Id.ToString();

                    //Creación de anexos
                    CreateAnnexes(model,document);


                    if (model.GoAnonymus)
                    {
                        return RedirectToAction("RenderAnonymus", "Documents", new { Id = document.Id });    
                    }
                }
            }
            
            return RedirectToAction("Render", new RouteValueDictionary( new { id = model.Item.Id }));
        }

        private void CreateAnnexes(RequestFormViewModel model, Document document)
        {
            var annexController = DependencyResolver.Current.GetService<DocumentAnnexesController>();
            annexController.ControllerContext = new ControllerContext(this.Request.RequestContext, annexController);

            var count = 0;
            foreach (var guid in model.FileTempToAnnexes)
            {
                var annex = ContentService.GetFile(guid);
                if (annex != null)
                {
                    count++;
                    DocumentAnnexFormViewModel annexModel = new DocumentAnnexFormViewModel
                    {
                        Item = new File
                        {
                            Path = document.Id + "_" + annex.Path,
                            Name = annex.Name,
                            Code = document.Code + "_" + count,
                            Language = document.Language
                        },
                        Document = document,
                        DocumentCode = document.Code,
                        UploadFileForm = new UploadFileFormViewModel
                        {
                            FileTempId = annex.Id,
                            File = annex,
                            FileName = annex.Name
                        }
                    };
                    annexController.Save(annexModel);
                }

            }
        }

        private void SetRequestFormValues(Document document, RequestForm requestForm)
        {
            foreach (var rqfield in requestForm.Fields)
            {
                if (rqfield.DocTypeFieldCode.Keys.Contains(document.EntityType))
                {
                    var valueKey = string.Format(RequestFormFieldExtensions.ProviderFieldConstant,rqfield.Id);
                    if (ValueProvider.GetValue(valueKey) != null)
                    {
                        var field = rqfield.DocTypeFieldCode[document.EntityType];
                        var value = ValueProvider.GetValue(valueKey).AttemptedValue;
                        document.SetFieldValue(field, value);
                    }
                }
            }
        }


        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public JsonResult AddOrUpdateField(string requestFormId, string rqFieldId, string type, string attr, string value)
        {
            if (requestFormId == "")
                return Json(new { error = true, message = "RFID faltante" });

            try {

                if (string.IsNullOrWhiteSpace(rqFieldId))
                {
                    var requestForm = RequestFormService.GetRequestForm(new Guid(requestFormId));

                    var position = requestForm.Fields != null ? requestForm.Fields.Count + 1 : 1;

                    RequestFormField rqField = new RequestFormField()
                    {
                        RequestForm = requestForm,
                        Position = position,
                        Type = "DropDownList"
                    };

                    rqField = RequestFormService.SaveRequestFormField(rqField);

                    return Json(new {error = false, message = "Campo creado con exito", id = rqField.Id});
                }
                else
                {
                    var requestForm = RequestFormService.GetRequestForm(new Guid(requestFormId));
                    var htmlCode = "";
                    var hasDataBox = false;
                        var rqFormField = requestForm.Fields.FirstOrDefault(x => x.Id == int.Parse(rqFieldId));
                        rqFormField.HtmlText = value;

                        if (!string.IsNullOrWhiteSpace(type))
                        {
                            rqFormField.Type = type;
                        }

                        htmlCode = RequestFormFieldExtensions.GetHtmlResult(rqFormField.Type, rqFieldId, value, out hasDataBox);
                        rqFormField.HtmlCode = htmlCode;
                        return Json(new { error = false, message = "Actualización del campo (" + attr + ") realizado con exito", htmlCode, htmlText = rqFormField.HtmlText, hasDataBox });
                }
            }
            catch (Exception e)
            {
                return Json(new { error = true, message = e.Message });
            }
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowMetadataPopup(RequestFormViewModel model)
        {
            model.Item=LoadItem(model);
            return View("MetadataPopup", model);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public JsonResult AddRequestFormField(string rqFieldId, string fieldId, string entTypeId)
        {
            try
            {
                var rqField = RequestFormService.GetRequestFormField(int.Parse(rqFieldId));
                if (rqField.DocTypeFieldCode.Keys.All(x => x.Id.ToString() != entTypeId))
                {
                    var docType = DocumentService.GetDocumentType(Guid.Parse(entTypeId));
                    var field = CustomFieldService.GetField(int.Parse(fieldId));
                    rqField.DocTypeFieldCode.Add(docType,field);

                    return Json(new
                    {
                        error = false, 
                        entitytype = new { name = docType.Name.SingleString, code = docType.Code},
                        schema = new { name = field.Schema.Name.SingleString, code = field.Schema.Code },
                        field = new { name = field.Name.SingleString, code = field.Code }
                    });
                }
                else
                {
                    return Json(new { error = true, message = "Seleccione otro tipo documental." });
                }
            }
            catch (Exception e)
            {
                return Json(new { error = true, message = e.Message });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public JsonResult DeleteRequestFormField(string rqFieldId, string fieldId, string entTypeId)
        {
            try
            {
                var rqField = RequestFormService.GetRequestFormField(int.Parse(rqFieldId));
                var toDelete = rqField.DocTypeFieldCode.FirstOrDefault(x => x.Value.Id.ToString() == fieldId && x.Key.Id.ToString() == entTypeId);
                rqField.DocTypeFieldCode.Remove(toDelete);
                return Json(new { error = false });
            }
            catch (Exception e)
            {
                return Json(new { error = true, message = e.Message });
            }
        }

    }
}
