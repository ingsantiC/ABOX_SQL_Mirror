namespace Adapting.Document.Controllers
{
    using System.Collections.Generic;
    using Common.Exceptions;
    using Common.Interfaces;
    using Core.Web.Models;
    using Common.Attributes;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Domain;
    using Models;
    using Core.Web.Extensions;
    using Core.Web.Settings;
    using Services;
    using Common.Util;
    using System;
    using System.Linq;
    using System.Web.Mvc;
    using Core.Web.ActionResults;
    using System.Text.RegularExpressions;
    using Adapting.Core.Contents;
    using Adapting.Core.Interfaces;
    using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
    using System.Text;

    [ManagesEntity("Keyword")]
    [Area("Document")]
    public class KeywordsController : CommonController<Keyword, Guid, KeywordListViewModel, KeywordFormViewModel>
    {
        public IDocumentService DocumentService { get; set; }

        protected override void OnList(KeywordListViewModel model)
        {

            model.ListInfo.SetDefaults("Word", false);

            model.Items = DocumentService.FindAllKeywords();
        }

        protected override IViewFilter<Keyword> BindFilter()
        {
            var filter = new KeywordFilter();

            UpdateModel(filter);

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

        protected override IList<RelatedAction> GetListRightTabs(KeywordListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(KeywordListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Keyword LoadItem(KeywordFormViewModel model)
        {
            return DocumentService.GetKeyword(model.Id);
        }

        protected override void LoadFormModelData(KeywordFormViewModel model)
        {

        }

        protected override void OnNew(KeywordFormViewModel model)
        {
            model.Item.Code = DocumentService.KeywordsCodeGenerator();
            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }

        [RequiresPermission("View")]
        public ActionResult NewKeyword(KeywordFormViewModel model)
        {
            model.Item.Code = DocumentService.KeywordsCodeGenerator();
            model.Cultures = GlobalSettings.Current.AvailableCultures;
            return View("PopupCreateKeywordEdit", model);
        }

        protected override void OnEdit(KeywordFormViewModel model)
        {

        }

        protected override void OnSave(KeywordFormViewModel model, Keyword item)
        {
            DocumentService.SaveKeyword(item);
        }
        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public JsonResult SaveKeyword(KeywordFormViewModel model, Keyword item)
        {
            model.Validate(this);
            model.UpdateItem(item);
            var keyword = DocumentService.GetKeyword(item.Code);
            if (keyword == null)
            {
                DocumentService.SaveKeyword(item);
                return Json(item);
               
            }
            return Json(false);
        }

      
        protected override void OnDelete(KeywordFormViewModel model, Keyword item)
        {
            if (!DocumentService.DeleteKeyword(item))
            {
                const string msg = "La palabra clave no se puede borrar, tiene documentos asociados";
                TempData["error"] = msg;
                ModelState.AddModelError("id", msg);
            }
        }

        protected override void OnShow(KeywordFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(KeywordFormViewModel model)
        {
            var formActions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Keyword_Edit" }))
            {
                formActions.Add(new ListAction("Edit", this.Resource("Core, Edit"),new { Id = model.Item.Id }));
                formActions.Add(new ListAction("Delete", this.Resource("Core, Delete"),this.Resource("Core, AlertDelete"),new { Id = model.Item.Id }));
            }

            return formActions;
        }

        protected override ListAction GetCancelAction(KeywordFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(KeywordFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(KeywordFormViewModel model)
        {
            var formLeftTabs = new List<RelatedAction>
                                                   {
                                                       new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Keywords",new {Id=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)
                                                   };

            return formLeftTabs;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(KeywordFormViewModel model)
        {
            return new List<RelatedActionsGroup>
                       {
                           new RelatedActionsGroup
                               {
                                   RelatedActions = new List<RelatedAction> { new RelatedAction(this.Resource("Core, Print"), "javascript:print();", "print") }, Title = this.Resource("Core, Actions")
                               }
                       };
        }

        protected override ActionResult GetListResult(KeywordListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Name", "Id" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {

                var excludedXmlProperties = new List<string> { "Name", "Id" };

                return new XmlResult<Keyword>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Word", this.Resource("Document, Keyword")},
                                             {"Definition", this.Resource("Document, Definition")},
                                         };

                return new PdfResult(model.Items, "Listado de vocablos", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {

                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Word", this.Resource("document, word")},
                                                {"Definition", this.Resource("document, definition")}
                                            };
                return new PrintPreviewResult(model.Items, "Listado de vocablos", printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        [RequiresPermission("Delete")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDelete()
        {
            var keywords = new List<Keyword>();

            keywords.BindCheckBoxList("Ids_Check", this.ValueProvider, x => DocumentService.GetKeyword(x), this);

            var error = false;
            var msgError = string.Empty;

            foreach (var keyword in keywords)
            {
                try
                {
                    DocumentService.DeleteKeyword(keyword);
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
            return RedirectToRoute("Keywords/List");
        }

        [RequiresPermission("View")]
        public ActionResult ShowKeywordsPopup(KeywordPopupViewModel model, ListInfo listInfo, string entityTypeCode = "")
        {
            model.Selected = new List<Keyword>();
            model.ListInfo = listInfo;
            model.ListInfo.SetDefaults("Word", false);

            if (!entityTypeCode.IsNullOrEmpty())
            {
                model.EntityTypeFilterCode = entityTypeCode;
                model.EntityTypeFilter = true;
            }


            if (model.EntityTypeFilter && !model.EntityTypeFilterCode.IsNullOrEmpty())
            {
                var keywords = new List<Keyword>();

                foreach (var keyword in DocumentService.FindAllKeywords())
                {
                    if (keyword.EntityTypeFilter.IsNullOrEmpty())
                    {
                        keywords.Add(keyword);
                    }
                    else
                    {
                        const char separator = ',';
                        var entityTypes = keyword.EntityTypeFilter.Split(separator);

                        foreach (var entityType in entityTypes)
                        {                          
                            if (Regex.IsMatch(model.EntityTypeFilterCode, entityType))
                            {
                                keywords.Add(keyword);
                            }
                        }
                    }
                }

                model.All = keywords.Distinct().OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);
            }
            else
            {
                model.All = DocumentService.FindAllKeywords().OrderBy(model.ListInfo.SortColumn, model.ListInfo.SortAscending);
            }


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
                    TempData["error"] = this.Resource("Messages, FilterError");
                }
            }

            foreach (var keywordId in model.SelectedIds.Split(','))
            {
                foreach (var keyword in model.All)
                {
                    if (keywordId == keyword.Id.ToString())
                    {
                        model.Selected.Add(keyword);
                        break;
                    }
                }
            }


            return View("PopupKeywords", model);
        }

        protected override PageInfo GetPageInfo(KeywordFormViewModel model)
        {
            return new PageInfo
            {
                Title = model.IsNew() ? string.Format("{0} : {1}", this.Resource("Document, Keyword"), this.Resource("Core, New")) : this.Resource("Document, Keyword") + "," + model.Item.Word.SingleString,
            };
        }

        
        [RequiresPermission("View")]
        public ContentResult GetKeywords(string entityTypeFilterCode = "", string entityFilter = "")
        {
            
            var keywords = new List<string>();

            var hasEntityFilter = false;
            Boolean.TryParse(entityFilter, out hasEntityFilter);

            if (hasEntityFilter && !entityTypeFilterCode.IsNullOrEmpty())
            {
                foreach (var keyword in DocumentService.FindAllKeywords())
                {
                    if (keyword.EntityTypeFilter.IsNullOrEmpty())
                    {
                        keywords.Add(keyword.Word.ToString());
                    }
                    else
                    {
                        const char separator = ',';
                        var entityTypes = keyword.EntityTypeFilter.Split(separator);

                        foreach (var entityType in entityTypes)
                        {
                            if (entityTypeFilterCode.Contains(entityType))
                            {
                                keywords.Add(keyword.Word.ToString());
                            }
                        }
                    }
                }
            }
            else
            {
                foreach (var keyword in DocumentService.FindAllKeywords())
                {
                    keywords.Add(keyword.Word.ToString());
                }
            }

            return Content(string.Join("\n", keywords.ToArray()));
        }

        /// <summary>
        /// Comprueba si el código existe en la BD y no es el de la keyword que se esta editando
        /// </summary>
        /// <param name="code">Código a comprobar</param>
        /// <param name="oldCode">Código de la keyword que se esta editando</param>
        /// <returns></returns>  
        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, string oldCode)
        {
            if (!string.IsNullOrEmpty(oldCode) && code == oldCode)
            {
                return Json(false);
            }

            var keyword = DocumentService.GetKeyword(code);

            return Json(keyword == null);
        }
    }
}
