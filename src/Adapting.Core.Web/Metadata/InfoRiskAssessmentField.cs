namespace Adapting.Core.Web.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Metadata;
    using Core.Attributes;
    using Core.Web.Extensions;
    using Core.Contents;
    using FluentNHibernate.Mapping;
    using System.Text;
    using System.Linq;
    using System.Web;

    [FieldImpl("InfoRiskAssessment", Description = "Calificación de Información")]
    public class InfoRiskAssessmentField : Field
    {
        public override string Type
        {
            get { return FieldType.InfoRiskAssessment; }
        }
        public override object Clone()
        {
            var copy = new InfoRiskAssessmentField();

            return this.CloneValues(copy);
        }
        public override IDictionary<string, string> ValidateDefinition()
        {
            return new Dictionary<string, string>();
        }
        public override string ValidateValue(string attemptedValue)
        {
            if (this.Compulsory && String.IsNullOrEmpty(attemptedValue))
            {
                return System.Web.HttpContext.Current.Resource("Core,NotEmpty");
            }
            return String.Empty;
        }
        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            var htmlResult = new StringBuilder();
            var scripts = string.Empty;
            var nameField = field.Id + "_" + field.Schema.Id;
            string[] values = { };
            var list = ""; var date = ""; var text = "";
            var urlHelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

            scripts += "<script type=\"text/javascript\">\n" +
                       "$(document).ready(function () {" +
                       "$('#form').submit(function(e){\n" +
                       "var defaultValue = \"\";\n" +
                       "if ($(\"[name=\'" + nameField + "_list\']\").val() != \"\") {\n" +
                       "defaultValue += \"list=\" + $(\"[name=\'" + nameField + "_list\']\").val();\n" +
                       "if ($(\"[name=\'" + nameField + "_date\']\").val() != \"\") {\n" +
                       "defaultValue += \"|date=\" + $(\"[name=\'" + nameField + "_date\']\").val();}\n" +
                       "if ($(\"[name=\'" + nameField + "_reason\']\").val() != \"\") {\n" +
                       "defaultValue += \"|reason=\" + $(\"[name=\'" + nameField + "_reason\']\").val();}}\n" +
                       "$(\"#field"+ nameField + "\").val(defaultValue);\n" +
                       "});\n" +
                       "//$(\"[name=\'" + nameField + "_date\']\").datepicker({showOn:'both',buttonImage:'" + urlHelper.Content("~/Content/Images/calendar.png") + "',buttonImageOnly:true });\n" +
                       "});\n" +
                       "</script>";

            if (!string.IsNullOrEmpty(fieldValue.Value))
            {
                values = fieldValue.Value.Split('|');
                list = (values.FirstOrDefault(x => x.Contains("list=")) ?? "").Replace("list=","");
                date = (values.FirstOrDefault(x => x.Contains("date=")) ?? "").Replace("date=", "");
                text = (values.FirstOrDefault(x => x.Contains("reason=")) ?? "").Replace("reason=", "");
            }
            
            var selectList = new SelectList(GetList(), "key", "value", list);
            htmlResult.Append(helper.Resource("Core, RiskIndex") + ":");
            htmlResult.Append(helper.DropDownList(nameField + "_list", selectList));            
            htmlResult.Append("<br>"+ helper.Resource("Core, MotiveAction") + ":<br>");
            htmlResult.Append(helper.TextArea(nameField + "_reason", text, 5, 20, new { style = "width:400px" }));
            htmlResult.Append("<br>"+ helper.Resource("Core, DateToExpire") + ":");
            htmlResult.Append(helper.TextBox(nameField + "_date", date, new { style = "margin-top: 5px" }));


            htmlResult.Append(helper.Hidden("field" + nameField, fieldValue.Value));
            return new MvcHtmlString(scripts + htmlResult.ToString());
        }
        public override MvcHtmlString ViewValue(HtmlHelper helper, string value, StaticContent content)
        {
            string[] values = { };
            var list = ""; var date = ""; var reason = "";
            if (!string.IsNullOrEmpty(value))
            {
                values = value.Split('|');
                list = (values.FirstOrDefault(x => x.Contains("list=")) ?? "").Replace("list=", "");
                date = (values.FirstOrDefault(x => x.Contains("date=")) ?? "").Replace("date=", "");
                reason = (values.FirstOrDefault(x => x.Contains("reason=")) ?? "").Replace("reason=", "");
            }
            var outText = string.Empty; var color = string.Empty;
            if (!string.IsNullOrEmpty(list))
            {
                color = !string.IsNullOrEmpty(this.MinValue) ? this.MinValue.Split(';').Length >= Convert.ToInt16(list) ? this.MinValue.Split(';')[Convert.ToInt16(list) - 1] : "" : "";
                outText = helper.Resource("Core, RiskIndex") + ": <span style=\"color: " + color + "\">" + GetList()[list] + "</span>" +
                    (!string.IsNullOrEmpty(date) ? ", "+ helper.Resource("Core, DateToExpire") + ": " + date : string.Empty)
                    + (!string.IsNullOrEmpty(reason) ? ",<p style=\"padding:0px; white-space: pre-wrap\">"+ helper.Resource("Core, MotiveAction") + ": " + reason + "</p>" : string.Empty);       
            }          

            return new MvcHtmlString(outText);
        }
        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            return value;
        }
        public virtual Dictionary<string, string> GetList()
        {
            return new Dictionary<string, string>() { { "", "" }, { "1", HttpContext.Current.Resource("Core, PublicInfo") }, { "2", HttpContext.Current.Resource("Core, ConfidentialInfo") }, { "3", HttpContext.Current.Resource("Core, ClassifiedInfo") } };
        }

    }

    public class InfoRiskAssessmentFieldMap : SubclassMap<InfoRiskAssessmentField>
    {
        public InfoRiskAssessmentFieldMap()
        {
            DiscriminatorValue("InfoRiskAssessment");
        }
    }
}
