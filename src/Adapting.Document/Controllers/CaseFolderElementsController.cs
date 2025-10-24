using Adapting.Core.Membership;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Common.Util;
    using Domain;
    using Models;
    using Services;

    [Area("Document")]
    [IsProtected]
    [ManagesEntity("CaseFolder")]
    public class CaseFolderElementsController : CommonController<CaseFolderElement, int, CaseFolderElementListViewModel, CaseFolderElementFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }

        protected override void OnList(CaseFolderElementListViewModel model)
        {
            if (!AuthorizationService.CheckAccess(HttpContext.User, new[] { "CaseFolderType_Edit" }) && (!HttpContext.User.IsInRole(Role.SuperUser) || !HttpContext.User.IsInRole(Role.Partner)))
                throw new AuthorizationException();

            model.ListInfo.SetDefaults("Position", false);

            var caseFolderTypeId = Request.Params["CaseFolderTypeId"];

            if (!string.IsNullOrEmpty(caseFolderTypeId))
            {
                model.RelatedCaseFolderType = DocumentService.GetCaseFolderType(new Guid(caseFolderTypeId));
            }

            if (model.RelatedCaseFolderType != null)
            {
                var listTemp = DocumentService.FindCaseFolderElementsByType(model.RelatedCaseFolderType);

                model.Items = CleanPosition(listTemp.ToList());

                if (model.Items != null && model.Items.Any())
                {
                    var element = model.Items.ToList().OrderByDescending(x => x.Position).FirstOrDefault();

                    if (element != null && element.Position != model.Items.Count())
                    {
                        model.Items = ResetPosition(model.Items.ToList());
                    }
                }

                model.LeftTabsActions = new List<RelatedAction>
                       {
                                            new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","string",new {Id=model.RelatedCaseFolderType.Id}),string.Empty)
                       };

            }
            
        }

        [RequiresPermission("Edit")]
        public JsonResult GetNewCodeForDocumentType(string documentTypeCode)
        {
            var caseFoldeElement = DocumentService.GetCaseFolderElement(documentTypeCode);
            if (caseFoldeElement == null)
            {
                return Json(documentTypeCode);
            }
            else
            {
                if (documentTypeCode.Contains("-"))
                {
                    var num = documentTypeCode.Split('-');
                    int id;
                    if (int.TryParse(num[1],out id))
                    {
                       return GetNewCodeForDocumentType(string.Format("{0}-{1}", num[0], id + 1));
                    }
                }
                else
                {
                    return GetNewCodeForDocumentType(string.Format("{0}-1", documentTypeCode));
                }
                return Json(documentTypeCode);
            }
        }

        private IEnumerable<CaseFolderElement> CleanPosition(List<CaseFolderElement> list)
        {
            var result = new List<CaseFolderElement>();
            //se verifica y ordena la posicion de cada elemento
            if (list.Select(x => x.Position).GroupBy(x => x).Count() != list.Count)
            {
                var count = 1;
                foreach (var caseFolderElement in list.OrderBy(x=> x.Position))
                {
                    caseFolderElement.Position = count;
                    DocumentService.SaveCaseFolderElement(caseFolderElement);
                    result.Add(caseFolderElement);
                    count++;
                }
            }
            else
            {
                return list;
            }
            return result;
        }

        private IEnumerable<CaseFolderElement> ResetPosition(List<CaseFolderElement> list)
        {
            var result = new List<CaseFolderElement>();

            var position = 1;
            foreach (var item in list)
            {
                item.Position = position;
                DocumentService.SaveCaseFolderElement(item);

                result.Add(item);

                position++;
            }

            return result;
        }

        protected override IViewFilter<CaseFolderElement> BindFilter()
        {
            // Por ahora esta entidad no hace falta filtrarla
            return null;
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

        protected override IList<RelatedActionsGroup> GetListRelatedActions(CaseFolderElementListViewModel model)
        {
            var relatedActions = new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, NewEntity", this.Resource("Document, DocumentType")), this.Url.Action("New","DocumentTypes"),string.Empty)
                       };

            return new List<RelatedActionsGroup> { new RelatedActionsGroup { RelatedActions = relatedActions, Title = this.Resource("Core, Actions") } };
        }


        protected override IList<RelatedAction> GetListRightTabs(CaseFolderElementListViewModel model)
        {
            return new List<RelatedAction> {
                                                 new RelatedAction(this.Resource("Document, Structure"), this.Url.Action("List","CaseFolderElements",new {CaseFolderTypeId=model.RelatedCaseFolderType.Id}),new {Class="selected"},string.Empty),
                                                 new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("ListSchemas","CaseFolderTypes",new {Id=model.RelatedCaseFolderType.Id}),string.Empty),
                                                 new RelatedAction(this.Resource("Document, Versions"), this.Url.Action("ShowVersions","CaseFolderTypes",new {Id=model.RelatedCaseFolderType.Id}), string.Empty)
                                             };
        }

        protected override IList<RelatedAction> GetListLeftTabs(CaseFolderElementListViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","CaseFolderTypes",new {Id=model.RelatedCaseFolderType.Id}),new {Class="tabgrande"},string.Empty)
                       };
        }

        protected override CaseFolderElement LoadItem(CaseFolderElementFormViewModel model)
        {
            return DocumentService.GetCaseFolderElement(model.Id);
        }

        protected override void LoadFormModelData(CaseFolderElementFormViewModel model)
        {
            var result = this.ValueProvider.GetValue("caseFolderType");

            if (result != null)
            {
                if (result.ToString() != Guid.Empty.ToString())
                {
                    var typeId = new Guid(result.AttemptedValue);

                    model.Item.CaseFolderType = this.DocumentService.GetCaseFolderType(typeId);
                }
            }

            if (model.Item.CaseFolderType != null)
            {
                model.CaseFolderElements =
                    new SelectList(
                        model.Item.CaseFolderType.CaseFolderElements.Where(x => x.Code != model.Item.Code).OrderBy(
                            "Position"),
                        "Code",
                        "Name",
                        model.Item.Prerequisite == null ? string.Empty : model.Item.Prerequisite.Code);
            }

            model.IsCodeEditable = DocumentService.IsCaseFolderElementCodeEditable();
            
            model.AllDocumentTypes = new SelectList(DocumentService.FindAllDocumentTypes(), "Id", "Name", model.Item.DocumentType == null ? Guid.Empty : model.Item.DocumentType.Id);

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            model.AllRole = userService.GetRole(Role.All);
        }

        protected override void OnNew(CaseFolderElementFormViewModel model)
        {
            TempData[MessageType.Warning] = this.Resource("Messages, NewCaseFolderElement");

            model.Item.Code = DocumentService.GenerateCaseFolderElementCode(model.Item.CaseFolderType);
        }

        /// <summary>
        /// Comprueba si el código existe en la BD y no es el de la entidad q se esta editando
        /// </summary>
        /// <param name="code">Código a comprobar</param>
        /// <param name="oldCode">Código de la entidad que se esta editando</param>
        /// <returns>Resultado de la acción.</returns>
        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, string oldCode)
        {
            // Si la entidad editada ya tenía ese código, no hay problema.
            if (!string.IsNullOrEmpty(oldCode))
            {
                if (code == oldCode)
                {
                    return Json(true);
                }
            }

            var caseFolderElement = DocumentService.FindAllCaseFolderElementsByCode(code);

            return Json(caseFolderElement.Count() == 0);
        }

        protected override void OnEdit(CaseFolderElementFormViewModel model)
        {
            
        }

        protected override void OnSave(CaseFolderElementFormViewModel model, CaseFolderElement item)
        {
            item.CaseFolderType.AddCaseFolderElement(item);

            if (model.IsNew())
            {
                item.Position = item.CaseFolderType.CaseFolderElements.Count;
            }

            DocumentService.UpdateCaseFolderElement(item);
        }

        protected override void OnDelete(CaseFolderElementFormViewModel model, CaseFolderElement item)
        {
            DocumentService.DeleteCaseFolderElement(item);
        }

        protected override void OnShow(CaseFolderElementFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(CaseFolderElementFormViewModel model)
        {
            var actions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "CaseFolder_Edit" }))
            {
                actions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                actions.Add(new ListAction("Delete", this.Resource("Core, Delete"),this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
            }

            return actions;
        }

        protected override ListAction GetCancelAction(CaseFolderElementFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { CaseFolderTypeId = model.Item.CaseFolderType.Id});
        }

        /// <summary>
        /// Establece las pestañas de la derecha de una ficha
        /// </summary>
        protected override IList<RelatedAction> GetFormRightTabs(CaseFolderElementFormViewModel model)
        {
            return new List<RelatedAction>
                       {
                           new RelatedAction(this.Resource("Document, Structure"), this.Url.Action("List","CaseFolderElements",new {CaseFolderTypeId=model.Item.Id}),new {Class="selected"},string.Empty),
                           new RelatedAction(this.Resource("Core, MetadataSchemas"), this.Url.Action("ListSchemas","CaseFolderTypes",new {Id=model.Item.Id}),string.Empty)
                      };
        }

        protected override IList<RelatedAction> GetFormLeftTabs(CaseFolderElementFormViewModel model)
        {
            return new List<RelatedAction>
                                      {
                                          new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","CaseFolderTypes",new {Id=model.Item.Id}),new {Class="tabgrande"},string.Empty)
                                      };
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(CaseFolderElementFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override PageInfo GetPageInfo(CaseFolderElementFormViewModel model)
        {
            return new PageInfo
                       {
                           Title = (model.IsNew()
                                        ?
                                        string.Format("{0} : {1}", this.Resource("Document, CaseFolderElements"), this.Resource("Core, New")) 
                                        : string.Format("{0} : {1}",
                                                        this.Resource("Document, CaseFolderElements"),
                                                        model.Item.Name)),

                           Crumbs = new List<ListAction>
                                        {
                                            new ListAction(this.Resource("Document, CaseFolderTypes"), "List",
                                                           new {Controller = "CaseFolderTypes"})
                                        }
                       };
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var caseFolderElements = new List<CaseFolderElement>();

            caseFolderElements.BindCheckBoxList("Ids_Check", this.ValueProvider, x => this.DocumentService.GetCaseFolderElement(x), this);

            foreach (var caseFolderElement in caseFolderElements)
            {
                if (caseFolderElement != null)
                {
                    this.DocumentService.DeleteCaseFolderElement(caseFolderElement);
                }
            }

            TempData[MessageType.Success] = this.Resource("Messages, ItemsDeleted");

            return Redirect(HttpContext.Request.UrlReferrer.ToString());
        }

        protected override PageInfo GetListPageInfo(CaseFolderElementListViewModel model)
        {
            return new PageInfo
                       {
                           Title =
                               string.Format("{0} : {1} {2}", this.Resource("Document, CaseFolderType"),this.Resource("Core, Show"),
                                             model.RelatedCaseFolderType.Name.SingleString),

                           Crumbs = new List<ListAction>
                                        {
                                            new ListAction(this.Resource("Document, CaseFolderTypes"), "List",
                                                           new {Controller = "CaseFolderTypes"})
                                        }
                       };
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveUp(CaseFolderElementListViewModel model)
        {

            var item = DocumentService.GetCaseFolderElement(model.id);

            var previusElement = DocumentService.GetPreviusCaseFolderElement(item);

            DocumentService.ToogleCaseFolderElementPosition(item, previusElement);

            model.Items = DocumentService.FindCaseFolderElementsByType(item.CaseFolderType).OrderBy("Position", false);

            TempData["success"] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveDown(CaseFolderElementListViewModel model)
        {
            var item = DocumentService.GetCaseFolderElement(model.id);

            var nextElement = DocumentService.GetNextCaseFolderElement(item);

            DocumentService.ToogleCaseFolderElementPosition(item, nextElement);

            model.Items = DocumentService.FindCaseFolderElementsByType(item.CaseFolderType).OrderBy("Position", false);

            TempData["success"] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveTop(CaseFolderElementListViewModel model)
        {
            var item = DocumentService.GetCaseFolderElement(model.id);

            var firstElement = DocumentService.GetFirstCaseFolderElement(item.CaseFolderType);

            DocumentService.ToogleCaseFolderElementPosition(item, firstElement);

            model.Items = DocumentService.FindCaseFolderElementsByType(item.CaseFolderType).OrderBy("Position", false);

            TempData["success"] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveBottom(CaseFolderElementListViewModel model)
        {
            var item = DocumentService.GetCaseFolderElement(model.id);

            var lastElement = DocumentService.GetLastCaseFolderElement(item.CaseFolderType);

            DocumentService.ToogleCaseFolderElementPosition(item, lastElement);

            model.Items = DocumentService.FindCaseFolderElementsByType(item.CaseFolderType).OrderBy("Position", false);

            TempData["success"] = "Orden modificado correctamente.";

            return View("Grid", model);
        }
    }
}
