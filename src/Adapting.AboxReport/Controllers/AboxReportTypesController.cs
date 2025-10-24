namespace Adapting.AboxReport.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Metadata;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Domain;
    using Models;
    using Services;

    [Area("AboxReport")]
    [ManagesEntity("AboxReportType")]
    public class AboxReportTypesController :
        CommonController<AboxReportType, Guid, AboxReportTypeListViewModel, AboxReportTypeFormViewModel>
    {
        public IAboxReportsService AboxReportService { get; set; }
        public ICustomFieldService CustomFieldService { get; set; }

        protected override void OnList(AboxReportTypeListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);
            model.Items = AboxReportService.FindAllAboxReportType();
        }

        protected override IViewFilter<AboxReportType> BindFilter()
        {
            return null;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("AboxReport, Delete"),
                                          this.Resource("AboxReport, AlertDelete"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(AboxReportTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(AboxReportTypeListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override AboxReportType LoadItem(AboxReportTypeFormViewModel model)
        {
            return AboxReportService.GetAboxReportType(model.Id);
        }

        protected override void LoadFormModelData(AboxReportTypeFormViewModel model)
        {
            var entityTranslations = new Dictionary<string, string>();

            entityTranslations.Add("Document", this.Resource("Core, Document"));
            entityTranslations.Add("Folder", this.Resource("Core, Folder"));
            entityTranslations.Add("CaseFolder", this.Resource("Core, CaseFolder"));

            entityTranslations.Add("Container", this.Resource("Core, Container"));
            entityTranslations.Add("Service", this.Resource("Core, Service"));

            model.Entities = new SelectList(entityTranslations.OrderBy("Value"), "Key", "Value", model.Item.Entity);
        }

        protected override void OnNew(AboxReportTypeFormViewModel model)
        {
        }

        protected override void OnEdit(AboxReportTypeFormViewModel model)
        {
        }

        protected override void OnSave(AboxReportTypeFormViewModel model, AboxReportType item)
        {
            AboxReportService.SaveOrUpdateAboxReportType(item);
        }

        protected override void OnDelete(AboxReportTypeFormViewModel model, AboxReportType item)
        {
            try
            {
                AboxReportService.DeleteAboxReportType(item);
                TempData[MessageType.Success] = this.Resource("AboxReport, AboxReportTypeDeleteSuccess");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override void OnShow(AboxReportTypeFormViewModel model)
        {
        }

        protected override IList<ListAction> GetFormActions(AboxReportTypeFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] {"AboxReportType_Edit"}))
            {
                actions.Add(new ListAction("Edit", this.Resource("AboxReport, Edit"), new {model.Item.Id}));
            }

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] {"AboxReportType_Delete"}))
            {
                actions.Add(new ListAction("Delete", this.Resource("AboxReport, Delete"),
                                           this.Resource("AboxReport, AlertDelete"),
                                           new {model.Item.Id}));
            }

            return actions;
        }

        protected override ListAction GetCancelAction(AboxReportTypeFormViewModel model)
        {
            return new ListAction("List", this.Resource("AboxReport, Cancel"), new {});
        }

        protected override IList<RelatedAction> GetFormRightTabs(AboxReportTypeFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("AboxReport, Metadata"),
                                             Url.Action("ListFields", "AboxReportTypes", new {model.Item.Id}),
                                             new {Class = "tabgrande "}, string.Empty)
                       };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(AboxReportTypeFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("AboxReport, BasicData"),
                                             Url.Action("Show", "AboxReportTypes", new {model.Id}),
                                             new {Class = "tabgrande selected"}, string.Empty),
                       };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(AboxReportTypeFormViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                         new RelatedAction(this.Resource("Core, Print"), "javascript:print();", "print")
                                     };

            return new List<RelatedActionsGroup>
                       {
                           new RelatedActionsGroup
                               {RelatedActions = relatedActions, Title = this.Resource("Core, Actions")}
                       };
        }

        protected override ActionResult GetListResult(AboxReportTypeListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> { "Id", };

                return new XmlResult<AboxReportType>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            { 
                var properties = new Dictionary<string, string>
                                        {
                                            {"Name", this.Resource("Core, Name")},
                                            {"Code", this.Resource("Core, Code")},
                                            {"Entity", this.Resource("AboxReport, Entity")},
                                            {"Description", this.Resource("AboxReport, Description")},
                                        };

            return new PdfResult(model.Items, "Listado de tipos de informes", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"Entity", this.Resource("AboxReport, Entity")},
                                                {"Description", this.Resource("AboxReport, Description")},
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("AboxReport, AboxReportTypes"),
                                                printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        protected override PageInfo GetPageInfo(AboxReportTypeFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("AboxReport, AboxReportTypes"), this.Resource("Core, New")) : this.Resource("AboxReport, AboxReportTypes") + "," + model.Item.Name,
            };
        }
        
        protected override PageInfo GetListPageInfo(AboxReportTypeListViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("Core, List")
            };
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var aboxReportTypes = new List<AboxReportType>();

            aboxReportTypes.BindCheckBoxList("Ids_Check", ValueProvider, x => AboxReportService.GetAboxReportType(x), this);

            bool error = false;
            string msgError = string.Empty;

            foreach (AboxReportType type in aboxReportTypes)
            {
                try
                {
                    AboxReportService.DeleteAboxReportType(type);
                }
                catch (OperationNotPossibleException ex)
                {
                    msgError += ex.Message + "<br />";
                    error = true;
                }
            }

            if (error)
            {
                TempData[MessageType.Error] = msgError;
            }
            else
            {
                TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToRoute("AboxReportTypes/List");
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Export(AboxReportTypeListViewModel model)
        {
            model.ListInfo = new ListInfo
                                 {
                                     Format = model.Format
                                 };

            return GetListResult(model);
        }
        
        [RequiresPermission("View")]
        public ActionResult ShowPopupMetadataSelector(MetadataSelectorPopupViewModel model, ListInfo listInfo, string schemaId)
        {
            model.ListInfo = listInfo;
            model.Filter = BindMetadataFilter(schemaId);

            List<Schema> schemas = CustomFieldService.FindAllSchemas().Where(x => x.Entity.ToLower() == model.EntityCode.ToLower() || x.Entity.ToLower() == "all").ToList();

            var schemaOrder = schemas.Where(x => x.Entity.ToLower() == "all").ToList();
            schemaOrder.AddRange(schemas.Where(x => x.Entity.ToLower() != "all"));

            Dictionary<string, string> schemasDic = schemaOrder.ToDictionary(x => x.Id.ToString(), x => x.Name.ToString());
            model.Schemas = new SelectList(schemasDic, "Key", "Value", schemaId);

            return View("PopupMetadataSelector", model);
        }

        [RequiresPermission("View")]
        public ActionResult LoadSchemasMetadata(MetadataSelectorPopupViewModel model, ListInfo listInfo, string schemaId)
        {
            model.ListInfo = listInfo;
            model.Filter = BindMetadataFilter(schemaId);

            List<Schema> schemas = CustomFieldService.FindAllSchemas().Where(x => x.Entity.ToLower() == model.EntityCode.ToLower() || x.Entity.ToLower() == "all").ToList();
            Dictionary<string, string> schemasDic = schemas.ToDictionary(x => x.Id.ToString(), x => x.Name.ToString());
            model.Schemas = new SelectList(schemasDic, "Key", "Value", schemaId);

            if (schemaId == null)
            {
                model.All = new List<Field>();
            }
            else
            {
                var fields = new List<Field>();

                foreach (Schema schema in schemas)
                {
                    fields.AddRange(schema.Fields);
                }

                model.All = model.Filter.Apply(fields).ToList();
            }

            return View("PopupMetadataSelectorGrid", model);
        }
        
        private IViewFilter<Field> BindMetadataFilter(string schemaId)
        {
            var filter = new MetadataFilter();

            UpdateModel(filter);

            filter.SchemaId = schemaId;

            return filter;
        }
        
        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleMetadataDelete()
        {
            var aboxReportType = AboxReportService.GetAboxReportType(Guid.Parse(Request.Params["Id"]));

            var fields = new List<Field>();
            fields.BindCheckBoxList("Ids_Check", ValueProvider, x => CustomFieldService.GetField(x), this);

            var error = false;
            var msgError = string.Empty;

            foreach (Field field in fields)
            {
                try
                {
                    AboxReportService.DeleteAboxReportTypeFields(aboxReportType, field);
                }
                catch (OperationNotPossibleException ex)
                {
                    msgError += ex.Message + "<br />";
                    error = true;
                }
            }

            if (error)
            {
                TempData[MessageType.Error] = msgError;
            }
            else
            {
                TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToRoute("AboxReportTypes/Metadata");
        }

        [RequiresPermission("View")]
        public ActionResult SaveFields(AboxReportTypeFormViewModel model, string selectedFieldsIds)
        {
            model.Item = LoadItem(model);

            if (!string.IsNullOrEmpty(selectedFieldsIds))
            {
                foreach (string selectedFieldCode in selectedFieldsIds.Split(','))
                {
                    int result;
                    if (string.IsNullOrEmpty(selectedFieldCode) && !int.TryParse(selectedFieldCode, out result))
                    {
                        continue;
                    }

                    Field field = CustomFieldService.GetField(int.Parse(selectedFieldCode));

                    if (field != null && model.Item.AboxReportTypeFields.All(x => x.Field.Code != field.Code))
                    {
                        var aboxReportTypeField = new AboxReportTypeField();
                        aboxReportTypeField.AboxReportType = model.Item;
                        aboxReportTypeField.Field = field;
                        aboxReportTypeField.Position = model.Item.AboxReportTypeFields.Count + 1;

                        model.Item.AboxReportTypeFields.Add(aboxReportTypeField);
                    }
                }

                AboxReportService.SaveOrUpdateAboxReportType(model.Item);
            }

            return LoadMetadata(model);
        }

        [RequiresPermission("View")]
        public ActionResult ListFields(AboxReportTypeFormViewModel model)
        {
            model.Item = LoadItem(model);

            model.LeftTabsActions = GetFormLeftTabs(model);
            model.RigthTabsActions = GetFormRightTabs(model);
            model.PageInfo = GetPageInfo(model);
            
            return View("Metadata", model);
        }

        private IList<ListAction> GetMetadataButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleMetadataDelete", this.Resource("AboxReport, Delete"),
                                          this.Resource("AboxReport, AlertDelete"))
                       };
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public ActionResult LoadMetadata(AboxReportTypeFormViewModel model)
        {
            model.Item = LoadItem(model);

            model.LeftTabsActions = GetFormLeftTabs(model);
            model.RigthTabsActions = GetFormRightTabs(model);
            model.RelatedActions = GetFormRelatedActions(model);
            model.ButtonActions = GetMetadataButtonActions();

            return MetadataGrid(model);
        }

        private ActionResult MetadataGrid(AboxReportTypeFormViewModel model)
        {
            IOrderedEnumerable<AboxReportTypeField> aboxReportTypeFields = model.Item.AboxReportTypeFields.OrderBy(x => x.Position);

            model.ButtonActions = GetMetadataButtonActions();

            model.ListModel = new ListFieldViewModel();
            model.ListModel.ListInfo = new ListInfo();
            model.ListModel.ListInfo.Page = 1;
            model.ListModel.ListInfo.PageSize = 100;
            model.ListModel.Items = aboxReportTypeFields;

            return View("MetadataGrid", model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public ActionResult MoveFieldUp(AboxReportTypeFormViewModel model, ListInfo listInfo, string fieldId)
        {
            model.Item = LoadItem(model);

            AboxReportTypeField aboxReportTypeFieldToUp = model.Item.AboxReportTypeFields.Where(x => x.Field.Id.ToString() == fieldId).First();
            AboxReportTypeField aboxReportTypeFieldToDown = model.Item.AboxReportTypeFields.Where(x => x.Position == aboxReportTypeFieldToUp.Position - 1).First();

            aboxReportTypeFieldToUp.Position = aboxReportTypeFieldToUp.Position - 1;
            aboxReportTypeFieldToDown.Position = aboxReportTypeFieldToDown.Position + 1;

            AboxReportService.SaveOrUpdateAboxReportTypeField(aboxReportTypeFieldToUp);
            AboxReportService.SaveOrUpdateAboxReportTypeField(aboxReportTypeFieldToDown);

            return MetadataGrid(model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public ActionResult MoveFieldTop(AboxReportTypeFormViewModel model, ListInfo listInfo, string fieldId)
        {
            model.Item = LoadItem(model);

            AboxReportTypeField aboxReportTypeFieldToTop = model.Item.AboxReportTypeFields.Where(x => x.Field.Id.ToString() == fieldId).First();
            var lastPosition = aboxReportTypeFieldToTop.Position;

            for (int i = lastPosition; i > 1; i--)
            {
                AboxReportTypeField aboxReportTypeField = model.Item.AboxReportTypeFields.Where(x => x.Position == i - 1).First();
                aboxReportTypeField.Position = i;
                AboxReportService.SaveOrUpdateAboxReportTypeField(aboxReportTypeField);
            }

            aboxReportTypeFieldToTop.Position = 1;
            AboxReportService.SaveOrUpdateAboxReportTypeField(aboxReportTypeFieldToTop);

            return MetadataGrid(model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public ActionResult MoveFieldDown(AboxReportTypeFormViewModel model, ListInfo listInfo, string fieldId)
        {
            model.Item = LoadItem(model);

            AboxReportTypeField aboxReportTypeFieldToDown = model.Item.AboxReportTypeFields.Where(x => x.Field.Id.ToString() == fieldId).First();
            AboxReportTypeField aboxReportTypeFieldToUp = model.Item.AboxReportTypeFields.Where(x => x.Position == aboxReportTypeFieldToDown.Position + 1).First();

            aboxReportTypeFieldToDown.Position = aboxReportTypeFieldToDown.Position + 1;
            aboxReportTypeFieldToUp.Position = aboxReportTypeFieldToUp.Position - 1;

            AboxReportService.SaveOrUpdateAboxReportTypeField(aboxReportTypeFieldToDown);
            AboxReportService.SaveOrUpdateAboxReportTypeField(aboxReportTypeFieldToUp);

            return MetadataGrid(model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public ActionResult MoveFieldBottom(AboxReportTypeFormViewModel model, ListInfo listInfo, string fieldId)
        {
            model.Item = LoadItem(model);

            AboxReportTypeField aboxReportTypeFieldToBottom = model.Item.AboxReportTypeFields.Where(x => x.Field.Id.ToString() == fieldId).First();
            var initPosition = aboxReportTypeFieldToBottom.Position;
            var lastPosition = model.Item.AboxReportTypeFields.Count;

            for (int i = initPosition; i < lastPosition; i++)
            {
                AboxReportTypeField aboxReportTypeField = model.Item.AboxReportTypeFields.Where(x => x.Position == i + 1).First();
                aboxReportTypeField.Position = i;
                AboxReportService.SaveOrUpdateAboxReportTypeField(aboxReportTypeField);
            }

            aboxReportTypeFieldToBottom.Position = lastPosition;
            AboxReportService.SaveOrUpdateAboxReportTypeField(aboxReportTypeFieldToBottom);

            return MetadataGrid(model);
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public ActionResult ShowOrHide(string id, string value)
        {
            List<AboxReportTypeField> aboxReportTypeFields = AboxReportService.FindAllAboxReportTypeFields().ToList();
            AboxReportTypeField aboxReportTypeField = aboxReportTypeFields.First(x => x.Id.ToString() == id);
            aboxReportTypeField.Hidden = bool.Parse(value);
            AboxReportService.SaveOrUpdateAboxReportTypeField(aboxReportTypeField);
            return Json(true);
        }

        [RequiresPermission("Edit")]
        public ActionResult DuplicateReportType(AboxReportTypeFormViewModel model)
        {
            AboxReportService.DuplicateReportType(model.Id);
            return RedirectToAction("List", model);
        }
    }
}