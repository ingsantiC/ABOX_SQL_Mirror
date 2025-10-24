namespace Adapting.Network.Binders.Forms
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Web;
    using System.Web.Mvc;
    using Common.Messaging;
    using Core.Forms;
    using Core.Web.Binding;
    using Core.Web.Extensions;
    using Core.Web.Settings;
    using Models.Forms;
    using Services;

    public class FormFormViewModelBinder : IFilteredModelBinder
    {
        public IFormService FormService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as FormFormViewModel ?? new FormFormViewModel();

            model.Item = new Form();

            model.Id = helper.BindGuid("id");
            
            model.Item.Code = helper.BindText("code");

            model.Item.Name = helper.BindCultureString("name");

            model.Item.Description = helper.BindCultureString("description");

            model.Item.IsProtected = helper.BindBool("isProtected");

            model.HasValues = helper.BindBool("hasValues");

            // Recoge el archivo
            try
            {
                var file = controllerContext.HttpContext.Request.Files["formActionFile"];

                if (file != null && file.ContentLength > 0)
                {
                    model.Item.FormActionFile = file.ToFile("formAction");
                    model.PostedFile = file;
                }
                else
                {
                    // Recogemos la edición online del xml
                    var xmlContent = bindingContext.ValueProvider.GetValue("xmlContent");

                    if (xmlContent != null)
                    {
                        model.XmlContent = bindingContext.ValueProvider.GetValue("xmlContent").AttemptedValue;
                    }
                }
            }
            catch (KeyNotFoundException)
            {
                // No hacemos nada, no esta el fichero
            }

            // Si estamos recargando la página tras un fallo de validación, volvemos a cargar el fichero
            if (model.Item.FormActionFile == null && !model.IsNew())
            {
                var storedXml = FormService.GetForm(model.Id);
                if (storedXml != null)
                {
                    model.Item.FormActionFile = storedXml.FormActionFile;
                }
            }

            var value = string.Empty;

            model.FormFieldsValues= new Dictionary<FormField, string>();

            if (model.Id != Guid.Empty)
            {
                var form = FormService.GetForm(model.Id);

                model.Images= new List<HttpPostedFileBase>();

                //Recogemos el valor de los campos del formulario
                foreach (var formField in form.FormFields)
                {
                    if (formField.Type != TemplateFieldType.Image)
                    {
                        value = helper.BindText(formField.Code);
                    }

                    if (formField.Type == TemplateFieldType.Coin || formField.Type == TemplateFieldType.Decimal)
                    {
                        decimal valueDecimal;
                        value = decimal.TryParse(value, out valueDecimal)
                                    ? valueDecimal.ToString(CultureInfo.InvariantCulture)
                                    : value;
                    } else if (formField.Type == TemplateFieldType.Int)
                    {
                        int valueInt;
                        value = int.TryParse(value, out valueInt)
                                    ? valueInt.ToString(CultureInfo.InvariantCulture)
                                    : value;
                    } else if (formField.Type == TemplateFieldType.Date)
                    {
                        DateTime valueDate;
                        value = DateTime.TryParse(value, out valueDate)
                                    ? valueDate.ToString(CultureInfo.InvariantCulture)
                                    : value;
                    }
                    else if (formField.Type == TemplateFieldType.Memo)
                    {
                        value = HttpUtility.HtmlDecode(value);
                    }
                    else if (formField.Type == TemplateFieldType.Image)
                    {
                        try
                        {
                            HttpPostedFileBase file = controllerContext.HttpContext.Request.Files[formField.Code];

                            if (file != null)
                            {
                                value = file.FileName;

                                if (file.ContentLength > 0)
                                {
                                    model.Images.Add(file);
                                }
                            }
                        }
                        catch (KeyNotFoundException)
                        {
                            // No hacemos nada, no esta la foto
                        }
                    }
                    else
                    {
                        //Para ningún caso
                    }

                    model.FormFieldsValues.Add(formField, value);
                }
            }

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            model.SelectedTab = helper.BindText("selectedTab");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(FormFormViewModel));
        }
    }
}
