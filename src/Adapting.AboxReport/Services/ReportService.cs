using Adapting.AboxReport.Helpers;

namespace Adapting.AboxReport.Services
{
    using System.Web.Mvc;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Common.Culture;
    using Core.Contents;
    using Core.Membership;
    using Core.Metadata;
    using Core.Workflow;
    using Core.Web.Extensions;
    using Document.Domain;
    using Document.Services;
    using System.Web;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using System.Linq;
    using Utils;
    using System.Drawing;
    using System.IO;
    using iTextSharp.text.pdf;
    using Adapting.Common.Util;

    public class ReportService : IReportService
    {
        public void Initialize()
        {
            
        }

        #region Services

        public IContentService _contentService;

        private IContentService ContentService
        {
            get { return _contentService ?? ServiceLocator.Current.GetInstance<IContentService>(); }
        }

        public IUserService _userService;

        private IUserService UserService
        {
            get { return _userService ?? ServiceLocator.Current.GetInstance<IUserService>(); }
        }

        public IWorkflowService _workflowService;

        private IWorkflowService WorkflowService
        {
            get { return _workflowService ?? ServiceLocator.Current.GetInstance<IWorkflowService>(); }
        }

        public IDocumentService _DocumentService;

        private IDocumentService documentService
        {
            get { return _DocumentService ?? ServiceLocator.Current.GetInstance<IDocumentService>(); }
        }

        #endregion

        #region Obtener staticContents y padres

        private static StaticContent GetParent(StaticContent staticContent)
        {
            var parent = staticContent.Parent;
            StaticContent sc = null;
            var sw = 0;

            while (sw == 0)
            {
                // Si no tiene padre
                if (parent == null)
                {
                    sc = null;
                    break;
                }

                // Si el padre es expediente
                var caseFolder = parent as CaseFolder;
                if (caseFolder != null)
                {
                    parent = caseFolder.Parent;
                    continue;
                }

                // Si el padre es carpeta
                sc = parent as StaticContent;
                sw = 1;
            }

            return sc;
        }

        private static StaticContent GetCaseFolderParent(StaticContent staticContent)
        {
            var parent = staticContent.Parent;
            StaticContent sc = null;
            var sw = 0;

            while (sw == 0)
            {
                // Si no tiene padre
                if (parent == null)
                {
                    sc = null;
                    sw = 1;
                    continue;
                }

                // Si el padre es expediente
                var caseFolder = parent as CaseFolder;
                if (caseFolder != null)
                {
                    sc = caseFolder;
                    sw = 1;
                    continue;
                }

                // Si el padre es carpeta
                parent = parent.Parent;
            }

            return sc;
        }

        private StaticContent GetStaticContent(FieldValue fieldValue)
        {
            Guid id = Guid.Empty;

            if (fieldValue.Value.EndsWith(","))
            {
                id = Guid.Parse(fieldValue.Value.Substring(0, fieldValue.Value.Length - 1));
            }
            else
            {
                id = Guid.Parse(fieldValue.Value);
            }

            return ContentService.GetContent(id);
        }

        #endregion

        #region Listas para rendimiento, no se vuelven a consultar en la bd solo se consultan en las listas

        private List<User> Users { get; set; }

        private User GetUser(string value)
        {
            Guid id = Guid.Empty;

            if (value.EndsWith(","))
            {
                id = Guid.Parse(value.Substring(0, value.Length - 1));
            }
            else
            {
                id = Guid.Parse(value);
            }

            IEnumerable<User> users = Users.Where(x => x.Id == id);

            if (users.Count() > 0)
            {
                return users.First();
            }

            var usr = UserService.GetUser(id);
            if (usr != null)
            Users.Add(usr);

            return usr;
        }

        private List<Organization> Organizations { get; set; }

        private Organization GetOrganization(string value)
        {
            var iden = value;

            if (value.EndsWith(","))
            {
                iden = value.Substring(0, value.Length - 1);
            }

            Guid id;
            List<Organization> organizations = new List<Organization>();

            if(Guid.TryParse(iden, out id))
            {
                organizations.AddRange(Organizations.Where(o => o != null).Where(o => o.Id == id));
            }
            else
            {
                organizations.AddRange(Organizations.Where(o => o != null).Where(o => o.Code == iden));
            }

            if (organizations.Count() > 0)
            {
                return organizations.First();
            }

            Organization org;

            if(id != Guid.Empty)
            {
                org = UserService.GetOrganization(id);
            }
            else
            {
                org = UserService.GetOrganization(iden);
            }

            Organizations.Add(org);
            return org;
        }

        private List<Role> RoleRoles { get; set; }

        private Role GetRoleRole(string id)
        {
            IEnumerable<Role> roleR = RoleRoles.Where(x => x.Id.ToString() == id);

            if (roleR.Count() > 0)
            {
                return roleR.First();
            }

            var rRole = UserService.GetRole(Guid.Parse(id));
            if(rRole != null)
            RoleRoles.Add(rRole);

            return rRole;
        }

        private List<Role> OrganizationRoles { get; set; }

        private Role GetOrganizationRole(Organization organization)
        {
            IEnumerable<Role> orgR = OrganizationRoles.Where(x => x.Code == "o" + organization.Id);

            if(orgR.Count() > 0)
            {
                return orgR.First();
            }

            var orgRole = UserService.GetOrCreateHiddenRoleForOrganization(organization);
            OrganizationRoles.Add(orgRole);
            return orgRole;
        }

        private List<Role> UserRoles { get; set; }

        private Role GetUserRole(User user)
        {
            IEnumerable<Role> usrR = UserRoles.Where(x => x.Code == "u" + user.Id);

            if (usrR.Count() > 0)
            {
                return usrR.First();
            }

            var usrRole = UserService.GetOrCreateHiddenRoleForUser(user);
            UserRoles.Add(usrRole);
            return usrRole;
        }

        private List<Workflow> Workflows { get; set; }

        private Dictionary<Guid, List<StateInfo>> WorkflowStates { get; set; }

        private Workflow GetWorkflow(Guid id)
        {
            var w = Workflows.Where(x => x.Id == id);

            if (w.Any())
            {
                return w.First();
            }

            var wf = WorkflowService.GetWorkflow(id);
            Workflows.Add(wf);
            return wf;
        }
        
        private void InitializePerformanceList()
        {
            Users = new List<User>();
            Organizations = new List<Organization>();

            UserRoles = new List<Role>();
            OrganizationRoles = new List<Role>();
            RoleRoles = new List<Role>();
            Workflows = new List<Workflow>();
            WorkflowStates = new Dictionary<Guid, List<StateInfo>>();
        }

        #endregion

        private static string GenerateBarCodeImage(string code, string id)
        {
            string imageName = "barcode_" + id + ".gif";;
            
            Barcode128 code128 = new Barcode128();
            code128.CodeType = Barcode.CODE128;
            code128.BarHeight = 20;

            code128.ChecksumText = true;
            code128.GenerateChecksum = true;
            code128.StartStopText = false;

            code128.Code = code;

            var bitmapWidth = 15 * code.Length;
            Bitmap bmpimg = new Bitmap(bitmapWidth, 30); 

            Graphics bmpgraphics = Graphics.FromImage(bmpimg);
            bmpgraphics.Clear(System.Drawing.Color.White);
            bmpgraphics.DrawImage(code128.CreateDrawingImage(System.Drawing.Color.Black, System.Drawing.Color.White), new Point(0, 0));
            bmpgraphics.DrawString(code, new System.Drawing.Font("Arial", 8, FontStyle.Regular), SystemBrushes.WindowText, new Point(16, 18));
            
            MemoryStream ms = new MemoryStream();
            bmpimg.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);

            string pathToCreate = "~/Content/Barcodes";
            string dir = HttpContext.Current.Server.MapPath(pathToCreate);

            if(!Directory.Exists(HttpContext.Current.Server.MapPath(pathToCreate)))
            {
                Directory.CreateDirectory(dir);
            }

            //using (FileStream file = new FileStream(fileRepository.RootPath + imageName, FileMode.Create, FileAccess.Write))
            using (FileStream file = new FileStream(dir + "\\" + imageName, FileMode.Create, FileAccess.Write))
            {
                ms.WriteTo(file);
            }
            
            return string.Format("{0},{1}", imageName, code);
        }

