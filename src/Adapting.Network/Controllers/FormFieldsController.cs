namespace Adapting.Network.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Attributes;
    using Common.Culture;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Messaging;
    using Common.Util;
    using Core.Contents;
    using Core.Forms;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Models.Forms;
    using Services;

    [ManagesEntity("Form")]
    [Area("Core")]
    public class FormFieldsController : CommonController<FormField, Guid, FormFieldListViewModel, FormFieldFormViewModel>
    {
        public IFormService FormService { get; set; }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveUp(FormFieldListViewModel model)
        {
            var item = FormService.GetFormField(model.id);

            var previusElement = FormService.GetPreviusFormField(item);

            FormService.ToogleFormFieldElementPosition(item, previusElement);

            model.Items = FormService.FindAllFormFieldByForm(item.Form).OrderBy("Position", false);

            TempData[MessageType.Success] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveDown(FormFieldListViewModel model)
        {
            var item = FormService.GetFormField(model.id);

            var nextElement = FormService.GetNextFormField(item);

            FormService.ToogleFormFieldElementPosition(item, nextElement);

            model.Items = FormService.FindAllFormFieldByForm(item.Form).OrderBy("Position", false);

            TempData[MessageType.Success] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveTop(FormFieldListViewModel model)
        {
            var item = FormService.GetFormField(model.id);

            var firstElement = FormService.GetFirstFormField(item);

            FormService.ToogleFormFieldElementPosition(item, firstElement);

            model.Items = FormService.FindAllFormFieldByForm(item.Form).OrderBy("Position", false);

            TempData[MessageType.Success] = "Orden modificado correctamente.";

            return View("Grid", model);
        }

        [AcceptVerbs("Post")]
        [RequiresPermission("View")]
        public ActionResult MoveBottom(FormFieldListViewModel model)
        {
            var item = FormService.GetFormField(model.id);

            var lastElement = FormService.GetLastFormField(item);

            FormService.ToogleFormFieldElementPosition(item, lastElement);

            model.Items = FormService.FindAllFormFieldByForm(item.Form).OrderBy("Position", false);

            TempData[MessageType.Success] = "Orden modificado correctamente.";

            return View("Grid", model);
        }


        protected override void OnList(FormFieldListViewModel model)
        {
            UpdateModel(model);

            model.ListInfo.SetDefaults("Position", false);

            model.Items = FormService.FindAllFormFieldByForm(model.Form);

            if (model.Form.IsProtected)
            {
                TempData[MessageType.Info] = this.Resource("Messages,ProtectedForm");
            }
        }

        protected override IViewFilter<FormField> BindFilter()
        {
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

        protected override IList<RelatedActionsGroup> GetListRelatedActions(FormFieldListViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        protected override IList<RelatedAction> GetListRightTabs(FormFieldListViewModel model)
        {
            return FormsController.GetFormsFormRightTabs(this, model.Form, model.SelectedTab);
        }

        protected override IList<RelatedAction> GetListLeftTabs(FormFieldListViewModel model)
        {
            return FormsController.GetFormsFormLeftTabs(this, model.Form, model.SelectedTab);
        }

        protected override FormField LoadItem(FormFieldFormViewModel model)
        {
            return FormService.GetFormField(model.Id);
        }

        protected override void LoadFormModelData(FormFieldFormViewModel model)
        {
            model.FormId = model.Item.Form == null ? Request.Params["formId"] : model.Item.Form.Id.ToString();

            model.Item.Form = FormService.GetForm(Guid.Parse(model.FormId));

            model.Types = GetFieldTypes(model);
            
            model.ListValues = new List<CultureString>();

            if (!string.IsNullOrEmpty(model.Item.Value))
            {
                foreach (var value in model.Item.Value.Split(','))
                {
                    model.ListValues.Add(new CultureString(value));
                }
            }
            
            model.Cultures = GlobalSettings.Current.AvailableCultures;
        }

        protected override void OnNew(FormFieldFormViewModel model)
        {
            var result = ValueProvider.GetValue("type");

            if (result != null)
            {
                model.Item.Type = result.AttemptedValue;
            }

            result = ValueProvider.GetValue("formId");

            if (result != null)
            {
                model.FormId = result.AttemptedValue;
            }
        }

        protected override void OnEdit(FormFieldFormViewModel model)
        {

        }

        protected override void OnSave(FormFieldFormViewModel model, FormField item)
        {
            if (model.IsNew())
            {
                item.Position = FormService.FindAllFormFieldByForm(item.Form).Count() + 1;
            }

            FormService.SaveFormField(item);
        }

        protected override void OnDelete(FormFieldFormViewModel model, FormField item)
        {
            if (model.Item.Form.IsProtected)
            {
                TempData[MessageType.Error] = "No se puede eliminar un elemento de un formulario protegido.";
            }
            else
            {
                FormService.DeleteFormField(item);
            }
        }

        protected override void OnShow(FormFieldFormViewModel model)
        {

        }

        protected override IList<ListAction> GetFormActions(FormFieldFormViewModel model)
        {
            var formActions = new List<ListAction>();

            if (AuthorizationService.CheckAccess(HttpContext.User, new[] { "Form_Edit" }) && !model.Item.Form.IsProtected)
            {
                formActions.Add(new ListAction("Edit", this.Resource("Core, Edit"), new { Id = model.Item.Id }));
                formActions.Add(new ListAction("Delete", this.Resource("Core, Delete"), this.Resource("Core, AlertDelete"), new { Id = model.Item.Id, formId = model.Item.Form.Id }));
            }

            return formActions;
        }

        protected override ListAction GetCancelAction(FormFieldFormViewModel model)
        {
            return new ListAction("List", this.Resource("Core, Cancel"), new { formId = model.Item.Form.Id });
        }

        protected override IList<RelatedAction> GetFormRightTabs(FormFieldFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(FormFieldFormViewModel model)
        {
            var formLeftTabs = new List<RelatedAction>
                                                   {
                                                       new RelatedAction(this.Resource("Core, BasicData"), this.Url.Action("Show","FieldForms",new {Id=model.Item.Id,formId=model.Item.Form.Id}),new {Class="tabgrande selected"},string.Empty)
                                                   };

            return formLeftTabs;
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(FormFieldFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        [AcceptVerbs("POST")]
        [RequiresPermission("View")]
        public virtual ActionResult Grid(FormFieldListViewModel model)
        {
            OnList(model);

            return View("Grid", model);
        }

        protected override PageInfo GetListPageInfo(FormFieldListViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("Document, Form") + "," + model.Form.Name.SingleString,
            };
        }

        protected override PageInfo GetPageInfo(FormFieldFormViewModel model)
        {
            return new PageInfo
            {
                Title = this.Resource("Document, Form") + "," + model.Item.Form.Name.SingleString,
            };
        }

        protected override ActionResult GetListResult(FormFieldListViewModel model)
        {
            model.CancelAction = new ListAction("List", this.Resource("Core, Cancel"), new { Controller = "Forms" });
            return View("List", model);
        }


        [RequiresPermission("Edit")]
        public ActionResult IsCodeAvailable(string fieldCode, string formCode)
        {
            var formFields = FormService.FindAllFormFieldByFormAndCode(FormService.GetForm(formCode), fieldCode);

            return Json(formFields.Count() == 0);
        }

        /// <summary>
        /// Obtiene el selectList para pintar el combo de tipos
        /// </summary>
        /// <returns></returns>
        private SelectList GetFieldTypes(FormFieldFormViewModel model)
        {
            var dictFormFieldTypes = new Dictionary<string, string>();
            foreach (var name in TemplateFieldType.GetNames())
            {
                dictFormFieldTypes.Add(name, this.Resource("Core, " + name));
            }

            return new SelectList(dictFormFieldTypes.OrderBy("Value"), "Key", "Value", model.Item.Type);
        }

        [RequiresPermission("Edit")]
        public ActionResult ChangeFormFieldType(FormFieldFormViewModel model)
        {
            return RedirectToAction("New", new RouteValueDictionary { { "type", model.Item.Type }, { "formId", model.FormId } });
        }

        protected override bool OnMultipleDelete(FormFieldListViewModel model, ref string message, ref string messageType)
        {
            var error = false;
            foreach (var item in model.Items)
            {
                try
                {
                    FormService.DeleteFormField(item);
                }
                catch (OperationNotPossibleException ex)
                {
                    message += ex.Message + "<br />";
                    error = true;
                }
            }

            return error;
        }

        /// <summary>
        /// No permitimos la edición de un campo si el formulario esta bloqueado
        /// </summary>        
        protected override bool CheckCustomPermissions(FormField formField, ContentPermissionType permission)
        {
            if ((permission == ContentPermissionType.Edit || permission == ContentPermissionType.Delete) && formField.Form.IsProtected)
            {
                return false;
            }

            return true;
        }
    }
}
