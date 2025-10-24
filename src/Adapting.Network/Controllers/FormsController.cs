namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Util;
    using Core.Contents;
    using Core.Forms;
    using Core.Membership;
    using Core.Web.ActionFilters;
    using Core.Web.ActionResults;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Domain;
    using Models.Forms;
    using Services;

    public class FormsController : CommonController<Form, Guid, FormListViewModel, FormFormViewModel>
    {
        public IFormService FormService { get; set; }
        public IRepositoryService RepositoryService { get; set; }
        public IContentService ContentService { get; set; }

        protected override void OnList(FormListViewModel model)
        {
            model.ListInfo.SetDefaults("Name", false);
            model.Items = FormService.FindAllForm();
        }

        protected override IViewFilter<Form> BindFilter()
        {
            var filter = new FormFilter();

            UpdateModel(filter);

            return filter;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            return new List<ListAction>
                       {
                           new ListAction("MultipleDelete", this.Resource("Core, Delete"),
                                          this.Resource("Core, AlertDelete"))
                       };
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            return new List<ListAction>();
        }


        protected override IList<RelatedAction> GetListRightTabs(FormListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetListLeftTabs(FormListViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override Form LoadItem(FormFormViewModel model)
        {
            Form form;

            if (!string.IsNullOrEmpty(model.Code))
            {
                form = FormService.GetForm(model.Code);
                model.Id = form.Id;
            }
            else
            {
                form = FormService.GetForm(model.Id);
            }

            return form;
        }

        protected override void LoadFormModelData(FormFormViewModel model)
        {
            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }


        protected override void OnNew(FormFormViewModel model)
        {

        }

        protected override void OnEdit(FormFormViewModel model)
        {
            // Obtenemos el contenido del xml para la edición online
            var repository = RepositoryService.GetRepository(NetworkModule.FormActionRepository);

            if (model.Item.FormActionFile != null)
            {
                var xmlPath = Path.Combine(repository.RootPath, model.Item.FormActionFile.Path);

                if (System.IO.File.Exists(xmlPath))
                {
                    model.XmlContent = System.IO.File.ReadAllText(xmlPath);
                }
            }
        }


        protected override void OnSave(FormFormViewModel model, Form item)
        {
            var formRepository = RepositoryService.GetRepository(NetworkModule.FormActionRepository);

            if (model.PostedFile != null)
            {
                // Obtenemos el fichero temporal que se creó para la validación. No utilizamos el PostedFile xq al abrirlo para validarlo ahora no se almacena correctamente
                var stream = new FileStream(model.TempXmlPath, FileMode.Open);

                formRepository.SaveContent(stream, item.FormActionFile);

                model.PostedFile.InputStream.Close();

                if (item.FormActionFile != null)
                {
                    ContentService.SaveFile(item.FormActionFile);
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(model.XmlContent))
                {
                    var xmlConfig = new MemoryStream(Encoding.Default.GetBytes(model.XmlContent));

                    formRepository.SaveContent(xmlConfig, item.FormActionFile);

                    xmlConfig.Close();
                }
            }

            FormService.SaveForm(item);

            // Borramos si existe el fichero temporal creado para la validación
            if (System.IO.File.Exists(model.TempXmlPath))
            {
                try
                {
                    System.IO.File.Delete(model.TempXmlPath);
                }
                catch (IOException)
                {
                    //Código para capturar excepción de tipo IOException
                }
            }

        }

        protected override void OnDelete(FormFormViewModel model, Form item)
        {
            try
            {
                FormService.DeleteForm(item);

                TempData[MessageType.Success] = this.Resource("Core, FormDeleteSuccess");
            }
            catch (OperationNotPossibleException ex)
            {
                TempData[MessageType.Error] = ex.Message;
            }
        }

        protected override void OnShow(FormFormViewModel model)
        {
        }

        protected override IList<ListAction> GetFormActions(FormFormViewModel model)
        {
            var formActions = new List<ListAction>();

            if (!model.Item.IsProtected ||
                (model.Item.IsProtected &&
                 (HttpContext.User.IsInRole(Role.SuperUser) || HttpContext.User.IsInRole(Role.Partner))))
            {
                if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Form_Edit" }))
                {
                    formActions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id, selectedTab = FormTabs.BasicData }));
                    formActions.Add(new ListAction("Delete", this.Resource("Core, Delete"),
                                                   this.Resource("Core, AlertDelete"), new { Id = model.Item.Id }));
                }
            }

            return formActions;
        }

        protected override ListAction GetCancelAction(FormFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { });
        }

        protected override IList<RelatedAction> GetFormRightTabs(FormFormViewModel model)
        {
            if (!model.IsNew())
            {
                var form = this.FormService.GetForm(model.Id);

                if (form == null)
                {
                    return new List<RelatedAction>();
                }

                return GetFormsFormRightTabs(this, form, model.SelectedTab);
            }

            return new List<RelatedAction>();
        }


        protected override IList<RelatedAction> GetFormLeftTabs(FormFormViewModel model)
        {
           var form = this.FormService.GetForm(model.Id);

           return GetFormsFormLeftTabs(this, form, FormTabs.BasicData);
        }


        protected override IList<RelatedActionsGroup> GetFormRelatedActions(FormFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override PageInfo GetPageInfo(FormFormViewModel model)
        {
            return new PageInfo
                         {
                             Title =
                                 model.IsNew()
                                     ? string.Format("{0} : {1}", this.Resource("Core, Form"),
                                                     this.Resource("Core, New"))
                                     : this.Resource("Core, Form") + "," + model.Item.Name.SingleString,
                         };
        }


        protected override bool OnMultipleDelete(FormListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    FormService.DeleteForm(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }

        protected override ActionResult GetListResult(FormListViewModel model)
        {
            if (model.ListInfo.Format == ListFormat.Csv)
            {
                var excludedCsvProperties = new List<string> { "Id", "FormFields", "Templates" };

                return new CsvResult(model.Items, excludedCsvProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Xml)
            {
                var excludedXmlProperties = new List<string> { "Id" };

                return new XmlResult<Form>(model.Items, excludedXmlProperties);
            }
            else if (model.ListInfo.Format == ListFormat.Pdf)
            {

                var properties = new Dictionary<string, string>
                                         {
                                             {"Name", this.Resource("Document, Form")},
                                             {"Code", this.Resource("Core, Code")},
                                             {"Folder", this.Resource("Document, Folder")},
                                             {"DocumentType", this.Resource("Document, DocumentType")},
                                             {"DateModified", this.Resource("Core, DateModified")},
                                         };

                return new PdfResult(model.Items, "Listado de formularios", properties);
            }
            else if (model.ListInfo.Format == ListFormat.Print)
            {
                var printProperties = new Dictionary<string, string>
                                            {
                                                {"Name", this.Resource("Core, Name")},
                                                {"DateModified", this.Resource("Core, DateModified")},
                                                {"Code", this.Resource("Core, DateCreated")},
                                                {"Folder", this.Resource("Document, folder")},
                                                {"DocumentType", this.Resource("Document, documenttype")}
                                            };
                return new PrintPreviewResult(model.Items, "Listado de formularios", printProperties);
            }
            else
            {
                //Para ningun caso
            }

            return View("List", model);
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

            var form = FormService.FindAllFormsByCode(code);

            return Json(form.Count() == 0);
        }

        public static IList<RelatedAction> GetFormsFormRightTabs(Controller controller, Form form, string selectedTab)
        {
            var relatedActions = new List<RelatedAction>
                                     {
                                        new RelatedAction(controller.Resource("Document, Formfields"),
                                                           controller.Url.Action("List", "FormFields",
                                                                                 new
                                                                                     {
                                                                                         formId = form.Id,
                                                                                         selectedTab = FormTabs.Forms
                                                                                     }),
                                                           new
                                                               {
                                                                   Class =
                                                               selectedTab == FormTabs.Forms ? "selected" : string.Empty
                                                               }, string.Empty)
                                     };

            return relatedActions;
        }

        public static IList<RelatedAction> GetFormsFormLeftTabs(Controller controller, Form form, string selectedTab)
        {
            var formLeftTabs = new List<RelatedAction>
                                   {
                                       new RelatedAction(controller.Resource("Core, BasicData"),controller.Url.Action("Show", "Forms",new {Id = form== null ? string.Empty :form.Id.ToString(), selectedTab = FormTabs.BasicData}),new{Class =selectedTab == FormTabs.BasicData? "selected": string.Empty}, string.Empty)};

            return formLeftTabs;
        }


        [RequiresPermission("View")]
        public JsonResult IsValidModel (FormFormViewModel model)
        {
             model.Item = LoadItem(model);

             model.Validate(this);

             if (ModelState.IsValid)
             {
                 return Json(true);
             }

            return Json(false);
        }

        [RequiresPermission("View")]
        public ActionResult InvalidModel (FormFormViewModel model)
        {
            model.Item = LoadItem(model);

            model.Validate(this);

            return View("InvalidModel", model);
        }

        [RequiresPermission("View")]
        public ActionResult Send(FormFormViewModel model)
        {
            model.Item = LoadItem(model);

             model.Validate(this);

             if (ModelState.IsValid)
             {
                 foreach (var image in model.Images)
                 {
                     var file = new Core.Contents.File
                     {
                         Name = image.FileName,
                         Path = image.FileName,
                         Size = image.ContentLength,
                         MimeType = image.ContentType
                     };

                     RepositoryService.GetRepository(NetworkModule.FormPhotosRepository).SaveContent(image.InputStream, file);
                 }
                 
                 
                 var context = new FormActionContextBase(HttpContext.User, HttpContext, model.Item,
                                                         model.FormFieldsValues);

                 var result = FormService.ExecuteFormActions(model.Item, context);

                 string messageType;
                 string message;

                 if (result.IsSuccess)
                 {
                     message = result.Message;
                     messageType = MessageType.Success;
                 }
                 else
                 {
                     messageType = MessageType.Error;
                     message = result.Message;
                 }

                 TempData[messageType] = message;

                 if (!string.IsNullOrEmpty(result.ActionToRedirect))
                 {
                     return Redirect(result.ActionToRedirect);
                 }

                 return View("Confirm", model);
             }

             return View("InvalidModel", model);
        }
    }
}
