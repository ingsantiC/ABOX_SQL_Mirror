namespace Adapting.AboxReport.Services
{
    using Scheduler;
    using Common.Logging;
    using System.Collections.Specialized;
    using System.Globalization;
    using System.Reflection;
    using System.Security.Principal;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using Common.Culture;
    using Common.Lucene;
    using Common.Providers;
    using Core.Contents;
    using Core.Membership;
    using Core.Web.Helpers;
    using Core.Web.Settings;
    using Core.Workflow;
    using Document.Services;
    using Network.Services;
    using Lucene.Net.Search;
    using Microsoft.Practices.ServiceLocation;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Data;
    using Core.Metadata;
    using Domain;
    using System.IO;
    using System.Text;
    using Common.Util;
    using Document;
    using Document.Domain;
    using Helpers;
    using File = Core.Contents.File;

    public class AboxReportsService : IAboxReportsService
    {
        public AboxReportsService(IRepository<AboxReport> aboxReportRepository, IRepository<AboxReportType> aboxReportTypeRepository, IRepository<RowOrder> rowOrderRepository, IRepository<AboxReportTypeField> aboxReportTypeFieldRepository, IRepository<AboxReportCategory> aboxReportCategoryRepository)
        {
            AboxReportRepository = aboxReportRepository;
            AboxReportTypeRepository = aboxReportTypeRepository;
            RowOrderRepository = rowOrderRepository;
            AboxReportTypeFieldRepository = aboxReportTypeFieldRepository;
            _aboxReportCategoryRepository = aboxReportCategoryRepository;
        }

        private IRepository<AboxReport> AboxReportRepository { get; set; }
        private IRepository<AboxReportType> AboxReportTypeRepository { get; set; }
        private IRepository<RowOrder> RowOrderRepository { get; set; }
        private IRepository<AboxReportTypeField> AboxReportTypeFieldRepository { get; set; }
        private readonly IRepository<AboxReportCategory> _aboxReportCategoryRepository;


        public IReportGenerator ReportGeneratorService { get; set; }
        public IReportService ReportService { get; set; }
        public ISortReportService SortReportService { get; set; }

        private List<string> ListErrorCriteria;

        private IContentService _ContentService;
        private IContentService ContentService
        {
            get { return _ContentService ?? (_ContentService = ServiceLocator.Current.GetInstance<IContentService>()); }
        }

        private IRepositoryService _RepositoryService;
        private IRepositoryService RepositoryService
        {
            get { return _RepositoryService ?? (_RepositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>()); }
        }

        private ISearchService _SearchService;
        private ISearchService SearchService
        {
            get { return _SearchService ?? (_SearchService = ServiceLocator.Current.GetInstance<ISearchService>()); }
        }

        private IDocumentService _DocumentService;
        private IDocumentService DocumentService
        {
            get { return _DocumentService ?? (_DocumentService = ServiceLocator.Current.GetInstance<IDocumentService>()); }
        }

        private IUserService _UserService;
        private IUserService UserService
        {
            get { return _UserService ?? (_UserService = ServiceLocator.Current.GetInstance<IUserService>()); }
        }

        private readonly ILogger logger = LogService.GetLogger(typeof(ExecuteReportAutomaticJob));

        #region IAboxReportsService Members

        public void Initialize()
        {
        }

        public AboxReportType SaveOrUpdateAboxReportType(AboxReportType aboxReportType)
        {
            AboxReportType result = AboxReportTypeRepository.SaveOrUpdate(aboxReportType);

            foreach (var aboxReportTypeField in result.AboxReportTypeFields)
            {
                SaveOrUpdateAboxReportTypeField(aboxReportTypeField);
            }

            return result;
        }

        public AboxReportType GetAboxReportType(Guid id)
        {
            AboxReportType aboxReportType = AboxReportTypeRepository.Get(id);
            var aboxReportTypeFields = AboxReportTypeFieldRepository.FindAll();
            aboxReportType.AboxReportTypeFields = aboxReportTypeFields.Where(x => x.AboxReportType.Id == aboxReportType.Id).ToList();
            return aboxReportType;
        }

        public AboxReportType GetAboxReportType(string code)
        {
            AboxReportType aboxReportType = AboxReportTypeRepository.FindAll().FirstOrDefault(x => x.Code.ToLower() == code.ToLower());
            if (aboxReportType == null)
            {
                return null;
            }
            var aboxReportTypeFields = AboxReportTypeFieldRepository.FindAll();
            aboxReportType.AboxReportTypeFields = aboxReportTypeFields.Where(x => x.AboxReportType.Id == aboxReportType.Id).ToList();
            return aboxReportType;
        }

        public AboxReportType FindAboxReportTypeByCode(string code)
        {
            return AboxReportTypeRepository.FindOne(x => x.Code == code);
        }

        public IQueryable<AboxReportType> FindAllAboxReportType()
        {
            return AboxReportTypeRepository.FindAll();
        }

        public void DeleteAboxReportType(AboxReportType aboxReportType)
        {
            int count = aboxReportType.AboxReportTypeFields.Count - 1;
            for (int i = count; i >= 0; i--)
            {
                AboxReportTypeFieldRepository.Delete(aboxReportType.AboxReportTypeFields[i]);
            }

            AboxReportTypeRepository.Delete(aboxReportType);
        }

        public AboxReportType GetAboxReportTypeByCodeExceptActual(string code, Guid id)
        {
            return AboxReportTypeRepository.FindAll().Where(x => x.Code == code && x.Id != id).FirstOrDefault();
        }

        public AboxReport SaveOrUpdateAboxReport(AboxReport aboxReport)
        {
            IQueryable<RowOrder> rowOrders = RowOrderRepository.FindAll().Where(x => x.AboxReport.Id == aboxReport.Id);

            foreach (var rowOrder in rowOrders)
            {
                if (!aboxReport.RowsOrder.Any(x => x.OrderName == rowOrder.OrderName))
                {
                    RowOrderRepository.Delete(rowOrder);
                }
            }

            AboxReport saveOrUpdate = AboxReportRepository.SaveOrUpdate(aboxReport);

            foreach (RowOrder rowOrder in saveOrUpdate.RowsOrder)
            {
                rowOrder.AboxReport = aboxReport;
                SaveOrUpdateRowOrder(rowOrder);
            }

            return saveOrUpdate;
        }

        public AboxReport GetAboxReport(Guid id)
        {
            AboxReport aboxReport = AboxReportRepository.Get(id);

            return GetAboxReport(aboxReport);
        }

        private AboxReport GetAboxReport(AboxReport aboxReport)
        {
            if (aboxReport != null)
            {
                IQueryable aboxReportTypeFields = AboxReportTypeFieldRepository.FindAll();

                List<AboxReportTypeField> fields =
                    aboxReportTypeFields.Cast<AboxReportTypeField>().Where(
                        x => x.AboxReportType.Id == aboxReport.AboxReportType.Id).ToList();
                IOrderedEnumerable<AboxReportTypeField> reportTypeFields = fields.OrderBy(x => x.Position);
                aboxReport.AboxReportType.AboxReportTypeFields = new List<AboxReportTypeField>();

                foreach (AboxReportTypeField aboxReportTypeField in reportTypeFields)
                {
                    aboxReport.AboxReportType.AboxReportTypeFields.Add(aboxReportTypeField);
                }

                var rowOrders = RowOrderRepository.FindAll();

                if (rowOrders.Count() > 0)
                {
                    aboxReport.RowsOrder = rowOrders.Where(x => x.AboxReport.Id == aboxReport.Id).ToList();
                }
            }
            return aboxReport;
        }

        public AboxReport GetAboxReport(string code)
        {
            AboxReport aboxReport = AboxReportRepository.FirstOrDefault(x => x.Code!=null && x.Code.Equals(code));

            return GetAboxReport(aboxReport);
        }

        public AboxReport FindAboxReportByCode(string code)
        {
            AboxReport aboxReport = AboxReportRepository.FindOne(x => x.Code == code);

            if (aboxReport == null)
            {
                return null;
            }

            var rowOrders = RowOrderRepository.FindAll();

            IQueryable aboxReportTypeFields = AboxReportTypeFieldRepository.FindAll();

            foreach (var aboxReportTypeField in aboxReportTypeFields.Cast<AboxReportTypeField>().Where(x => x.AboxReportType.Id == aboxReport.AboxReportType.Id))
            {
                aboxReport.AboxReportType.AboxReportTypeFields.Add(aboxReportTypeField);
            }

            if (rowOrders.Count() > 0)
            {
                aboxReport.RowsOrder = rowOrders.Where(x => x.AboxReport.Id == aboxReport.Id).ToList();
            }

            return aboxReport;
        }

        public IQueryable<AboxReport> FindAllAboxReport()
        {
            var aboxReports = AboxReportRepository.FindAll();
            var rowOrders = RowOrderRepository.FindAll();

            foreach (AboxReport aboxReport in aboxReports)
            {
                aboxReport.RowsOrder = new List<RowOrder>();
                var rowsOrder = rowOrders.Where(x => x.AboxReport.Id == aboxReport.Id).ToList();
                aboxReport.RowsOrder = rowsOrder;
            }

            return aboxReports;
        }

        public void DeleteAboxReport(AboxReport aboxReport)
        {
            IQueryable<RowOrder> rowOrders = RowOrderRepository.FindAll().Where(x => x.AboxReport.Id == aboxReport.Id);

            foreach (var rowOrder in rowOrders)
            {
                RowOrderRepository.Delete(rowOrder);
            }

            AboxReportRepository.Delete(aboxReport);
        }

        public AboxReport GetAboxReportByCodeExceptActual(string code, Guid id)
        {
            return AboxReportRepository.FindAll().Where(x => x.Code == code && x.Id != id).FirstOrDefault();
        }

        public void DuplicateReport(Guid id)
        {
            AboxReport aboxReport = GetAboxReport(id);

            AboxReport deepClone = new AboxReport();

            deepClone.Code = string.Format("{0} (Copia)", aboxReport.Code);
            deepClone.Name = string.Format("{0} (Copia)", aboxReport.Name);

            deepClone.Description = aboxReport.Description;

            deepClone.SavedSearch = aboxReport.SavedSearch;
            deepClone.AboxReportType = aboxReport.AboxReportType;
            deepClone.DocumentType = aboxReport.DocumentType;

            foreach (var rowOrder in aboxReport.RowsOrder)
            {
                RowOrder newRowOrder = new RowOrder();

                newRowOrder.AboxReport = deepClone;

                newRowOrder.AboxReportTypeField = new AboxReportTypeField();
                newRowOrder.AboxReportTypeField = rowOrder.AboxReportTypeField;

                newRowOrder.OrderName = rowOrder.OrderName;
                newRowOrder.SortType = rowOrder.SortType;

                deepClone.RowsOrder.Add(newRowOrder);
            }

            SaveOrUpdateAboxReport(deepClone);
        }

        public void DuplicateReportType(Guid id)
        {
            AboxReportType aboxReportType = GetAboxReportType(id);

            AboxReportType deepClone = new AboxReportType();

            deepClone.Code = string.Format("{0} (Copia)", aboxReportType.Code);
            deepClone.Name = string.Format("{0} (Copia)", aboxReportType.Name);

            deepClone.Entity = aboxReportType.Entity;

            deepClone.Description = aboxReportType.Description;
            if (aboxReportType.AboxReportTypeFields != null)
            {
                foreach (var fields in aboxReportType.AboxReportTypeFields)
                {
                    var aboxReportTypeField = new AboxReportTypeField() { AboxReportType = deepClone,Field = fields.Field,Hidden = fields.Hidden,Position = fields.Position};
                    SaveOrUpdateAboxReportTypeField(aboxReportTypeField);
                }
            }

            SaveOrUpdateAboxReportType(deepClone);
        }

        public AboxReportTypeField SaveOrUpdateAboxReportTypeField(AboxReportTypeField aboxReportTypeField)
        {
            return AboxReportTypeFieldRepository.SaveOrUpdate(aboxReportTypeField);
        }

        public IQueryable<AboxReportTypeField> FindAllAboxReportTypeFields()
        {
            return AboxReportTypeFieldRepository.FindAll();
        }

        public void DeleteAboxReportTypeFields(AboxReportType aboxReportType, Field field)
        {
            // Si tiene RowOrder Asociado a el field a borrar también lo borra.
            if (RowOrderRepository.FindAll().Any(x => x.AboxReportTypeField.Field.Id == field.Id))
            {
                RowOrderRepository.Delete(RowOrderRepository.FindAll().First(x => x.AboxReportTypeField.Field.Id == field.Id));
            }

            AboxReportTypeField aboxReportTypeFieldToDelete = aboxReportType.AboxReportTypeFields.First(x => x.Field.Id == field.Id);

            int aboxReportTypeFieldToDeletePosition = aboxReportTypeFieldToDelete.Position;

            AboxReportTypeFieldRepository.Delete(aboxReportTypeFieldToDelete);

            IEnumerable<AboxReportTypeField> aboxReportTypeFields = aboxReportType.AboxReportTypeFields.Where(x => x.Position > aboxReportTypeFieldToDeletePosition);

            foreach (var aboxReportTypeField in aboxReportTypeFields)
            {
                aboxReportTypeField.Position = aboxReportTypeField.Position - 1;
            }
        }

        public RowOrder SaveOrUpdateRowOrder(RowOrder rowOrder)
        {
            return RowOrderRepository.SaveOrUpdate(rowOrder);
        }

        public IQueryable<RowOrder> FindAllRowsOrder()
        {
            return RowOrderRepository.FindAll();
        }

        public void DeleteRowOrder(RowOrder rowOrder)
        {
            RowOrderRepository.Delete(rowOrder);
        }

        public AboxReportCategory SaveAboxReportCategory(AboxReportCategory aboxReportCategory)
        {
            return _aboxReportCategoryRepository.SaveOrUpdate(aboxReportCategory);
        }

        public AboxReportCategory GetAboxReportCategory(Guid id)
        {
            return _aboxReportCategoryRepository.Get(id);
        }

        public AboxReportCategory GetAboxReportCategory(string code)
        {
            IQueryable<AboxReportCategory> aboxReportCategories = _aboxReportCategoryRepository.FindAll().Where(x => x.Code == code);

            if (aboxReportCategories.Count() > 0)
            {
                return aboxReportCategories.First();
            }

            return null;
        }

        public IQueryable<AboxReportCategory> FindAllAboxReportCategories()
        {
            return _aboxReportCategoryRepository.FindAll();
        }

        public void DeleteAboxReportCategory(AboxReportCategory aboxReportCategory)
        {
            _aboxReportCategoryRepository.Delete(aboxReportCategory);
        }
        #endregion



        //todo: Metodos para el ijob
        private CurrentReport cReport;
        public Document CreateDocumentForAutomatic(AboxReport aboxReport)
        {
            //por alguna razon no esta trayendo bien el tipo
            var aboxReportCompleto = GetAboxReport(aboxReport.Id);
            bool isNew;
            cReport = CreateCurrentReport(aboxReport.Code, out isNew);

            cReport.Starting = true;
            cReport.UpdateDatetime();
            var document = CreateReportDocument(aboxReport);
            document.WorkflowStateDate = DateTime.Now;
            try
            {

                var listReport = GenerateReport(aboxReport, GetQuery(aboxReport));
                if (cReport.IsDeleting)
                {
                    AboxReportHelper.ReportUsersMap["partner"].Remove(cReport);
                    return null;
                }
                if (ListErrorCriteria != null && ListErrorCriteria.Any())
                {
                    aboxReport.Description =
                    string.Format("los siguientes criterios no se tuvieron en cuenta para la busqueda {0}", string.Join(", ", ListErrorCriteria));
                }

                if (!aboxReport.Columns.Any())
                {
                    var columns = aboxReportCompleto.AboxReportType.AboxReportTypeFields.Where(x => !x.Hidden).OrderBy(x => x.Position).ToDictionary(field => Utils.AboxReportUtil.GetRealCode(field.Field.Code), field => field.Field.Name.ToString());
                    aboxReport.Columns = columns;
                }
                else
                {
                    aboxReport.Columns = aboxReport.Columns.ToDictionary(column => Utils.AboxReportUtil.GetRealCode(column.Key), column => column.Value);
                }

                //Asignamos metadatos de captura
                SetCaptureData(document);
                DocumentService.SetRegistryCaptureValues(document, DocumentCaptureMetadata.FormNewCode, document.Code);

                var documentNew = SaveReportAsDocument(aboxReport, listReport, document);
                cReport.LoadingActions = true;
                cReport.SavingReport = true;
                AboxReportHelper.ReportUsersMap["partner"].Remove(cReport);
                return documentNew;

            }
            catch (Exception e)
            {
                this.logger.Error("Error al crear el documento desde el JOB {0}, detalle: {1}", e.Message, e.InnerException.Message);
            }
            return null;
        }

        private const string UserName = "partner";

        private CurrentReport CreateCurrentReport(string reportCode, out bool isNew)
        {
            isNew = true;
            if (AboxReportHelper.ReportUsersMap == null)
            {
                AboxReportHelper.ReportUsersMap = new Dictionary<string, List<CurrentReport>>();
            }

            //!AboxReportHelper.CurrentReports.Any(x => x.AboxReport.Code == aboxReport.Code))

            if (!AboxReportHelper.ReportUsersMap.ContainsKey(UserName))
            {
                var currentReport = new CurrentReport
                {
                    AboxReport = { Code = reportCode },
                    Preview = null,
                    IsExecuting = true,
                    WorkCurrent = 0,
                    GroupWorkCurrent = 0,
                    IsInMemory = true,
                    IsDeleting = false,
                    Automatic = true,
                    Author = "partner"
                };

                List<CurrentReport> currentReports = new List<CurrentReport>();
                currentReports.Add(currentReport);

                AboxReportHelper.ReportUsersMap.Add(UserName, currentReports);
                return currentReport;
            }
            else
            {
                if (AboxReportHelper.ReportUsersMap[UserName].Any(x => x.AboxReport.Code == reportCode))
                {
                    CurrentReport cr = AboxReportHelper.ReportUsersMap[UserName].First(x => x.AboxReport.Code == reportCode);
                    isNew = false;
                    return cr;
                }
                else
                {
                    var currentReport = new CurrentReport
                    {
                        AboxReport = { Code = reportCode },
                        Preview = { ReportCode = reportCode, Author = "partner" },
                        IsExecuting = true,
                        WorkCurrent = 0,
                        GroupWorkCurrent = 0,
                        IsInMemory = true,
                        IsDeleting = false,
                        Automatic = true
                    };

                    AboxReportHelper.ReportUsersMap[UserName].Add(currentReport);

                    return currentReport;
                }
            }
        }

        private void SetReportDocumentFile(Document document, AboxReport aboxReport, List<ObjectWithProperties> report, string type)
        {
            try
            {
                Guid guid = new Guid();

                switch (type.ToLower())
                {
                    case "pdf":

                        var pdfFile = ReportGeneratorService.GeneratePdfReport(aboxReport, report, true);

                        if (pdfFile.Length > 0)
                        {
                            var name = Path.GetFileName(string.Concat(aboxReport.Name, ".pdf"));

                            var file = new File
                            {
                                Code = document.Code + "_" + DateTime.Now.Ticks,
                                MimeType = MimeHelper.MimeType(name),
                                Path = guid + "_" + name,
                                Size = pdfFile.Length,
                                Name = name.Shorten(250),
                                RepositoryName = DocumentModule.DocumentRepository
                            };

                            Stream stream = new MemoryStream(pdfFile);

                            SaveFileInDocumentRepository(file, document, name, stream);
                        }

                        break;

                    case "csv":
                        var csvFile = ReportGeneratorService.GenerateCsvReport(aboxReport, report, true);
                        if (!string.IsNullOrEmpty(csvFile))
                        {
                            var name = Path.GetFileName(string.Concat(aboxReport.Name, ".csv"));

                            var file = new File
                            {
                                MimeType = MimeHelper.MimeType(name),
                                Code = guid.ToString(),
                                Path = guid + "_" + name,
                                Size = csvFile.Length,
                                Name = name.Shorten(250),
                                RepositoryName = DocumentModule.DocumentRepository
                            };

                            MemoryStream mStream = new MemoryStream(ASCIIEncoding.Default.GetBytes(csvFile));
                            Stream stream = mStream;
                            SaveFileInDocumentRepository(file, document, name, stream);
                        }

                        break;
                }
            }
            catch (Exception e)
            {

                this.logger.Error("Error \"SetReportDocumentFile\" {0}, detalle: {1}", e.Message, e.InnerException.Message);
            }

        }

        private void SaveFileInDocumentRepository(File file, Document document, string name, Stream stream)
        {
            file.DateCreated = DateTime.Now.ToUniversalTime();
            file.Parent = document;

            if (file.Code.Length > 60)
            {
                file.Code = file.Code.Shorten(60).Sanitize();
            }

            // Lo almacenamos en el directorio definitivo
            ContentService.SaveFile(file);
            file.Path = file.Id + "_" + name;
            RepositoryService.GetRepository(DocumentModule.DocumentRepository).SaveContent(stream, file);
            stream.Close();

            ContentService.SaveFile(file, true);

            document.MainFile = file;
        }

        private Query GetQuery(AboxReport aboxReport)
        {
            try
            {
                var dic =
                    new ValueProviderDictionary(null)
                        { { "actualModule" , aboxReport.AboxReportType.Entity },
                          { "entity", aboxReport.AboxReportType.Entity },
                          { "@operator", aboxReport.SavedSearch.Operator },
                          { "savedSearchId", aboxReport.SavedSearch.Id }
                        };

                AddQueryStringToDictionary(dic, aboxReport.SavedSearch.SearchUrl);
                dic.Add("Id", aboxReport.Id.ToString());

                var type = EntityRegistry.GetType(aboxReport.AboxReportType.Entity);

                var criterias = SearchHelper.GetCriterionsByEntity(type);

                var bindingContext = new ModelBindingContext() { ModelName = "foo", ValueProvider = dic };


                foreach (var criteria in criterias)
                {
                    try
                    {
                        criteria.ModuleName = dic["actualModule"].ToString();
                        criteria.BindModel(null, bindingContext);
                    }
                    catch (Exception)
                    {
                        if (ListErrorCriteria == null)
                        {
                            ListErrorCriteria = new List<string>();
                        }
                        ListErrorCriteria.Add(criteria.Name);
                        criterias.Remove(criteria);
                    }

                }


                var contextOperator = dic["@operator"].ToString() == "Or" ? BooleanClause.Occur.SHOULD : BooleanClause.Occur.MUST;
                BooleanQuery booleanQuery = null;
                BooleanQuery.SetMaxClauseCount(int.MaxValue);

                foreach (var criteria in criterias)
                {
                    var criteriaQuery = criteria.Query;

                    if (criteriaQuery != null)
                    {
                        if (booleanQuery == null)
                        {
                            booleanQuery = new BooleanQuery(true);
                        }

                        if (criteria.SelectedOperator == OperatorSearchType.NotEqual)
                        {
                            booleanQuery.Add(criteriaQuery, BooleanClause.Occur.MUST_NOT);
                        }
                        else
                        {
                            booleanQuery.Add(criteriaQuery, contextOperator);
                        }

                    }
                }

                return booleanQuery;
            }
            catch (Exception)
            {
                return null;
            }

        }

        private static void AddQueryStringToDictionary(ValueProviderDictionary dictionary, string queryString)
        {
            NameValueCollection dic = HttpUtility.ParseQueryString(queryString);
            foreach (string val in dic.AllKeys)
            {
                dictionary.Add(val, dic[val]);
            }
        }

        private List<ObjectWithProperties> GenerateReport(AboxReport aboxReport, Query query)
        {
            Type entity = EntityRegistry.GetType(aboxReport.AboxReportType.Entity);

            MethodInfo searchMethod = SearchService.GetType().GetMethod("SearchPaginatedLimited",
                                                                            new[]
                                                                                {
                                                                                    typeof (Query),
                                                                                    typeof (int),
                                                                                    typeof (int),
                                                                                    typeof (int)
                                                                                }).MakeGenericMethod(entity);

            var results = searchMethod.Invoke(SearchService, new object[] { query, 1, -1, 50000 });

            cReport.SearchContents = true;
            cReport.UpdateDatetime();

            var report = new List<ObjectWithProperties>();
            if (results != null)
            {
                switch (aboxReport.AboxReportType.Entity.ToLower())
                {
                    case "document":
                        {
                            var documents = (IEnumerable<Document>)results;
                            cReport.LoadingWorkflow = true;
                            cReport.UpdateDatetime();
                            report = ReportService.GetDocumentsReport(aboxReport, documents);
                            if (!cReport.IsDeleting)
                            {
                                cReport.LoadingContents = true;
                                cReport.UpdateDatetime();
                                report = SortReportService.SortReport(aboxReport, report);
                                cReport.SortingContents = true;
                                cReport.UpdateDatetime();
                                report = ReportService.GetDocumentGroupsAllExport(aboxReport, report, documents);
                                cReport.GroupingContents = true;
                                cReport.UpdateDatetime();
                            }

                        }
                        break;
                    case "casefolder":
                        {
                            var caseFolders = (IEnumerable<CaseFolder>)results;
                            cReport.LoadingWorkflow = true;
                            cReport.UpdateDatetime();
                            report = ReportService.GetCaseFoldersReport(aboxReport, caseFolders);
                            if (!cReport.IsDeleting)
                            {
                                cReport.LoadingContents = true;
                                cReport.UpdateDatetime();
                                report = SortReportService.SortReport(aboxReport, report);
                                cReport.SortingContents = true;
                                cReport.UpdateDatetime();
                                report = ReportService.GetCaseFolderGroupsAllExport(aboxReport, report, caseFolders);
                                cReport.GroupingContents = true;
                                cReport.UpdateDatetime();
                            }
                        }
                        break;
                    case "folder":
                        {
                            var folders = (IEnumerable<Folder>)results;
                            cReport.LoadingWorkflow = true;
                            cReport.UpdateDatetime();
                            report = ReportService.GetFoldersReport(aboxReport, folders);
                            if (!cReport.IsDeleting)
                            {
                                cReport.LoadingContents = true;
                                cReport.UpdateDatetime();
                                report = SortReportService.SortReport(aboxReport, report);
                                cReport.SortingContents = true;
                                cReport.UpdateDatetime();
                                report = ReportService.GetFolderGroupsAllExport(aboxReport, report, folders);
                                cReport.GroupingContents = true;
                                cReport.UpdateDatetime();
                            }
                        }
                        break;
                }
            }

            if (report != null)
            foreach (var r in report) { r.Exportable = true; }

            return report;
        }

        public Document SaveReportAsDocument(AboxReport aboxReport, List<ObjectWithProperties> report, Document document)
        {
            try
            {
                if (document.EntityType.AssociatedWorkflowId != Guid.Empty)
                {
                    InitializeDocumentWorkflow(document);
                }

                SetRecordsProperties(document);
                DocumentService.SaveDocument(document, true, false);
                SetReportDocumentFile(document, aboxReport, report, aboxReport.TypeAnnex);
                DocumentService.SaveDocument(document, true, true);

                return document;
            }
            catch (Exception exception)
            {
                logger.Error(exception.Message);
            }
            return null;
        }

        private Document CreateReportDocument(AboxReport aboxReport)
        {
            var document = new Document();

            document.Code = string.Format("{0}-{1}", DateTime.Now.ToLocalTime().ToString("yyyyMMdd"), aboxReport.Code);
            document.Title = new CultureString(Thread.CurrentThread.CurrentCulture.ToString(), string.Format("{0} {1}", aboxReport.Name, DateTime.Now.ToLocalTime()));
            document.Name = string.Format("{0} {1}", aboxReport.Name, DateTime.Now.ToLocalTime());

            document.Description =
                new CultureString(Thread.CurrentThread.CurrentCulture.ToString(), 
                    string.Format("{0} Este documento ha sido creado automáticamente a partir del informe con código: {1}. <br>",
                    string.IsNullOrEmpty(aboxReport.Description) ? aboxReport.Description + "<br>" : aboxReport.Description,
                    aboxReport.Code));

            document.Author = "partner";

            if (aboxReport.DocumentType != null)
            {
                var docType = DocumentService.GetDocumentType(aboxReport.DocumentType.Id);
                document.EntityType = docType;
                document.Parent = docType.DefaultFolder;
            }

            if (document.EntityType.AssociatedWorkflowId != Guid.Empty)
            {
                var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
                document.EntityType.Workflow = workflowService.GetWorkflow(document.EntityType.AssociatedWorkflowId);
            }

            document.VersionSerieId = Guid.NewGuid();
            document.VersionLabel = "1.0";
            document.VersionDetail = "Original document";
            document.IsActiveVersion = true;

            document.Mode = DocumentRegistryMode.Normal;

            return document;
        }

        private static void SetRecordsProperties(Document document)
        {
            if (DocumentSettings.Current.HasRecords && ((DocumentType)document.EntityType).Record && document.MainFile != null)
            {
                document.IsRecord = true;
                document.RecordDateCreated = DateTime.Now.ToUniversalTime();
                document.RecordAuthor = document.Author;
                document.RecordDateHashChecked = DateTime.Now.ToUniversalTime();
            }
        }

        private void SetCaptureData(Document document)
        {
            var deviceCode = DocumentCaptureMetadata.FormNewCode;
            var deviceName = DocumentCaptureMetadata.FormNewName;

            DocumentService.SetCaptureValues(document, deviceCode, deviceName);
        }

        private void InitializeDocumentWorkflow(Document document)
        {
            var workflowService = ServiceLocator.Current.GetInstance<IWorkflowService>();
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            if (document.WorkflowId != Guid.Empty)
            {
                if (string.IsNullOrEmpty(document.WorkflowState))
                {
                    var initialState = workflowService.GetAllPossibleInitialStates(document).FirstOrDefault();
                    if (initialState != null)
                    {
                        document.WorkflowState = initialState.StateName;
                    }
                }

                IPrincipal user = new UserPrincipal(userService.GetUser("partner"));

                var context = new WorkflowContextBase()
                {
                    Content = document,
                    User = user,
                    Comments = new CultureString(CultureInfo.CurrentUICulture.Name, "Inicio del workflow")/*Este mensaje debe ser reemplazado por Html.Resource("Document, WorkflowInit")
                                                                                                           , pero como hasta ahora no se ha implementado un sistema para el manejo de las estiquetas
                                                                                                           en la capa de negocio, se ha colocado la cadena fija*/
                };

                workflowService.OnCreateItemWithWorkflow(document, context);
            }
        }

        private static string GetRelatedCompletePath(Document document)
        {
            var uri = System.Web.HttpContext.Current.Request.Url;
            var url = uri.AbsoluteUri;

            var split = url.Split('/');
            string path = url.Split('/')[3];
            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? "/Document/Documents/Show/" : string.Format("/{0}/Document/Documents/Show/", path);

            string completePath = string.Format("{0}//{1}{2}{3}", split[0], split[2], showPath, document.Code);
            return completePath;
        }
    }
}