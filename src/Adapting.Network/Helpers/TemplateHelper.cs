namespace Adapting.Network.Helpers
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Threading;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Core.Contents;
    using Core.Template;
    using Core.Web.Extensions;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Models.Template;

    public static class TemplateHelper
    {
        public static MvcHtmlString TemplateFiles(this HtmlHelper helper, UrlHelper urlHelper, TemplateFormViewModel model, bool editMode)
        {
            var sb = new StringBuilder();

            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            foreach (var culture in model.Cultures)
            {
                var cultureInfo = new CultureInfo(culture);

                sb.Append("<tr>");
                sb.Append("<td class=\"tcolumna1\">");
                sb.AppendFormat("{0} {1}{2}:", helper.Resource("Document, Template"), cultureInfo.DisplayName, (GlobalSettings.Current.AvailableCultures[0]== culture && editMode)? "*" : string.Empty);
                sb.Append("</td>");

                sb.Append("<td class=\"tcolumna2\">");

                var templateFile = model.Item.TemplateFiles.Where(x => x.Language == culture).FirstOrDefault();

                if (templateFile != null)
                {
                    var templateName = string.Format("{0}{1}",
                                                     repositoryService.GetRepository(NetworkModule.TemplateRepository).
                                                         RootPath, templateFile.Path);

                    var fileExist = System.IO.File.Exists(templateName);

                    if (fileExist)
                    {
                        sb.AppendFormat("<span id=\"file_{0}\">",culture);
                        sb.Append(helper.FileImageActionLink(templateFile, "GetFile", "File",
                                                             new
                                                                 {
                                                                     id = templateFile.Id,
                                                                     repository = NetworkModule.TemplateRepository,
                                                                     area = "Network"
                                                                 }));
                        sb.Append("&nbsp;");
                        sb.Append(helper.ActionLink(templateFile.Name, "GetFile", "File",
                                                    new
                                                        {
                                                            id = templateFile.Id,
                                                            repository = NetworkModule.TemplateRepository,
                                                            area = "Network"
                                                        }, new {}));

                        if (editMode)
                        {
                            if (culture != GlobalSettings.Current.AvailableCultures[0])
                            {
                                sb.AppendFormat(
                                    "&nbsp; (<a href=\"{0}\" onclick=\"$.post(this.href); $('#file_{1}').remove(); return false;  \">",
                                    urlHelper.Action("DeleteTemplateFile", "Templates",
                                                     new {templateId = model.Item.Id, language = culture}), culture);
                                sb.Append(helper.Resource("Core, Delete"));
                                sb.Append("</a>)");
                            }

                            var index = model.Item.TemplateFiles.IndexOf(templateFile);

                            sb.AppendFormat("&nbsp;(<a href=\"#\" onclick=\"GetTemplateContent('{0}','{1}','{2}', '{4}')\">{3}</a>)", model.Item.Id, index, templateFile.Language, helper.Resource("Core, OnLineEdit"), helper.Resource("Core, LanguageEdit", cultureInfo.DisplayName));
                            sb.Append("<br />");
                        }

                        sb.Append("<br /></span>");
                    }
                }

                if (editMode)
                {
                    sb.AppendFormat("<input type=\"file\" id=\"templateFile_{0}\" name=\"templateFile_{0}\" value={1}/>",
                                    culture, templateFile == null ? string.Empty : templateFile.Path);
                    sb.Append(helper.ValidationMessage(string.Format("templateFile_{0}",culture)));
                }
                sb.Append("</td>");
                    sb.Append("</tr>");
            }

                return new MvcHtmlString(sb.ToString());
        }

        public static string GetTemplateFileExtension(IList<File> files)
        {
            if (files == null || files.Count == 0) return string.Empty;

            string extension = string.Empty;
            
            string currentCultureName = Thread.CurrentThread.CurrentCulture.Name;
            IEnumerable<File> currentCultureFiles = files.Where(x => x.Language == currentCultureName);

            if(currentCultureFiles.Count() > 0)
            {
                var name = currentCultureFiles.First().Name;
                extension = name.Split('.')[1];
            }

            return extension;
        }

        public static SelectList GetDocumentTypeTemplates(IList<Template> templates)
        {
            List<SelectListItem> tmpList = new List<SelectListItem>();

            foreach (var template in templates)
            {
                SelectListItem selectListItem = new SelectListItem();
                selectListItem.Value = template.Id.ToString();
                selectListItem.Text = string.Format("{0} ({1})", template.Name, GetTemplateFileExtension(template.TemplateFiles));
                
                tmpList.Add(selectListItem);
            }

            SelectList formTemplates = new SelectList(tmpList, "Value", "Text");
            return formTemplates;
        }
    }
}
