namespace Adapting.AboxReport.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Web;
    using System.Web.Mvc;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Helpers;
    using Network.Web.Helpers;
    using Document.Domain;
    using Domain;
    using Microsoft.Practices.ServiceLocation;

    public static class AboxReportUtil
    {
        public static List<Organization> Organizations { get; set; }

        public static List<StaticContentWorkflowLogs> StaticContentWorkflowLogs { get; set; }

        public static int StatesAmount { get; set; }

        public static List<string> StateCodes { get; set; }

        public static IUserService _userService;

        public static string GetRealCode(string column)
        {
            if (column.ToLower() == "aboxreportcontentbasicdata.name")
            {
                column = "Name";
            } else if (column.ToLower() == "aboxreportbasicdata.title" || column.ToLower() == "aboxreportcasefolderbasicdata.title" || column.ToLower() == "aboxreportfolderbasicdata.title" || column.ToLower() == "aboxreportcontentbasicdata.title")
            {
                column = "Title";
            }
            else if (column.ToLower() == "aboxreportbasicdata.code" || column.ToLower() == "aboxreportcasefolderbasicdata.code" || column.ToLower() == "aboxreportfolderbasicdata.code" || column.ToLower() == "aboxreportcontentbasicdata.code")
            {
                column = "Code";
            }
            else if (column.ToLower() == "aboxreportbasicdata.entitytype" || column.ToLower() == "aboxreportcasefolderbasicdata.entitytype" || column.ToLower() == "aboxreportfolderbasicdata.entitytype" || column.ToLower() == "aboxreportcontentbasicdata.entitytype")
            {
                column = "EntityType";
            }
            else if (column.ToLower() == "aboxreportbasicdata.author" || column.ToLower() == "aboxreportcasefolderbasicdata.author" || column.ToLower() == "aboxreportfolderbasicdata.author" || column.ToLower() == "aboxreportcontentbasicdata.author")
            {
                column = "Author";
            }
            else if (column.ToLower() == "aboxreportbasicdata.datecreated" || column.ToLower() == "aboxreportcasefolderbasicdata.datecreated" || column.ToLower() == "aboxreportfolderbasicdata.datecreated" || column.ToLower() == "aboxreportcontentbasicdata.datecreated")
            {
                column = "DateCreated";
            }
            else if (column.ToLower() == "aboxreportbasicdata.datemodified" || column.ToLower() == "aboxreportcasefolderbasicdata.datemodified" || column.ToLower() == "aboxreportfolderbasicdata.datemodified" || column.ToLower() == "aboxreportcontentbasicdata.datemodified")
            {
                column = "DateModified";
            }
            else if (column.ToLower() == "aboxreportbasicdata.folder" || column.ToLower() == "aboxreportcasefolderbasicdata.folder" || column.ToLower() == "aboxreportfolderbasicdata.folder" || column.ToLower() == "aboxreportcontentbasicdata.folder")
            {
                column = "Folder";
            }
            else if (column.ToLower() == "aboxreportbasicdata.workflowstate" || column.ToLower() == "aboxreportcasefolderbasicdata.workflowstate" || column.ToLower() == "aboxreportfolderbasicdata.workflowstate" || column.ToLower() == "aboxreportcontentbasicdata.workflowstate")
            {
                column = "WorkflowState";
            }
            else if (column.ToLower() == "aboxreportbasicdata.workflowstatedate" || column.ToLower() == "aboxreportcasefolderbasicdata.workflowstatedate" || column.ToLower() == "aboxreportfolderbasicdata.workflowstatedate" || column.ToLower() == "aboxreportcontentbasicdata.workflowstatedate")
            {
                column = "WorkflowStateDate";
            }
            else if (column.ToLower() == "aboxreportbasicdata.historystates" || column.ToLower() == "aboxreportcasefolderbasicdata.historystates" || column.ToLower() == "aboxreportfolderbasicdata.historystates" || column.ToLower() == "aboxreportcontentbasicdata.historystates")
            {
                column = "HistoryStates";
            }
            else if (column.ToLower() == "aboxreportbasicdata.casefolder" || column.ToLower() == "aboxreportcasefolderbasicdata.casefolder" || column.ToLower() == "aboxreportfolderbasicdata.casefolder" || column.ToLower() == "aboxreportcontentbasicdata.casefolder")
            {
                column = "CaseFolder";
            }
            else if (column.ToLower() == "aboxreportbasicdata.foldercode" || column.ToLower() == "aboxreportcasefolderbasicdata.foldercode" || column.ToLower() == "aboxreportfolderbasicdata.foldercode" || column.ToLower() == "aboxreportcontentbasicdata.foldercode")
            {
                column = "FolderCode";
            }
            else if (column.ToLower() == "aboxreportbasicdata.casefoldercode" || column.ToLower() == "aboxreportcasefolderbasicdata.casefoldercode" || column.ToLower() == "aboxreportfolderbasicdata.casefoldercode" || column.ToLower() == "aboxreportcontentbasicdata.casefoldercode")
            {
                column = "CaseFolderCode";
            }
            else if(column.ToLower() == "aboxreportbasicdata.levelrisk" || column.ToLower() == "aboxreportcasefolderbasicdata.levelrisk" || column.ToLower() == "aboxreportfolderbasicdata.levelrisk" || column.ToLower()== "aboxreportcontentbasicdata.levelrisk") 
            {
                column = "LevelRisk";
            }
            else{
                if (column.ToLower().StartsWith("aboxreportbasicdata.") ||
                     column.ToLower().StartsWith("aboxreportcasefolderbasicdata.") ||
                     column.ToLower().StartsWith("aboxreportfolderbasicdata.") ||
                     column.ToLower().StartsWith("aboxreportcontentbasicdata."))
                {
                    column = column.Split('.')[1];
                }
            }

            return column;
        }

        public static string GetFormatedValue(string key, string value)
        {
            if (key == "AboxReportBasicData.TimeInLastState" || 
                key == "AboxReportCaseFolderBasicData.TimeInLastState" ||
                key == "AboxReportContentBasicData.TimeInLastState" || 
                key == "HistoryStates" || 
                key == "Workflow" ||
                key == "TimeInLastState" ||
                (StateCodes != null && StateCodes.Any(x => x == key)))
            {
                DateTime dt;
                if (DateTime.TryParse(value, out dt))
                {
                    var timeSpan = new TimeSpan(dt.Ticks);
                    string format = string.Format("{0} dias {1}", timeSpan.Days,
                                                  string.Format("{0:D2}:{1:D2}:{2:D2}", timeSpan.Hours, timeSpan.Minutes,
                                                                timeSpan.Seconds));
                    return format;
                }
            }

            if(key == "WorkflowState")
            {
                return GetTranslateTag("Workflow", value);
            }

            return value;
        }

        public static string GetFormatedValueForCsv(string key, string value)
        {
            if (key == "AboxReportBasicData.TimeInLastState" || 
                key == "AboxReportCaseFolderBasicData.TimeInLastState" ||
                key == "AboxReportContentBasicData.TimeInLastState" || 
                key == "TimeInLastState" ||
                key == "HistoryStates" ||
                (StateCodes != null && StateCodes.Any(x => x == key)))
            {
                DateTime dt;
                if (DateTime.TryParse(value, out dt))
                {
                    var timeSpan = new TimeSpan(dt.Ticks);
                    var hours = timeSpan.TotalHours;
                    return hours.ToString();
                }
            }

            if (key == "WorkflowState")
            {
                return GetTranslateTag("Workflow", value);
            }

            return value;
        }

        public static string GetTranslateTag(string resouceName, string value)
        {
            object result = HttpContext.GetGlobalResourceObject(resouceName, value, CultureInfo.CurrentCulture);

            if(result != null)
            {
                return result.ToString();
            }
            return value;
        }

        public static string ScapeHtmlTagsPdf(string value)
        {
            if (string.IsNullOrEmpty(value)) return value;

            if (value.Contains("<p>"))
            {
                value = value.Replace("<p>", string.Empty);
            }

            if (value.Contains("</p>"))
            {
                value = value.Replace("</p>", "\n\n");
            }

            if (value.Contains("<br>") || value.Contains("<br/>") || value.Contains("</br>"))
            {
                value = value.Replace("<br>", "\n");
                value = value.Replace("<br/>", "\n");
                value = value.Replace("</br>", "\n");
            }
            const string HTML_TAG_PATTERN = "<.*?>";

            value = Regex.Replace(value, HTML_TAG_PATTERN, string.Empty);

            return value;
        }

        public static string ScapeHtmlTagsCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return value;

            if (value.Contains("<p>"))
            {
                value = value.Replace("<p>", string.Empty);
            }

            if (value.Contains("</p>"))
            {
                value = value.Replace("</p>", "\n\n");
            }

            if (value.Contains("<br>") || value.Contains("<br/>") || value.Contains("</br>"))
            {
                value = value.Replace("<br>", "\n");
                value = value.Replace("<br/>", "\n");
                value = value.Replace("</br>", "\n");
            }
            const string HTML_TAG_PATTERN = "<.*?>";

            value = Regex.Replace(value, HTML_TAG_PATTERN, string.Empty);

            if (value.Contains("\""))
            {
                value = value.Replace("\"", "\"\"");
            }

            return string.Format("\"{0}\"", value);
        }

        public static WorkflowInfo GetWorkflowInfo(string source)
        {
            var groupId = source.Split('¬')[0];
            var compositeGroupName = source.Split('¬')[1];
            var indexOf = compositeGroupName.IndexOf("♫");
            var groupName = compositeGroupName.Substring(indexOf + 2, compositeGroupName.Length - (indexOf + 2));

            var workflowName = compositeGroupName.Substring(0, indexOf - 1);

            var workflowInfo = new WorkflowInfo {Id = groupId, GroupName = groupName, WorkflowName = workflowName};

            return workflowInfo;
        }

        public static List<AboxReportTypeField> GetAboxReportTypeFieldsWithOutHistoryStates(AboxReport aboxReport)
        {
            List<AboxReportTypeField> reportTypeFields = new List<AboxReportTypeField>();
            foreach (AboxReportTypeField aboxReportTypeField in aboxReport.AboxReportType.AboxReportTypeFields)
            {
                if (aboxReportTypeField.Field.Code.ToLower() != "aboxreportbasicdata.historystates" && aboxReportTypeField.Field.Code.ToLower() != "aboxreportcasefolderbasicdata.historystates")
                {
                    reportTypeFields.Add(aboxReportTypeField);
                }
            }
            return reportTypeFields;
        }

        public static Dictionary<string, string> GetColumnsWithOutHistoryStates(AboxReport aboxReport)
        {
            Dictionary<string, string> columns = new Dictionary<string, string>();

            foreach (var column in aboxReport.Columns)
            {
                if (column.Key != "HistoryStates")
                {
                    columns.Add(column.Key, column.Value);
                }
            }

            return columns;
        }
        
        // Numero de contenidos totales y fechas extremas al generar informe
        public static void SetContentsAmountAndDates(IReportCommon reportCommon, IEnumerable<StaticContent> staticContents)
        {
            reportCommon.ContentAmount = staticContents.Count();
            reportCommon.MinDate = staticContents.Min(x => x.DateCreated).ToLocalTime();
            reportCommon.MaxDate = staticContents.Max(x => x.DateCreated).ToLocalTime();
        }

        // Numero de contenidos totales y fechas extremas para los grupos de informes
        public static void SetPreviewContentAmountAndDatesForObjs(IReportCommon reportCommon, IEnumerable<ObjectWithProperties> objs)
        {
            reportCommon.ContentAmount = objs.Count();
            reportCommon.MinDate = objs.Min(x => x.DateCreated).ToLocalTime();
            reportCommon.MaxDate = objs.Max(x => x.DateCreated).ToLocalTime();
        }

        public static void SetContentAmountAndDates(AboxReport aboxReport, IEnumerable<ObjectWithProperties> objectWithProperties)
        {
            if (aboxReport.Groups == null)
            {
                SetContentAmountAndDatesForObjs(aboxReport, objectWithProperties);
            }
            else
            {
                SetContentAmountAndDatesForGroup(aboxReport);
            }
        }

        public static void SetContentAmountAndDatesForObjs(IReportCommon reportCommon, IEnumerable<ObjectWithProperties> objs)
        {
            if (!objs.Any()) return;

            var exportables = objs.Where(x => x.Exportable);

            if (!exportables.Any()) return;

            reportCommon.ContentAmount = exportables.Count();
            reportCommon.MinDate = exportables.Min(x => x.DateCreated).ToLocalTime();
            reportCommon.MaxDate = exportables.Max(x => x.DateCreated).ToLocalTime();
        }

        public static void SetContentAmountAndDatesForGroup(AboxReport aboxReport)
        {
            if (aboxReport.GroupsList == null || !aboxReport.GroupsList.Any()) return;

            var objs = aboxReport.GroupsList.SelectMany(g => g.Elements);

            if (!objs.Any()) return;

            var exportables = objs.Where(x => x.Exportable);

            var exportablesDistinc = exportables.Distinct(new ObjectWithPropertiesComparer());

            if (!exportablesDistinc.Any()) return;

            aboxReport.ContentAmount = exportablesDistinc.Count();
            aboxReport.MinDate = exportablesDistinc.Min(x => x.DateCreated).ToLocalTime();
            aboxReport.MaxDate = exportablesDistinc.Max(x => x.DateCreated).ToLocalTime();
        }

        public static IEnumerable<Organization> GetOrganizations(IEnumerable<AboxReportTypeField> aboxReportTypeFields, IEnumerable<ObjectWithProperties> objectWithProperties)
        {
            return Organizations;
        }

        public static List<OrganizationType> GetOrganizationTypes(IEnumerable<AboxReportTypeField> aboxReportTypeFields)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var organizationTypes = new List<OrganizationType>();

            foreach (var aboxReportTypeField in aboxReportTypeFields)
            {
                var field = aboxReportTypeField.Field;

                if (field.Type.ToLower().Contains("organizationdatabaselink"))
                {
                    var orgTypeCode = field.MinValue;

                    if (!organizationTypes.Any(x => x.Code == orgTypeCode))
                    {
                        var orgType = userService.GetOrganizationType(orgTypeCode);
                        organizationTypes.Add(orgType);
                    }
                }
            }

            return organizationTypes;
        }

        public static Dictionary<string, string> RemoveHiddenColumns(Dictionary<string, string> columns, List<AboxReportTypeField> reportTypeFields)
        {
            foreach (var r in reportTypeFields.Where(x => x.Hidden))
            {
                columns.Remove(GetRealCode(r.Field.Code));
            }

            return columns;
        }

        public static string GetDownloadZipLink(CaseFolder caseFolder)
        {
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);
            var link = urlhelper.Action("CreateAnnexesZip", "CaseFolders", new { Id = caseFolder.Code, area = "Document", filter = "true" });
            return string.Format("<a href=\"{0}\" moredetails=\"Document/Documents/GetMinFolderInfo\"><img id=\"{3}\" title=\"{1}\" src=\"{2}\" alt=\"{1}\"></a>", link, "Descargar Zip", urlhelper.Content("~/Content/Images/zip.png"), caseFolder.Id);

        }

        public static string GetDownloadZipLink(string value)
        {
            if (value.IsNullOrEmpty()) return string.Empty;

            var iniId = value.IndexOf("id=\"") + 4;
            var id = value.Substring(iniId, 36);
            return string.Format("{0}{1}/{2}", BaseUrlHelper.GetBaseUrl(HttpContext.Current), "Document/CaseFolders/CreateAnnexesZip", id); 
        }
    }
}