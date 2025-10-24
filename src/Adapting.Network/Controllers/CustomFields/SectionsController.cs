namespace Adapting.Network.Web.Controllers.CustomFields
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Common.Attributes;
    using Common.Interfaces;
    using Common.Util;
    using Network.Models.Contents;

    [Area("Network")]
    [ManagesEntity("MetadataSchemes")]
    public class SectionsController : CommonController<Section, int, SectionListViewModel, SectionFormViewModel>
    {
        private readonly ICustomFieldService customFieldService;

        public SectionsController(ICustomFieldService customFieldService)
        {
            this.customFieldService = customFieldService;
        }

        public ActionResult IsCodeAvaliable(string code)
        {
            return Json(customFieldService.FindFieldByCode(code) == null);
        }


        public ActionResult ShowSectionsPopup(SectionsPopupViewModel model)
        {

            return View("SectionsPopup", model);
        }

        [AcceptVerbs("Post")]
        public ActionResult MoveUp(SectionListViewModel model)
        {
            var item = customFieldService.GetSection(model.Id);

            var previusElement = customFieldService.GetPreviousSection(item);

            customFieldService.ChangeSectionEntryPositions(item, previusElement);

            model.Items = customFieldService.FindAllSections(item.EntityType).OrderBy("Position", false);

            TempData["success"] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        public ActionResult MoveDown(SectionListViewModel model)
        {
            var item = customFieldService.GetSection(model.Id);

            var nextElement = customFieldService.GetNextSection(item);

            customFieldService.ChangeSectionEntryPositions(item, nextElement);

            model.Items = customFieldService.FindAllSections(item.EntityType).OrderBy("Position", false);

            TempData["success"] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        public ActionResult MoveTop(SectionListViewModel model)
        {
            var item = customFieldService.GetSection(model.Id);

            var firstElement = customFieldService.GetFirstSection(item);

            customFieldService.ChangeSectionEntryPositions(item, firstElement);

            model.Items = customFieldService.FindAllSections(item.EntityType).OrderBy("Position", false);

            TempData["success"] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        public ActionResult MoveBottom(SectionListViewModel model)
        {
            var item = customFieldService.GetSection(model.Id);

            var lastElement = customFieldService.GetLastSection(item);

            customFieldService.ChangeSectionEntryPositions(item, lastElement);

            model.Items = customFieldService.FindAllSections(item.EntityType).OrderBy("Position", false);

            TempData["success"] = "Orden modificado correctamente.";

            return View("Grid", model);
        }


        protected override void OnList(SectionListViewModel model)
        {
            if (string.IsNullOrEmpty(model.ListInfo.SortColumn))
            {
                model.ListInfo.SortColumn = "Name";
                model.ListInfo.SortAscending = false;
            }

            model.EntityName = Request.Params["entity"] ?? string.Empty;

            if (!string.IsNullOrEmpty(model.EntityName))
            {
                model.Items = customFieldService.FindSectionsByEntityName(model.EntityName);
            }
            else
            {
                model.Items = new List<Section>();
                model.Entities = customFieldService.FindAllEntitiesWithTypes();
            }

            model.Items = model.Items.OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);
        }

        protected override void OnNew(SectionFormViewModel model)
        {
            model.Item = new Section();

            if (!string.IsNullOrEmpty(model.EntityName))
            {
                model.Entities = customFieldService.FindEntitiesByTypeName(model.EntityName);
            }
        }

        protected override IList<RelatedAction> GetListRightTabs(SectionListViewModel model)
        {
            var filter = model.Filter as SectionFilter;
            var relatedActionList = new List<RelatedAction>();

            if (filter != null && filter.SortableList && filter.EntityType != null)
            {
                switch (model.EntityName)
                {
                    case "CaseFolder":
                        relatedActionList.Add(new RelatedAction(string.Empty, "Document, Structure", "CaseFolderElements", "List", string.Format("CaseFolderTypeId={0}", filter.EntityType.Id), string.Empty));
                        relatedActionList.Add(new RelatedAction(string.Empty, "Core, MetadataSchemes", string.Empty,
                                                                string.Empty, string.Empty, "class=selected"));
                        break;
                    default:
                        relatedActionList.Add(new RelatedAction(string.Empty, "Core, MetadataSchemes", string.Empty,
                                        string.Empty, string.Empty, "class=tabgrande selected"));
                        break;
                }
            }

            return relatedActionList;
        }

        protected override IList<RelatedAction> GetListLeftTabs(SectionListViewModel model)
        {
            var filter = model.Filter as SectionFilter;

            var relatedActionList = new List<RelatedAction>();

            if (filter != null && filter.SortableList && filter.EntityType != null)
            {
                switch (model.EntityName)
                {
                    case "CaseFolder":
                        relatedActionList.Add(new RelatedAction(string.Empty, "Core, BasicData", string.Format("{0}Types", model.EntityName), "Show",
                                                 "Id=" + filter.EntityType.Id, string.Empty));
                        break;
                    default:
                        relatedActionList.Add(new RelatedAction(string.Empty, "Core, BasicData", string.Format("{0}Types", model.EntityName), "Show",
                                                 "Id=" + filter.EntityType.Id, "class=tabgrande"));
                        break;
                }
            }

            return relatedActionList;
        }

        protected override ActionResult GetListResult(SectionListViewModel model)
        {
            var filter = model.Filter as SectionFilter;

            if (filter != null && filter.SortableList && filter.EntityType != null)
            {
                var pageInfo = new PageInfo
                                   {

                                       Title = this.Resource("Core, Type") + "," + filter.EntityType.Name
                                   };


                model.PageInfo = pageInfo;

                model.Items = model.Items.OrderBy("Position", false);

                model.ButtonActions = new List<ListAction>
                                          {
                                              new ListAction("Remove",this.Resource("Core, RemoveEntity",this.Resource("Core, MetadataSchema")))
                                          };

                model.DropDownActions = new List<ListAction>();

                model.CancelAction = new ListAction("List", this.Resource("Core, BackToList"), new { Controller = "DocumentTypes" });

                foreach (var item in model.Items)
                {
                    model.selectedIds += item.Id + ",";
                }

                return View("SortableList", model);
            }

            return View("List", model);
        }

        protected override Section LoadItem(SectionFormViewModel model)
        {
            return customFieldService.GetSection(model.Id);
        }

        protected override void LoadFormModelData(SectionFormViewModel model)
        {
            model.Entities = customFieldService.FindAllEntityTypes();
            model.EntityName = Request.Params["entity"] ?? string.Empty;
            model.EntityType = Request.Params["type"] ?? string.Empty;
            model.Sortable = Request.Params["sortable"] ?? string.Empty;
        }


        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var sections = new List<Section>();

            sections.BindCheckBoxList("Ids_Check", ValueProvider, x => customFieldService.GetSection(x), this);

            foreach (var section in sections)
            {
                customFieldService.DeleteSection(section);
            }

            if (!RouteParams.ContainsKey("entity"))
            {
                RouteParams.Add("entity", Request.Params["entity"]);
            }

            TempData["success"] = this.Resource("Messages, DeleteOK");

            return RedirectToAction("List", RouteParams);
        }

        protected override void OnEdit(SectionFormViewModel model)
        {
        }

        protected override void OnSave(SectionFormViewModel model, Section item)
        {
            if (model.IsNew())
            {
                item.Position = customFieldService.FindAllSections(item.EntityType).Count + 1;
            }

            customFieldService.SaveSection(item);
        }


        protected override void OnDelete(SectionFormViewModel model, Section item)
        {
            // Pasamos la entidad para saber a que listado de secciones tenemos que volver
            if (!RouteParams.ContainsKey("entity"))
            {
                RouteParams.Add("entity", Request.Params["entity"]);
            }

            customFieldService.DeleteSection(item);
        }

        protected override void OnShow(SectionFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(SectionFormViewModel model)
        {
            List<ListAction> formActions;

            formActions = model.Sortable.ToLower() == "true"
                              ?

                                  new List<ListAction>
                                      {
                                          new ListAction("Edit", this.Resource("Core, Edit"),
                                                         new {Id = model.Item.Id, entity = model.EntityName, type = model.EntityType, sortable = true }),
                                          new ListAction("Delete", this.Resource("Core, Delete"),
                                                         this.Resource("Core, AlertDelete"),
                                                         new {Id = model.Item.Id, entity = model.EntityName, type = model.EntityType, sortable = true})
                                      }
                              :
                                  new List<ListAction>
                                      {
                                          new ListAction("Edit", this.Resource("Core, Edit"),
                                                         new {Id = model.Item.Id, entity = model.EntityName}),
                                          new ListAction("Delete", this.Resource("Core, Delete"),
                                                         this.Resource("Core, AlertDelete"),
                                                         new {Id = model.Item.Id, entity = model.EntityName})
                                      };

            return formActions;
        }

        protected override ListAction GetCancelAction(SectionFormViewModel model)
        {
            ListAction cancelAction;

            cancelAction = model.Sortable.ToLower() == "true" ? new ListAction("List", this.Resource("Core, BackToList"),
                                  new
                                  {
                                      entity = model.Item.EntityType != null ? model.Item.EntityType.Entity : model.EntityName,
                                      type = model.EntityType,
                                      sortable = true
                                  })
                                  :
                                  new ListAction("List", this.Resource("Core, BackToList"),
                                  new
                                  {
                                      entity =
                                        model.Item.EntityType != null
                                          ? model.Item.EntityType.Entity
                                          : model.EntityName
                                  });

            return cancelAction;
        }

        protected override IList<RelatedAction> GetFormRightTabs(SectionFormViewModel model)
        {
            List<RelatedAction> formRigthTabs = model.Sortable.ToLower()=="true" ? new List<RelatedAction>
                                                              {
                                                                  new RelatedAction(string.Empty, "Core, Metadata", "Fields", "List",
                                                                                    string.Format("sectionId={0}&entity={1}&type={2}&sortable=true",model.Item.Id,model.EntityName,model.EntityType), "class=tabgrande")

                                                              }:
                                                                   new List<RelatedAction>
                                                                       {
                                                                           new RelatedAction(string.Empty, "Core, Metadata", "Fields", "List",
                                                                                             string.Format("sectionId={0}&entity={1}",model.Item.Id,model.EntityName), "class=tabgrande")

                                                                       };

            return formRigthTabs;
        }

        protected override IList<RelatedAction> GetFormLeftTabs(SectionFormViewModel model)
        {
            List<RelatedAction> formLeftTabs = model.Sortable.ToLower()=="true" ? new List<RelatedAction>
                                                                       {
                                                                           new RelatedAction(string.Empty,"Core, BasicData","Sections","Show",string.Format("sectionId={0}&entity={1}&type={2}&sortable=true",model.Item.Id,model.EntityName,model.EntityType), "class=tabgrande selected" )
                                                                       }
                                    :
                                        new List<RelatedAction>
                                            {
                                                new RelatedAction(string.Empty,"Core, BasicData","Sections","Show","sectionId="+model.Item.Id, "class=tabgrande selected" )
                                            };
            return formLeftTabs;
        }


        protected override IViewFilter<Section> BindFilter()
        {
            var filter = new SectionFilter();

            UpdateModel(filter);

            filter.EntityName = Request.Params["entity"] ?? string.Empty;

            filter.Entities = customFieldService.FindEntitiesByTypeName(filter.EntityName);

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

        protected override IList<RelatedAction> GetRelatedActions()
        {
            var relatedActions = new List<RelatedAction>();

            //if (model.Item == null)
            //{
            //    relatedActions.Add(new RelatedAction("Core, NewEntity", "Core, Field", "Fields", "New"));
            //    relatedActions.Add(new RelatedAction(string.Empty, "Core, AddExistingField", "Fields", "AddList"));
            //}
            //else
            //{
            //    relatedActions.Add(new RelatedAction("Core, NewEntity", "Core, Field", "Fields", "New?sectionId=" + model.Item.Id));
            //    relatedActions.Add(new RelatedAction("Core, AddEntity", "Core, AddExistingField", "Fields", "AddList?sectionId=" + model.Item.Id));
            //}

            return relatedActions;
        }

        protected override PageInfo GetPageInfo(SectionFormViewModel model)
        {
            return new PageInfo()
                       {
                           Title =
                               model.IsNew()
                                   ? this.Resource("Core, NewEntity", this.Resource("Core, Section"))
                                   : this.Resource("Core, Section") + "," + model.Item.Name,
                           Header = this.Resource("Core, Network"),
                           SubHeader = this.Resource("Core, Sections")
                       };
        }
    }
}
