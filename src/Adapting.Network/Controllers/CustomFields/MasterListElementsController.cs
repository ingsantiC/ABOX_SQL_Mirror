using System.Text.RegularExpressions;

namespace Adapting.Network.Controllers.CustomFields
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Core.Metadata;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Models.Contents;


    [Area("Network")]
    [ManagesEntity("MasterList")]
    public class MasterListElementsController : CommonController<MasterListElement, int, MasterListElementListViewModel, MasterListElementFormViewModel>
    {
        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveUp(MasterListElementListViewModel model)
        {
            var item = CustomFieldService.GetMasterListElement(model.id);

            var previusElement = CustomFieldService.GetPreviousMasterListElement(item);

            CustomFieldService.ToggleMasterListElementElementPosition(item, previusElement);

            model.Items = CustomFieldService.FindAllMasterListElementsByMasterList(item.MasterList).OrderBy("Position", false);

            TempData["success"] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveDown(MasterListElementListViewModel model)
        {
            var item = CustomFieldService.GetMasterListElement(model.id);

            var nextElement = CustomFieldService.GetNextMasterListElement(item);

            CustomFieldService.ToggleMasterListElementElementPosition(item, nextElement);

            model.Items = CustomFieldService.FindAllMasterListElementsByMasterList(item.MasterList).OrderBy("Position", false);

            TempData["success"] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveTop(MasterListElementListViewModel model)
        {
            var item = CustomFieldService.GetMasterListElement(model.id);


            var oldPosition = item.Position;

            item.Position = 1;

            CustomFieldService.SaveMasterListElement(item);

            // Actualizamos las posiciones de los campos de esa sección
            foreach (var masterListElement in item.MasterList.ListElements)
            {
                if (masterListElement != item && masterListElement.Position < oldPosition)
                {
                    masterListElement.Position++;
                    CustomFieldService.SaveMasterListElement(masterListElement);
                }
            }

            model.Items = CustomFieldService.FindAllMasterListElementsByMasterList(item.MasterList).OrderBy("Position", false);

            TempData["success"] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveBottom(MasterListElementListViewModel model)
        {
            var item = CustomFieldService.GetMasterListElement(model.id);

            var lastElement = CustomFieldService.GetLastMasterListElement(item);

            var oldPosition = item.Position;

            item.Position = lastElement.Position;

            foreach (var masterListElement in CustomFieldService.FindAllMasterListElementsByMasterList(item.MasterList).Where(x=>x.Position > oldPosition))
            {
                if (masterListElement != item)
                {
                    masterListElement.Position--;
                    CustomFieldService.SaveMasterListElement(masterListElement);
                }
            }

            CustomFieldService.ToggleMasterListElementElementPosition(item, lastElement);

            model.Items = CustomFieldService.FindAllMasterListElementsByMasterList(item.MasterList).OrderBy("Position", false);

            TempData["success"] = "Orden modificado correctamente.";

            return View("Grid", model);
        }


        protected override void OnList(MasterListElementListViewModel model)
        {
            UpdateModel(model);

            model.ListInfo.SetDefaults("Position", false);

            model.Items = CustomFieldService.FindAllMasterListElementsByMasterList(model.MasterList).OrderBy("Position",false);

            VerifyAndReOrder(model.Items);
        }

        private void VerifyAndReOrder(IEnumerable<MasterListElement> masterListElements)
        {
            //aqui
            var currentPosition = 1;
            bool reorder = false;
            foreach (var element in masterListElements.OrderBy(x => x.Position))
            {
                if (!reorder)
                {
                    if (element.Position != currentPosition)
                    {
                        element.Position = currentPosition;
                        reorder = true;
                    }
                }
                else
                {
                    element.Position = currentPosition;
                }
                currentPosition++;
            }
        }

        protected override IViewFilter<MasterListElement> BindFilter()
        {
            var filter = new MasterListElementFilter();

            this.UpdateModel(filter);

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(MasterListElementListViewModel model)
        {
            var listRigthTabs = new List<RelatedAction>
                                                              {
                                                                  new RelatedAction(this.Resource("Core, MasterListElement"),this.Url.Action("List","MasterListElements",new {masterListId=model.MasterList==null ? string.Empty: model.MasterList.Id.ToString()}),new {Class="tabgrande selected"},string.Empty)
                                                              };

            return listRigthTabs;
        }

        protected override IList<RelatedAction> GetListLeftTabs(MasterListElementListViewModel model)
        {
            var listLeftTabs = new List<RelatedAction>
                                                              {
                                                                 new RelatedAction(this.Resource("Core, BasicData"),this.Url.Action("Show","MasterLists",new {Id= model.MasterList == null ? string.Empty: model.MasterList.Id.ToString()}),new {Class="tabgrande"},string.Empty)
                                                              };

            return listLeftTabs;
        }

        protected override MasterListElement LoadItem(MasterListElementFormViewModel model)
        {
            return this.CustomFieldService.GetMasterListElement(model.Id);
        }

        protected override void LoadFormModelData(MasterListElementFormViewModel model)
        {
            model.MasterListId = model.Item.MasterList == null ? Request.Params["masterListId"] : model.Item.MasterList.Id.ToString();

            Guid masterListId;
            model.Item.MasterList = Guid.TryParse(model.MasterListId, out masterListId) ? CustomFieldService.GetMasterList(masterListId) : 
                                                                                          CustomFieldService.GetMasterList(model.MasterListId);

            model.AllMasterList = CustomFieldService.FindAllMasterLists().ToList();

            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }

        protected override void OnNew(MasterListElementFormViewModel model)
        {
            var result = ValueProvider.GetValue("masterListId");

            if (result != null)
            {
                model.MasterListId = result.AttemptedValue;
            }
        }

        protected override void OnEdit(MasterListElementFormViewModel model)
        {
            
        }

        protected override void OnSave(MasterListElementFormViewModel model, MasterListElement item)
        {
            if (model.IsNew())
            {
                item.Position = CustomFieldService.FindAllMasterListElementsByMasterList(item.MasterList).Count + 1;
            }

            CustomFieldService.SaveMasterListElement(item);
        }

        protected override void OnDelete(MasterListElementFormViewModel model, MasterListElement item)
        {
            CustomFieldService.DeleteMasterListElement(item);
        }

        protected override void OnShow(MasterListElementFormViewModel model)
        {
            
        }

        protected override IList<ListAction> GetFormActions(MasterListElementFormViewModel model)
        {
            var formActions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "MasterList_Edit" }))
            {
                formActions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                formActions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id, masterListId = model.Item.MasterList.Id }));
            }

            return formActions;
        }

        protected override ListAction GetCancelAction(MasterListElementFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { masterListId = model.Item.MasterList.Id });
        }

        protected override IList<RelatedAction> GetFormRightTabs(MasterListElementFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(MasterListElementFormViewModel model)
        {
            var listLeftTabs = new List<RelatedAction>
                                                              {
                                                                 new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","MasterListElements", new {Id=model.Id}),new {Class="tabgrande selected"},string.Empty)
                                                              };

            return listLeftTabs;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(MasterListElementFormViewModel model)
        {
           return new List<RelatedActionsGroup>();
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var masterListElements = new List<MasterListElement>();

            masterListElements.BindCheckBoxList("Ids_Check", ValueProvider, x => CustomFieldService.GetMasterListElement(x), this);

            foreach (var masterListElement in masterListElements)
            {
                CustomFieldService.DeleteMasterListElement(masterListElement);
            }

            TempData["success"] = this.Resource("Messages, DeleteOK");

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }
            return RedirectToRoute("MasterListElements/List");
        }

        protected override PageInfo GetListPageInfo(MasterListElementListViewModel model)
        {
            var name = model.MasterList == null ? string.Empty : model.MasterList.Name;

            return new PageInfo
            {
                Title = this.Resource("Core, MasterList") + "," + name,
            };
        }

        protected override PageInfo GetPageInfo(MasterListElementFormViewModel model)
        {
            return new PageInfo
            {
                Title = string.Format("{0}, {1}", this.Resource("Core, MasterList"), model.Item.MasterList != null ? model.Item.MasterList.Name : string.Empty),
            };
        }

        protected override ActionResult GetListResult(MasterListElementListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Id" };

                return new XmlResult<MasterListElement>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Value", this.Resource("Core, Value")},
                                             {"Code", this.Resource("Core, Code")},
                                         };

                return new PdfResult(model.Items, "Listado de elementos", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Value", this.Resource("Core, Value")},
                                                {"Code", this.Resource("Core, Code")},
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Core, MasterListElements"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            model.CancelAction = new ListAction("List", this.Resource("Core, Cancel"), new { Controller = "MasterLists" });
            return View("List", model);
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string masterListElementCode, string masterListCode, string masterListElementId)
        {
            int elementId;

            if (int.TryParse(masterListElementId, out elementId))
            {

                var masterListElements =
                    CustomFieldService.FindAllMasterListElementsByMasterListAndCodeExceptMasterListElement(
                        CustomFieldService.GetMasterList(masterListCode), masterListElementCode, elementId);

                return Json(masterListElements.Count == 0);
            }
            else
            {
                var masterListElements =
                   CustomFieldService.FindAllMasterListElementsByMasterListAndCode(
                       CustomFieldService.GetMasterList(masterListCode), masterListElementCode);

                return Json(masterListElements.Count == 0);
            }


        }

        [RequiresPermission("")]
        public JsonResult GetMasterListElementsJson(string masterListId,string query, string filter)
        {
            List<object> result = new List<object>();
            
            if (!string.IsNullOrEmpty(masterListId))
            {
                var masterList = CustomFieldService.GetMasterList(masterListId);
                
                var listElements = masterList.ListElements;

                if (!string.IsNullOrEmpty(query))
                {
                    listElements = listElements.Where(x => x.Value.SingleString.ToLower().Contains(query.ToLower())).ToList();
                }
                if (!string.IsNullOrEmpty(filter))
                {
                    Regex reg = new Regex(filter);
                    foreach (var listElement in listElements.Where(x => reg.IsMatch(x.Code)).OrderBy(x => x.Value))
                    {
                        result.Add(new { id = listElement.Id.ToString(), nameMasterList = listElement.ChildList != null ? listElement.ChildList.Name : string.Empty, codeMasterList = listElement.ChildList != null ? listElement.ChildList.Code : string.Empty, value = listElement.IsInactive ? string.Format("{0} ({1})", listElement.Value.SingleString, "Inactivo") : listElement.Value.SingleString, hasChild = listElement.ChildList != null, code = listElement.Code, isInactive = listElement.IsInactive });
                    }
                }
                else
                {
                    foreach (var listElement in listElements.OrderBy(x => x.Value))
                    {
                        result.Add(new { id = listElement.Id.ToString(), nameMasterList = listElement.ChildList != null ? listElement.ChildList.Name : string.Empty, codeMasterList = listElement.ChildList != null ? listElement.ChildList.Code : string.Empty, value = listElement.IsInactive ? string.Format("{0} ({1})", listElement.Value.SingleString, "Inactivo") : listElement.Value.SingleString, hasChild = listElement.ChildList != null, code = listElement.Code, isInactive = listElement.IsInactive });
                    }
                }
            }
            
            return Json(result);
        }

        [RequiresPermission("")]
        public JsonResult GetMasterListElementsForDrawHtml(string masterListId, string query, string filter)
        {
            List<object> result = new List<object>();

            if (!string.IsNullOrEmpty(masterListId))
            {
                var masterList = CustomFieldService.GetMasterList(masterListId);

                var listElements = masterList.ListElements;

                if (!string.IsNullOrEmpty(query))
                {
                    listElements = listElements.Where(x => x.Value.SingleString.ToLower().Contains(query.ToLower())).ToList();
                }

                listElements = listElements.Where(x => x.IsInactive == false).ToList();

                if (!string.IsNullOrEmpty(filter))
                {
                    Regex reg = new Regex(filter);
                    foreach (var listElement in listElements.Where(x => reg.IsMatch(x.Code)).OrderBy(x => x.Value))
                    {
                        result.Add(new { id = listElement.Id.ToString(), nameMasterList = listElement.ChildList != null ? listElement.ChildList.Name : string.Empty, codeMasterList = listElement.ChildList != null ? listElement.ChildList.Code : string.Empty, value = listElement.Value.SingleString, hasChild = listElement.ChildList != null, code = listElement.Code, isInactive = listElement.IsInactive });
                    }
                }
                else
                {
                    foreach (var listElement in listElements.OrderBy(x => x.Value))
                    {
                        result.Add(new { id = listElement.Id.ToString(), nameMasterList = listElement.ChildList != null ? listElement.ChildList.Name : string.Empty, codeMasterList = listElement.ChildList != null ? listElement.ChildList.Code : string.Empty, value = listElement.Value.SingleString, hasChild = listElement.ChildList != null, code = listElement.Code, isInactive = listElement.IsInactive });
                    }
                }
            }

            return Json(result);
        }

        [RequiresPermission("View")]
        public ActionResult ShowPopupMasterListElement(MasterListElementPopupViewModel model, ListInfo listInfo)
        {
            
            if (!string.IsNullOrEmpty(model.FilterExpresion))
            {
                Regex reg = new Regex(model.FilterExpresion);
                model.All = model.MasterList.ListElements.Where(x => reg.IsMatch(x.Code));
            }
            else
            {
                model.All = model.MasterList.ListElements;
            }
            model.Selected = new List<MasterListElement>();
            model.ListInfo = listInfo;
            model.ListInfo.SetDefaults("Position", false);

            model.IsPartnerOrSuper = AuthorizationService.IsAllAccessUser(HttpContext.User);

            model.Filter = BindFilter();

            if (model.Filter != null)
            {
                model.Filter.Validate();

                if (ModelState.IsValid)
                {
                    if (model.Filter.IsActive)
                    {
                        model.All = model.Filter.Apply(model.All).ToList();
                    }
                }
                else
                {
                    TempData[MessageType.Error] = this.Resource("Messages, FilterError");
                }
            }

            model.All = model.All.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);


            foreach (var masterListElementId in model.SelectedIds.Split(','))
            {
                int elementId;

                if (int.TryParse(masterListElementId, out elementId))
                {
                    foreach (var masterListElement in model.All)
                    {
                        if (elementId == masterListElement.Id)
                        {
                            model.Selected.Add(masterListElement);
                            break;
                        }
                    }
                }
            }

            return View("PopupMasterListElements", model);
        }

        [RequiresPermission("")]
        [AcceptVerbs("POST", "GET")]
        public JsonResult GetValueMasterListElement(string idMasterListElement)
        {
            object result = null;

            if (!string.IsNullOrEmpty(idMasterListElement))
            {
                int.TryParse(idMasterListElement, out int id);
                var masterList = CustomFieldService.GetMasterListElement(id);
                if (masterList != null)
                {
                    result = new { Value = masterList.Value.SingleString, CodeParent = masterList.MasterList != null ? masterList.MasterList.Code : string.Empty, CodeItem = masterList.Code };
                }
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

    }
}
