namespace Adapting.Core.Web.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Threading;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using Extensions;
    using FluentNHibernate.Mapping;

    using Microsoft.Practices.ServiceLocation;

    [FieldImpl("List", Description = "Campo de tipo lista", Searchable = true)]
    public class ListField : Field
    {
        public ListField()
        {

        }

        public override string Type
        {
            get { return FieldType.List; }
        }


        public override IDictionary<string, string> ValidateDefinition()
        {
            return new Dictionary<string, string>();
        }


        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && string.IsNullOrEmpty(attemptedValue))
            {
                return "Seleccione un valor de la lista.";
            }

            if (string.IsNullOrEmpty(attemptedValue))
            {
                return string.Empty;
            }            if (int.TryParse(attemptedValue, out int intValue))
            {
                var element = this.ListElements.SingleOrDefault(x => x.Id == intValue);

                return element != null ? string.Empty : string.Format("El valor \"{0}\" no se encontró en la lista.", attemptedValue);
            }            else
            {
                var element = this.ListElements.SingleOrDefault(x => string.Equals(x.Code, attemptedValue, StringComparison.OrdinalIgnoreCase));

                return element != null ? string.Empty : string.Format("El valor \"{0}\" no se encontró en la lista.", attemptedValue);
            }
        }

        public override object Clone()
        {
            var copy = new ListField();

            copy = this.CloneValues(copy) as ListField;

            if (copy != null && this.ListElements != null)
            {
                var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

                foreach (var item in this.ListElements)
                {
                    var itemCloned = item.Clone() as ListElement;                    

                    if (itemCloned != null)
                    {
                        copy.ListElements.Add(itemCloned);

                        itemCloned.Field = copy;

                        customFieldService.SaveListElement(itemCloned);
                    }
                }
                
                customFieldService.SaveField(copy);
            }

            return copy;
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            var listField = (ListField)field;

            var val = !string.IsNullOrEmpty(fieldValue.Value)
                          ? fieldValue.Value
                          : (string.IsNullOrEmpty(field.DefaultValue) ? "" : field.DefaultValue);

            var localizedList = ToLocalizedDictionary(listField.ListElements, Thread.CurrentThread.CurrentCulture);

            var selectList = new SelectList(localizedList, "Key", "Value", val);


            return helper.DropDownList("field" + field.Id + "_" + field.Schema.Id,
                                          selectList,
                                          "Seleccione un valor...");
        }

        private static IDictionary<int, string> ToLocalizedDictionary(IEnumerable<ListElement> list, CultureInfo culture)
        {
            var dictionary = new Dictionary<int, string>();

            foreach (var element in list)
            {
                dictionary.Add(element.Id, element.Value.ToString(culture.Name)+" ["+element.Code+"]");
            }

            return dictionary;
        }

        public override string StoreValue(string userValue)        {            if (string.IsNullOrEmpty(userValue))            {                return string.Empty;            }            var element = this.ListElements.SingleOrDefault(x => string.Equals(x.Code, userValue, StringComparison.OrdinalIgnoreCase));            return element != null ? element.Id.ToString() : userValue;        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value, StaticContent content)
        {
            if (!string.IsNullOrEmpty(value))
            {
                int v;

                if (!int.TryParse(value, out v))
                {
                    return MvcHtmlString.Empty;
                }

                var element = (from e in this.ListElements
                               where e.Id == v
                               select e).SingleOrDefault();

                if (element != null)
                {
                    value = string.Format("{0}",element.Value.ToString(Thread.CurrentThread.CurrentCulture.Name));
                }
            }

            return MvcHtmlString.Create(value);
        }

        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            var sb = new StringBuilder();

            sb.Append("<tr><td class=\"tcolumna1\">Elementos de la lista:</td><td class=\"tcolumna2\"></td></tr>");

            foreach (ListElement listElement in field.ListElements)
            {
                sb.Append("<tr><td></td><td class=\"tcolumna2\">");

                sb.Append(listElement.Value.ToString(Thread.CurrentThread.CurrentCulture.Name));

                sb.Append("</td></tr>");
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        public override MvcHtmlString DrawSearchHtml(HtmlHelper helper, Field field, Core.Search.MetadataCriteriaPair criteria, string name)
        {
            var sb = new StringBuilder();

            var listField = criteria.SelectedField as ListField;

            if (listField != null)
            {
                var elementListArrayValue = string.Empty;
                var elementListArrayId = string.Empty;
                foreach (var elementList in listField.ListElements.OrderBy(x => x.Value.SingleString))
                {
                    elementListArrayValue =  elementListArrayValue + string.Format("{0},", elementList.Value.SingleString);
                    elementListArrayId = elementListArrayId + string.Format("{0},", elementList.Id);
                }

                if (!string.IsNullOrEmpty(elementListArrayValue))
                {
                    elementListArrayValue = elementListArrayValue.TrimEnd(',');
                }

                if (!string.IsNullOrEmpty(elementListArrayId))
                {
                    elementListArrayId = elementListArrayId.TrimEnd(',');
                }

                var valueCriteria = listField.ListElements.FirstOrDefault(x => x.Id.ToString() == criteria.Value);

                var textBoxId = "value_" + criteria.Order + "_" + name;
                sb.Append(helper.Hidden(textBoxId));
                var textBoxValue = "tags_" + criteria.Order + "_" + name;
                sb.Append(helper.TextBox(textBoxValue, valueCriteria != null ? valueCriteria.Value.SingleString : criteria.Value));

                sb.Append("<script type=\"text/javascript\">$(document).ready(function(){" +
                          "var iavailableTags = [];" +
                          "var values = \"" + elementListArrayValue + "\";" +
                          "var ids = \"" + elementListArrayId + "\";" +
                          "var aux = ids.split(',');" +
                          "var availableTags = values.split(',');" +
                          "availableTags.forEach(function (x, index) {" +
                          "iavailableTags[x]=aux[index];" +
                          "});" +
                          "$('#" + textBoxValue + "').autocomplete({" +
                          "source: availableTags," +
                          "select: function( event , ui ) {" +
								"var texto = ui.item.label;" +
								"var id = parseInt(iavailableTags[texto]);" +
                                "$(\"#"+textBoxId+"\").val(id);}" +
                          "});" +
                          "$('ul.ui-autocomplete').css('background','white');});" +
                          "</script>");
            }

            return MvcHtmlString.Create(sb.ToString());
        }
    }

    public class ListFieldMap : SubclassMap<ListField>
    {
        public ListFieldMap()
        {
            DiscriminatorValue("List");
        }
    }
}