        public List<ObjectWithProperties> GetDocumentsReport(AboxReport aboxReport, IEnumerable<Document> documents)
        {
            InitializePerformanceList();
            
            var objects = new List<ObjectWithProperties>();

            if (documents.Count() > 0)
            {
                AboxReportUtil.SetContentsAmountAndDates(aboxReport, documents);

                if (aboxReport.RowsOrder != null && aboxReport.RowsOrder.Any(x =>
                    x.OrderName == "GroupBy" &&
                    x.AboxReportTypeField.Field.Code.ToLower() == "aboxreportbasicdata.workflow"))
                {
                    if (documents.Any(x => x.WorkflowId != Guid.Empty))
                    {
                        var guids = new List<Guid>();
                        Guid id = documents.First(x => x.WorkflowId != Guid.Empty).WorkflowId;
                        guids.Add(id);

                        GetContentWorkflows(guids);

                        foreach (var w in Workflows)
                        {
                            var sInfos = WorkflowService.GetStateMachine(w).StatesInfo;
                            WorkflowStates.Add(w.Id, sInfos.Any() ? sInfos.ToList() : new List<StateInfo>());
                        }

                        AboxReportUtil.StatesAmount = WorkflowStates.First().Value.Count;
                        AboxReportUtil.StateCodes = WorkflowStates.First().Value.Select(x => x.StateName).ToList();
                    }
                }
            }

            CurrentReport cReport = null;

            if (AboxReportHelper.ReportUsersMap != null &&
                AboxReportHelper.ReportUsersMap.ContainsKey(HttpContext.Current.User.Identity.Name) &&
                AboxReportHelper.ReportUsersMap[HttpContext.Current.User.Identity.Name].Any(
                    x => x.AboxReport.Code == aboxReport.Code))
            {
                cReport = AboxReportHelper.ReportUsersMap[HttpContext.Current.User.Identity.Name].First(x => x.AboxReport.Code == aboxReport.Code);
                cReport.WorkCurrent = 0;
                cReport.WorkTotal = documents.Count();
                cReport.UpdateDatetime();
            }

            foreach (var doc in documents)
            {
                var obj = new ObjectWithProperties();
                obj.Id = doc.Id.ToString();
                obj.WorkflowId = doc.WorkflowId.ToString();
                obj.SetFieldValues(new List<FieldValue>(doc.FieldValues));
                obj.Properties = new Dictionary<string, string>();
                obj.DateCreated = doc.DateCreated;
                obj.StaticCode = doc.Code;

                foreach (AboxReportTypeField aboxReportTypeField in aboxReport.AboxReportType.AboxReportTypeFields.OrderBy(x => x.Position))
                {
                    if (aboxReportTypeField.Field.Schema.Code.ToLower() == "aboxreportbasicdata" || aboxReportTypeField.Field.Schema.Code.ToLower() == "aboxreportcontentbasicdata")
                    {
                        var codeSplited = aboxReportTypeField.Field.Code.Split('.');
                        if (codeSplited.Length != 2) continue;
                        var propertyName = codeSplited[1];

                        // si no existe ya, lo añado
                        if (aboxReport.Columns.All(x => x.Key != propertyName))
                        {
                            aboxReport.Columns.Add(propertyName, aboxReportTypeField.Field.Name.ToString());
                        }

                        // busco la propiedad por reflexion y obtengo el valor
                        var propertyValue = string.Empty;

                        switch (propertyName)
                        {
                            case "TimeInLastState":
                                var timeSpan = DateTime.Now.ToLocalTime() - doc.WorkflowStateDate.ToLocalTime();
                                propertyValue =
                                    new DateTime().Add(TimeSpan.FromMilliseconds(timeSpan.TotalMilliseconds)).ToString();
                                break;

                            case "HistoryStates":
                                if (aboxReport.RowsOrder != null && aboxReport.RowsOrder.Any( x =>
                                        x.OrderName == "GroupBy" &&
                                        x.AboxReportTypeField.Field.Code.ToLower() == "aboxreportbasicdata.historystates") &&
                                          aboxReportTypeField.Field.Code.ToLower() == "aboxreportbasicdata.historystates")
                                {
                                    propertyValue = string.Empty;
                                }
                                break;

                            case "Workflow":
                                
                                if (aboxReport.RowsOrder != null && aboxReport.RowsOrder.Any(x =>
                                    x.OrderName == "GroupBy" &&
                                    x.AboxReportTypeField.Field.Code.ToLower() == "aboxreportbasicdata.workflow") &&
                                    aboxReportTypeField.Field.Code.ToLower() == "aboxreportbasicdata.workflow")
                                {
                                    var w = Workflows.Where(x => x.Id.ToString() == obj.WorkflowId);

                                    if (w.Any())
                                    {
                                        obj.Properties.Add(propertyName, w.First().Name.ToString());

                                        foreach (var ws in WorkflowStates)
                                        {
                                            if (ws.Key.ToString() == obj.WorkflowId)
                                            {
                                                var si = ws.Value;

                                                foreach (var s in si.Where(x => x.StateName != "BeforeCreate"))
                                                {
                                                    if (aboxReport.Columns.All(x => x.Key != s.StateName))
                                                    {
                                                        aboxReport.Columns.Add(s.StateName,
                                                            AboxReportUtil.GetTranslateTag("workflow", s.StateName));
                                                    }

                                                    obj.Properties.Add(s.StateName, "");
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        obj.Properties.Add(propertyName, propertyValue);
                                    }

                                    continue;
                                }
                                
                                if (doc.WorkflowId != Guid.Empty)
                                {
                                    var wf = GetWorkflow(doc.WorkflowId);
                                    propertyValue = wf.Name.ToString();
                                }

                                break;

                            case "Parent":
                                var parent = GetParent(doc);
                                propertyValue = parent != null ? parent.Name : string.Empty;
                                break;

                            case "FolderCode":
                                var parentToGetCode = GetParent(doc);
                                propertyValue = parentToGetCode != null ? parentToGetCode.Code : string.Empty;
                                break;

                            case "CaseFolderCode":
                                var caseFolderToGetCode = GetCaseFolderParent(doc);
                                propertyValue = caseFolderToGetCode != null ? caseFolderToGetCode.Code : string.Empty;
                                break;

                            case "ParentCaseFolder":
                                var caseFolderToGetName = GetCaseFolderParent(doc);
                                propertyValue = caseFolderToGetName != null ? caseFolderToGetName.Name : string.Empty;
                                break;

                            case "BarCode":
                                propertyValue = GenerateBarCodeImage(doc.Code, doc.Id.ToString());
                                break;

                            case "RelatedDocs":
                                propertyValue = GetRelatedDocuments(doc);
                                break;

                            case "Comment":
                                propertyValue = GetComment(doc);
                                break;
                            case "LevelRisk":
                                propertyValue = GetInfoRiskLevel(doc);
                                break;
                            default:
                                var documentProperty =
                                    doc.GetType().GetProperties().FirstOrDefault(x => x.Name == propertyName);
                                if (documentProperty == null) continue;

                                var documentPropertyValue = documentProperty.GetValue(doc, null);

                                propertyValue = documentPropertyValue != null ? documentPropertyValue.ToString() : string.Empty;

                                if (documentPropertyValue != null)
                                {
                                    var valueFormattedType = FormatValueByType(documentPropertyValue, propertyValue);
                                    if (!string.IsNullOrEmpty(valueFormattedType))
                                    {
                                        propertyValue = valueFormattedType;
                                    }
                                }

                                break;
                        }

                        if (!obj.Properties.ContainsKey(propertyName))
                        {
                            obj.Properties.Add(propertyName, propertyValue);
                        }
                    }
                    else
                    {
                        if (!aboxReport.Columns.Any(x => x.Key == aboxReportTypeField.Field.Code))
                            aboxReport.Columns.Add(aboxReportTypeField.Field.Code,
                                                   aboxReportTypeField.Field.Name.ToString());

                        var fieldValue = obj.GetFieldValue(doc, aboxReportTypeField.Field.Code);
                        AddFieldToObjetWithProperties(obj, aboxReportTypeField, fieldValue, doc);
                        continue;
                    }
                }

                objects.Add(obj);

                if (cReport != null)
                {
                    cReport.WorkCurrent++;
                    cReport.UpdateDatetime();
                    if (cReport.IsDeleting)
                    {
                        return null;
                    }
                }
            }

            AboxReportUtil.Organizations = Organizations;
            return objects;
        }

        private string FormatValueByType(object documentPropertyValue, string propertyValue)
        {
            var result = string.Empty;
            switch (documentPropertyValue.GetType().ToString())
            {
                case "Adapting.Common.Culture.CultureString":
                    result = documentPropertyValue is CultureString s
                        ? s.SingleString
                        : string.Empty;
                    break;

                case "System.DateTime":
                    if (DateTime.TryParse(propertyValue, out var date))
                    {
                        result = date.ToLocalTime().ToString();
                    }

                    break;
            }

            return result;
        }

        /// <summary>
        /// armar un listado de los documentos relacionados con link y separados por ,
        /// </summary>
        /// <param name="doc"></param>
        /// <returns>cadena de codigos de documentos (con enlace al documento) + fecha de alta</returns>
        public string GetRelatedDocuments(Document doc)
        {
            var result = string.Empty;
            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);
            if (doc.HasRelations) 
            {
                var relations = documentService.GetRelationsQueryOver(doc);

                if (relations != null && relations.TotalCount() > 0)
                {     
                    foreach (var relation in relations.List().Where(x => !x.Target.IsRemoved).OrderByDescending(x => x.Target.DateCreated))
                    {
                        var relationTypeName = relation.RelationType?.Name;

                        relationTypeName = !string.IsNullOrEmpty(relationTypeName) ? string.Format("({0})", helper.Resource("Document, " + relationTypeName)) : string.Empty;
                        result += string.Format("{0} {1}, ", relation.Target.Code, relationTypeName);

                    }

                    if (!string.IsNullOrEmpty(result))
                    {
                        result = result.Remove(result.Length - 2);
                    }
                }
            }

            
            return result;
        }

        public List<ObjectWithProperties> GetCaseFoldersReport(AboxReport cf_aboxReport, IEnumerable<CaseFolder> caseFolders)
        {
            InitializePerformanceList();

            var objects = new List<ObjectWithProperties>();

            if (caseFolders.Count() > 0)
            {
                AboxReportUtil.SetContentsAmountAndDates(cf_aboxReport, caseFolders);

                if (cf_aboxReport.RowsOrder != null && cf_aboxReport.RowsOrder.Any(x =>
                    x.OrderName == "GroupBy" &&
                    x.AboxReportTypeField.Field.Code.ToLower() == "aboxreportcasefolderbasicdata.workflow"))
                {
                    if (caseFolders.Any(x => x.WorkflowId != Guid.Empty))
                    {
                        var guids = new List<Guid>();
                        Guid id = caseFolders.First(x => x.WorkflowId != Guid.Empty).WorkflowId;
                        guids.Add(id);

                        GetContentWorkflows(guids);

                        foreach (var w in Workflows)
                        {
                            var sInfos = WorkflowService.GetStateMachine(w).StatesInfo;
                            WorkflowStates.Add(w.Id, sInfos.Any() ? sInfos.ToList() : new List<StateInfo>());
                        }

                        AboxReportUtil.StatesAmount = WorkflowStates.Count;
                        AboxReportUtil.StateCodes = WorkflowStates.First().Value.Select(x => x.StateName).ToList();
                    }
                }
            }

            CurrentReport cf_cReport = null;

            if (AboxReportHelper.ReportUsersMap != null &&
                AboxReportHelper.ReportUsersMap.ContainsKey(HttpContext.Current.User.Identity.Name) &&
                AboxReportHelper.ReportUsersMap[HttpContext.Current.User.Identity.Name].Any(
                    x => x.AboxReport.Code == cf_aboxReport.Code))
            {
                cf_cReport = AboxReportHelper.ReportUsersMap[HttpContext.Current.User.Identity.Name].First(x => x.AboxReport.Code == cf_aboxReport.Code);
                cf_cReport.WorkCurrent = 0;
                cf_cReport.WorkTotal = caseFolders.Count();
                cf_cReport.UpdateDatetime();
            }

            foreach (CaseFolder cs in caseFolders)
            {
                var obj = new ObjectWithProperties();
                obj.Id = cs.Id.ToString();
                obj.WorkflowId = cs.WorkflowId.ToString();
                obj.SetFieldValues(new List<FieldValue>(cs.FieldValues));
                obj.Properties = new Dictionary<string, string>();
                obj.DateCreated = cs.DateCreated;
                obj.StaticCode = cs.Code;

                foreach (AboxReportTypeField aboxReportTypeField in cf_aboxReport.AboxReportType.AboxReportTypeFields.OrderBy(x => x.Position))
                {
                    if (aboxReportTypeField.Field.Schema.Code.ToLower() == "aboxreportcasefolderbasicdata" || aboxReportTypeField.Field.Schema.Code.ToLower() == "aboxreportcontentbasicdata")
                    {
                        var codeSplited = aboxReportTypeField.Field.Code.Split('.');
                        if (codeSplited.Length != 2) continue;
                        var propertyName = codeSplited[1];

                        // si no existe ya, lo añado
                        if (cf_aboxReport.Columns.All(x => x.Key != propertyName))
                        {
                            cf_aboxReport.Columns.Add(propertyName, aboxReportTypeField.Field.Name.ToString());
                        }

                        // busco la propiedad por reflexion y obtengo el valor
                        var propertyValue = string.Empty;

                        switch (propertyName)
                        {
                            case "TimeInLastState":
                                var timeSpan = DateTime.Now.ToLocalTime() - cs.WorkflowStateDate.ToLocalTime();
                                propertyValue = new DateTime().Add(TimeSpan.FromMilliseconds(timeSpan.TotalMilliseconds)).ToString();
                                break;

                            case "HistoryStates":
                                if (cf_aboxReport.RowsOrder != null &&
                                    cf_aboxReport.RowsOrder.Any(x => x.OrderName == "GroupBy" && x.AboxReportTypeField.Field.Code.ToLower() == "aboxreportcasefolderbasicdata.historystates") &&
                                    aboxReportTypeField.Field.Code.ToLower() == "aboxreportcasefolderbasicdata.historystates")
                                {
                                    propertyValue = string.Empty;
                                }
                                break;

                            case "Workflow":

                                if (cf_aboxReport.RowsOrder != null && cf_aboxReport.RowsOrder.Any(x =>
                                    x.OrderName == "GroupBy" &&
                                    x.AboxReportTypeField.Field.Code.ToLower() == "aboxreportcasefolderbasicdata.workflow") &&
                                    aboxReportTypeField.Field.Code.ToLower() == "aboxreportcasefolderbasicdata.workflow")
                                {
                                    var w = Workflows.Where(x => x.Id.ToString() == obj.WorkflowId);

                                    if (w.Any())
                                    {
                                        obj.Properties.Add(propertyName, w.First().Name.ToString());

                                        foreach (var ws in WorkflowStates)
                                        {
                                            if (ws.Key.ToString() == obj.WorkflowId)
                                            {
                                                var si = ws.Value;

                                                foreach (var s in si.Where(x => x.StateName != "BeforeCreate"))
                                                {
                                                    if (cf_aboxReport.Columns.All(x => x.Key != s.StateName))
                                                    {
                                                        cf_aboxReport.Columns.Add(s.StateName,
                                                            AboxReportUtil.GetTranslateTag("workflow", s.StateName));
                                                    }

                                                    obj.Properties.Add(s.StateName, "");
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        obj.Properties.Add(propertyName, propertyValue);
                                    }

                                    continue;
                                }

                                if (cs.WorkflowId != Guid.Empty)
                                {
                                    var wf = GetWorkflow(cs.WorkflowId);
                                    propertyValue = wf.Name.ToString();
                                }

                                break;

                            case "Parent":
                                var parent = GetParent(cs);
                                propertyValue = parent != null ? parent.Name : string.Empty;
                                break;

                            case "FolderCode":
                                var parentToGetCode = GetParent(cs);
                                propertyValue = parentToGetCode != null ? parentToGetCode.Code : string.Empty;
                                break;

                            case "CaseFolderCode":
                                var caseFolderToGetCode = cs.Parent as CaseFolder;
                                propertyValue = caseFolderToGetCode != null ? caseFolderToGetCode.Code : string.Empty;
                                break;

                            case "ParentCaseFolder":
                                var caseFolderToGetName = cs.Parent as CaseFolder;
                                propertyValue = caseFolderToGetName != null ? caseFolderToGetName.Name : string.Empty;
                                break;

                            case "BarCode":
                                propertyValue = GenerateBarCodeImage(cs.Code, cs.Id.ToString()); ;
                                break;

                            case "DocTypeCodesList":
                                 propertyValue = documentService.FindAllDocumentTypesInCasefolderFormatted(cs);
                                break;
                            case "DownloadZip":
                                propertyValue = AboxReportUtil.GetDownloadZipLink(cs);
                                break;

                            case "RelatedDocs":
                                propertyValue = GetRelatedCaseFolder(cs);
                                break;

                            case "Comment":
                                propertyValue = GetComment(cs);
                                break;
                            case "LevelRisk":
                                propertyValue = GetInfoRiskLevel(cs);
                                break;

                            default:
                                var documentProperty = cs.GetType().GetProperties().FirstOrDefault(x => x.Name == propertyName);
                                if (documentProperty == null) continue;

                                var documentPropertyValue = documentProperty.GetValue(cs, null);
                                propertyValue = documentPropertyValue != null ? documentPropertyValue.ToString() : string.Empty;

                                if (!string.IsNullOrEmpty(propertyValue))
                                {
                                    var valueFormattedType = FormatValueByType(documentPropertyValue, propertyValue);
                                    if (!string.IsNullOrEmpty(valueFormattedType))
                                    {
                                        propertyValue = valueFormattedType;
                                    }
                                }

                                break;
                        }

                        if (!obj.Properties.ContainsKey(propertyName))
                        {
                            obj.Properties.Add(propertyName, propertyValue);
                        }
                    }
                    else
                    {
                        if (!cf_aboxReport.Columns.Any(x => x.Key == aboxReportTypeField.Field.Code))
                            cf_aboxReport.Columns.Add(aboxReportTypeField.Field.Code, aboxReportTypeField.Field.Name.ToString());

                        var fieldValue = obj.GetFieldValue(cs, aboxReportTypeField.Field.Code);
                        AddFieldToObjetWithProperties(obj, aboxReportTypeField, fieldValue, cs);
                        continue;
                    }
                }
                objects.Add(obj);

                if (cf_cReport != null)
                {
                    cf_cReport.WorkCurrent++;
                    cf_cReport.UpdateDatetime();
                    if (cf_cReport.IsDeleting)
                    {
                        return null;
                    }
                }
            }

            AboxReportUtil.Organizations = Organizations;
            return objects;
        }

        public string GetRelatedCaseFolder(CaseFolder cs)
        {
            var result = string.Empty;
            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);
            if (cs.HasRelations)
            {
                var relatedCaseFolders = documentService.GetRelatedCaseFolders(cs);
                foreach (var caseFolder in relatedCaseFolders.OrderByDescending(x => x.DateCreated))
                {
                    var relationTypeName = ContentService.GetRelationType(cs, caseFolder)?.Name;
                    relationTypeName = !string.IsNullOrEmpty(relationTypeName) ? string.Format("({0})", helper.Resource("Document, " + relationTypeName)) : string.Empty;
                    result += string.Format("{0} {1}, ", caseFolder.Code, relationTypeName);
                }
                if (!string.IsNullOrEmpty(result))
                {
                    result = result.Remove(result.Length - 2);
                }

            }

            return result;
        }

        public string GetComment(StaticContent cs)
        {
            var result = string.Empty;
            if (cs.Comments.Any())
            {
                result = "<div moredetails=\"Document/Documents/GetMinCommentsInfo\">";
                foreach (var comment in cs.Comments)
                {
                    result += string.Format("<b>{0}</b> {1} <a href=\"#\" id=\"{2}\" >Ver</a> </br> </br>", comment.UserName, comment.Date, comment.Text);
                }
                if (!string.IsNullOrEmpty(result))
                {
                    result = result.Remove(result.Length - 6);
                }
                result += "</div>";
            }

            return result;
        }
        public string  GetInfoRiskLevel(StaticContent x)
        {
            var htmlResult = string.Empty;
            var controllerContext = new ControllerContext();
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            
            if (x != null)
            {
                if (!x.IsAssingPermission)
                {
                    return "<span>"+ GetNewHtmlHelper(controllerContext).Resource("Core, DefaultLevelRisk") + "</span>";
                }
                var name = authorizationService.GetLevelRiskAssign(x);
                htmlResult += string.Format("<span>{0}({1})</span></br>",name,(x.IsExecutePermission)?"Aplicado":"Asignado");
                if (!string.IsNullOrEmpty(x.MotiveRiskInformation))
                {
                    htmlResult += string.Format("<span>{0}</span>", (x.MotiveRiskInformation.Contains('ß')) ? x.MotiveRiskInformation.Replace("ß", "\n"): x.MotiveRiskInformation);
                }
                if (!string.IsNullOrEmpty(x.ExpiryDateRiskInformation))
                {
                    htmlResult += "</br><span>" + x.ExpiryDateRiskInformation + "</span>";
                }

            }
            return htmlResult;
        }
        public List<ObjectWithProperties> GetFoldersReport(AboxReport f_aboxReport, IEnumerable<Folder> folders)
        {
            InitializePerformanceList();

            var objects = new List<ObjectWithProperties>();

            if (folders.Any())
            {
                AboxReportUtil.SetContentsAmountAndDates(f_aboxReport, folders);
            }

            CurrentReport cReport = null;

            if (AboxReportHelper.ReportUsersMap != null &&
                AboxReportHelper.ReportUsersMap.ContainsKey(HttpContext.Current.User.Identity.Name) &&
                AboxReportHelper.ReportUsersMap[HttpContext.Current.User.Identity.Name].Any(
                    x => x.AboxReport.Code == f_aboxReport.Code))
            {
                cReport = AboxReportHelper.ReportUsersMap[HttpContext.Current.User.Identity.Name].First(x => x.AboxReport.Code == f_aboxReport.Code);
                cReport.WorkCurrent = 0;
                cReport.WorkTotal = folders.Count();
                cReport.UpdateDatetime();
            }

            foreach (Folder folder in folders)
            {
                var obj = new ObjectWithProperties();
                obj.Id = folder.Id.ToString();
                obj.SetFieldValues(new List<FieldValue>(folder.FieldValues));
                obj.Properties = new Dictionary<string, string>();
                obj.DateCreated = folder.DateCreated;

                foreach (AboxReportTypeField aboxReportTypeField in f_aboxReport.AboxReportType.AboxReportTypeFields.OrderBy(x => x.Position))
                {
                    if (aboxReportTypeField.Field.Schema.Code.ToLower() == "aboxreportfolderbasicdata" || aboxReportTypeField.Field.Schema.Code.ToLower() == "aboxreportcontentbasicdata")
                    {
                        var codeSplited = aboxReportTypeField.Field.Code.Split('.');
                        if (codeSplited.Length != 2) continue;
                        var propertyName = codeSplited[1];

                        // si no existe ya, lo añado
                        if (f_aboxReport.Columns.All(x => x.Key != propertyName))
                        {
                            f_aboxReport.Columns.Add(propertyName, aboxReportTypeField.Field.Name.ToString());
                        }

                        // busco la propiedad por reflexion y obtengo el valor
                        var propertyValue = string.Empty;

                        switch (propertyName)
                        {
                            case "TimeInLastState":

                                break;

                            case "HistoryStates":
                                if (f_aboxReport.RowsOrder != null &&
                                    f_aboxReport.RowsOrder.Any(x => x.OrderName == "GroupBy" && x.AboxReportTypeField.Field.Code.ToLower() == "aboxreportbasicdata.historystates") &&
                                    aboxReportTypeField.Field.Code.ToLower() == "aboxreportbasicdata.historystates")
                                {
                                    propertyValue = string.Empty;
                                }
                                break;

                            case "Parent":
                                var parent = GetParent(folder);
                                propertyValue = parent != null ? parent.Name : string.Empty;
                                break;

                            case "FolderCode":
                                var parentToGetCode = GetParent(folder);
                                propertyValue = parentToGetCode != null ? parentToGetCode.Code : string.Empty;
                                break;

                            case "CaseFolderCode":
                                var caseFolderToGetCode = folder.Parent as CaseFolder;
                                propertyValue = caseFolderToGetCode != null ? caseFolderToGetCode.Code : string.Empty;
                                break;

                            case "ParentCaseFolder":
                                var caseFolderToGetName = folder.Parent as CaseFolder;
                                propertyValue = caseFolderToGetName != null ? caseFolderToGetName.Name : string.Empty;
                                break;
                            case "LevelRisk":
                                propertyValue = GetInfoRiskLevel(folder);
                                break;

                            default:
                                var documentProperty = folder.GetType().GetProperties().FirstOrDefault(x => x.Name == propertyName);
                                if (documentProperty == null) continue;

                                var documentPropertyValue = documentProperty.GetValue(folder, null);
                                propertyValue = documentPropertyValue.ToString();

                                var valueFormattedType = FormatValueByType(documentPropertyValue, propertyValue);
                                if (!string.IsNullOrEmpty(valueFormattedType))
                                {
                                    propertyValue = valueFormattedType;
                                }

                                break;
                        }

                        if (!obj.Properties.ContainsKey(propertyName))
                        {
                            obj.Properties.Add(propertyName, propertyValue);
                        }
                    }
                    else
                    {
                        if (!f_aboxReport.Columns.Any(x => x.Key == aboxReportTypeField.Field.Code))
                            f_aboxReport.Columns.Add(aboxReportTypeField.Field.Code, aboxReportTypeField.Field.Name.ToString());

                        var fieldValue = obj.GetFieldValue(folder, aboxReportTypeField.Field.Code);
                        AddFieldToObjetWithProperties(obj, aboxReportTypeField, fieldValue, folder);
                        continue;
                    }
                }

                objects.Add(obj);

                if (cReport != null)
                {
                    cReport.WorkCurrent++;
                    cReport.UpdateDatetime();
                    if (cReport.IsDeleting)
                    {
                        return null;
                    }
                }

            }

            AboxReportUtil.Organizations = Organizations;
            return objects;
        }


        public List<ObjectWithProperties> GetContentsReport(AboxReport c_aboxReport, IEnumerable<StaticContent> contents)
        {
            InitializePerformanceList();

            var objects = new List<ObjectWithProperties>();

            if (contents.Any())
            {
                AboxReportUtil.SetContentsAmountAndDates(c_aboxReport, contents);
            }

            CurrentReport cReport = null;

            if (AboxReportHelper.ReportUsersMap != null &&
                AboxReportHelper.ReportUsersMap.ContainsKey(HttpContext.Current.User.Identity.Name) &&
                AboxReportHelper.ReportUsersMap[HttpContext.Current.User.Identity.Name].Any(
                    x => x.AboxReport.Code == c_aboxReport.Code))
            {
                cReport = AboxReportHelper.ReportUsersMap[HttpContext.Current.User.Identity.Name].First(x => x.AboxReport.Code == c_aboxReport.Code);
                cReport.WorkCurrent = 0;
                cReport.WorkTotal = contents.Count();
                cReport.UpdateDatetime();
            }

            foreach (StaticContent content in contents)
            {
                var obj = new ObjectWithProperties();
                obj.Id = content.Id.ToString();
                obj.SetFieldValues(new List<FieldValue>(content.FieldValues));
                obj.Properties = new Dictionary<string, string>();
                obj.DateCreated = content.DateCreated;

                foreach (AboxReportTypeField aboxReportTypeField in c_aboxReport.AboxReportType.AboxReportTypeFields.OrderBy(x => x.Position))
                {
                    if (aboxReportTypeField.Field.Schema.Code.ToLower() == "aboxreportcontentbasicdata")
                    {
                        var codeSplited = aboxReportTypeField.Field.Code.Split('.');
                        if (codeSplited.Length != 2) continue;
                        var propertyName = codeSplited[1];

                        // si no existe ya, lo añado
                        if (c_aboxReport.Columns.All(x => x.Key != propertyName))
                        {
                            c_aboxReport.Columns.Add(propertyName, aboxReportTypeField.Field.Name.ToString());
                        }

                        // busco la propiedad por reflexion y obtengo el valor
                        var propertyValue = string.Empty;

                        switch (propertyName)
                        {
                            case "TimeInLastState":

                                break;

                            case "HistoryStates":
                                if (c_aboxReport.RowsOrder != null &&
                                    c_aboxReport.RowsOrder.Any(x => x.OrderName == "GroupBy" && x.AboxReportTypeField.Field.Code.ToLower() == "aboxreportbasicdata.historystates") &&
                                    aboxReportTypeField.Field.Code.ToLower() == "aboxreportbasicdata.historystates")
                                {
                                    propertyValue = string.Empty;
                                }
                                break;

                            case "Parent":
                                var parent = GetParent(content);
                                propertyValue = parent != null ? parent.Name : string.Empty;
                                break;

                            case "FolderCode":
                                var parentToGetCode = GetParent(content);
                                propertyValue = parentToGetCode != null ? parentToGetCode.Code : string.Empty;
                                break;

                            case "CaseFolderCode":
                                var caseFolderToGetCode = content.Parent as CaseFolder;
                                propertyValue = caseFolderToGetCode != null ? caseFolderToGetCode.Code : string.Empty;
                                break;

                            case "ParentCaseFolder":
                                var caseFolderToGetName = content.Parent as CaseFolder;
                                propertyValue = caseFolderToGetName != null ? caseFolderToGetName.Name : string.Empty;
                                break;
                            case "LevelRisk":
                                propertyValue = GetInfoRiskLevel(content);
                                break;

                            default:
                                var documentProperty = content.GetType().GetProperties().FirstOrDefault(x => x.Name == propertyName);
                                if (documentProperty == null) continue;

                                var documentPropertyValue = documentProperty.GetValue(content, null);
                                propertyValue = documentPropertyValue.ToString();

                                var valueFormattedType = FormatValueByType(documentPropertyValue, propertyValue);
                                if (!string.IsNullOrEmpty(valueFormattedType))
                                {
                                    propertyValue = valueFormattedType;
                                }

                                break;
                        }

                        if (!obj.Properties.ContainsKey(propertyName))
                        {
                            obj.Properties.Add(propertyName, propertyValue);
                        }
                    }
                    else
                    {
                        if (!c_aboxReport.Columns.Any(x => x.Key == aboxReportTypeField.Field.Code))
                            c_aboxReport.Columns.Add(aboxReportTypeField.Field.Code, aboxReportTypeField.Field.Name.ToString());

                        var fieldValue = obj.GetFieldValue(content, aboxReportTypeField.Field.Code);

                        AddFieldToObjetWithProperties(obj, aboxReportTypeField, fieldValue, content);
                        continue;
                    }
                }

                objects.Add(obj);

                if (cReport != null)
                {
                    cReport.WorkCurrent++;
                    cReport.UpdateDatetime();
                    if (cReport.IsDeleting)
                    {
                        return null;
                    }
                }

            }

            AboxReportUtil.Organizations = Organizations;
            return objects;
        }


        private void AddFieldToObjetWithProperties(ObjectWithProperties obj, AboxReportTypeField aboxReportTypeField, FieldValue fieldValue, StaticContent staticContentMetadata)
        {
            StaticContent staticContent;
            Organization org;
            StringBuilder stringBuilder;

            if (fieldValue != null)
            {
                var valueOrDefatult = string.IsNullOrEmpty(fieldValue.Value) ? fieldValue.Field.GetDefaultValue() : fieldValue.Value;
                if (!string.IsNullOrEmpty(valueOrDefatult))
                {

                    switch (fieldValue.Field.Type.ToLower())
                    {
                        case "document":
                        case "folder":
                        case "casefolder":
                        case "containerlink":
                            staticContent = GetStaticContent(fieldValue);
                            if (staticContent != null)
                            {
                                obj.Properties.Add(aboxReportTypeField.Field.Code,
                                    string.Format("{0} ({1})", staticContent.Name, staticContent.Code));
                            }
                            else
                            {
                                obj.Properties.Add(aboxReportTypeField.Field.Code, string.Empty);
                            }

                            return;

                        case "user":

                            User user = GetUser(valueOrDefatult);

                            if (user != null)
                            {
                                obj.Properties.Add(aboxReportTypeField.Field.Code,
                                    string.Format("{0}, {1} ({2})", user.LastName, user.FirstName, user.UserName));
                            }
                            else
                            {
                                obj.Properties.Add(aboxReportTypeField.Field.Code, string.Empty);
                            }

                            return;

                        case "organization":

                            org = GetOrganization(valueOrDefatult);

                            if (org != null)
                            {
                                obj.Properties.Add(aboxReportTypeField.Field.Code,
                                    string.Format("{0} ({1})", org.Name, org.Code));
                            }
                            else
                            {
                                obj.Properties.Add(aboxReportTypeField.Field.Code, string.Empty);
                            }

                            return;

                        case "organizationdatabaselink":
                        case "customorganizationdatabaselink":

                            org = GetOrganization(valueOrDefatult);

                            if (org != null)
                            {
                                stringBuilder = new StringBuilder();
                                stringBuilder.AppendLine(string.Format("{0}<br/>", org.Name));

                                var orgFieldValues = org.Content.FieldValues;

                                if (orgFieldValues != null)
                                {
                                    IEnumerable<FieldValue> nombreContactoList =
                                        orgFieldValues.Where(x => x.Field.Code == "NombreContacto");
                                    if (nombreContactoList.Count() > 0)
                                    {
                                        var nombreContactoFieldValue = nombreContactoList.FirstOrDefault();
                                        stringBuilder.AppendLine(string.Format("{0}<br/>",
                                            nombreContactoFieldValue.Value));
                                    }

                                    IEnumerable<FieldValue> ciudadList =
                                        orgFieldValues.Where(x => x.Field.Code == "Ciudad");
                                    if (ciudadList.Count() > 0)
                                    {
                                        var ciudadFieldValue = ciudadList.FirstOrDefault();
                                        stringBuilder.AppendLine(string.Format("{0}<br/>", ciudadFieldValue.Value));
                                    }

                                    IEnumerable<FieldValue> paisList = orgFieldValues.Where(x => x.Field.Code == "Pais");
                                    if (paisList.Count() > 0)
                                    {
                                        var paisFieldValue = paisList.FirstOrDefault();
                                        stringBuilder.AppendLine(string.Format("{0}<br/>", paisFieldValue.Value));
                                    }
                                }

                                obj.Properties.Add(aboxReportTypeField.Field.Code, stringBuilder.ToString());
                            }
                            else
                            {
                                obj.Properties.Add(aboxReportTypeField.Field.Code, string.Empty);
                            }
                            return;

                        case "list":

                            IList<ListElement> listElements = fieldValue.Field.ListElements;

                            if (listElements != null && listElements.Count > 0)
                            {
                                ListElement element =
                                    listElements.FirstOrDefault(x => x.Id.ToString() == valueOrDefatult);

                                if (element != null)
                                {
                                    obj.Properties.Add(aboxReportTypeField.Field.Code, element.Value.SingleString);
                                }
                                else
                                {
                                    obj.Properties.Add(aboxReportTypeField.Field.Code, string.Empty);
                                }
                            }
                            else
                            {
                                obj.Properties.Add(aboxReportTypeField.Field.Code, string.Empty);
                            }

                            return;

                        case "rolelink":
                            string[] roleLink = valueOrDefatult.Split(',');

                            FillRoles(roleLink, out var roles, out var userRoles, out var orgRoles);

                            stringBuilder = new StringBuilder();

                            if (orgRoles.Count > 0)
                            {
                                stringBuilder.Append("ORGANIZACIONES: ");

                                for (int index = 0; index < orgRoles.Count; index++)
                                {
                                    var r = orgRoles[index];
                                    stringBuilder.Append(string.Format("{0}", r.Name));

                                    if (index != orgRoles.Count - 1)
                                    {
                                        stringBuilder.Append(", ");
                                    }
                                    else
                                    {
                                        stringBuilder.Append(". ");
                                    }
                                }
                            }

                            if (roles.Count > 0)
                            {
                                stringBuilder.Append("ROLES: ");

                                for (int index = 0; index < roles.Count; index++)
                                {
                                    var r = roles[index];
                                    stringBuilder.Append(string.Format("{0}", r.Name));

                                    if (index != roles.Count - 1)
                                    {
                                        stringBuilder.Append(", ");
                                    }
                                    else
                                    {
                                        stringBuilder.Append(". ");
                                    }
                                }
                            }

                            if (userRoles.Count > 0)
                            {
                                stringBuilder.Append("USUARIOS: ");

                                for (int index = 0; index < userRoles.Count; index++)
                                {
                                    var r = userRoles[index];
                                    stringBuilder.Append(string.Format("{0}", r.Name));

                                    if (index != userRoles.Count - 1)
                                    {
                                        stringBuilder.Append(", ");
                                    }
                                    else
                                    {
                                        stringBuilder.Append(". ");
                                    }
                                }
                            }

                            obj.Properties.Add(aboxReportTypeField.Field.Code, stringBuilder.ToString());
                            return;

                        case "masterlist":
                            var val = fieldValue.Field.ViewValue(null, valueOrDefatult, null);
                            obj.Properties.Add(aboxReportTypeField.Field.Code, val.ToString());
                            return;
                        case "boolean":
                            if (valueOrDefatult == "true")
                            {
                                obj.Properties.Add(aboxReportTypeField.Field.Code, "Si");
                            }
                            else
                            {
                                obj.Properties.Add(aboxReportTypeField.Field.Code, "No");
                            }
                            return;
                        default:
                            if (aboxReportTypeField.Field.GetType().GetMethod("StringValue").DeclaringType ==
                                aboxReportTypeField.Field.GetType())
                            {
                                var controllerContext = new ControllerContext();
                                var helper = GetNewHtmlHelper(controllerContext);
                                obj.Properties.Add(aboxReportTypeField.Field.Code,
                                    fieldValue.Field.StringValue(helper, valueOrDefatult, staticContentMetadata));
                            }
                            else
                            {
                                obj.Properties.Add(aboxReportTypeField.Field.Code, valueOrDefatult);
                            }

                            return;
                    }
                }
            }

            obj.Properties.Add(aboxReportTypeField.Field.Code, string.Empty);
            return;
        }

        private void FillRoles(string[] roleLink, out List<Role> roles, out List<Role> userRoles, out List<Role> orgRoles)
        {

            roles = new List<Role>();
            userRoles = new List<Role>();
            orgRoles = new List<Role>();

            foreach (var role in roleLink)
            {
                var startsWith = role.Substring(0, 1);

                switch (startsWith)
                {
                    case "r":
                        var r = GetRoleRole(role.Substring(2, role.Length - 2));
                        if (r != null)
                        {
                            roles.Add(r);
                        }
                        break;
                    case "u":
                        var us = GetUser(role.Substring(2, role.Length - 2));
                        if (us != null)
                        {
                            userRoles.Add(GetUserRole(us));
                        }
                        break;
                    case "o":
                        var org = GetOrganization(role.Substring(2, role.Length - 2));
                        if (org != null)
                        {
                            orgRoles.Add(GetOrganizationRole(org));
                        }
                        break;
                }
            }
        }

        private HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }

        public List<ObjectWithProperties> GetDocumentGroups(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, IEnumerable<Document> documents)
        {
            return GetContentGroups(aboxReport, objectWithProperties, documents);
        }

        public List<ObjectWithProperties> GetDocumentGroupsAllExport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, IEnumerable<Document> documents)
        {
            return GetContentGroupsAllExport(aboxReport, objectWithProperties, documents);
        }

        public List<ObjectWithProperties> GetCaseFolderGroups(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, IEnumerable<CaseFolder> caseFolders)
        {
            return GetContentGroups(aboxReport, objectWithProperties, caseFolders);
        }

        public List<ObjectWithProperties> GetCaseFolderGroupsAllExport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, IEnumerable<CaseFolder> caseFolders)
        {
            return GetContentGroupsAllExport(aboxReport, objectWithProperties, caseFolders);
        }

        public List<ObjectWithProperties> GetFolderGroups(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, IEnumerable<Folder> folders)
        {
            return GetContentGroups(aboxReport, objectWithProperties, folders);
        }

        public List<ObjectWithProperties> GetContentGroups(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, IEnumerable<StaticContent> contents)
        {
            var rowOrders = aboxReport.RowsOrder.Where(x => x.OrderName == "GroupBy");

            if (rowOrders.Any())
            {
                CurrentReport cReport = null;

                if (AboxReportHelper.ReportUsersMap != null &&
                    AboxReportHelper.ReportUsersMap.ContainsKey(HttpContext.Current.User.Identity.Name) &&
                    AboxReportHelper.ReportUsersMap[HttpContext.Current.User.Identity.Name].Any(
                        x => x.AboxReport.Code == aboxReport.Code))
                {
                    cReport = AboxReportHelper.ReportUsersMap[HttpContext.Current.User.Identity.Name].First(x => x.AboxReport.Code == aboxReport.Code);
                    cReport.UpdateDatetime();
                }

                var rowOrder = rowOrders.First();
                aboxReport.GroupColumn = AboxReportUtil.GetRealCode(rowOrder.AboxReportTypeField.Field.Code);
                var contentsType = contents.GetType().GetGenericArguments()[0].Name.ToLower();
                if (contentsType == "document")
                {
                    MakeContentReportGroups(aboxReport, objectWithProperties, contents as IEnumerable<Document>, cReport);
                }
                else if (contentsType == "casefolder")
                {
                    MakeContentReportGroups(aboxReport, objectWithProperties, contents as IEnumerable<CaseFolder>, cReport);
                }
                else if (contentsType == "folder")
                {
                    MakeContentReportGroups(aboxReport, objectWithProperties, contents as IEnumerable<Folder>);
                }
                else
                {
                    MakeContentReportGroups(aboxReport, objectWithProperties, contents);
                }

                foreach (var group in aboxReport.Groups)
                {
                    var reportGroup = new ReportGroup();
                    reportGroup.GroupName = group;
                    reportGroup.Elements = GetGroupElements(aboxReport, objectWithProperties, group);

                    if (reportGroup.Elements.Count > 0)
                    {
                        AboxReportUtil.SetPreviewContentAmountAndDatesForObjs(reportGroup, reportGroup.Elements);
                    }

                    aboxReport.GroupsList.Add(reportGroup);

                    if (cReport != null)
                    {
                        cReport.UpdateDatetime();
                        if (cReport.IsDeleting)
                        {
                            return null;
                        }
                    }
                }
            }
            else
            {
                aboxReport.Groups = null;
            }

            return objectWithProperties;
        }

        public List<ObjectWithProperties> GetFolderGroupsAllExport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, IEnumerable<Folder> folders)
        {
            return GetContentGroupsAllExport(aboxReport, objectWithProperties, folders);
        }

