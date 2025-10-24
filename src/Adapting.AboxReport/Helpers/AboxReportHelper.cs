namespace Adapting.AboxReport.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using System.Web.Routing;
    using Core.Membership;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Microsoft.Web.Mvc;
    using Network.Web.Helpers;
    using Utils;
    using Document.Helpers;
    using Core.Contents;
    using Core.Web.Extensions;
    using Core.Web.Helpers;

    public static class AboxReportHelper
    {
        public static Dictionary<string, List<CurrentReport>> ReportUsersMap;

        public static MvcHtmlString PreviewImageLink(this HtmlHelper helper, string url, AboxReport aboxReport)
        {
            var dic = new RouteValueDictionary();
            dic.Add("Id", aboxReport.Id.ToString());
            return ImageActionLink(helper, url, aboxReport.Name, "ReportPreview", "AboxReports", dic);
        }

        public static MvcHtmlString ImageActionLink(HtmlHelper helper, string imageRelativeUrl, string linkText, string actionName, string controllerName, RouteValueDictionary values)
        {
            string url = helper.ActionLink("[replaceMe]", actionName, controllerName, values, null).ToString();
            url = url.Replace("[replaceMe]", helper.Image(imageRelativeUrl, linkText).ToString());
            return MvcHtmlString.Create(url);
        }

        private static StringBuilder GetHtmlButtons(HtmlHelper helper, bool isFirst, bool isLast, string id)
        {
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            var sb = new StringBuilder();

            if (!isFirst)
            {
                // TOP
                sb.Append(helper.Image("~/Content/Images/bullet_arrow_top.png", "Move top",
                                       new { onclick = "metadataUtils.moveField('" + urlhelper.Action("MoveFieldTop", "AboxReportTypes") + "', '" + id + "')", Class = "icon16x16 button" }));

                // UP
                sb.Append(helper.Image("~/Content/Images/bullet_arrow_up.png", "Move up",
                                       new { onclick = "metadataUtils.moveField('" + urlhelper.Action("MoveFieldUp", "AboxReportTypes") + "', '" + id + "')", Class = "icon16x16 button" }));
            }
            else
            {
                sb.Append("<span class=\"icon16x16\"></span><span class=\"icon16x16\"></span>");
            }

            sb.Append(helper.Image("~/Content/Images/draggable.png", "", new { Class = "icon16x16" }));

            if (!isLast)
            {
                // DOWN
                sb.Append(helper.Image("~/Content/Images/bullet_arrow_down.png", "Move down",
                                       new { onclick = "metadataUtils.moveField('" + urlhelper.Action("MoveFieldDown", "AboxReportTypes") + "', '" + id + "')", Class = "icon16x16 button" }));

                // BOTTOM
                sb.Append(helper.Image("~/Content/Images/bullet_arrow_bottom.png", "Move bottom",
                                       new { onclick = "metadataUtils.moveField('" + urlhelper.Action("MoveFieldBottom", "AboxReportTypes") + "', '" + id + "')", Class = "icon16x16 button" }));
            }
            else
            {
                sb.Append("<span class=\"icon16x16\"></span><span class=\"icon16x16\"></span>");
            }
            return sb;
        }

        public static string OrderingButtons(this HtmlHelper helper, string id, AboxReportTypeField element, IEnumerable<AboxReportTypeField> elements)
        {
            if (elements.Count() == 1)
            {
                return string.Empty;
            }

            var isFirst = IsFirst(element.Position, elements);

            var isLast = IsLast(element.Position, elements);

            return GetHtmlButtons(helper, isFirst, isLast, id).ToString();
        }

        private static bool IsFirst(int position, IEnumerable<AboxReportTypeField> elements)
        {
            return position == elements.Min(x => x.Position);
        }

        private static bool IsLast(int position,IEnumerable<AboxReportTypeField> elements)
        {
            return position == elements.Max(x => x.Position);
        }

        public static MvcHtmlString DrawTypeImageByData(HtmlHelper helper, string name, string controllerName, string actionName, string area, string itemId, string suffix, string alt)
        {
            var baseId = itemId + "_" + suffix;
            var htmlResult = string.Empty;
            var contentsService = ServiceLocator.Current.GetInstance<IContentService>();
            var image = contentsService.GetFile(baseId);
            var baseUrl = BaseUrlHelper.GetBaseUrl(helper.ViewContext.HttpContext);
            
            if (itemId != Guid.Empty.ToString() && image != null && ImageHelper.ExistsImage(FileRepository.ImageTypeRepository, image.Id))
            {
                //height=\"60\" width=\"60\"
                htmlResult += ImageHelper.GetHtmlImage(baseUrl, FileRepository.ImageTypeRepository, image, alt, "class=\"" + baseId + "\"  ");

                htmlResult += DocumentExtensions.ImageDeleteLink(helper, baseId, FileRepository.ImageTypeRepository, controllerName,
                                              actionName, itemId, " " + helper.Resource("Core, Delete"),
                                              area);
            }

            htmlResult += "<input type=\"file\" id=\"" + name + "\" name=\"" + name + "\" />";
            return MvcHtmlString.Create(htmlResult);
        }

        public static MvcHtmlString ShowReportLogo(HtmlHelper helper, string name, string controllerName, string area, string itemId, string suffix, string alt)
        {
            var baseId = itemId + "_" + suffix;
            var htmlResult = string.Empty;
            var contentsService = ServiceLocator.Current.GetInstance<IContentService>();
            var image = contentsService.GetFile(baseId);
            var baseUrl = BaseUrlHelper.GetBaseUrl(helper.ViewContext.HttpContext);
            
            if (itemId != Guid.Empty.ToString() && image != null && ImageHelper.ExistsImage(FileRepository.ImageTypeRepository, image.Id))
            {
                // height=\"60\" width=\"60\"
                htmlResult += ImageHelper.GetHtmlImage(baseUrl, FileRepository.ImageTypeRepository, image, alt, "class=\"" + baseId + "\"  ");
            }
            
            return MvcHtmlString.Create(htmlResult);
        }

        public static string GetValue(string key, string value)
        {
            return AboxReportUtil.GetFormatedValue(key, value);
        }

        public static string ShowLink(HtmlHelper helper, KeyValuePair<string, string> column, ObjectWithProperties obj, string controllerName)
        {
            switch (column.Key)
            {
                case "Code":
                    if (controllerName.ToLower() == "documents" || controllerName.ToLower() == "folders" || controllerName.ToLower() == "casefolders")
                        return helper.EditViewLink(obj.Properties[column.Key], "Show", null, controllerName, new { Id = obj.Id, area = "Document" }, false);
                    if (controllerName.ToLower() == "containers" || controllerName.ToLower() == "services")
                        return helper.EditViewLink(obj.Properties[column.Key], "Show", null, controllerName, new { Id = obj.Id, area = "Archivo" }, false);
                    return obj.Properties[column.Key];

                case "FolderCode":
                    return (!string.IsNullOrEmpty(obj.Properties[column.Key]))
                        ? helper.EditViewLink(obj.Properties[column.Key], "Show", null, "Folders", new { Id = obj.Properties[column.Key], area = "Document" }, false)
                        : string.Empty;

                case "CaseFolderCode":
                    return (!string.IsNullOrEmpty(obj.Properties[column.Key]))
                        ? helper.EditViewLink(obj.Properties[column.Key], "Show", null, "CaseFolders", new { Id = obj.Properties[column.Key], area = "Document" }, false)
                        : string.Empty;

                case "RelatedDocs":
                    if ((!string.IsNullOrEmpty(obj.Properties[column.Key])))
                    {
                        var result = obj.Properties[column.Key];
                        var codes = obj.Properties[column.Key].Split(',');
                        foreach (var codeDate in codes)
                        {
                            var code = codeDate.Split('(')[0].Trim();
                            result = result.Replace(code,helper.EditViewLink(code, "Show", null, controllerName,
                                                               new {Id = code, area = "Document"}, false));
                        }
                        return result;
                    }
                    else
                    {
                        return string.Empty;
                    }

                default:
                    return string.Empty;
            }
        }

        public static MvcHtmlString GetInfoRiskLevel(HtmlHelper helper, ObjectWithProperties obj)
        {
            var htmlResult = string.Empty;
            var contentsService = ServiceLocator.Current.GetInstance<IContentService>();
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            StaticContent x = contentsService.GetContent(Guid.Parse(obj.Id));
            if (x != null)
            {
                if (!x.IsAssingPermission)
                {
                    return MvcHtmlString.Create("<span>" + helper.Resource("Core, DefaultLevelRisk") + "</span>");
                }
                var name = authorizationService.GetLevelRiskAssign(x);
                htmlResult += string.Format("<span>{0}({1})</span></br>", name, (x.IsExecutePermission) ? "Aplicado" : "Asignado");
                if (!string.IsNullOrEmpty(x.MotiveRiskInformation))
                {
                    htmlResult += string.Format("<span>{0}</span>", (x.MotiveRiskInformation.Contains('ß')) ? x.MotiveRiskInformation.Replace("ß", "\n") : x.MotiveRiskInformation);
                }
                if (!string.IsNullOrEmpty(x.ExpiryDateRiskInformation))
                {
                    htmlResult += "</br><span>" + x.ExpiryDateRiskInformation + "</span>";
                }
            }
            return MvcHtmlString.Create(htmlResult);
        }

        public static WorkflowInfo GetWorkflowInfo(string source)
        {
            return AboxReportUtil.GetWorkflowInfo(source);
        }

        public static string CheckAll()
        {
            var tag = new TagBuilder("input");

            tag.GenerateId("toggle_check");
            tag.Attributes.Add("type", "checkbox");
            tag.Attributes.Add("name", "toggle_check");
            tag.Attributes.Add("onclick", "ToggleChecksMetadata(this.checked)");

            return tag.ToString(TagRenderMode.SelfClosing);
        }

        public static string CreateCheck(string id, string value)
        {
            var tag = new TagBuilder("input");
            tag.Attributes.Add("type", "checkbox");
            tag.Attributes.Add("name", "hide_checks");
            tag.Attributes.Add("id", string.Format("aboxReportTypeFields_{0}",id));

            if (value.ToLower() == "false")
            {
                tag.Attributes.Add("value", "false");
            }
            else
            {
                tag.Attributes.Add("checked", "checked");
                tag.Attributes.Add("value", "true");
            }

            var urlHelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            tag.Attributes.Add("onclick", string.Format("showOrHide('{0}', '{1}', '{2}');", id, value, urlHelper.Action("ShowOrHide", "AboxReportTypes")));

            return tag.ToString(TagRenderMode.SelfClosing);
        }

        public static string CreateExportableCheckAll()
        {
            var tag = new TagBuilder("input");

            tag.Attributes.Add("type", "checkbox");
            tag.Attributes.Add("name", "exportable_checks");
            tag.Attributes.Add("id", "exportableAll");
            tag.Attributes.Add("value", "false");
            
            var urlHelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            tag.Attributes.Add("onclick", string.Format("changeExportableValueToAll('{0}', '{1}');", urlHelper.Action("ChangeExportableValueToAll", "AboxReports"), urlHelper.Action("ChangeExportableValue", "AboxReports")));

            return tag.ToString(TagRenderMode.SelfClosing);
        }

        public static string CreateExportableCheck(string id, string value)
        {
            var tag = new TagBuilder("input");
            
            tag.Attributes.Add("type", "checkbox");
            tag.Attributes.Add("name", "exportable_checks");
            tag.Attributes.Add("id", string.Format("exportable_{0}", id));

            if (value.ToLower() == "false")
            {
                tag.Attributes.Add("value", "false");
            }
            else
            {
                tag.Attributes.Add("checked", "checked");
                tag.Attributes.Add("value", "true");
            }

            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            tag.Attributes.Add("onclick", string.Format("changeExportableValue('{0}', '{1}', '{2}');", id, value, urlhelper.Action("ChangeExportableValue", "AboxReports")));
            
            return tag.ToString(TagRenderMode.SelfClosing);
        }

        public static string CreateExportableCheckForGroupAll(string numberOfGroup)
        {
            var tag = new TagBuilder("input");

            tag.Attributes.Add("type", "checkbox");
            tag.Attributes.Add("name", "exportable_checks");
            tag.Attributes.Add("id", string.Format(numberOfGroup + "-exportableAll"));
            tag.Attributes.Add("value", "false");

            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            tag.Attributes.Add("onclick", string.Format("changeExportableValueForGroupToAll('{0}', '{1}', '{2}');", urlhelper.Action("ChangeExportableValueForGroupToAll", "AboxReports"), urlhelper.Action("ChangeExportableValue", "AboxReports"), numberOfGroup));

            return tag.ToString(TagRenderMode.SelfClosing);
        }

        public static string CreateExportableCheckForGroup(string id, string value, string numberOfGroup)
        {
            var tag = new TagBuilder("input");

            tag.Attributes.Add("type", "checkbox");
            tag.Attributes.Add("name", "exportable_checks");
            tag.Attributes.Add("id", string.Format(numberOfGroup + "-exportable_{0}", id));

            if (value.ToLower() == "false")
            {
                tag.Attributes.Add("value", "false");
            }
            else
            {
                tag.Attributes.Add("checked", "checked");
                tag.Attributes.Add("value", "true");
            }

            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            tag.Attributes.Add("onclick", string.Format("changeExportableValueForGroup('{0}', '{1}', '{2}', '{3}');", id, value, urlhelper.Action("ChangeExportableValueForGroup", "AboxReports"), numberOfGroup));

            return tag.ToString(TagRenderMode.SelfClosing);
        }

        public static List<AboxReportTypeField> GetAboxReportTypeFieldsWithOutHistoryStates(AboxReport aboxReport)
        {
            return AboxReportUtil.GetAboxReportTypeFieldsWithOutHistoryStates(aboxReport);
        }

        public static Dictionary<string, string> GetColumnsWithOutHistoryStates(AboxReport aboxReport)
        {
            return AboxReportUtil.GetColumnsWithOutHistoryStates(aboxReport);
        }

        public static string GetRealCode(string column)
        {
            return AboxReportUtil.GetRealCode(column);
        }

        public static string CreateExportableCheckSelectAll(string amountOfGroups)
        {
            var tag = new TagBuilder("input");

            tag.Attributes.Add("type", "checkbox");
            tag.Attributes.Add("name", "exportableCheckSelectAll");
            tag.Attributes.Add("id", "exportableCheckSelectAll");
            tag.Attributes.Add("value", "false");
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            tag.Attributes.Add("onclick", string.Format("selectAll('{0}', '{1}', '{2}');", urlhelper.Action("ChangeExportableValueForGroupToAll", "AboxReports"), urlhelper.Action("ChangeExportableValueForGroup", "AboxReports"), amountOfGroups));

            return tag.ToString(TagRenderMode.SelfClosing);
        }

        public static  MvcHtmlString DropDownListSingle(string id,Dictionary<string,string> listValues,string select )
        {
            var sb = new StringBuilder();
            sb.Append(string.Format("<select id=\"{0}\" name=\"{0}\">", id));
            foreach (var values in listValues)
            {
                if (!string.IsNullOrEmpty(select) && values.Value.ToLower() == select.ToLower())
                {
                    sb.Append(string.Format("<option value=\"{0}\" selected>{1}</option>", values.Key, values.Value));
                }
                else
                {
                    sb.Append(string.Format("<option value=\"{0}\">{1}</option>", values.Key, values.Value));   
                }
            }
            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString DrawDaysWeekSelected(this HtmlHelper helper,Dictionary<int , bool> listValues)
        {
            var days = "";
            foreach (var values in listValues.OrderBy(x=> x.Key))
            {
                if (values.Value)
                {
                    switch (values.Key)
                    {
                        case 1:
                            days += helper.Resource("AboxReport, Monday")+", ";
                            break;
                        case 2:
                            days += helper.Resource("AboxReport, Tuesday") + ", ";
                            break;
                        case 3:
                            days += helper.Resource("AboxReport, Wednesday") + ", ";
                            break;
                        case 4:
                            days += helper.Resource("AboxReport, Thursday") + ", ";
                            break;
                        case 5:
                            days += helper.Resource("AboxReport, Friday") + ", ";
                            break;
                        case 6:
                            days += helper.Resource("AboxReport, Saturday") + ", ";
                            break;
                        case 7:
                            days += helper.Resource("AboxReport, Sunday") + ", ";
                            break;
                    }
                }
            }
            if (!string.IsNullOrEmpty(days))
            {
                days = days.Remove(days.Length - 2);
            }
            
            return new MvcHtmlString(days);
        }

        public static MvcHtmlString DrawDaysMonthSelected(this HtmlHelper helper, Dictionary<int, bool> listValues)
        {
            var days = "";
            foreach (var values in listValues.OrderBy(x => x.Key))
            {
                if (values.Value)
                {
                    days += values.Key + ", ";
                }
            }
            if (!string.IsNullOrEmpty(days))
            {
                if (days.Contains("31"))
                {
                    days = days.Replace("31", helper.Resource("AboxReport, LastDayMonth"));
                }
                days = days.Remove(days.Length - 2);
            }

            return new MvcHtmlString(days);
        }


        public static AboxReport GetCurrentAboxReport(string reportCode)
        {
            return GetCurrentAboxReport(reportCode, HttpContext.Current.User.Identity.Name);
        }

        public static AboxReport GetCurrentAboxReport(string reportCode, string author)
        {
            if (string.IsNullOrWhiteSpace(author) || !(HttpContext.Current.User.IsInRole(Role.SuperUser) || HttpContext.Current.User.IsInRole(Role.Partner)))
            {
                author = HttpContext.Current.User.Identity.Name;
            }
            return ReportUsersMap[author].FirstOrDefault(x => x.AboxReport.Code == reportCode).AboxReport;
        }

        public static List<ObjectWithProperties> GetCurrentReport(string reportCode)
        {
            return ReportUsersMap[HttpContext.Current.User.Identity.Name].FirstOrDefault(x => x.AboxReport.Code == reportCode).Report;
        }
    }
}