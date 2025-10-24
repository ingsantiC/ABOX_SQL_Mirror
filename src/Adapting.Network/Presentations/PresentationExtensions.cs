namespace Adapting.Network.Presentations
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Common.Messaging;
    using Core.Banners;
    using Core.Contents;
    using Core.Forms;
    using Core.Membership;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Helpers;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;
    using Microsoft.Web.Mvc;
    using Web.Helpers;

    public static class PresentationExtensions
    {
        public static bool IsContentPresententationKeywordInTemplate(string keyword, string tamplatePath)
        {
            string templateText;

            try
            {
                using (var streamReader = new StreamReader(tamplatePath, Encoding.Default))
                {
                    templateText = streamReader.ReadToEnd();
                }
            }
            catch (FileNotFoundException)
            {
                // Si no se ha encontrado la plantilla
                return false;
            }

            return templateText.Contains(keyword);
        }


        public static string MetadataPresentation(HtmlHelper helper, Controller controller, StaticContent content)
        {
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            var divBuider = new TagBuilder("div");
            divBuider.AddCssClass("presentationMetadata");

            divBuider.InnerHtml = string.Format("<h2>{0}</h2>", controller.Resource("Core, Metadatas"));

            foreach (var schema in content.Schemas.Where(schema => customFieldService.HasSchemaVisibleFields(schema, false)).OrderBy(x => x.Position))
            {
                divBuider.InnerHtml += SchemaPresentation(helper, content, schema);
            }


            return divBuider.ToString(TagRenderMode.Normal);
        }


        public static string SchemaPresentation(HtmlHelper helper, StaticContent content, Schema schema)
        {
            if (schema == null)
            {
                throw new ArgumentNullException(nameof(schema), @"Es obligatorio pasar el esquema para poder generar el HTML");
            }

            var ulBuilder = new TagBuilder("ul");

            ulBuilder.AddCssClass("presentationSchema");
            ulBuilder.SetInnerText(schema.Name.SingleString);

            foreach (var field in schema.Fields)
            {
                var liBuilder = new TagBuilder("li");

                liBuilder.AddCssClass("presentationField");

                liBuilder.InnerHtml = FieldPresentation(helper, content, field);

                ulBuilder.InnerHtml += liBuilder.ToString(TagRenderMode.Normal);
            }

            return ulBuilder.ToString(TagRenderMode.Normal);
        }


        public static string FieldPresentation(HtmlHelper helper, StaticContent content, Field field)
        {
            var fieldValue = content.GetFieldValue(field.Code);
            var value = field.ViewValue(helper, fieldValue.Value, content);

            if (!string.IsNullOrEmpty(value.ToHtmlString()))
            {
                foreach (var role in field.ViewRoles)
                {
                    var r = role as Role;

                    if (r != null && r.IsCurrentUserInRole())
                    {
                        return string.Format("<span class='presentationField'>{0}: {1}</span>", field.Name.SingleString, value);
                    }
                }
            }

            return string.Empty;
        }

        public static string FieldNamePresentation(HtmlHelper helper, StaticContent content, Field field)
        {
            foreach (var role in field.ViewRoles)
            {
                var r = role as Role;
                if (r != null && r.IsCurrentUserInRole())
                {
                    return string.Format("<span class='presentationFieldName'>{0}</span>", field.Name.SingleString);
                }
            }

            return string.Empty;
        }

        public static string FieldValuePresentation(HtmlHelper helper, StaticContent content, Field field)
        {
            var fieldValue = content.GetFieldValue(field.Code);
            var value = field.ViewValue(helper, fieldValue.Value,content);

            if (!string.IsNullOrEmpty(value.ToHtmlString()))
            {
                foreach (var role in field.ViewRoles)
                {
                    var r = role as Role;
                    if (r != null && r.IsCurrentUserInRole())
                    {
                        return string.Format("<span class='presentationField'>{0}</span>", value);
                    }
                }
            }

            return string.Empty;
        }

        public static string BannerPresentation(HtmlHelper helper, Banner banner)
        {
            var random = new Random();

            var file = banner.Files.ElementAt(random.Next(0, banner.Files.Count));

            var sbbanner = new StringBuilder();


            if (file != null)
            {
                var sb = new StringBuilder();

                //Titulo

                var target = file.NewWindow ? "rel=\"external\"" : string.Empty;

                sb.AppendFormat("<div class=\"bannerTitle\"><a href=\"{1}\" title=\"{0}\" {2} >{0}</a></div>", file.Title.SingleString, file.Link, target);

                if (file.DownloadFile != null)
                {
                    //Fichero relacionado

                    sb.Append("<div class=\"bannerImage\">");

                    if (file.DownloadFile.FileType == DownloadsType.Image)
                    {

                        sb.AppendFormat("<a href=\"{0}\" {2} >{1}</a>", file.Link,
                                        helper.ShowImage(file.DownloadFile.Id, file.DownloadFile.RepositoryName,
                                                         file.Title.SingleString, Guid.Empty, string.Empty).ToHtmlString(), target);

                    }

                    if (file.DownloadFile.FileType == DownloadsType.Flash)
                    {

                        sb.AppendFormat("<a href=\"{0}\" {2} >{1}</a>", file.Link, helper.ShowFlash(file.DownloadFile.Id, file.DownloadFile.RepositoryName,
                                                   file.DownloadFile.Alt.SingleString, string.Empty), target);

                    }

                    if (file.DownloadFile.FileType == DownloadsType.File)
                    {
                        sb.AppendFormat(helper.FileImageActionLink(file.DownloadFile, "GetFile", "File", new { area = "Network", id = file.DownloadFile.Id, repository = file.DownloadFile.RepositoryName }, false).ToHtmlString());
                    }

                    sb.Append("</div>");
                }

                if (!string.IsNullOrEmpty(file.Description.SingleString))
                {
                    sb.AppendFormat("<div class=\"bannerBody\"><a href=\"{1}\" {2} >{0}</a></div>",
                                    file.Description.SingleString, file.Link, target);

                }

                sbbanner.AppendFormat("<div id=\"banner-{0}\" class=\"banner\">{1}</div>", banner.Id, sb);

                return sbbanner.ToString();
            }

            return string.Empty;
        }

        public static string FormPresentation(HtmlHelper helper, Form form)
        {
            return FormPresentation(helper, form, true);
        }

        public static string FormPresentation(HtmlHelper helper, Form form,bool includeScripts)
        {
            var sb = new StringBuilder();
            
            sb.AppendFormat("<form name='form' id='form' method='post' enctype='multipart/form-data' action='{0}/Core/Forms/Send/{1}'>",BaseUrlHelper.GetBaseUrl(helper.ViewContext.HttpContext),form.Id);
            sb.Append("<div id=\"renderForm\">");
            sb.Append("<table class='grid'>");

            sb.Append(helper.Hidden("id", form.Id));
            sb.Append(helper.Hidden("hasValues", true));
            foreach (var formField in form.FormFields.OrderBy(x => x.Position))
            {
                sb.Append("<tr>");
                sb.Append("<td class='tcolumna1'>");
                sb.Append(formField.Name.SingleString);

                if (formField.Compulsory)
                {
                    sb.Append("*");
                }

                if (formField.Type == TemplateFieldType.Image)
                {
                    sb.Append(helper.HelpTooltip(HttpUtility.HtmlDecode(helper.Resource("Messages, ImageFormField")), 0,
                                                 false, "help_field" + form.FormFields.IndexOf(formField),
                                                 HttpUtility.HtmlDecode(helper.Resource("Messages, ImageFormField"))));
                }
                sb.Append("</td>");
                sb.Append("<td class='tcolumna2'>");

                sb.Append(helper.ViewFormFieldsValues(formField, formField.Code, null));

                sb.Append(helper.ValidationMessage(formField.Code));

                if (!string.IsNullOrEmpty(formField.Description.SingleString))
                {
                    sb.Append(helper.HelpTooltip(HttpUtility.HtmlDecode(formField.Description.SingleString), 0, false,
                                               "help_group_" + form.FormFields.IndexOf(formField),
                                               HttpUtility.HtmlDecode(formField.Description.SingleString)));
                }
                sb.Append("</td>");
                sb.Append("</tr>");
            }

            sb.Append("</table>");

            sb.Append("</br>");

            sb.Append(helper.Button("saveCloseButton", helper.Resource("Core, Send"), HtmlButtonType.Button,
                                    "javascript:SendForm();"));

            sb.Append("</div>");

            sb.Append("</form>");           
            
            return sb.ToString();
        }
    }
}