        public List<ObjectWithProperties> GetContentGroupsAllExport(AboxReport aboxReport, List<ObjectWithProperties> objectWithProperties, IEnumerable<StaticContent> contents)
        {
            var rowOrders = aboxReport.RowsOrder.Where(x => x.OrderName == "GroupBy");

            if (rowOrders.Any())
            {
                var rowOrder = rowOrders.First();
                aboxReport.GroupColumn = AboxReportUtil.GetRealCode(rowOrder.AboxReportTypeField.Field.Code);
                var _contentsType = contents.GetType().GetGenericArguments()[0].Name.ToLower();
                if (_contentsType == "document")
                {
                    MakeContentReportGroups(aboxReport, objectWithProperties, contents as IEnumerable<Document>);
                }
                else if (_contentsType == "casefolder")
                {
                    MakeContentReportGroups(aboxReport, objectWithProperties, contents as IEnumerable<CaseFolder>);
                }
                else if (_contentsType == "folder")
                {
                    MakeContentReportGroups(aboxReport, objectWithProperties, contents as IEnumerable<Folder>);
                }
                else
                {
                    MakeContentReportGroups(aboxReport, objectWithProperties, contents);
                }


                foreach (var group in aboxReport.Groups)
                {
                    var reportGroup = new ReportGroup();
                    reportGroup.GroupName = group;
                    reportGroup.Elements = GetGroupElements(aboxReport, objectWithProperties, group);

                    foreach (var elemnt in reportGroup.Elements)
                    {
                        elemnt.Exportable = true;
                    }

                    if (reportGroup.Elements.Count > 0)
                    {
                        AboxReportUtil.SetPreviewContentAmountAndDatesForObjs(reportGroup, reportGroup.Elements);
                    }

                    aboxReport.GroupsList.Add(reportGroup);
                }
            }
            else
            {
                aboxReport.Groups = null;
            }

            return objectWithProperties;
        }
        private void MakeContentReportGroups(AboxReport aboxReport, IEnumerable<ObjectWithProperties> objectWithProperties, IEnumerable<StaticContent> contents, CurrentReport cReport = null)
        {
            var reference = aboxReport.GroupColumn;
            var aboxReportTypeFields = aboxReport.AboxReportType.AboxReportTypeFields.Where(x => x.Field.Code == reference);

            if (aboxReportTypeFields.Any())
            {
                reference = aboxReportTypeFields.First().Field.Type.ToLower();
            }

            var _contentsType = contents.GetType().GetGenericArguments()[0].Name.ToLower();
            if (_contentsType == "document" || _contentsType == "casefolder")
            {
                switch (reference)
                {
                    case "Workflow":
                        if (_contentsType == "document")
                        {
                            MakeDocumentWorkflowsGroup(contents as IEnumerable<Document>, cReport);
                        }
                        else
                        {
                            MakeCaseFolderWorkflowsGroup(contents as IEnumerable<CaseFolder>, cReport);
                        }
                        var ObjWithWorkflows = objectWithProperties.Where(x => x.WorkflowId == Workflows.First().Id.ToString());
                        aboxReport.Groups.AddRange(ObjWithWorkflows.Select(obj => obj.Properties.Where(x => x.Key == aboxReport.GroupColumn).Select(x => x.Value).First()));
                        aboxReport.Groups = aboxReport.Groups.Distinct().OrderBy(x => x).ToList();
                        break;

                    case "HistoryStates":
                    case "WorkflowState":
                        if (_contentsType == "document")
                        {
                            GetContentWorkflows(((IEnumerable<Document>)contents).Where(x => x.WorkflowId != Guid.Empty).Select(x => x.WorkflowId));
                            MakeDocumentWorkflowsGroups(aboxReport, (IEnumerable<Document>)contents, cReport);
                        }
                        else
                        {
                            GetContentWorkflows(((IEnumerable<CaseFolder>)contents).Where(x => x.WorkflowId != Guid.Empty).Select(x => x.WorkflowId));
                            MakeCaseFolderWorkflowsGroups(aboxReport, (IEnumerable<CaseFolder>)contents, cReport);
                        }
                        break;
                    default:
                        //Para ningún caso.
                        break;
                }
            }

            switch (reference)
            {
                case "multiplemasterlist":

                    var groups = new List<string>();

                    foreach (var obj in objectWithProperties)
                    {
                        foreach (var p in obj.Properties)
                        {
                            if (p.Key == aboxReport.GroupColumn)
                            {
                                foreach (var element in p.Value.Split('.'))
                                {
                                    if (element != "" && element != " ")
                                        groups.Add(element.Trim());
                                }
                            }
                        }
                    }

                    aboxReport.Groups = groups.Distinct().ToList();
                    aboxReport.Groups = aboxReport.Groups.Distinct().OrderBy(x => x).ToList();
                    break;

                default:
                    aboxReport.Groups.AddRange(objectWithProperties.Select(obj => obj.Properties.Where(x => x.Key == aboxReport.GroupColumn).Select(x => x.Value).First()));
                    aboxReport.Groups = aboxReport.Groups.Distinct().OrderBy(x => x).ToList();
                    break;
            }
        }

