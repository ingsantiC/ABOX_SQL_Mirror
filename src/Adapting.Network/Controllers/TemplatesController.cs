using Adapting.Core.Web.Attributes;

namespace Adapting.Network.Controllers
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Template;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Models.Template;
    using System;
    using File = Core.Contents.File;
    using System.Threading;

    [ManagesEntity("Template")]
    [Area("Network")]
    public class TemplatesController : CommonController<Template, Guid, TemplateListViewModel, TemplateFormViewModel>
    {
        public ITemplateService TemplateService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public IContentService ContentService { get; set; }

        protected override void OnList(TemplateListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);

            model.Items = TemplateService.FindAllTemplates();
        }

        protected override IViewFilter<Template> BindFilter()
        {
            var filter = new TemplateFilter
                             {
                                 AllTemplatesTypes = (from TemplateType s in Enum.GetValues(typeof (TemplateType))
                                                      select new
                                                                 {
                                                                     Id = s.ToString(),
                                                                     Name =
                                                          this.Resource(string.Format("Core, {0}", s.ToString()))
                                                                 }),
                                 AllTemplateEntities = (from TemplateEntity s in Enum.GetValues(typeof (TemplateEntity))
                                                        select new
                                                                   {
                                                                       Id = s.ToString(),
                                                                       Name =
                                                            this.Resource(string.Format("Core, {0}", s.ToString()))
                                                                   }
                                                        )
                             };
            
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
            var listAction = new List<ListAction>();
            listAction.Add(new ListAction("MultipleDuplicate", this.Resource("Core, Duplicate"), string.Empty));
            return listAction;
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MultipleDuplicate()
        {
            var templates = new List<Template>();

            templates.BindCheckBoxList("Ids_Check", ValueProvider, x => TemplateService.GetTemplate(x), this);

            var error = false;
            var msgError = string.Empty;

            foreach (var template in templates)
            {
                try
                {
                    TemplateService.DuplicateTemplate(template);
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
                TempData[MessageType.Success] = this.Resource("Messages, DuplicateMultipleOK");
            }

            if (HttpContext.Request.UrlReferrer != null)
            {
                return Redirect(HttpContext.Request.UrlReferrer.ToString());
            }
            return RedirectToRoute("Templates/List");
        }
        
        protected override IList<RelatedAction> GetListRightTabs(TemplateListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(TemplateListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Template LoadItem(TemplateFormViewModel model)
        {
            return TemplateService.GetTemplate(model.Id);
        }


        private bool IsDefaultTemplate(TemplateFormViewModel model)
        {
            return true;
        }


        protected override void LoadFormModelData(TemplateFormViewModel model)
        {
            model.Cultures = GlobalSettings.Current.AvailableCultures;

            model.ShowIsDefault = IsDefaultTemplate(model);

            model.AllTemplatesTypes = (from TemplateType s in Enum.GetValues(typeof(TemplateType))
                                       select new
                                       {
                                           Id = s.ToString(),
                                           Name = this.Resource(string.Format("Core, {0}",s.ToString()))
                                       });

            model.AllTemplateEntities = (from TemplateEntity s in Enum.GetValues(typeof (TemplateEntity)) 
                                         select new
                                                    {
                                                        Id=s.ToString(),
                                                        Name =this.Resource(string.Format("Core, {0}", s.ToString()))
                                                    }
                                        );


        }

        protected override void OnNew(TemplateFormViewModel model)
        {
            UpdateModel(model);

            model.ShowIsDefault = IsDefaultTemplate(model);            
        }

        protected override void OnEdit(TemplateFormViewModel model)
        {
            
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public JsonResult GetTemplateContent(Guid id, int index)
        {
            var template = TemplateService.GetTemplate(id);

            if (template!=null)
            {
                var templateFile = template.TemplateFiles.ElementAt(index);

                if (templateFile != null)
                {
                    var xmlPath = Path.Combine(RepositoryService.GetRepository(templateFile.RepositoryName).RootPath, templateFile.Path);

                    var text = System.IO.File.ReadAllText(xmlPath, Encoding.Default);

                    return new JsonResult { Data=text };
                }
            }

            return new JsonResult();
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public JsonResult GetTemplateContentOfLanguage(Guid id, string language)
        {
            var template = TemplateService.GetTemplate(id);

            if (template != null)
            {
                var templateFile = template.TemplateFiles.Where(x => x.Language == language).FirstOrDefault();

                if (templateFile != null)
                {
                    var xmlPath = Path.Combine(RepositoryService.GetRepository(templateFile.RepositoryName).RootPath, templateFile.Path);

                    var text = System.IO.File.ReadAllText(xmlPath, Encoding.Default);

                    return new JsonResult { Data = text };
                }
            }

            return new JsonResult();
        }
        protected override void OnSave(TemplateFormViewModel model, Template item)
        {
            var templateRepository = RepositoryService.GetRepository(NetworkModule.TemplateRepository);

            if (!string.IsNullOrEmpty(model.TemplateContent))
            {
                var templateContent = new MemoryStream(Encoding.Default.GetBytes(model.TemplateContent));

                templateRepository.SaveContent(templateContent, item.TemplateFiles.Where(x => x.Language == model.ActiveLanguage).FirstOrDefault());

                templateContent.Close();
            }

            foreach (var file in model.Item.TemplateFiles )
            {
                var index = model.Item.TemplateFiles.IndexOf(file);

                if (model.PostedFiles!=null && model.PostedFiles.ElementAt(index) != null)
                {

                    RepositoryService.GetRepository(NetworkModule.TemplateRepository).SaveContent(
                        model.PostedFiles.ElementAt(index).InputStream, file);

                    this.ContentService.SaveFile(file);

                    if (item.TemplateFiles == null)
                    {
                        item.TemplateFiles= new List<File>();
                    }

                    var oldTemplate = item.TemplateFiles.Where(x => x.Language == file.Language).FirstOrDefault();

                        if (oldTemplate != null)
                        {
                            item.TemplateFiles.Remove(oldTemplate);
                        }
                    

                    item.TemplateFiles.Add(file);
                }
            }

            if (model.IsNew())
            {
                item.Code = TemplateService.GenerateTemplateCode();
            }

            item.DateModified = DateTime.Now.ToUniversalTime();

            TemplateService.SaveTemplate(item);
        }

        protected override void OnDelete(TemplateFormViewModel model, Template item)
        {
            TemplateService.DeleteTemplate(item);
        }

        protected override void OnShow(TemplateFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(TemplateFormViewModel model)
        {
            var formActions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Form_Edit" }))
            {
                formActions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                formActions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
            }

            return formActions;
        }

        protected override ListAction GetCancelAction(TemplateFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"));
        }

        protected override IList<RelatedAction> GetFormRightTabs(TemplateFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(TemplateFormViewModel model)
        {
            var formLeftTabs = new List<RelatedAction>
                                                   {
                                                       new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","Templates",new {Id=model.Item.Id}),new {Class="tabgrande selected"},string.Empty)
                                                   };

            return formLeftTabs;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(TemplateFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override ActionResult GetListResult(TemplateListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {

                var excludedCsvProperties = new List<string> { "Id" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> { "Id" };

                return new XmlResult<Template>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {
                var properties = new Dictionary<string, string>
                                        {
                                            {"Name", this.Resource("Document, Template")},
                                            {"DateCreated", this.Resource("Core, DateCreated")},
                                            {"DateModified", this.Resource("Core, DateModified")},
                                        };

                return new PdfResult(model.Items, "Listado de plantillas", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                    
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"DateModified", this.Resource("Core, DateModified")},
                                                {"DateCreated", this.Resource("Core, DateCreated")}
                                            };

                return new PrintPreviewResult(model.Items, "Listado de plantillas", printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
        }

        protected override PageInfo GetPageInfo(TemplateFormViewModel model)
        {
            return new PageInfo
            {
                Title =
                    model.IsNew()
                        ? string.Format("{0} : {1}", this.Resource("Document, Template"), this.Resource("Core, New"))
                        : this.Resource("Document, Template") + "," + model.Item.Name,
            }; 
        }

        protected override bool OnMultipleDelete(TemplateListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    TemplateService.DeleteTemplate(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }

        
        [RequiresPermission("Edit")]
        public ActionResult DeleteTemplateFile(Guid templateId, string language)
        {

            var template = TemplateService.GetTemplate(templateId);

            if (template == null) return Json(false);

            var file = template.TemplateFiles.Where(x => x.Language == language).FirstOrDefault();

            if (file == null) return Json(false);

            template.TemplateFiles.Remove(file);

            TemplateService.UpdateTemplate(template);

            ContentService.DeleteFile(file);
 
            return Json(true);
        }

        [PopupAction]
        [RequiresPermission("View")]
        public ActionResult ShowTemplatesPopup(TemplatePopupViewModel model, ListInfo listInfo)
        {
            model.All = TemplateService.FindAllTemplates().OrderBy(x => x.Name);
            model.Selected = new List<Template>();
            model.ListInfo = listInfo;

            if (string.IsNullOrEmpty(model.ListInfo.SortColumn))
            {
                model.ListInfo.SortColumn = "Name";
                model.ListInfo.SortAscending = false;
            }
            model.ListInfo.PageSize = 10;
            model.Filter = BindFilter();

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

            foreach (var templateId in model.SelectedIds.Split(','))
            {
                foreach (var template in model.All)
                {
                    if (templateId.IsGuid())
                    {
                        if (templateId == template.Id.ToString())
                        {
                            model.Selected.Add(template);
                            break;
                        }
                    }
                    
                }
            }
            
            return View("PopupTemplates", model);
        }

        /// <summary>
        /// Comprueba si el código del template no existe en la BD
        /// </summary>
        /// <param name="code">Código a comprobar</param>
        /// <param name="oldCode">Código del template que se esta editando</param>
        /// <returns></returns>  
        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string code, string oldCode)
        {
            if (!string.IsNullOrEmpty(oldCode))
            {
                if (code == oldCode)
                {
                    return Json(true);
                }
            }

            var template = TemplateService.GetTemplate(code);

            return Json(template == null);
        }

        [RequiresPermission("Download")]
        [AcceptVerbs("GET")]
        public ActionResult GetFile(string templateId)
        {

            var template = TemplateService.GetTemplate(new Guid(templateId));

            var language = Thread.CurrentThread.CurrentUICulture.Name;

            var file = template.TemplateFiles.FirstOrDefault(x => x.Language == language);

            var rep = RepositoryService.GetRepository("Templates");

            if (file == null || rep == null)
            {
                throw new ResourceNotFoundException(typeof(File), templateId);
            }

            var content = rep.GetContent(file.Path);
            var name = Encoding.ASCII.GetString(Encoding.Convert(Encoding.UTF8, Encoding.ASCII,
                Encoding.UTF8.GetBytes(file.Name)));

            if (!name.Contains(Path.GetExtension(file.Path)))
            {
                name = string.Format("{0}{1}", name, Path.GetExtension(file.Path));
            }

            return File(content, file.MimeType, name);
        }

        [RequiresPermission("View")]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ValidateIfExistFile(string templateId)
        {

            var existFile = false;

            try
            {
                Guid.TryParse(templateId, out var guid);

                var template = TemplateService.GetTemplate(guid);
                if (template != null)
                {

                    var language = Thread.CurrentThread.CurrentUICulture.Name;

                    var file = template.TemplateFiles.FirstOrDefault(x => x.Language == language);

                    var rep = RepositoryService.GetRepository("Templates");

                    if (rep == null || file == null)
                    {
                        return Json(new { exist = false});
                    }

                    var fullPath = Path.Combine(rep.RootPath, file.Path);

                    if (System.IO.File.Exists(fullPath))
                    {
                        existFile = true;
                    }
                  
                }

                return Json(new { exist = existFile });
            }
            catch (Exception e)
            {
                return Json(new { exist = existFile, error = e });
            }

        }

    }
}
