namespace Adapting.Network.Presentations
{
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using System.Collections.Generic;
    using Common.Culture;
    using Common.Messaging;
    using Core.Forms;
    using Microsoft.Web.Mvc;
    using Core.Web.Extensions;
    using System.Linq;
    using Web.Helpers;
    using System;
    using System.Globalization;
    using System.Threading;
    using System.Web;

    public static class FormExtensions
    {
        public static string ViewFormFieldsValues(this HtmlHelper helper, FormField formField, string elementId)
        {
            return ViewFormFieldsValues(helper, formField, elementId, null);
        }

        public static string ViewFormFieldsValues(this HtmlHelper helper, FormField formField, string elementId, IDictionary<Guid, TemplateFieldValue> formFieldsValues)
        {
            var sb = new StringBuilder();
            var listValues = new List<CultureString>();

            if (!string.IsNullOrEmpty(formField.Value))
            {
                foreach (var value in formField.Value.Split(','))
                {
                    listValues.Add(new CultureString(value));
                }

            }

            if (formField.Type == TemplateFieldType.Check)
            {
                foreach (var value in listValues)
                {
                    bool check;
                    if (formFieldsValues == null)
                    {
                        check = false;
                    }
                    else
                    {
                        bool result;
                        check = bool.TryParse(formFieldsValues[formField.Id].Value.Contains(value.SingleString).ToString(), out result) ? result : false;
                    }

                    sb.AppendFormat("<input type=\"checkbox\" name=\"{0}\" id=\"{1}\" {2} value=\"{3}\"> <label for={3}>{3}</label><br />", elementId, string.Format("{0}_{1}", elementId, listValues.IndexOf(value)), check ? "checked=checked" : "", value.SingleString);
                }
            } else if (formField.Type == TemplateFieldType.Radio)
            {
                foreach (var value in listValues)
                {
                    var parameters = new Dictionary<string, object>
                                                {
                                                    {"Id", string.Format("{0}_{1}", elementId, listValues.IndexOf(value))}
                                                };

                    bool check;

                    if (formFieldsValues != null)
                    {
                        bool result;
                        check = bool.TryParse(formFieldsValues[formField.Id].Value.Contains(value.SingleString).ToString(), out result) ? result : false;
                    }
                    else
                    {
                        check = false;
                    }

                    sb.AppendLine(string.Format("{0} <label for={1}>{1}</label><br />", helper.RadioButton(elementId, value.SingleString, check, parameters), value.SingleString));
                }
            } else if (formField.Type == TemplateFieldType.DropDownList)
            {
                var valuesList = new List<string>();

                foreach (var value in listValues)
                {
                    valuesList.Add(value.SingleString);
                }

                if (formFieldsValues == null)
                {
                    sb.AppendLine(helper.DropDownList(elementId, new SelectList(valuesList), helper.Resource("Document, SelectOption")).ToString());
                }
                else
                {
                    sb.AppendLine(helper.DropDownList(elementId, new SelectList(valuesList, formFieldsValues[formField.Id].Value), helper.Resource("Document, SelectOption")).ToString());
                }
            } else if (formField.Type == TemplateFieldType.Decimal)
            {
                if (formFieldsValues == null)
                {
                    sb.AppendLine(helper.TextBox(elementId).ToString());
                }
                else
                {
                    decimal resulDecimal;
                    sb.AppendLine(helper.TextBox(elementId, decimal.TryParse(formFieldsValues[formField.Id].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out resulDecimal) ? resulDecimal.ToString(Thread.CurrentThread.CurrentCulture) : "").ToString());
                }
            } else if (formField.Type == TemplateFieldType.Int || formField.Type == TemplateFieldType.Text)
            {
                if (formFieldsValues == null)
                {
                    sb.AppendLine(helper.TextBox(elementId, "", new { size = "106" }).ToString());
                }
                else
                {
                    sb.AppendLine(helper.TextBox(elementId, formFieldsValues[formField.Id].Value, new { size = "106" }).ToString());
                }
            }
            else if (formField.Type == TemplateFieldType.Coin)
            {
                if (formFieldsValues == null)
                {
                    sb.AppendLine(helper.TextBox(elementId).ToString());
                }
                else
                {
                    decimal resultCoin;
                    sb.AppendLine(helper.TextBox(elementId, decimal.TryParse(formFieldsValues[formField.Id].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out resultCoin) ? decimal.Round(resultCoin, 2).ToString(Thread.CurrentThread.CurrentCulture) : "").ToString());
                }
            }
            else if (formField.Type == TemplateFieldType.Date)
            {
                if (formFieldsValues == null)
                {
                    sb.AppendLine(helper.DatePicker(elementId, "formscripts").ToString());
                }
                else
                {
                    DateTime dateResult;
                    sb.AppendLine(helper.DatePicker(elementId, DateTime.TryParse(formFieldsValues[formField.Id].Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateResult) ? dateResult.ToString(Thread.CurrentThread.CurrentCulture.DateTimeFormat.ShortDatePattern) : "", "formscripts").ToString());
                }
            }
            else if (formField.Type == TemplateFieldType.Memo)
            {
                if (formFieldsValues == null)
                {
                    sb.AppendLine(helper.TextArea(elementId, new { cols = 150 }).ToHtmlString());
                }
                else
                {
                    sb.AppendLine(helper.TextArea(elementId, formFieldsValues[formField.Id].Value, new { cols = 150 }).ToHtmlString());
                }
            }
            else if (formField.Type == TemplateFieldType.Image)
            {
                sb.AppendFormat("<input type=\"file\" id=\"{0}\" name=\"{0}\" />", elementId);
            }
            else
            {
                //Para ningún caso
            }

            return sb.ToString();
        }

        public static string EditFormFieldsValues(this HtmlHelper helper, IList<CultureString> listValues, string type, string[] cultures)
        {
            var sb = new StringBuilder();

            var pos = 0;


            foreach (var element in listValues)
            {
                pos++;
                sb.AppendLine(string.Format("<li id=\"liElement{0}\" class=\"item\">", pos));

                sb.AppendLine(helper.LocalizationPopup("listElement" + pos, new CultureInfo(cultures[0]), element, (from c in cultures select new CultureInfo(c)).ToList()));

                sb.AppendLine(helper.Image("~/Content/Images/delete.png", helper.Resource("Core, Delete"), new { onclick = "RemoveListElement('" + pos + "');" }).ToString());
                sb.AppendLine("</li>");
            }


            return sb.ToString();
        }


    }
}