        #region Lógica de workflows

        // Obtener workflows de contenidos
        private void GetContentWorkflows(IEnumerable<Guid> ids)
        {
            var workflowsGuid = ids.Distinct();

            // Obtenemos los workflows no nulos
            Workflows = workflowsGuid.Select(guid => WorkflowService.GetWorkflow(guid)).Where(workflow => workflow != null).ToList();

            // Ordenamos los workflows por código
            if (Workflows.Count > 0)
            {
                Workflows = Workflows.OrderBy(x => x.Code).ToList();
            }
        }

        // Crea los grupos de workflows y estados para documentos
        private void MakeDocumentWorkflowsGroups(AboxReport aboxReport, IEnumerable<Document> documents, CurrentReport cReport)
        {
            var staticContentWorkflowLogsList = new List<StaticContentWorkflowLogs>();

            if (cReport != null)
            {
                cReport.LoadingWorkflowStates = false;
                cReport.GroupWorkCurrent = 0;
            }

            var count = 0;

            foreach (var workflow in Workflows)
            {
                var sInfos = WorkflowService.GetStateMachine(workflow).StatesInfo;
                var statesList = sInfos.Select(sinfo => sinfo.StateName).Distinct().ToList();

                foreach (var doc in documents.Where(x => x.WorkflowId == workflow.Id))
                {
                    OrderWorkflowLogsQO(doc, statesList, staticContentWorkflowLogsList, workflow);
                    count++;
                    if (cReport != null)
                    {
                        cReport.GroupWorkCurrent = count;
                        cReport.UpdateDatetime();
                    }
                }

                MakeWorkflowGroups(sInfos, staticContentWorkflowLogsList, aboxReport);
            }
            if (cReport != null) cReport.LoadingWorkflowStates = true;
            AboxReportUtil.StaticContentWorkflowLogs = staticContentWorkflowLogsList;
        }

