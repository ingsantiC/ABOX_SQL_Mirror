namespace Adapting.Network.Binders.Forms
{
    using System;
    using System.Globalization;
    using System.Web.Mvc;
    using Common.Messaging;
    using Core.Forms;
    using Core.Web.Binding;
    using Models.Forms;
    using Services;

    public class FormFieldFormViewModelBinder : IFilteredModelBinder
    {
        public IFormService FormService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as FormFieldFormViewModel ?? new FormFieldFormViewModel();

            model.Item = new FormField();

            model.Id = helper.BindGuid("id");

            model.Item.Code = helper.BindText("code");

            model.Item.Name = helper.BindCultureString("name");

            model.Item.Compulsory = helper.BindBool("compulsory");

            model.Item.Description = helper.BindCultureString("description");

            model.Item.Type = helper.BindText("type");

            model.SelectedTab = helper.BindText("selectedTab");

            if (model.Item.Type == TemplateFieldType.Coin || model.Item.Type == TemplateFieldType.Decimal)
            {
                decimal value;
                model.Item.MaxValue = decimal.TryParse(helper.BindText("maxValue"), out value) ? value.ToString(CultureInfo.InvariantCulture) : helper.BindText("DecimalMaxValue");
                model.Item.MinValue = decimal.TryParse(helper.BindText("minValue"), out value) ? value.ToString(CultureInfo.InvariantCulture) : helper.BindText("DecimalMinValue");
            }
            else if (model.Item.Type == TemplateFieldType.Memo || model.Item.Type == TemplateFieldType.Text)
            {
                int valueText;
                model.Item.MaxValue = int.TryParse(helper.BindText("maxValue"), out valueText) ? valueText.ToString(CultureInfo.InvariantCulture) : helper.BindText("TextMaxValue");
                model.Item.MinValue = int.TryParse(helper.BindText("minValue"), out valueText) ? valueText.ToString(CultureInfo.InvariantCulture) : helper.BindText("TextMinValue");
            }
            else if (model.Item.Type == TemplateFieldType.Int)
            {
                int valueInt;
                model.Item.MaxValue = int.TryParse(helper.BindText("maxValue"), out valueInt) ? valueInt.ToString(CultureInfo.InvariantCulture) : helper.BindText("IntMaxValue");
                model.Item.MinValue = int.TryParse(helper.BindText("minValue"), out valueInt) ? valueInt.ToString(CultureInfo.InvariantCulture) : helper.BindText("IntMinValue");
            }
            else if (model.Item.Type == TemplateFieldType.Date)
            {
                DateTime valueDate;
                model.Item.MaxValue = DateTime.TryParse(helper.BindText("maxValue"), out valueDate) ? valueDate.ToString(CultureInfo.InvariantCulture) : helper.BindText("DateMaxValue");
                model.Item.MinValue = DateTime.TryParse(helper.BindText("minValue"), out valueDate) ? valueDate.ToString(CultureInfo.InvariantCulture) : helper.BindText("DateMinValue");
            }
            else
            {
                //Para ningún caso
            }
            

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            model.FormId = helper.BindText("formId");

            model.Item.Form = helper.BindEntityByGuid("formId", x => FormService.GetForm(x));

            if (!string.IsNullOrEmpty(helper.BindText("listOrder")))
            {
                var listOrder = helper.BindText("listOrder").Split(',');
                int pos = 0;

                foreach (var p in listOrder)
                {
                    pos++;
                    var id = p.Substring(9); // El 9 es por el numero de caracteres de liElement.

                    if (helper.BindCultureString("listElement" + id) != null)
                    {
                        model.Item.Value = string.Format("{2}{0}{1}", pos == 1 ? "" : ",", helper.BindCultureString("listElement" + id).XmlString, model.Item.Value);
                    }
                }

            }

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(FormFieldFormViewModel));
        }
    }
}
