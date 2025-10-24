namespace Adapting.Network.Models.Forms
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Culture;
    using Common.Messaging;
    using Core.Forms;
    using Core.Web.Models;
    using Services;

    public class FormFieldFormViewModel : FormViewModel<FormField, Guid>
    {
        public IFormService FormService { get; set; }

        public string[] Cultures { get; set; }
        public string FormId { get; set; }
        public IList<CultureString> ListValues { get; set; }
        public SelectList Types { get; set; }

        public override bool IsNew()
        {
            return (this.Id == Guid.Empty && (this.Code == Guid.Empty.ToString() || string.IsNullOrEmpty(this.Code)));
        }

        public override void UpdateItem(FormField item)
        {
            item.Code = Item.Code;
            item.Name = Item.Name;
            item.Description = Item.Description;
            item.Value = Item.Value;
            item.Type = Item.Type;
            item.Form = Item.Form;
            item.Compulsory = Item.Compulsory;
            item.MaxValue = Item.MaxValue;
            item.MinValue = Item.MinValue;
        }

        public override RouteValueDictionary GetListRouteValues()
        {
            return new RouteValueDictionary { { "formId", FormId } };
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);


            if (Item.Type == TemplateFieldType.Check)
            {
                if (string.IsNullOrEmpty(Item.Value))
                {
                    controller.ModelState.AddModelError("name", "Debe añadir valores al listado de checks");
                    controller.ModelState.SetModelValue("name", new ValueProviderResult(Item.Name, Item.Name.ToString(), CultureInfo.InvariantCulture));
                }
            }
            else if (Item.Type == TemplateFieldType.Memo || Item.Type == TemplateFieldType.Int || Item.Type == TemplateFieldType.Text)
            {
                var valueIntMax = 0;
                var valueIntMin = 0;
                if (!string.IsNullOrEmpty(Item.MaxValue) && !int.TryParse(Item.MaxValue, NumberStyles.Any, CultureInfo.InvariantCulture, out valueIntMax))
                {
                    controller.ModelState.AddModelError("maxValue", "El valor máximo debe ser un entero");
                    controller.ModelState.SetModelValue("maxValue", new ValueProviderResult(Item.MaxValue, Item.MaxValue, CultureInfo.InvariantCulture));
                }
                if (!string.IsNullOrEmpty(Item.MinValue) && !int.TryParse(Item.MinValue, NumberStyles.Any, CultureInfo.InvariantCulture, out valueIntMin))
                {
                    controller.ModelState.AddModelError("minValue", "El valor mínimo debe ser un entero");
                    controller.ModelState.SetModelValue("minValue", new ValueProviderResult(Item.MaxValue, Item.MaxValue, CultureInfo.InvariantCulture));
                }
                if (!string.IsNullOrEmpty(Item.MaxValue) && !string.IsNullOrEmpty(Item.MinValue) && (valueIntMax < valueIntMin))
                {
                    controller.ModelState.AddModelError("maxValue", "El valor máximo debe ser mayor al valor mínimo");
                    controller.ModelState.SetModelValue("maxValue", new ValueProviderResult(Item.MaxValue, Item.MaxValue, CultureInfo.InvariantCulture));
                }
            }
            else if (Item.Type == TemplateFieldType.Decimal || Item.Type == TemplateFieldType.Coin)
            {
                decimal valueDecimalMax = 0;
                decimal valueDecimalMin = 0;
                if (!string.IsNullOrEmpty(Item.MaxValue) && !decimal.TryParse(Item.MaxValue, NumberStyles.Any, CultureInfo.InvariantCulture, out valueDecimalMax))
                {
                    controller.ModelState.AddModelError("maxValue", "El valor máximo debe ser un decimal");
                    controller.ModelState.SetModelValue("maxValue", new ValueProviderResult(Item.MaxValue, Item.MaxValue, CultureInfo.InvariantCulture));
                }
                if (!string.IsNullOrEmpty(Item.MinValue) && !decimal.TryParse(Item.MinValue, NumberStyles.Any, CultureInfo.InvariantCulture, out valueDecimalMin))
                {
                    controller.ModelState.AddModelError("minValue", "El valor mínimo debe ser un decimal");
                    controller.ModelState.SetModelValue("minValue", new ValueProviderResult(Item.MaxValue, Item.MaxValue, CultureInfo.InvariantCulture));
                }
                if (!string.IsNullOrEmpty(Item.MaxValue) && !string.IsNullOrEmpty(Item.MinValue) && (valueDecimalMax < valueDecimalMin))
                {
                    controller.ModelState.AddModelError("maxValue", "El valor máximo debe ser mayor al valor mínimo");
                    controller.ModelState.SetModelValue("maxValue", new ValueProviderResult(Item.MaxValue, Item.MaxValue, CultureInfo.InvariantCulture));
                }
            }
            else if(Item.Type == TemplateFieldType.Date)
            {
                DateTime valueDateTimeMax = DateTime.Now;
                DateTime valueDateTimeMin = DateTime.Now;
                if (!string.IsNullOrEmpty(Item.MaxValue) && !DateTime.TryParse(Item.MaxValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out valueDateTimeMax))
                {
                    controller.ModelState.AddModelError("maxValue", "El valor máximo debe ser una fecha");
                    controller.ModelState.SetModelValue("maxValue", new ValueProviderResult(Item.MaxValue, Item.MaxValue, CultureInfo.InvariantCulture));
                }
                if (!string.IsNullOrEmpty(Item.MinValue) && !DateTime.TryParse(Item.MinValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out valueDateTimeMin))
                {
                    controller.ModelState.AddModelError("minValue", "El valor mínimo debe ser una fecha");
                    controller.ModelState.SetModelValue("minValue", new ValueProviderResult(Item.MaxValue, Item.MaxValue, CultureInfo.InvariantCulture));
                }
                if (!string.IsNullOrEmpty(Item.MaxValue) && !string.IsNullOrEmpty(Item.MinValue) && (valueDateTimeMax < valueDateTimeMin))
                {
                    controller.ModelState.AddModelError("maxValue", "La fecha máxima debe ser mayor a la fecha mínima");
                    controller.ModelState.SetModelValue("maxValue", new ValueProviderResult(Item.MaxValue, Item.MaxValue, CultureInfo.InvariantCulture));
                }
            }
            else
            {
                //Para ningún caso
            }
        }
    }
}