        // Crea los grupos de workflows y estados para expedientes
        private void MakeCaseFolderWorkflowsGroups(AboxReport aboxReport, IEnumerable<CaseFolder> caseFolders, CurrentReport cReport)
        {
            var staticContentWorkflowLogsList = new List<StaticContentWorkflowLogs>();

            if (cReport != null)
            {
                cReport.LoadingWorkflowStates = false;
                cReport.GroupWorkCurrent = 0;
            }

            var count = 0;

            foreach (var workflow in Workflows)
            {
                var sInfos = WorkflowService.GetStateMachine(workflow).StatesInfo;
                var statesList = sInfos.Select(sinfo => sinfo.StateName).Distinct().ToList();

                foreach (var cs in caseFolders.Where(x => x.WorkflowId == workflow.Id))
                {
                    OrderWorkflowLogsQO(cs, statesList, staticContentWorkflowLogsList, workflow);
                    count++;
                    if (cReport != null)
                    {
                        cReport.GroupWorkCurrent = count;
                        cReport.UpdateDatetime();
                    }
                }

                MakeWorkflowGroups(sInfos, staticContentWorkflowLogsList, aboxReport);
            }

            if (cReport != null) cReport.LoadingWorkflowStates = true;
            AboxReportUtil.StaticContentWorkflowLogs = staticContentWorkflowLogsList;
        }

