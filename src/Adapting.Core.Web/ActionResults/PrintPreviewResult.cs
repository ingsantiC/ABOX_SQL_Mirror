using System;

namespace Adapting.Core.Web.ActionResults
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Web;
    using System.Web.Mvc;
    using Common.Culture;
    using Extensions;
    using Helpers;
    using Models;

    public class PrintPreviewResult : BaseResult
    {
        private readonly string title;
        private readonly IDictionary<string, string> propertyNames;        

        public PrintPreviewResult(IEnumerable items, string title, IDictionary<string, string> propertyNames)
        {
            this.propertyNames = propertyNames;
            this.Items = items;
            this.title = title;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            var html = this.BuildHtml(context.HttpContext);

            HttpResponseBase response = context.HttpContext.Response;

            response.ContentType = ListFormat.Print;

            response.Write(html);
        }

        internal string BuildHtml(HttpContextBase httpContextBase)
        {
            var sb = new StringBuilder();

            sb.Append("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\" >");
            sb.Append("<head><title>" + this.title + " :: abox</title>");
            sb.AppendFormat("<link rel=\"shortcut icon\" href=\"{0}\" />", httpContextBase.Theming().Image("favicon.ico"));
            sb.Append(httpContextBase.Theming().ThemeCSS());

            var logoPath = httpContextBase.Theming().Image("elogo_ima_es.png");

            sb.AppendFormat("<body><div id=\"envoltorio\"><div id=\"encabezado\"><div id=\"Econtenido\"><div id=\"Elogo\"><img src=\"{0}\" alt=\"Abox\"></div></div></div><div id=\"cuerpo\"><div id=\"Ccontenido\">", logoPath);

            sb.AppendFormat("<div id=\"Cencabezadocontenido\"><h1>{0}</h1></div>", this.title);

            sb.Append("<div id=\"Ccontenidocontenido2columnas\">");
            
            sb.Append("<div id=\"Ctextocontenido\">");

            sb.Append("<table class=\"grid\"><thead><tr>");

            foreach (var prop in this.propertyNames)
            {
                sb.Append("<th>" + prop.Value + "</th>");
            }

            sb.Append("</tr></thead>");

            var cont = 0;
            foreach(var item in this.Items)
            {
                cont++;

                var styleClass = cont%2 == 0 ? "gridrow" : "gridrow_alternate";
                         
                sb.Append("<tr class=\"" + styleClass + "\">");

                var itemProperties = (from p in ExtractProperties()
                                      where this.propertyNames.ContainsKey(p.Name)
                                      select p).ToList();

                foreach (var propertyName in this.propertyNames)
                {
                    var name = propertyName;

                    var prop = (from p in itemProperties
                                where p.Name == name.Key
                                select p).ToList()[0];

                    if (prop.PropertyType.Name == "IList`1")
                    {
                        var objValues = (IList) prop.GetValue(item, null);

                        var listValues = string.Empty;

                        CultureString cultureValue;
                        foreach (var element in objValues)
                        {
                            cultureValue = element as CultureString;
                            listValues += cultureValue != null ? HttpUtility.HtmlDecode(cultureValue.SingleString) + "," : element + ",";
                        }

                        sb.Append("<td>" + listValues + "</td>");
                    }
                    else
                    {
                        var objValue = prop.GetValue(item, null);

                        var cultureStringValue = objValue as CultureString;

                        var value = string.Empty;

                        if (cultureStringValue != null)
                        {
                            value = HttpUtility.HtmlDecode(cultureStringValue.SingleString);
                        }
                        else
                        {
                            if(objValue == null)
                            {
                                value = string.Empty;
                            }
                            else
                            {
                                value = objValue.ToString();

                                if (prop.Name == "Sender" || prop.Name == "Recipient")
                                {
                                    value = Regex.Replace(value, @"[<>]+", "");
                                }

                                DateTime dt;
                                if(DateTime.TryParse(value, out dt))
                                {
                                    value = dt.ToLocalTime().ToString();
                                }
                            }
                        }
                        
                        sb.Append("<td>" + value + "</td>");                                                                                
                    }
                }

                sb.Append("</tr>");
            }

            sb.Append("</table>");

            sb.Append("</div>"); // Ctextocontenido

            sb.Append("</div>"); // Ccontenidocontenido2columnas

            sb.Append("</div></div></div></body></html>");

            return sb.ToString();
        }
    }
}