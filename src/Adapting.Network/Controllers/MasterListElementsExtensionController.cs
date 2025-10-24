namespace Adapting.Network.Controllers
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
    public class MasterListElementsExtensionController : CommonController<MasterListElement, int, MasterListElementListViewModel, MasterListElementFormViewModel>
    {
        
        protected override void OnList(MasterListElementListViewModel model)
        {
            UpdateModel(model);

            model.ListInfo.SetDefaults("Position", false);

            model.Items = CustomFieldService.FindAllMasterListElementsByMasterList(model.MasterList).OrderBy("Position", false);
        }

        protected override IViewFilter<MasterListElement> BindFilter()
        {
            var filter = new MasterListElementFilter();

            this.UpdateModel(filter);

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>{new ListAction("MultipleDelete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"))};
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }

        protected override IList<RelatedAction> GetListRightTabs(MasterListElementListViewModel model)
        {
            var listRigthTabs = new List<RelatedAction>{new RelatedAction(this.Resource("Core, MasterListElement"),this.Url.Action("List","MasterListElements",new {masterListId=model.MasterList==null ? string.Empty: model.MasterList.Id.ToString()}),new {Class="tabgrande selected"},string.Empty)};

            return listRigthTabs;
        }

        protected override IList<RelatedAction> GetListLeftTabs(MasterListElementListViewModel model)
        {
            var listLeftTabs = new List<RelatedAction>{new RelatedAction(this.Resource("Core, BasicData"),this.Url.Action("List","MasterLists",new {Id=model.MasterList==null ? string.Empty: model.MasterList.Id.ToString()}),new {Class="tabgrande"},string.Empty)};

            return listLeftTabs;
        }

        protected override MasterListElement LoadItem(MasterListElementFormViewModel model)
        {
            return this.CustomFieldService.GetMasterListElement(model.Id);
        }

        protected override void LoadFormModelData(MasterListElementFormViewModel model)
        {
            model.MasterListId = model.Item.MasterList == null ? Request.Params["masterListId"] : model.Item.MasterList.Id.ToString();

            model.Item.MasterList = CustomFieldService.GetMasterList(new Guid(model.MasterListId));

            model.AllMasterList = CustomFieldService.FindAllMasterLists().Except(new[] { model.Item.MasterList }).ToList();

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
            var listLeftTabs = new List<RelatedAction>{new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","MasterListElements", new {Id=model.Id}),new {Class="tabgrande selected"},string.Empty)};

            return listLeftTabs;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(MasterListElementFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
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
                Title = this.Resource("Core, MasterList") + "," + model.Item.MasterList.Name,
            };
        }

        protected override ActionResult GetListResult(MasterListElementListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "ChildList", "MasterList" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> { "ChildList", "MasterList" };

                return new XmlResult<MasterListElement>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Value", this.Resource("Core, Value")},
                                             {"Reference", this.Resource("Core, Reference")},
                                         };

                return new PdfResult(model.Items, "Listado de elementos", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Value", this.Resource("Core, Value")},
                                                {"Reference", this.Resource("Core, Reference")},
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

        [RequiresPermission("")]
        public ActionResult ShowPopupMasterListElementMultipleSelection(MasterListElementPopupViewModel model, ListInfo listInfo)
        {
            model.All = model.MasterList.ListElements.Where(x=> x.IsInactive == false);

            model.Selected = new List<MasterListElement>();
            model.ListInfo = listInfo;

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

            model.IsPartnerOrSuper = AuthorizationService.IsAllAccessUser(HttpContext.User);

            foreach (var masterListElementId in model.SelectedIds.Split(','))
            {
                foreach (var masterListElement in model.All)
                {
                    if (masterListElement != null)
                        if (masterListElementId == masterListElement.Code)
                        {
                            model.Selected.Add(masterListElement);
                            break;
                        }
                }
            }
            return View("~/Areas/Network/Views/MasterListElements/PopupMasterListElementsMultipleSelection.aspx", model);
        }
    }
}