        // Crea los grupos de workflow para documentos
        private void MakeDocumentWorkflowsGroup(IEnumerable<Document> documents, CurrentReport cReport)
        {
            var staticContentWorkflowLogsList = new List<StaticContentWorkflowLogs>();

            if (cReport != null)
            {
                cReport.LoadingWorkflowStates = false;
                cReport.GroupWorkCurrent = 0;
            }

            var count = 0;

            foreach (var workflow in Workflows)
            {
                var sInfos = WorkflowStates.First(x => x.Key == workflow.Id).Value;
                var statesList = sInfos.Select(sinfo => sinfo.StateName).Distinct().ToList();

                foreach (var cs in documents.Where(x => x.WorkflowId == workflow.Id))
                {
                    OrderWorkflowLogsQO(cs, statesList, staticContentWorkflowLogsList, workflow);
                    count++;
                    if (cReport != null)
                    {
                        cReport.GroupWorkCurrent = count;
                        cReport.UpdateDatetime();
                    }
                }
            }

            if (cReport != null) cReport.LoadingWorkflowStates = true;
            AboxReportUtil.StaticContentWorkflowLogs = staticContentWorkflowLogsList;
        }

        // Crea los grupos de workflow para expedientes
        private void MakeCaseFolderWorkflowsGroup(IEnumerable<CaseFolder> caseFolders, CurrentReport cReport)
        {
            var staticContentWorkflowLogsList = new List<StaticContentWorkflowLogs>();

            if (cReport != null)
            {
                cReport.LoadingWorkflowStates = false;
                cReport.GroupWorkCurrent = 0;
            }

            var count = 0;

            foreach (var workflow in Workflows)
            {
                var sInfos = WorkflowStates.First(x => x.Key == workflow.Id).Value;
                var statesList = sInfos.Select(sinfo => sinfo.StateName).Distinct().ToList();

                foreach (var cs in caseFolders.Where(x => x.WorkflowId == workflow.Id))
                {
                    OrderWorkflowLogsQO(cs, statesList, staticContentWorkflowLogsList, workflow);
                    count++;
                    if (cReport != null)
                    {
                        cReport.GroupWorkCurrent = count;
                        cReport.UpdateDatetime();
                    }
                }
            }

            if (cReport != null) cReport.LoadingWorkflowStates = true;
            AboxReportUtil.StaticContentWorkflowLogs = staticContentWorkflowLogsList;
        }

