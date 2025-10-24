namespace Adapting.Network.Models.Forms
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using Common.Messaging;
    using Common.Validation;
    using Core.Forms;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Services;

    public class FormFormViewModel : FormViewModel<Form, Guid>
    {
        public string[] Cultures { get; set; }

        //Aquí se almacenará el valor de los campos del formulario que se hayan introducido
        public IDictionary<FormField, string> FormFieldsValues { get; set; }

        public HttpPostedFileBase PostedFile { get; set; }

        /// <summary>
        /// Contenido del xml de configuración
        /// </summary>
        public string XmlContent { get; set; }

        /// <summary>
        /// Para validar el xml necesitamos almacenarlo temporalmente
        /// </summary>
        public string TempXmlPath { get; set; }

        public bool HasValues { get; set; }

        public IList<HttpPostedFileBase> Images { get; set; }

        public override bool IsNew()
        {
            return (this.Id == Guid.Empty && (this.Code == Guid.Empty.ToString() || string.IsNullOrEmpty(this.Code)));
        }

        public override void UpdateItem(Form item)
        {
            item.Code = Item.Code;
            item.Name = Item.Name;
            item.Description = Item.Description;
            item.IsProtected = Item.IsProtected;

            if (this.Item.FormActionFile != null)
            {
                item.FormActionFile = this.Item.FormActionFile;
            }
        }

        public override void Validate(Controller controller)
        {
            if (!HasValues)
            {
                base.Validate(controller);

                var formService = ServiceLocator.Current.GetInstance<IFormService>();

                if (formService.FindAllFormsByCodeExceptActual(Item.Code, this.Id).Count() > 0)
                {
                    controller.ModelState.AddModelError("Code", controller.S("InvalidCode"));
                }

                if (Item.FormActionFile != null && Path.GetExtension(Item.FormActionFile.Path) != ".xml")
                {
                    Item.FormActionFile = null;
                    controller.ModelState.AddModelError("formActionFile", controller.S("XmlBadExtension", "Messages"));
                }

                if (IsNew() && Item.FormActionFile == null)
                {
                    controller.ModelState.AddModelError("formActionFile", controller.S("XmlExtension", "Messages"));
                }
                else
                {
                    //// Siempre validamos el xml antes de guardarlo
                    var tempXmlPath = Path.GetTempFileName() + ".xml";

                    if (PostedFile != null)
                    {
                        // Obtenemos datos del fichero xml nuevo
                        var buffer = new byte[PostedFile.InputStream.Length];

                        PostedFile.InputStream.Read(buffer, 0, buffer.Length);

                        File.WriteAllBytes(tempXmlPath, buffer);
                    }
                    else
                    {
                        using (var tempFile = File.CreateText(tempXmlPath))
                        {
                            // Obtenemos datos si se ha editado online                                          
                            tempFile.Write(this.XmlContent);
                        }
                    }

                    var xmlValidation = formService.ValidateXml(tempXmlPath);

                    if (!xmlValidation.IsSuccess)
                    {
                        controller.ModelState.AddModelError("formActionFile", xmlValidation.Message);
                    }

                    TempXmlPath = tempXmlPath;
                }
            }

            //Validamos los campos de los formularios
            if (HasValues)
            {

                foreach (var formValueDictionary in FormFieldsValues)
                {

                    var formField = formValueDictionary.Key;

                    if (formField.Compulsory && string.IsNullOrEmpty(formValueDictionary.Value))
                    {
                       controller.ModelState.AddModelError(
                            formField.Code,
                            controller.S("CompulsoryField", "Document"));
                        controller.ModelState.SetModelValue(
                            formField.Code,
                            new ValueProviderResult(formValueDictionary.Value, formValueDictionary.Value,
                                                    CultureInfo.InvariantCulture));
                    }

                    if (formField.Type == TemplateFieldType.Coin || formField.Type == TemplateFieldType.Decimal)
                    {
                        decimal resultDecimal;
                        if (
                            !decimal.TryParse(formValueDictionary.Value, NumberStyles.Number,
                                              CultureInfo.InvariantCulture, out resultDecimal))
                        {

                            controller.ModelState.AddModelError(
                                formField.Code,
                                "El valor debe ser un número decimal");
                            controller.ModelState.SetModelValue(
                                formField.Code,
                                new ValueProviderResult(formValueDictionary.Value, formValueDictionary.Value,
                                                        CultureInfo.InvariantCulture));
                        }
                        if (!string.IsNullOrEmpty(formField.MinValue) &&
                            !string.IsNullOrEmpty(formValueDictionary.Value) &&
                            resultDecimal < decimal.Parse(formField.MinValue, CultureInfo.InvariantCulture))
                        {

                            controller.ModelState.AddModelError(
                               formField.Code,
                               string.Format("El valor mínimo es {0}", formField.MinValue));
                            controller.ModelState.SetModelValue(
                                formField.Code,
                                new ValueProviderResult(formValueDictionary.Value, formValueDictionary.Value,
                                                        CultureInfo.InvariantCulture));
                        }
                        if (!string.IsNullOrEmpty(formField.MaxValue) &&
                            !string.IsNullOrEmpty(formValueDictionary.Value) &&
                            resultDecimal > decimal.Parse(formField.MaxValue, CultureInfo.InvariantCulture))
                        {
                            controller.ModelState.AddModelError(
                                formField.Code,
                                string.Format("El valor máximo es {0}", formField.MaxValue));
                            controller.ModelState.SetModelValue(
                                formField.Code,
                                new ValueProviderResult(formValueDictionary.Value, formValueDictionary.Value,
                                                        CultureInfo.InvariantCulture));
                        }
                    } else if (formField.Type == TemplateFieldType.Memo || formField.Type == TemplateFieldType.Text)
                    {
                        if (!string.IsNullOrEmpty(formField.MinValue) &&
                            !string.IsNullOrEmpty(formValueDictionary.Value) &&
                            formValueDictionary.Value.Length <
                            int.Parse(formField.MinValue, CultureInfo.InvariantCulture))
                        {

                            controller.ModelState.AddModelError(
                                formField.Code,
                                string.Format("El texto debe tener al menos {0} caracteres", formField.MinValue));
                            controller.ModelState.SetModelValue(
                                formField.Code,
                                new ValueProviderResult(formValueDictionary.Value, formValueDictionary.Value,
                                                        CultureInfo.InvariantCulture));
                        }


                        if (!string.IsNullOrEmpty(formField.MaxValue) &&
                            !string.IsNullOrEmpty(formValueDictionary.Value) &&
                            formValueDictionary.Value.Length > int.Parse(formField.MaxValue))
                        {

                            controller.ModelState.AddModelError(
                                formField.Code,
                                string.Format("El texto debe tener menos de {0} caracteres", formField.MaxValue));
                            controller.ModelState.SetModelValue(
                               formField.Code,
                                new ValueProviderResult(formValueDictionary.Value, formValueDictionary.Value,
                                                        CultureInfo.InvariantCulture));
                        }
                    } else if (formField.Type == TemplateFieldType.Int)
                    {
                        int resultInt;
                        if (
                            !int.TryParse(formValueDictionary.Value, NumberStyles.Number,
                                          CultureInfo.InvariantCulture, out resultInt))
                        {

                            controller.ModelState.AddModelError(
                               formField.Code,
                               "El valor debe ser un entero");
                            controller.ModelState.SetModelValue(
                                formField.Code,
                                new ValueProviderResult(formValueDictionary.Value, formValueDictionary.Value,
                                                        CultureInfo.InvariantCulture));
                        }
                        if (!string.IsNullOrEmpty(formField.MinValue) &&
                            !string.IsNullOrEmpty(formValueDictionary.Value) &&
                            resultInt < int.Parse(formField.MinValue, CultureInfo.InvariantCulture))
                        {

                            controller.ModelState.AddModelError(
                               formField.Code,
                               string.Format("El valor mínimo es {0}", formField.MinValue));
                            controller.ModelState.SetModelValue(
                               formField.Code,
                                new ValueProviderResult(formValueDictionary.Value, formValueDictionary.Value,
                                                        CultureInfo.InvariantCulture));
                        }
                        if (!string.IsNullOrEmpty(formField.MaxValue) &&
                            !string.IsNullOrEmpty(formValueDictionary.Value) &&
                            resultInt > int.Parse(formField.MaxValue, CultureInfo.InvariantCulture))
                        {
                            controller.ModelState.AddModelError(
                                formField.Code,
                                string.Format("El valor máximo es {0}", formField.MaxValue));
                            controller.ModelState.SetModelValue(
                                formField.Code,
                                new ValueProviderResult(formValueDictionary.Value, formValueDictionary.Value,
                                                        CultureInfo.InvariantCulture));
                        }
                    } else if (formField.Type == TemplateFieldType.Date)
                    {
                        DateTime resultDate;
                        if (
                            !DateTime.TryParse(formValueDictionary.Value, CultureInfo.InvariantCulture,
                                               DateTimeStyles.None, out resultDate))
                        {
                            controller.ModelState.AddModelError(
                               formField.Code,
                               "El valor debe ser una fecha");
                            controller.ModelState.SetModelValue(
                                formField.Code,
                                new ValueProviderResult(formValueDictionary.Value, formValueDictionary.Value,
                                                        CultureInfo.InvariantCulture));
                        }
                        if (!string.IsNullOrEmpty(formField.MinValue) &&
                            !string.IsNullOrEmpty(formValueDictionary.Value) &&
                            DateTime.Parse(formValueDictionary.Value, CultureInfo.InvariantCulture) <
                            DateTime.Parse(formField.MinValue, CultureInfo.InvariantCulture))
                        {
                            controller.ModelState.AddModelError(
                                formField.Code,
                                string.Format("La fecha mínima es {0}", formField.MinValue));
                            controller.ModelState.SetModelValue(
                                formField.Code,
                                new ValueProviderResult(formValueDictionary.Value, formValueDictionary.Value,
                                                        CultureInfo.InvariantCulture));
                        }
                        if (!string.IsNullOrEmpty(formField.MaxValue) &&
                            !string.IsNullOrEmpty(formValueDictionary.Value) &&
                            DateTime.Parse(formValueDictionary.Value, CultureInfo.InvariantCulture) >
                            DateTime.Parse(formField.MaxValue, CultureInfo.InvariantCulture))
                        {
                            controller.ModelState.AddModelError(
                                formField.Code,
                                string.Format("La fecha máxima es {0}", formField.MaxValue));
                            controller.ModelState.SetModelValue(
                                formField.Code,
                                new ValueProviderResult(formValueDictionary.Value, formValueDictionary.Value,
                                                        CultureInfo.InvariantCulture));
                        }
                    }else if (formField.Type == TemplateFieldType.Image)
                    {
                        if (!string.IsNullOrEmpty(Path.GetExtension(formValueDictionary.Value)))
                        {
                            if (
                                !ValidationHelpers.IsSupportedExtension(
                                    Path.GetExtension(formValueDictionary.Value),
                                    GlobalSettings.Current.SupportedImageExtensions))
                            {
                                controller.ModelState.AddModelError(
                                    formField.Code,
                                    "Archivo no válido como archivo de imagen");
                                controller.ModelState.SetModelValue(
                                    formField.Code,
                                    new ValueProviderResult(formValueDictionary.Value, formValueDictionary.Value,
                                                            CultureInfo.InvariantCulture));
                            }
                        }
                    }
                    else
                    {
                        //Para ningún caso
                    }
                }
            }

            base.Validate(controller);
        }
    }
}
