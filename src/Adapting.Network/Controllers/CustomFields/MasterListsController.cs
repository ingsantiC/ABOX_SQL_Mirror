namespace Adapting.Network.Controllers.CustomFields
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Models.Contents;

    [Area("Network")]
    [ManagesEntity("MasterList")]
    public class MasterListsController : CommonController<MasterList, Guid, MasterListListViewModel, MasterListFormViewModel>
    {        
        protected override void OnList(MasterListListViewModel model)
        {
            model.ListInfo.SetDefaults("Code", false);

            model.Items = CustomFieldService.FindAllMasterLists();
        }

        protected override IViewFilter<MasterList> BindFilter()
        {
            var filter = new MasterListFilter();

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
        
        protected override IList<RelatedAction> GetListRightTabs(MasterListListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(MasterListListViewModel model)
        {
            return new List<RelatedAction>();
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var masterLists = new List<MasterList>();

            masterLists.BindCheckBoxList("Ids_Check", this.ValueProvider, x => this.CustomFieldService.GetMasterList(x), this);
            
            try
            {
                foreach (var masterList in masterLists)
                {
                    CustomFieldService.DeleteMasterList(masterList);
                }

                TempData[MessageType.Success] = this.Resource("Messages,DeleteOK");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }            

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }

            return RedirectToRoute("MasterLists/List");
        }

        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code)
        {
            var master = CustomFieldService.GetMasterList(code);

            return Json(master == null ? true : false);
        }

        protected override PageInfo GetPageInfo(MasterListFormViewModel model)
        {
            return new PageInfo
            {
                Title =
                    model.Item.Id == Guid.Empty
                        ? string.Format("{0} : {1}", this.Resource("Core, MasterList"), this.Resource("Core, New"))
                        : string.Format("{0},{1}", this.Resource("Core, MasterList"), model.Item.Name)

            };
        }

        protected override MasterList LoadItem(MasterListFormViewModel model)
        {
            return this.CustomFieldService.GetMasterList(model.Id);
        }

        protected override void LoadFormModelData(MasterListFormViewModel model)
        {
            
        }

        protected override void OnNew(MasterListFormViewModel model)
        {
            
        }

        protected override void OnEdit(MasterListFormViewModel model)
        {

        }

        protected override void OnSave(MasterListFormViewModel model, MasterList item)
        {
            CustomFieldService.SaveMasterList(item);
        }

        protected override void OnDelete(MasterListFormViewModel model, MasterList item)
        {
            try
            {
                CustomFieldService.DeleteMasterList(item);

                TempData[MessageType.Success] = this.Resource("Messages, DeleteOK");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
            finally
            {
                model.ActionToRedirect = Url.Action("List", "MasterLists", new {area = "Core", id = item.Id});
            }
        }

        protected override void OnShow(MasterListFormViewModel model)
        {
            
        }

        protected override IList<ListAction> GetFormActions(MasterListFormViewModel model)
        {
            var actions = new List<ListAction>();
            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "MasterList_Edit" }))
            {
                if (!model.Item.IsProtected || (model.Item.IsProtected && (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
                {
                    actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new {Id = model.Item.Id}));
                }
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
            }

            return actions;
        }

        protected override ListAction GetCancelAction(MasterListFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(MasterListFormViewModel model)
        {
            var formRigthTabs = new List<RelatedAction>
                                                              {
                                                                 new RelatedAction(this.Resource("Core, MasterListElement"), this.Url.Action("List","MasterListElements",new {masterListId=model.Item.Id}),new {Class="tabgrande"},string.Empty)

                                                              };

            return formRigthTabs;
        }

        protected override IList<RelatedAction> GetFormLeftTabs(MasterListFormViewModel model)
        {
            var formLeftTabs = new List<RelatedAction>
                                                              {
                                                                  new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","MasterLists",new {Id=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)

                                                              };

            return formLeftTabs;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(MasterListFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override bool CheckCustomPermissions(MasterList item, ContentPermissionType permission)
        {
            if (permission == ContentPermissionType.Edit)
            {
                if (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))
                {
                    return true;
                }

                if (item.IsProtected)
                {
                    return false;
                }
            }
            return base.CheckCustomPermissions(item, permission);
        }

        /// <summary>
        /// Comprueba si puedo eliminar una entrada de la lista. Dependerá si ese valor ya esta asociado a algún campo
        /// </summary>
        /// <param name="entryId">Identificador del elemento de la lista a borrar</param>
        /// <param name="isMasterList">Indica si se trata de una lisata maestra o lista normal</param>
        /// <returns>Booleano indicando si se puede borrar o no</returns>
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermission("")]
        public JsonResult CanRemoveEntry(string entryId, string isMasterList)
        {
            int id;

            if (int.TryParse(entryId, out id))
            {                
                bool isMasterListEntry;

                if (bool.TryParse(isMasterList, out isMasterListEntry) && isMasterListEntry)
                {
                    return Json(CustomFieldService.CanDeleteMasterListElement(id));       
                }              
            }

            return Json(true);
        }


        protected override ActionResult GetListResult(MasterListListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "ListElements" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> { "ListElements" };

                return new XmlResult<MasterList>(model.Items.ToList());
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Core, Name")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"DateCreated", this.Resource("Core, DateCreated")},
                                             {"DateModified", this.Resource("Core, DateModified")},

                                         };

                return new PdfResult(model.Items, "Listado de listas maestras", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {

                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"Code", this.Resource("Core, Code")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, this.Resource("Core, MasterLists"), printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }
    }
}