        // Ordenar workflowLogs de contenidos
        private void OrderWorkflowLogs(StaticContent content, IEnumerable<StateInfo> sInfos, List<StaticContentWorkflowLogs> staticContentWorkflowLogsList, Workflow workflow)
        {
            var workflowLog = WorkflowService.FindWorkflowLogs(content);

            var sortedWorkflowLog = (from si in sInfos
                                     from log in workflowLog
                                     where si.StateName == log.CurrentState
                                     select log).ToList();

            staticContentWorkflowLogsList.Add(new StaticContentWorkflowLogs
            {
                Id = content.Id,
                WorkflowId = workflow.Id,
                WorkflowName = workflow.Name.ToString(),
                WorkflowLogs = sortedWorkflowLog
            });
        }

        // Ordenar workflowLogs de contenidos
        private void OrderWorkflowLogsQO(StaticContent content, List<string> sInfos, List<StaticContentWorkflowLogs> staticContentWorkflowLogsList, Workflow workflow)
        {


            var sortedWorkflowLog =
                WorkflowService.FindAllWorkflowsLogs()
                    .Where(log => log.TargetId == content.Id)
                    .AndRestrictionOn(log => log.CurrentState)
                    .IsIn(sInfos).OrderBy(log => log.DateState).Asc.List().ToList();

            staticContentWorkflowLogsList.Add(new StaticContentWorkflowLogs
            {
                Id = content.Id,
                WorkflowId = workflow.Id,
                WorkflowName = workflow.Name.ToString(),
                WorkflowLogs = sortedWorkflowLog
            });
        }

        // Ordenar grupos de workflows
        private static void MakeWorkflowGroups(IEnumerable<StateInfo> sInfos, List<StaticContentWorkflowLogs> staticContentWorkflowLogsList, AboxReport aboxReport)
        {
            foreach (var scwl in staticContentWorkflowLogsList)
            {
                foreach (var wl in scwl.WorkflowLogs)
                {
                    var groupName = string.Format("{0}¬{1} ♫ {2}", scwl.WorkflowId, scwl.WorkflowName, wl.CurrentState);

                    if (aboxReport.Groups.All(x => x != groupName))
                    {
                        aboxReport.Groups.Add(groupName);
                    }
                }
            }
        }

        #endregion

        private static List<ObjectWithProperties> GetGroupElements(AboxReport aboxReport, IEnumerable<ObjectWithProperties> objectWithProperties, string group)
        {
           var reference = aboxReport.GroupColumn;

            var aboxReportTypeFields = aboxReport.AboxReportType.AboxReportTypeFields.Where(x => x.Field.Code == reference);
            
            if (aboxReportTypeFields.Any())
            {
                reference = aboxReportTypeFields.First().Field.Type.ToLower();
            }

            var objs = new List<ObjectWithProperties>();
            WorkflowInfo workflowInfo;

            switch (reference)
            {
                case "Workflow":

                    if (string.IsNullOrEmpty(group)) return objs;

                    var objects = new List<ObjectWithProperties>();

                    foreach (var obj in objectWithProperties)
                    {
                        foreach (var prop in obj.Properties)
                        {
                            if (prop.Key == aboxReport.GroupColumn && prop.Value == group)
                            {
                                objects.Add(obj);
                            }
                        }
                    }

                    var diffe = new TimeSpan();

                    foreach (var obj in objects)
                    {
                        var workflowLogs = AboxReportUtil.StaticContentWorkflowLogs.First(x => x.Id.ToString() == obj.Id).WorkflowLogs;
                        var clone = obj.Clone();

                        foreach (var workflowLog in workflowLogs)
                        {
                            if (workflowLogs.Any(x => x.CurrentState == workflowLog.CurrentState))
                            {
                                var distincLogs = workflowLogs.GroupBy(x => x.CurrentState == workflowLog.CurrentState).Select(x => x.First());

                                for (int i = 0; i < distincLogs.Count(); i++)
                                {
                                    if (distincLogs.ElementAt(i).CurrentState == workflowLog.CurrentState)
                                    {
                                        var currentStates = workflowLogs.Where(x => x.CurrentState == workflowLog.CurrentState).OrderBy(x => x.DateState);
                                        var previousStates = workflowLogs.Where(x => x.PreviousState == workflowLog.CurrentState).OrderBy(x => x.DateState);
                                        double sum = 0;

                                        for (int j = 0; j < currentStates.Count(); j++)
                                        {
                                            if (j <= previousStates.Count() - 1)
                                            {
                                                diffe = currentStates.ElementAt(j).DateState.ToLocalTime() - previousStates.ElementAt(j).DateState.ToLocalTime();
                                            }
                                            else
                                            {
                                                diffe = DateTime.Now - currentStates.ElementAt(j).DateState.ToLocalTime();
                                            }

                                            double milliSeconds = diffe.TotalMilliseconds;

                                            if (milliSeconds < 0)
                                            {
                                                milliSeconds = milliSeconds * -1;
                                            }

                                            sum += milliSeconds;
                                        }

                                        DateTime dt = new DateTime().Add(TimeSpan.FromMilliseconds(sum));
                                        clone.Properties[workflowLog.CurrentState] = dt.ToString();


                                    }
                                }
                            }    
                        }

                        objs.Add(clone);
                    }

                    break;

                case "HistoryStates":

                    workflowInfo = AboxReportUtil.GetWorkflowInfo(group);
                    var diff = new TimeSpan();

                    foreach (var obj in objectWithProperties.Where(x => x.WorkflowId == workflowInfo.Id))
                    {
                        var workflowLogs = AboxReportUtil.StaticContentWorkflowLogs.First(x => x.Id.ToString() == obj.Id).WorkflowLogs;
                        var clone = obj.Clone();

                        if (workflowLogs.Any(x => x.CurrentState == workflowInfo.GroupName))
                        {
                            var distincLogs = workflowLogs.GroupBy(x => x.CurrentState == workflowInfo.GroupName).Select(x => x.First());

                            for (int i = 0; i < distincLogs.Count(); i++)
                            {
                                if (distincLogs.ElementAt(i).CurrentState == workflowInfo.GroupName)
                                {
                                    var currentStates = workflowLogs.Where(x => x.CurrentState == workflowInfo.GroupName).OrderBy(x => x.DateState);
                                    var previousStates = workflowLogs.Where(x => x.PreviousState == workflowInfo.GroupName).OrderBy(x => x.DateState);
                                    double sum = 0;

                                    for (int j = 0; j < currentStates.Count(); j++)
                                    {
                                        if(j <= previousStates.Count() - 1)
                                        {
                                            diff = currentStates.ElementAt(j).DateState.ToLocalTime() - previousStates.ElementAt(j).DateState.ToLocalTime();
                                        }
                                        else
                                        {
                                            diff = DateTime.Now - currentStates.ElementAt(j).DateState.ToLocalTime();
                                        }

                                        double milliSeconds = diff.TotalMilliseconds;

                                        if (milliSeconds < 0)
                                        {
                                            milliSeconds = milliSeconds * -1;
                                        }

                                        sum += milliSeconds;
                                    }

                                    DateTime dt = new DateTime().Add(TimeSpan.FromMilliseconds(sum));
                                    clone.Properties["HistoryStates"] = dt.ToString();

                                    if (clone.Properties.ContainsKey("WorkflowStateDate"))
                                    {
                                        clone.Properties["WorkflowStateDate"] = workflowLogs.Last(x => x.CurrentState == workflowInfo.GroupName).DateState.ToLocalTime().ToString();
                                    }
                                }
                            }

                            objs.Add(clone);
                        }
                    }

                    break;

                case "WorkflowState":

                    workflowInfo = AboxReportUtil.GetWorkflowInfo(group);

                    objs.AddRange(objectWithProperties.Where(x => x.WorkflowId == workflowInfo.Id).Where(obj => workflowInfo.GroupName == obj.Properties["WorkflowState"]));

                    if (aboxReport.Columns.ContainsKey("WorkflowStateDate"))
                    {
                        foreach (var obj in objectWithProperties.Where(x => x.WorkflowId == workflowInfo.Id))
                        {
                            var workflowLogs = AboxReportUtil.StaticContentWorkflowLogs.First(x => x.Id.ToString() == obj.Id).WorkflowLogs;

                            if (workflowLogs.Any(x => x.CurrentState == workflowInfo.GroupName))
                            {
                                for (int i = 0; i < workflowLogs.Count; i++)
                                {
                                    if (workflowLogs[i].CurrentState == workflowInfo.GroupName)
                                    {
                                        obj.Properties["WorkflowStateDate"] = workflowLogs[i].DateState.ToLocalTime().ToString();
                                    }
                                }
                            }
                        }
                    }

                    break;

                case "multiplemasterlist":

                    foreach (var obj in objectWithProperties)
                    {
                        foreach (var p in obj.Properties)
                        {
                            if (p.Key == aboxReport.GroupColumn)
                            {
                                foreach (var element in p.Value.Split('.'))
                                {
                                    if (element.Trim() == group)
                                    {
                                        objs.Add(obj);
                                    }
                                }
                            }
                        }
                    }

                    break;

                default:

                    foreach (var obj in objectWithProperties)
                    {
                        foreach (var prop in obj.Properties)
                        {
                            if (prop.Key == aboxReport.GroupColumn && prop.Value == group)
                            {
                                objs.Add(obj);
                            }
                        }
                    }

                    break;
            }
            
            return objs;
        }
    }
}