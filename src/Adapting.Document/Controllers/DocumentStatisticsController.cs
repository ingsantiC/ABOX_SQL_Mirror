using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Mvc;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Document.Controllers
{
    using Adapting.Common.Attributes;
    using Adapting.Core.Web.ActionFilters;
    using Adapting.Core.Web.Models;
    using Adapting.Core.Web.Settings;
    using Adapting.Document.Models;
    using Adapting.Document.Services;
    using Syncfusion.EJ.Export;
    using Syncfusion.JavaScript.Models;
    using Syncfusion.JavaScript;
    using Syncfusion.XlsIO;
    using System.IO;
    using System.Web.Script.Serialization;
    using Syncfusion.JavaScript.DataSources;
    using Adapting.Document.Domain;
    using static Adapting.Document.Controllers.CompressController;
    using Adapting.Core.Web.Extensions;
    using Adapting.Common.NH;
    using System.Xml.Serialization;
    using System.Xml;
    using Adapting.Core.Metadata;
    using NHibernate;
    using NHibernate.Criterion;
    using Adapting.Document.Domain.Compress;
    using Adapting.Core.Web.Controllers;
    using Adapting.Common.Interfaces;
    using Adapting.Common.Util;


    [Area("Document")]
    [ManagesEntity("DocumentStatistics")]
    public class DocumentStatisticsController : CommonController<CaseFolder, Guid, CompressListViewModel, CompressFormViewModel>
    {
        private IDocumentService _DocumentService;

        private IDocumentService DocumentService
        {
            get { return _DocumentService ?? (_DocumentService = ServiceLocator.Current.GetInstance<IDocumentService>()); }
        }

        private ICompressService _CompressService;

        private ICompressService CompressService
        {
            get { return _CompressService ?? (_CompressService = ServiceLocator.Current.GetInstance<ICompressService>()); }
        }

        private IFolderService _FolderService;
        private IFolderService FolderService
        {
            get { return _FolderService ?? (_FolderService = ServiceLocator.Current.GetInstance<IFolderService>()); }
        }

        private IDocumentStatisticsService _DocumentsStatsService;
        private IDocumentStatisticsService DocumentsStatsService
        {
            get { return _DocumentsStatsService ?? (_DocumentsStatsService = ServiceLocator.Current.GetInstance<IDocumentStatisticsService>()); }
        }

        protected override void OnList(CompressListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IViewFilter<CaseFolder> BindFilter()
        {
            return null;
        }

        protected override IList<ListAction> GetButtonActions()
        {
            throw new NotImplementedException();
        }

        protected override IList<ListAction> GetDropDownActions()
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListRightTabs(CompressListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override IList<RelatedAction> GetListLeftTabs(CompressListViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override CaseFolder LoadItem(CompressFormViewModel model)
        {
            return null;
        }

        protected override void LoadFormModelData(CompressFormViewModel model)
        {
        }
        
        protected override void OnNew(CompressFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnEdit(CompressFormViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override void OnSave(CompressFormViewModel model, CaseFolder item)
        {
            throw new NotImplementedException();
        }

        protected override void OnDelete(CompressFormViewModel model, CaseFolder item)
        {
            throw new NotImplementedException();
        }

        protected override void OnShow(CompressFormViewModel model)
        {
        }

        protected override IList<ListAction> GetFormActions(CompressFormViewModel model)
        {
            return new List<ListAction>();
        }

        protected override ListAction GetCancelAction(CompressFormViewModel model)
        {
            return new ListAction("List", "Cancel");
        }

        protected override IList<RelatedAction> GetFormRightTabs(CompressFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedAction> GetFormLeftTabs(CompressFormViewModel model)
        {
            return new List<RelatedAction>();
        }

        protected override IList<RelatedActionsGroup> GetFormRelatedActions(CompressFormViewModel model)
        {
            return new List<RelatedActionsGroup>();
        }

        private static readonly string DATADASHBOARD = @"data\config\Dashboard";
        private static readonly string ROUTDASHBOARD = AppDomain.CurrentDomain.BaseDirectory + DATADASHBOARD;
        private static readonly string FILEACCESSLOG = ROUTDASHBOARD + "/AccessLog.config";
        private static readonly string FILEDOCUMENT = ROUTDASHBOARD + "/Documents.config";
        private static readonly string FILECASEFOLDER = ROUTDASHBOARD + "/CaseFolders.config";
        private static readonly string FILEFOLDER = ROUTDASHBOARD + "/Folders.config";
        private static readonly string FILEDOCUMENTINACTIVE = ROUTDASHBOARD + "/DocumentsInactive.config";
        private static readonly string FILECONTAINER = ROUTDASHBOARD + "/Containers.config";

        private XmlDocument XmlConfig { get; set; }

        [RequiresPermission("View")]
        [CheckRequiresPermissionAttribute]
        [IsVisible]
        [AcceptVerbs("GET")]
        public ActionResult Show(DocumentStatisticsListViewModel model)
        {
            model.PageInfo = new PageInfo() { Title = "Informes estadísticos" };
            model.ListInfo = new ListInfo() { Page = 1, PageSize = GlobalSettings.Current.PageSize };

            var helper = GetHtmlHelper(this);

            switch (model.OptionSelected)
            {
                case "documentType":
                case "documentTypeInactive":
                    model.PlaceholderOptionSelected = helper.Resource("Document, DocumentType");
                    break;
                case "caseforlderType":
                    model.PlaceholderOptionSelected = helper.Resource("Core, CasefolderType");
                    break;
                case "author":
                case "authorInactive":
                    model.PlaceholderOptionSelected = helper.Resource("Core, Author");
                    break;
                case "container":
                    model.PlaceholderOptionSelected = helper.Resource("Core, Containers");
                    break;
            }

            if (model.OptionSelected != "dashboard" && model.OptionSelected != "configuration")
            {
                model.GroupBy = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = model.PlaceholderOptionSelected, Value = "groupDocumentType" },
                    new SelectListItem() { Text = helper.Resource("Core, Date"), Value = "groupDate" }
                };

                if (model.OptionSelected != "author")
                {
                    model.StateContent = new List<SelectListItem>()
                    {
                        new SelectListItem() { Text = helper.Resource("Core, Created"), Value = "contentCreated" },
                        new SelectListItem() { Text = helper.Resource("Core, Deleted"), Value = "contentDeleted" }
                    };
                }
                else
                {
                    model.StateContent = new List<SelectListItem>()
                    {
                        new SelectListItem() { Text = string.Format("{0} {1}",helper.Resource("Core, Created"), helper.Resource("Core, Document")), Value = "contentCreatedDocument" },
                        new SelectListItem() { Text = string.Format("{0} {1}",helper.Resource("Core, Deleted"), helper.Resource("Core, Document")), Value = "contentDeletedDocument" },
                        new SelectListItem() { Text = string.Format("{0} {1}",helper.Resource("Core, Created"), helper.Resource("Core, CaseFolder")), Value = "contentCreatedCasefolder" },
                        new SelectListItem() { Text = string.Format("{0} {1}",helper.Resource("Core, Deleted"), helper.Resource("Core, CaseFolder")), Value = "contentDeletedCasefolder" }

                    };
                }

                model.ConsolidateBy = new List<SelectListItem>()
                {
                    new SelectListItem() { Text = helper.Resource("Core, Year"), Value = "consolidateYear" },
                    new SelectListItem() { Text = helper.Resource("Core, Month"), Value = "consolidateMonth" }
                };
            }

            if (!string.IsNullOrEmpty(model.OptionSelected))
            {
                return GetNameOptionAndView(model);
            }

            return View("DocumentStatistics", model);
        }

        [RequiresPermission("Edit")]
        [AcceptVerbs("POST")]
        public ActionResult SaveConfiguration(string ids)
        {
            var helper = GetHtmlHelper(this);

            string message = helper.Resource("Messages, SelectType");

            if (!string.IsNullOrEmpty(ids))
            {
                var typesFolder = DocumentService.FindAllFolderTypes().Select(x => x.Id).ToList();
                var entityTypeToStats = DocumentsStatsService.GetAllEntityTypesToStats().Select(x => x.EntityTypeId).ToList();
                var entityTypeToStatsFolder = typesFolder.Where(x => entityTypeToStats.Contains(x)).ToList();

                string[] arrayId = ids.Split(',');

                if (arrayId.Length >= 1)
                {
                    message = helper.Resource("Core, SavedData");
                    foreach (var id in arrayId)
                    {
                        if (Guid.TryParse(id, out Guid guidId))
                        {
                            var type = entityTypeToStatsFolder.FirstOrDefault(x => x == guidId);

                            if (type == Guid.Empty)
                            {
                                DocumentsStatsService.SaveEntityTypesToStats(new EntityTypesToStats() { EntityTypeId = guidId });
                            }
                            else
                            {
                                entityTypeToStatsFolder.Remove(guidId);
                            }
                        }
                    }

                    foreach(var idDelete in entityTypeToStatsFolder)
                    {
                        EntityTypesToStats current = DocumentsStatsService.GetEntityTypesToStats(idDelete);
                        if (current != null)
                        {
                            DocumentsStatsService.DeleteEntityTypesToStats(current);
                        }
                    }
                }
            }
                
            return Json(new { message }, JsonRequestBehavior.AllowGet);
        }

        private ActionResult GetNameOptionAndView(DocumentStatisticsListViewModel model)
        {

            IQueryOver<DocumentModuleStats, DocumentModuleStats> dataActive = null;
            IQueryOver<DocumentCompressed, DocumentCompressed> dataInactive = null;

            var endWordInactive = model.OptionSelected.EndsWith("Inactive");

            if (model.OptionSelected != "showalldata" && !string.Equals(model.OptionSelected, "dashboard", StringComparison.OrdinalIgnoreCase) && !endWordInactive)
            {
                dataActive = DocumentsStatsService.GetAllStatisticsQueryOver();
            }

            if (model.OptionSelected != "showalldataInactive" && endWordInactive)
            {
                dataInactive = CompressService.FindAllDocumentsCompressedQueryOver();
            }

            if (model.OptionSelected != "showalldata" && dataActive != null && dataActive.RowCount() >= 1)
            {
                model.LastDateTime = dataActive.SelectList(list => list
                    .SelectGroup(x => x.EventMonth)
                    ).List<DateTime>().OrderBy(x => x).First().ToString("yyyy/MM/dd");
            }

            if (model.OptionSelected != "showalldataInactive" && dataInactive != null && dataInactive.RowCount() >= 1)
            {
                model.LastDateTime = dataInactive.SelectList(list => list
                    .SelectGroup(x => x.DateCreated)
                    ).List<DateTime>().OrderBy(x => x).First().ToString("yyyy/MM/dd");
            }

            EntityTypeBase entityType = null;

            switch (model.OptionSelected.ToLower())
            {
                case "documenttype":
                    var dt = dataActive?.Inner.JoinAlias(x => x.EntityType, () => entityType).Where(x => x.ContentAuthor != "contentsMoved" && entityType.GetType() == typeof(DocumentType));

                    model.EntityTypes = dt?.SelectList(list => list
                        .SelectGroup(x => x.EntityType)
                        ).List<EntityTypeBase>()
                        .Select(x => new SelectListItem()
                        {
                            Value = x.Code,
                            Text = string.Format("{0}({1})", x.Name.ToString(), x.Code)
                        }).ToList();

                    return View("_DocumentType", model);
                case "caseforldertype":
                    var dt1 = dataActive?.Inner.JoinAlias(x => x.EntityType, () => entityType).Where(x => x.ContentAuthor != "contentsMoved" && entityType.GetType() == typeof(CaseFolderType));

                    model.EntityTypes = dt1?.SelectList(list => list
                        .SelectGroup(x => x.EntityType)
                        ).List<EntityTypeBase>()
                        .Select(x => new SelectListItem()
                        {
                            Value = x.Code,
                            Text = string.Format("{0}({1})", x.Name.ToString(), x.Code)
                        }).ToList();

                    return View("_CaseFolderType", model);
                case "author":
                    model.EntityTypes = dataActive?.Where(x => x.ContentAuthor != "contentsMoved")
                        .SelectList(list => list
                        .SelectGroup(x => x.ContentAuthor)
                        ).List<string>()
                        .Select(x => new SelectListItem()
                        {
                            Value = x,
                            Text = x
                        }).ToList();

                    return View("_Author", model);
                case "createdanddeleted":
                    return View("_CreatedAndDeleted", model);
                case "movedinandmovedout":
                    return View("_MoveINOUT", model);
                case "showalldata":
                    return View("_ViewDataActive", model);
                case "documenttypeinactive":

                    model.EntityTypes = dataInactive?.SelectList(list => list
                        .SelectGroup(x => x.DocumentTypeCompressed)
                        ).List<DocumentTypeCompressed>()
                        .Select(x => new SelectListItem()
                        {
                            Value = x.Code,
                            Text = string.Format("{0}({1})", x.Name.ToString(), x.Code)
                        }).ToList();

                    return View("_DocumentType", model);
                case "authorinactive":
                    model.EntityTypes = dataInactive?.SelectList(list => list
                        .SelectGroup(x => x.Author)
                        ).List<string>()
                        .Select(x => new SelectListItem()
                        {
                            Value = x,
                            Text = x
                        }).ToList();
                    return View("_DocumentType", model);
                case "showalldatainactive":
                    return View("_ViewDataInactive", model);
                case "configuration":
                    model.PageInfo = new PageInfo() { Title = "Informes estadísticos" };
                    model.ListInfo = new ListInfo() { Page = 1, PageSize = GlobalSettings.Current.PageSize };
                    model.Types = DocumentService.FindAllFolderTypes().ToList();
                    return View("_Configuration", model);
                default:
                    model.DashBoardDocument = GetDataFile(FILEDOCUMENT);
                    model.DashBoardCaseFolder = GetDataFile(FILECASEFOLDER);
                    model.DashBoardFolder = GetDataFile(FILEFOLDER);
                    model.DashBoardDocumentInactive = GetDataFile(FILEDOCUMENTINACTIVE);
                    model.DashBoardContainer = GetDataFile(FILECONTAINER);

                    UpdateDataAccessLog();

                    return View("_Dashboard", model);
            }
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult UrlDataGridMovedINOUT(DataManager dm)
        {
            IEnumerable<GridType> data = DocumentsStatsService.GetAllStatistics()
                .Where(x => x.ContentAuthor.ToLower() == "contentsmoved")
                .Select(c => new GridType()
                {
                    FolderName = c.Folder.Name,
                    FolderCode = c.Folder.Code,
                    FolderTypeName = c.Folder.EntityType.Name.ToString(),
                    FolderTypeCode = c.Folder.EntityType.Code,
                    EventMonth = c.EventMonth.ToString("yyyy-MM"),
                    ContentAuthor = c.ContentAuthor,
                    InsertedDocumentCount = c.InsertedDocumentCount,
                    DeletedDocumentCount = c.DeletedDocumentCount,
                    InsertedCaseFolderCount = c.InsertedCaseFolderCount,
                    DeletedCaseFolderCount = c.DeletedCaseFolderCount
                })
                .OrderBy(x => x.EventMonth).ToList();

            DataOperations operation = new DataOperations();

            if (dm.Sorted != null && dm.Sorted.Count > 0) //Sorting
            {
                data = operation.PerformSorting(data, dm.Sorted);
            }
            if (dm.Where != null && dm.Where.Count > 0) //Filtering
            {
                data = operation.PerformWhereFilter(data, dm.Where, dm.Where[0].Operator);
            }
            if (dm.Search != null && dm.Search.Count > 0) //Searching
            {
                data = operation.PerformSearching(data, dm.Search);
            }

            var count = data.AsQueryable().Count();

            if (dm.Skip != 0)
            {
                data = operation.PerformSkip(data, dm.Skip);
            }

            if (dm.Take != 0)
            {
                data = operation.PerformTake(data, dm.Take);
            }

            return Json(new { result = data, count }, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult UrlDataGridDocumentType(DataGridFilter dataManager)
        {
            IEnumerable data = DocumentsStatsService.GetAllStatistics()
                .Where(x => x.ContentAuthor.ToLower() != "contentsmoved" && x.EntityType.Entity.ToLower() == "document")
                .GroupBy(x => new { x.EventMonth, x.EntityType?.Code, x.EntityType.Name })
                .Select(group => new GridType()
                {
                    EventMonth = group.Key.EventMonth.ToString("yyyy-MM"),
                    EntityTypeCode = group.Key.Code,
                    EntityTypeName = group.Key.Name.ToString(),
                    InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                    DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount)
                })
                .OrderBy(x => x.EventMonth).ToList();

            DataOperations operation = new DataOperations();

            if (dataManager.Sorted != null && dataManager.Sorted.Count > 0) //Sorting
            {
                data = operation.PerformSorting(data, dataManager.Sorted);
            }
            if (dataManager.Where != null && dataManager.Where.Count > 0) //Filtering
            {
                var wherefilter = new List<WhereFilter>();

                foreach (var item in dataManager.Where)
                {
                    var predicatefilter = new List<WhereFilter>();
                    foreach (var el in item.predicates)
                    {
                        wherefilter.Add(new WhereFilter()
                        {
                            Condition = item.Condition,
                            Field = item.Field,
                            IgnoreCase = item.IgnoreCase,
                            IsComplex = item.IsComplex,
                            Operator = item.Operator,
                            value = item.value
                        });
                    }

                    wherefilter.Add(new WhereFilter()
                    {
                        Condition = item.Condition,
                        Field = item.Field,
                        IgnoreCase = item.IgnoreCase,
                        IsComplex = item.IsComplex,
                        Operator = item.Operator,
                        predicates = predicatefilter,
                        value = item.value
                    });
                }

                data = operation.PerformWhereFilter(data, wherefilter, dataManager.Where[0].Operator);
            }
            if (dataManager.Search != null && dataManager.Search.Count > 0) //Searching
            {
                data = operation.PerformSearching(data, dataManager.Search);
            }

            var count = data.Cast<GridType>().Count();

            if (dataManager.Skip != 0)
            {
                data = operation.PerformSkip(data, dataManager.Skip);
            }

            if (dataManager.Take != 0)
            {
                data = operation.PerformTake(data, dataManager.Take);
            }

            return Json(new { result = data, count }, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult UrlDataGridCaseFolderType(DataManager dataManager)
        {
            IEnumerable data = DocumentsStatsService.GetAllStatistics()
                .Where(x => x.ContentAuthor.ToLower() != "contentsmoved" && x.EntityType.Entity.ToLower() == "casefolder")
                .GroupBy(x => new { x.EventMonth, x.EntityType?.Code, x.EntityType.Name })
                .Select(group => new GridType()
                {
                    EventMonth = group.Key.EventMonth.ToString("yyyy-MM"),
                    EntityTypeCode = group.Key.Code,
                    EntityTypeName = group.Key.Name.ToString(),
                    InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                    DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                })
                .OrderBy(x => x.EventMonth).ToList();

            DataOperations operation = new DataOperations();

            if (dataManager.Sorted != null && dataManager.Sorted.Count > 0) //Sorting
            {
                data = operation.PerformSorting(data, dataManager.Sorted);
            }
            if (dataManager.Where != null && dataManager.Where.Count > 0) //Filtering
            {
                data = operation.PerformWhereFilter(data, dataManager.Where, dataManager.Where[0].Operator);
            }
            if (dataManager.Search != null && dataManager.Search.Count > 0) //Searching
            {
                data = operation.PerformSearching(data, dataManager.Search);
            }

            var count = data.Cast<GridType>().Count();

            if (dataManager.Skip != 0)
            {
                data = operation.PerformSkip(data, dataManager.Skip);
            }

            if (dataManager.Take != 0)
            {
                data = operation.PerformTake(data, dataManager.Take);
            }

            return Json(new { result = data, count = count }, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult UrlDataGridAuthor(DataManager dataManager)
        {
            IEnumerable data = DocumentsStatsService.GetAllStatistics()
                .GroupBy(x => new { x.EventMonth, x.ContentAuthor })
                .Select(group => new GridType()
                {
                    EventMonth = group.Key.EventMonth.ToString("yyyy-MM"),
                    ContentAuthor = group.Key.ContentAuthor,
                    InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                    DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                    InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                    DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                })
                .OrderBy(x => x.EventMonth).ToList();

            DataOperations operation = new DataOperations();

            if (dataManager.Sorted != null && dataManager.Sorted.Count > 0) //Sorting
            {
                data = operation.PerformSorting(data, dataManager.Sorted);
            }
            if (dataManager.Where != null && dataManager.Where.Count > 0) //Filtering
            {
                data = operation.PerformWhereFilter(data, dataManager.Where, dataManager.Where[0].Operator);
            }
            if (dataManager.Search != null && dataManager.Search.Count > 0) //Searching
            {
                data = operation.PerformSearching(data, dataManager.Search);
            }

            var count = data.Cast<GridType>().Count();

            if (dataManager.Skip != 0)
            {
                data = operation.PerformSkip(data, dataManager.Skip);
            }

            if (dataManager.Take != 0)
            {
                data = operation.PerformTake(data, dataManager.Take);
            }

            return Json(new { result = data, count = count }, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult UrlDataGridContainer(DataGridFilter dataManager)
        {
            IEnumerable data = DocumentsStatsService.GetAllStatistics()
                .Where(x => x.ContentAuthor.ToLower() != "contentsmoved" && x.EntityType?.Entity.ToLower() == "document" || x.EntityType?.Entity.ToLower() == "casefolder")
                .GroupBy(x => new { x.EventMonth, x.EntityType?.Code, x.EntityType?.Name })
                .Select(group => new GridType()
                {
                    EventMonth = group.Key.EventMonth.ToString("yyyy-MM"),
                    EntityTypeCode = group.Key.Code,
                    EntityTypeName = group.Key.Name.ToString(),
                    InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                    DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                    InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                    DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                })
                .OrderBy(x => x.EventMonth).ToList();

            DataOperations operation = new DataOperations();

            if (dataManager.Sorted != null && dataManager.Sorted.Count > 0) //Sorting
            {
                data = operation.PerformSorting(data, dataManager.Sorted);
            }
            if (dataManager.Where != null && dataManager.Where.Count > 0) //Filtering
            {
                var wherefilter = new List<WhereFilter>();

                foreach (var item in dataManager.Where)
                {
                    var predicatefilter = new List<WhereFilter>();
                    foreach (var el in item.predicates)
                    {
                        wherefilter.Add(new WhereFilter()
                        {
                            Condition = item.Condition,
                            Field = item.Field,
                            IgnoreCase = item.IgnoreCase,
                            IsComplex = item.IsComplex,
                            Operator = item.Operator,
                            value = item.value
                        });
                    }

                    wherefilter.Add(new WhereFilter()
                    {
                        Condition = item.Condition,
                        Field = item.Field,
                        IgnoreCase = item.IgnoreCase,
                        IsComplex = item.IsComplex,
                        Operator = item.Operator,
                        predicates = predicatefilter,
                        value = item.value
                    });
                }

                data = operation.PerformWhereFilter(data, wherefilter, dataManager.Where[0].Operator);
            }
            if (dataManager.Search != null && dataManager.Search.Count > 0) //Searching
            {
                data = operation.PerformSearching(data, dataManager.Search);
            }

            var count = data.Cast<GridType>().Count();

            if (dataManager.Skip != 0)
            {
                data = operation.PerformSkip(data, dataManager.Skip);
            }

            if (dataManager.Take != 0)
            {
                data = operation.PerformTake(data, dataManager.Take);
            }

            return Json(new { result = data, count }, JsonRequestBehavior.AllowGet);
        }
        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult UrlDataGridViewActive(DataGridFilter dataManager)
        {
            try
            {
                var dataResult = DocumentsStatsService.GetAllStatisticsQueryOver()
                .Where(x => x.ContentAuthor != "contentsMoved")
                .SelectList(list => list
                    .SelectGroup(x => x.EventMonth)
                    .SelectGroup(x => x.EntityTypeId)
                    .SelectGroup(x => x.EntityType)
                    .SelectGroup(x => x.ContentAuthor)
                    .SelectGroup(x => x.Folder)
                    .SelectGroup(x => x.FolderId)
                    .SelectSum(x => x.InsertedDocumentCount)
                    .SelectSum(x => x.DeletedDocumentCount)
                    .SelectSum(x => x.InsertedCaseFolderCount)
                    .SelectSum(x => x.DeletedCaseFolderCount)
                    )
                .List<object[]>()
                .Select(x => new GridType()
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                    EntityTypeName = ((EntityTypeBase)x[2]) != null ? string.Format("{0} ({1})", ((EntityTypeBase)x[2]).Name.ToString(), ((EntityTypeBase)x[2]).Code) : (string)x[1],
                    ContentAuthor = (string)x[3],
                    FolderName = ((Folder)x[4]) != null ? string.Format("{0} ({1})", ((Folder)x[4]).Name.ToString(), ((Folder)x[4]).Code) : (string)x[5],
                    FolderTypeName = ((Folder)x[4]) != null ? string.Format("{0} ({1})", ((Folder)x[4]).EntityType.Name.ToString(), ((Folder)x[4]).EntityType.Code) : (string)x[5],
                    InsertedDocumentCount = (int)x[6],
                    DeletedDocumentCount = (int)x[7],
                    InsertedCaseFolderCount = (int)x[8],
                    DeletedCaseFolderCount = (int)x[9]
                })
                .OrderBy(x => x.EventMonth).ToList();

                IEnumerable data = dataResult
                    .GroupBy(x => new { x.EventMonth, x.EntityTypeName, x.ContentAuthor, x.FolderName, x.FolderTypeName })
                    .Select(group => new GridType()
                    {
                        EventMonth = group.Key.EventMonth,
                        FolderName = group.Key.FolderName,
                        FolderTypeName = group.Key.FolderTypeName,
                        EntityTypeName = group.Key.EntityTypeName,
                        ContentAuthor = group.Key.ContentAuthor,
                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                    })
                    .OrderBy(x => x.EventMonth).ToList();

                DataOperations operation = new DataOperations();

                if (dataManager.Sorted != null && dataManager.Sorted.Count > 0) //Sorting
                {
                    data = operation.PerformSorting(data, dataManager.Sorted);
                }
                if (dataManager.Where != null && dataManager.Where.Count > 0) //Filtering
                {
                    var wherefilter = new List<WhereFilter>();

                    GetPredicate(wherefilter, dataManager.Where);

                    data = operation.PerformWhereFilter(data, wherefilter, dataManager.Where[0].Operator);
                }
                if (dataManager.Search != null && dataManager.Search.Count > 0) //Searching
                {
                    data = operation.PerformSearching(data, dataManager.Search);
                }

                var count = data.Cast<GridType>().Count();

                if (dataManager.Skip != 0)
                {
                    data = operation.PerformSkip(data, dataManager.Skip);
                }

                if (dataManager.Take != 0)
                {
                    data = operation.PerformTake(data, dataManager.Take);
                }

                return Json(new { result = data, count }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception)
            {
                return Json(new { result = "Ha ocurrido un error (active)", count = 0 }, JsonRequestBehavior.AllowGet);
            }
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        
        public ActionResult UrlDataGridViewInactive(DataGridFilter dataManager)
        {
            try
            {
                var documentsInactive = CompressService.FindAllDocumentsCompressedQueryOver();

                var count = documentsInactive.RowCount();

                FolderCompressed folderCompressed = new FolderCompressed();
                folderCompressed = null;
                DocumentTypeCompressed documentTypeCompressed = new DocumentTypeCompressed();
                documentTypeCompressed = null;
                FolderTypeCompressed folderTypeCompressed = new FolderTypeCompressed();
                folderTypeCompressed = null;

                var dataResult = documentsInactive
                    .Inner
                    .JoinAlias(x => x.FolderCompressed, () => folderCompressed)
                    .JoinAlias(x => x.DocumentTypeCompressed, () => documentTypeCompressed)
                    .JoinAlias(x => x.FolderCompressed.FolderTypeCompressed, () => folderTypeCompressed)
                    .SelectList(list => list
                        .SelectGroup(x => x.DateCreated)
                        .SelectGroup(x => x.DocumentTypeCompressed)
                        .SelectGroup(x => x.Author)
                        .SelectGroup(x => x.FolderCompressed)
                        .SelectCount(x => x.Id)
                    )
                    .List<object[]>()
                    .Select(x => new
                    {
                        EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                        FolderName = string.Format("{0} ({1})", ((FolderCompressed)x[3]).Name.ToString(), ((FolderCompressed)x[3]).Code),
                        FolderTypeName = string.Format("{0} ({1})", ((FolderCompressed)x[3]).FolderTypeCompressed.Name.ToString(), ((FolderCompressed)x[3]).FolderTypeCompressed.Code),
                        EntityTypeName = string.Format("{0} ({1})", ((DocumentTypeCompressed)x[1]).Name.ToString(), ((DocumentTypeCompressed)x[1]).Code),
                        ContentAuthor = (string)x[2],
                        InsertedDocumentCount = (int)x[4]
                    });

                IEnumerable data = dataResult
                    .GroupBy(x => new { x.EventMonth, x.EntityTypeName, x.ContentAuthor, x.FolderName, x.FolderTypeName })
                    .Select(group => new GridType()
                    {
                        EventMonth = group.Key.EventMonth,
                        FolderName = group.Key.FolderName,
                        FolderTypeName = group.Key.FolderTypeName,
                        EntityTypeName = group.Key.EntityTypeName,
                        ContentAuthor = group.Key.ContentAuthor,
                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                    })
                    .OrderBy(x => x.EventMonth).ToList();

                DataOperations operation = new DataOperations();

                if (dataManager.Sorted != null && dataManager.Sorted.Count > 0) //Sorting
                {
                    data = operation.PerformSorting(data, dataManager.Sorted);
                }
                if (dataManager.Where != null && dataManager.Where.Count > 0) //Filtering
                {
                    var wherefilter = new List<WhereFilter>();

                    GetPredicate(wherefilter, dataManager.Where);

                    data = operation.PerformWhereFilter(data, wherefilter, dataManager.Where[0].Operator);
                }
                if (dataManager.Search != null && dataManager.Search.Count > 0) //Searching
                {
                    data = operation.PerformSearching(data, dataManager.Search);
                }


                if (dataManager.Skip != 0)
                {
                    data = operation.PerformSkip(data, dataManager.Skip);
                }

                if (dataManager.Take != 0)
                {
                    data = operation.PerformTake(data, dataManager.Take);
                }

                return Json(new { result = data, count }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception)
            {
                return Json(new { result = "Ha ocurrido un error (inactive)", count = 0 }, JsonRequestBehavior.AllowGet);
            }
        }

        private void GetPredicate(List<WhereFilter> wherefilter, List<CustomWhereFilter> predicates)
        {
            foreach (var item in predicates)
            {
                var predicate = new List<WhereFilter>();

                if (item.predicates != null)
                {
                    GetPredicate(predicate, item.predicates);
                    wherefilter.Add(new WhereFilter()
                    {
                        Condition = item.Condition,
                        Field = item.Field,
                        IgnoreCase = item.IgnoreCase,
                        IsComplex = item.IsComplex,
                        Operator = item.Operator,
                        predicates = predicate,
                        value = item.value
                    });
                }
                else
                {
                    wherefilter.Add(new WhereFilter()
                    {
                        Condition = item.Condition,
                        Field = item.Field,
                        IgnoreCase = item.IgnoreCase,
                        IsComplex = item.IsComplex,
                        Operator = item.Operator,
                        predicates = predicate,
                        value = item.value
                    });
                }
            }
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        
        public ActionResult UrlDataChartActiveAndInactive(ChartFilter dataManager)
        {
            var data = GetDataGroupBy(dataManager.GroupBy, dataManager.Source, dataManager.ConsolidateBy, dataManager.To, dataManager.From, dataManager.TypeCode);

            if (dataManager.GroupBy == "groupDate")
            {
                data = FillMissing(data, dataManager.TypeCode, dataManager.To, dataManager.From, dataManager.ConsolidateBy, dataManager.Source);
            }

            if (dataManager.Skip != 0)
            {
                data = data.Skip(dataManager.Skip).ToList();
            }

            if (dataManager.Take != 0)
            {
                data = data.Take(dataManager.Take).ToList();
            }

            return Json(new { result = data, count = data.Count }, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        
        public ActionResult UrlDataChartDashboard(ChartFilter dataManager)
        {
            var endDate = new DateTime();
            var startDate = new DateTime();
            var filePath = string.Empty;

            switch (dataManager.Source)
            {
                case "document":
                    filePath = FILEDOCUMENT;
                    break;
                case "casefolder":
                    filePath = FILECASEFOLDER;
                    break;
                case "folder":
                    filePath = FILEFOLDER;
                    break;
                case "documentinactive":
                    filePath = FILEDOCUMENTINACTIVE;
                    break;
                case "container":
                    filePath = FILECONTAINER;
                    break;
                case "accesslog":
                    filePath = FILEACCESSLOG;
                    break;
            }

            var data = GetDataFile(filePath).Data;

            List<DashboardData> result = data;
            List<DashboardData> result2 = new List<DashboardData>();

            if (!string.IsNullOrEmpty(dataManager.GroupBy))
            {
                var currentYear = DateTime.Now.ToLocalTime().Year;
                var lastYear = (currentYear - 1);

                var dateCurrent = new DateTime(currentYear, 1, 1);
                var dateLast = new DateTime(lastYear, 1, 1);

                result = data.Where(x => x.Date.Year == currentYear).ToList();
                FillMissingByMonth(result, dateCurrent);

                result2 = data.Where(x => x.Date.Year == lastYear).ToList();
                FillMissingByMonth(result2, dateLast);
            }

            if (result.Count >= 1)
            {
                endDate = result.Last().Date;
                startDate = result.First().Date;
            }

            return Json(new { result, result2, endDate, startDate, count = result.Count }, JsonRequestBehavior.AllowGet);
        }

        private void FillMissingByMonth(List<DashboardData> data, DateTime date)
        {
            var startMonth = date.Month;

            for (var i = date.Year; i <= date.Year; i++)
            {
                for (var j = startMonth; j <= 12; j++)
                {
                    var currentDate = new DateTime(i, j, 1);
                    DashboardData current;
                   
                    current = data.Find(x => string.Equals(x.Date, currentDate));

                    if (current == null)
                    {
                        data.Add(new DashboardData()
                        {
                            Date = currentDate,
                            DateFormat = currentDate.ToString("MMMM"),
                            Total = 0
                        });
                    }
                }

                startMonth = 1;
            }
        }

        private List<GridType> FillMissing(List<GridType> data, string typeCode, DateTime to, DateTime from, string consolidateType, string source)
        {
            if (data.Count >= 1)
            {
                if (!string.IsNullOrEmpty(typeCode))
                {
                    var arrayTypeCode = typeCode.Split(',');

                    foreach (var code in arrayTypeCode)
                    {
                        List<GridType> filter;

                        if (source == "author" || source == "authorInactive")
                        {
                            filter = data.FindAll(x => string.Equals(x.ContentAuthor, code, StringComparison.OrdinalIgnoreCase));
                        }
                        else
                        {
                            filter = data.FindAll(x => string.Equals(x.EntityTypeCode, code, StringComparison.OrdinalIgnoreCase));
                        }

                        if (filter.Count >= 1)
                        {
                            if (string.Equals(consolidateType, "consolidateMonth", StringComparison.OrdinalIgnoreCase))
                            {
                                GetByMonth(data, filter, from, to);
                            }

                            if (string.Equals(consolidateType, "consolidateYear", StringComparison.OrdinalIgnoreCase))
                            {
                                GetByYear(data, filter, from, to);
                            }

                            if (string.IsNullOrEmpty(consolidateType))
                            {
                                GetByDate(data, filter, from, to);
                            }
                        }
                    }
                }
                else
                {
                    for (var i = from.Year; i <= to.Year; i++)
                    {
                        if (string.Equals(consolidateType, "consolidateMonth", StringComparison.OrdinalIgnoreCase))
                        {
                            GetByMonth(data, data, from, to, true);
                        }

                        if (string.Equals(consolidateType, "consolidateYear", StringComparison.OrdinalIgnoreCase))
                        {
                            GetByYear(data, data, from, to, true);
                        }

                        if (string.IsNullOrEmpty(consolidateType))
                        {
                            GetByDate(data, data, from, to, true);
                        }
                    }
                }
                return data.OrderBy(x => x.EventMonth).ToList();
            }

            return data;
        }

        private void GetByMonth(List<GridType> data, List<GridType> filter, DateTime from, DateTime to, bool isNullTypeCode = false)
        {
            var entityTypeName = filter.First().EntityTypeName;
            var entityTypeCode = filter.First().EntityTypeCode;
            var author = filter.First().ContentAuthor;

            var startMonth = from.Month;

            for (var i = from.Year; i <= to.Year; i++)
            {
                for (var j = startMonth; j <= 12; j++)
                {
                    var currentDate = string.Format(j < 10 ? "{0}-0{1}" : "{0}-{1}", i, j);
                    GridType current;

                    if (!isNullTypeCode)
                    {
                        current = filter.Find(x => string.Equals(x.EventMonth, currentDate));
                    }
                    else
                    {
                        current = data.Find(x => string.Equals(x.EventMonth, currentDate));
                    }

                    if (current == null)
                    {
                        if (i == to.Year && j > to.Month)
                        {
                            continue;
                        }

                        if (!isNullTypeCode)
                        {
                            data.Add(new GridType()
                            {
                                ContentAuthor = author,
                                EventMonth = currentDate,
                                EntityTypeName = entityTypeName,
                                EntityTypeCode = entityTypeCode,
                                InsertedDocumentCount = 0,
                                DeletedDocumentCount = 0,
                                InsertedCaseFolderCount = 0,
                                DeletedCaseFolderCount = 0
                            });
                        }
                        else
                        {
                            data.Add(new GridType()
                            {
                                ContentAuthor = author,
                                EventMonth = currentDate,
                                InsertedDocumentCount = 0,
                                DeletedDocumentCount = 0,
                                InsertedCaseFolderCount = 0,
                                DeletedCaseFolderCount = 0
                            });
                        }
                    }
                }

                startMonth = 1;
            }
        }

        private void GetByYear(List<GridType> data, List<GridType> filter, DateTime from, DateTime to, bool isNullTypeCode = false)
        {
            var entityTypeName = filter.First().EntityTypeName;
            var entityTypeCode = filter.First().EntityTypeCode;
            var author = filter.First().ContentAuthor;

            for (var i = from.Year; i <= to.Year; i++)
            {
                var currentDate = i.ToString();
                GridType current;

                if (!isNullTypeCode)
                {
                    current = filter.Find(x => string.Equals(x.EventMonth, currentDate));
                }
                else
                {
                    current = data.Find(x => string.Equals(x.EventMonth, currentDate));
                }


                if (current == null)
                {
                    if (i > to.Year)
                    {
                        continue;
                    }

                    if (!isNullTypeCode)
                    {
                        data.Add(new GridType()
                        {
                            ContentAuthor = author,
                            EventMonth = currentDate,
                            EntityTypeName = entityTypeName,
                            EntityTypeCode = entityTypeCode,
                            InsertedDocumentCount = 0,
                            DeletedDocumentCount = 0,
                            InsertedCaseFolderCount = 0,
                            DeletedCaseFolderCount = 0
                        });
                    }
                    else
                    {
                        data.Add(new GridType()
                        {
                            ContentAuthor = author,
                            EventMonth = currentDate,
                            InsertedDocumentCount = 0,
                            DeletedDocumentCount = 0,
                            InsertedCaseFolderCount = 0,
                            DeletedCaseFolderCount = 0
                        });
                    }
                }
            }
        }

        private void GetByDate(List<GridType> data, List<GridType> filter, DateTime from, DateTime to, bool isNullTypeCode = false)
        {
            var entityTypeName = filter.First().EntityTypeName;
            var entityTypeCode = filter.First().EntityTypeCode;
            var author = filter.First().ContentAuthor;

            for (var i = from.Year; i <= to.Year; i++)
            {
                for (var j = from.Month; j <= 12; j++)
                {
                    var days = DateTime.DaysInMonth(i, j);

                    for (var k = 1; k <= days; k++)
                    {
                        var currentDate = string.Format(j < 10 ? "{0}/0{1}/" : "{0}/{1}", i, j);
                        currentDate = k < 10 ? string.Format("0{0}", k) : k.ToString();

                        GridType current;

                        if (!isNullTypeCode)
                        {
                            current = filter.Find(x => string.Equals(x.EventMonth, currentDate));
                        }
                        else
                        {
                            current = data.Find(x => string.Equals(x.EventMonth, currentDate));
                        }

                        if (current == null)
                        {
                            if (i == to.Year && j > to.Month)
                            {
                                continue;
                            }

                            if (!isNullTypeCode)
                            {
                                data.Add(new GridType()
                                {
                                    ContentAuthor = author,
                                    EventMonth = currentDate,
                                    EntityTypeName = entityTypeName,
                                    EntityTypeCode = entityTypeCode,
                                    InsertedDocumentCount = 0,
                                    DeletedDocumentCount = 0,
                                    InsertedCaseFolderCount = 0,
                                    DeletedCaseFolderCount = 0
                                });
                            }
                            else
                            {
                                data.Add(new GridType()
                                {
                                    ContentAuthor = author,
                                    EventMonth = currentDate,
                                    InsertedDocumentCount = 0,
                                    DeletedDocumentCount = 0,
                                    InsertedCaseFolderCount = 0,
                                    DeletedCaseFolderCount = 0
                                });
                            }
                        }
                    }
                }
            }
        }

        private List<GridType> GetDataGroupBy(string groupBy,
                                              string source,
                                              string consolidateBy,
                                              DateTime to,
                                              DateTime from,
                                              string typeCode)
        {
            return GetData(source, typeCode, to, from, groupBy, consolidateBy);
        }

        private List<GridType> GetData(string source,
                                       string typeCode,
                                       DateTime to,
                                       DateTime from,
                                       string groupBy,
                                       string consolidateBy)
        {
            var inactive = source.EndsWith("Inactive");

            if (!inactive)
            {
                var dataSource = DocumentsStatsService.GetAllStatisticsQueryOver();

                EntityTypeBase entityType = null;

                if (source == "documentType")
                {
                    dataSource = dataSource.Inner.JoinAlias(x => x.EntityType, () => entityType).Where(x => x.ContentAuthor != "contentsMoved" && entityType.GetType() == typeof(DocumentType));
                  
                }

                if (source == "caseforlderType")
                {
                    dataSource = dataSource.Inner.JoinAlias(x => x.EntityType, () => entityType).Where(x => x.ContentAuthor != "contentsMoved" && entityType.GetType() == typeof(CaseFolderType));
                }

                bool isNullTypeCode = true;

                if (!string.IsNullOrEmpty(typeCode))
                {
                    isNullTypeCode = false;

                    var arrayTypeCode = typeCode.Split(',');

                    if (source == "author")
                    {
                        dataSource = dataSource?.Where(x => x.ContentAuthor.IsIn(arrayTypeCode));
                    }
                    else
                    {
                        dataSource = dataSource?.Where(Expression.In("entityType.Code", arrayTypeCode));
                    }
                }

                dataSource = dataSource?.Where(x => x.EventMonth.IsBetween(from).And(to));

                if (groupBy == "groupDocumentType")
                {
                    if (source == "author")
                    {
                        var dataResult = dataSource?
                            .SelectList(list => list
                                .SelectGroup(x => x.ContentAuthor)
                                .SelectSum(x => x.InsertedDocumentCount)
                                .SelectSum(x => x.DeletedDocumentCount)
                                .SelectSum(x => x.InsertedCaseFolderCount)
                                .SelectSum(x => x.DeletedCaseFolderCount)
                            )
                            .List<object[]>()
                            .Select(x => new GridType()
                            {
                                ContentAuthor = (string)x[0],
                                InsertedDocumentCount = (int)x[1],
                                DeletedDocumentCount = (int)x[2],
                                InsertedCaseFolderCount = (int)x[3],
                                DeletedCaseFolderCount = (int)x[4]
                            });

                        return dataResult.ToList();
                    }
                    else
                    {
                        var dataResult = dataSource?
                        .SelectList(list => list
                            .SelectGroup(x => x.EntityType)
                            .SelectGroup(x => x.EntityTypeId)
                            .SelectSum(x => x.InsertedDocumentCount)
                            .SelectSum(x => x.DeletedDocumentCount)
                            .SelectSum(x => x.InsertedCaseFolderCount)
                            .SelectSum(x => x.DeletedCaseFolderCount)
                        )
                        .List<object[]>()
                        .Select(x => new GridType()
                        {
                            EntityTypeCode = ((EntityTypeBase)x[0]) != null ? ((EntityTypeBase)x[0]).Code : (string)x[1],
                            EntityTypeName = ((EntityTypeBase)x[0]) != null ? string.Format("{0}({1})", ((EntityTypeBase)x[0]).Name.ToString(), ((EntityTypeBase)x[0]).Code) : (string)x[1],
                            InsertedDocumentCount = (int)x[2],
                            DeletedDocumentCount = (int)x[3],
                            InsertedCaseFolderCount = (int)x[4],
                            DeletedCaseFolderCount = (int)x[5]
                        });

                        return dataResult.ToList();
                    }
                }
                else
                {
                    if (consolidateBy == "consolidateYear")
                    {
                        if (!isNullTypeCode)
                        {
                            if (source == "author")
                            {
                                var dataResult = dataSource?
                                  .SelectList(list => list
                                    .SelectGroup(x => x.EventMonth)
                                    .SelectGroup(x => x.ContentAuthor)
                                    .SelectSum(x => x.InsertedDocumentCount)
                                    .SelectSum(x => x.DeletedDocumentCount)
                                    .SelectSum(x => x.InsertedCaseFolderCount)
                                    .SelectSum(x => x.DeletedCaseFolderCount)
                                  )
                                  .List<object[]>()
                                  .Select(x => new
                                  {
                                      EventMonth = ((DateTime)x[0]).Year.ToString(),
                                      ContentAuthor = (string)x[1],
                                      InsertedDocumentCount = (int)x[2],
                                      DeletedDocumentCount = (int)x[3],
                                      InsertedCaseFolderCount = (int)x[4],
                                      DeletedCaseFolderCount = (int)x[5]
                                  });

                                var result = dataResult.GroupBy(x => new { x.EventMonth, x.ContentAuthor })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.EventMonth,
                                        ContentAuthor = group.Key.ContentAuthor,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                                    }).ToList();

                                return result;
                            }
                            else
                            {
                                var dataResult = dataSource?
                                .SelectList(list => list
                                    .SelectGroup(x => x.EventMonth)
                                    .SelectGroup(x => x.EntityType)
                                    .SelectGroup(x => x.EntityTypeId)
                                    .SelectSum(x => x.InsertedDocumentCount)
                                    .SelectSum(x => x.DeletedDocumentCount)
                                    .SelectSum(x => x.InsertedCaseFolderCount)
                                    .SelectSum(x => x.DeletedCaseFolderCount)
                                )
                                .List<object[]>()
                                .Select(x => new
                                {
                                    EventMonth = ((DateTime)x[0]).Year.ToString(),
                                    EntityTypeCode = ((EntityTypeBase)x[1]) != null ? ((EntityTypeBase)x[1]).Code : (string)x[2],
                                    EntityTypeName = ((EntityTypeBase)x[1]) != null ? string.Format("{0}({1})", ((EntityTypeBase)x[1]).Name.ToString(), ((EntityTypeBase)x[1]).Code) : (string)x[2],
                                    InsertedDocumentCount = (int)x[3],
                                    DeletedDocumentCount = (int)x[4],
                                    InsertedCaseFolderCount = (int)x[5],
                                    DeletedCaseFolderCount = (int)x[6]
                                });

                                var result = dataResult.GroupBy(x => new { x.EventMonth, x.EntityTypeCode, x.EntityTypeName })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.EventMonth,
                                        EntityTypeCode = group.Key.EntityTypeCode,
                                        EntityTypeName = group.Key.EntityTypeName,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                                    }).ToList();

                                return result;
                            }
                        }

                        return GetDataByYear(dataSource, null);
                    }

                    if (consolidateBy == "consolidateMonth")
                    {
                        if (!isNullTypeCode)
                        {
                            if (source == "author")
                            {
                                var dataResult = dataSource?
                                  .SelectList(list => list
                                    .SelectGroup(x => x.EventMonth)
                                    .SelectGroup(x => x.ContentAuthor)
                                    .SelectSum(x => x.InsertedDocumentCount)
                                    .SelectSum(x => x.DeletedDocumentCount)
                                    .SelectSum(x => x.InsertedCaseFolderCount)
                                    .SelectSum(x => x.DeletedCaseFolderCount)
                                  )
                                  .List<object[]>()
                                  .Select(x => new
                                  {
                                      EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                                      ContentAuthor = (string)x[1],
                                      InsertedDocumentCount = (int)x[2],
                                      DeletedDocumentCount = (int)x[3],
                                      InsertedCaseFolderCount = (int)x[4],
                                      DeletedCaseFolderCount = (int)x[5]
                                  });

                                var result = dataResult.GroupBy(x => new { x.EventMonth, x.ContentAuthor })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.EventMonth,
                                        ContentAuthor = group.Key.ContentAuthor,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                                    }).ToList();

                                return result;
                            }
                            else
                            {
                                var dataResult = dataSource?
                                    .SelectList(list => list
                                        .SelectGroup(x => x.EventMonth)
                                        .SelectGroup(x => x.EntityType)
                                        .SelectGroup(x => x.EntityTypeId)
                                        .SelectSum(x => x.InsertedDocumentCount)
                                        .SelectSum(x => x.DeletedDocumentCount)
                                        .SelectSum(x => x.InsertedCaseFolderCount)
                                        .SelectSum(x => x.DeletedCaseFolderCount)
                                    )
                                    .List<object[]>()
                                    .Select(x => new GridType()
                                    {
                                        EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                                        EntityTypeCode = ((EntityTypeBase)x[1]) != null ? ((EntityTypeBase)x[1]).Code : (string)x[2],
                                        EntityTypeName = ((EntityTypeBase)x[1]) != null ? string.Format("{0}({1})", ((EntityTypeBase)x[1]).Name.ToString(), ((EntityTypeBase)x[1]).Code) : (string)x[2],
                                        InsertedDocumentCount = (int)x[3],
                                        DeletedDocumentCount = (int)x[4],
                                        InsertedCaseFolderCount = (int)x[5],
                                        DeletedCaseFolderCount = (int)x[6]
                                    });

                                var result = dataResult.GroupBy(x => new { Month = x.EventMonth, x.EntityTypeCode, x.EntityTypeName })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.Month,
                                        EntityTypeCode = group.Key.EntityTypeCode,
                                        EntityTypeName = group.Key.EntityTypeName,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                                    }).ToList();

                                return result;
                            }
                        }

                        return GetDataByMonth(dataSource, null);
                    }

                    if (!isNullTypeCode)
                    {
                        if (source == "author")
                        {
                            var dataResult = dataSource?
                                  .SelectList(list => list
                                    .SelectGroup(x => x.EventMonth)
                                    .SelectGroup(x => x.ContentAuthor)
                                    .SelectSum(x => x.InsertedDocumentCount)
                                    .SelectSum(x => x.DeletedDocumentCount)
                                    .SelectSum(x => x.InsertedCaseFolderCount)
                                    .SelectSum(x => x.DeletedCaseFolderCount)
                                  )
                                  .List<object[]>()
                                  .Select(x => new
                                  {
                                      EventMonth = ((DateTime)x[0]).ToString("yyyy/MM/dd"),
                                      ContentAuthor = (string)x[1],
                                      InsertedDocumentCount = (int)x[2],
                                      DeletedDocumentCount = (int)x[3],
                                      InsertedCaseFolderCount = (int)x[4],
                                      DeletedCaseFolderCount = (int)x[5]
                                  });

                            var result = dataResult.GroupBy(x => new { x.EventMonth, x.ContentAuthor })
                                .Select(group => new GridType()
                                {
                                    EventMonth = group.Key.EventMonth,
                                    ContentAuthor = group.Key.ContentAuthor,
                                    InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                                    DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                                    InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                                    DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                                }).ToList();

                            return result;
                        }
                        else
                        {
                            var dataResult = dataSource?
                                .SelectList(list => list
                                    .SelectGroup(x => x.EventMonth)
                                    .SelectGroup(x => x.EntityType)
                                    .SelectGroup(x => x.EntityTypeId)
                                    .SelectSum(x => x.InsertedDocumentCount)
                                    .SelectSum(x => x.DeletedDocumentCount)
                                    .SelectSum(x => x.InsertedCaseFolderCount)
                                    .SelectSum(x => x.DeletedCaseFolderCount)
                                )
                                .List<object[]>()
                                .Select(x => new GridType()
                                {
                                    EventMonth = ((DateTime)x[0]).ToString("yyyy/MM/dd"),
                                    EntityTypeCode = ((EntityTypeBase)x[1]) != null ? ((EntityTypeBase)x[1]).Code : (string)x[2],
                                    EntityTypeName = ((EntityTypeBase)x[1]) != null ? string.Format("{0}({1})", ((EntityTypeBase)x[1]).Name.ToString(), ((EntityTypeBase)x[1]).Code) : (string)x[2],
                                    InsertedDocumentCount = (int)x[3],
                                    DeletedDocumentCount = (int)x[4],
                                    InsertedCaseFolderCount = (int)x[5],
                                    DeletedCaseFolderCount = (int)x[6]
                                });

                            var result = dataResult.GroupBy(x => new { Fecha = x.EventMonth, x.EntityTypeCode, x.EntityTypeName })
                                .Select(group => new GridType()
                                {
                                    EventMonth = group.Key.Fecha,
                                    EntityTypeCode = group.Key.EntityTypeCode,
                                    EntityTypeName = group.Key.EntityTypeName,
                                    InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                                    DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                                    InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                                    DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                                }).ToList();

                            return result;
                        }
                    }

                    return GetDataByFecha(dataSource, null);
                }
            }
            else
            {
                var dataSource = CompressService.FindAllDocumentsCompressedQueryOver();

                bool isNullTypeCode = true;

                if (!string.IsNullOrEmpty(typeCode))
                {
                    isNullTypeCode = false;

                    var arrayTypeCode = typeCode.Split(',');

                    if (source == "authorInactive")
                    {
                        dataSource = dataSource.Where(x => x.Author.IsIn(arrayTypeCode));
                    }
                    else
                    {
                        DocumentTypeCompressed documentTypeCompressed = new DocumentTypeCompressed();
                        documentTypeCompressed = null;
                        dataSource = dataSource.Inner.JoinAlias(x => x.DocumentTypeCompressed, () => documentTypeCompressed).Where(x => documentTypeCompressed.Code.IsIn(arrayTypeCode));
                    }
                }

                dataSource = dataSource.Where(x => x.DateCreated.IsBetween(from).And(to));

                if (groupBy == "groupDocumentType")
                {
                    if (source == "authorInactive")
                    {
                        var dataResult = dataSource
                            .SelectList(list => list
                                .SelectGroup(x => x.Author)
                                .SelectCount(x => x.Id)
                            )
                            .List<object[]>()
                            .Select(x => new GridType()
                            {
                                ContentAuthor = (string)x[0],
                                InsertedDocumentCount = (int)x[1],
                            });

                        return dataResult.ToList();
                    }
                    else
                    {
                        var dataResult = dataSource?
                        .SelectList(list => list
                            .SelectGroup(x => x.DocumentTypeCompressed)
                            .SelectCount(x => x.Id)
                        )
                        .List<object[]>()
                        .Select(x => new GridType()
                        {
                            EntityTypeCode = ((DocumentTypeCompressed)x[0]).Code,
                            EntityTypeName = string.Format("{0}({1})", ((DocumentTypeCompressed)x[0]).Name.ToString(), ((DocumentTypeCompressed)x[0]).Code),
                            InsertedDocumentCount = (int)x[1],
                        });

                        return dataResult.ToList();
                    }
                }
                else
                {
                    if (consolidateBy == "consolidateYear")
                    {
                        if (!isNullTypeCode)
                        {
                            if (source == "authorInactive")
                            {
                                var dataResult = dataSource
                                  .SelectList(list => list
                                    .SelectGroup(x => x.DateCreated)
                                    .SelectGroup(x => x.Author)
                                    .SelectCount(x => x.Id)
                                  )
                                  .List<object[]>()
                                  .Select(x => new
                                  {
                                      EventMonth = ((DateTime)x[0]).Year.ToString(),
                                      ContentAuthor = (string)x[1],
                                      InsertedDocumentCount = (int)x[2],
                                  });

                                var result = dataResult.GroupBy(x => new { x.EventMonth, x.ContentAuthor })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.EventMonth,
                                        ContentAuthor = group.Key.ContentAuthor,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                                    }).ToList();

                                return result;
                            }
                            else
                            {
                                var dataResult = dataSource?
                                .SelectList(list => list
                                    .SelectGroup(x => x.DateCreated)
                                    .SelectGroup(x => x.DocumentTypeCompressed)
                                    .SelectSum(x => x.Id)
                                )
                                .List<object[]>()
                                .Select(x => new
                                {
                                    EventMonth = ((DateTime)x[0]).Year.ToString(),
                                    EntityTypeCode = ((DocumentTypeCompressed)x[1]).Code,
                                    EntityTypeName = string.Format("{0}({1})", ((DocumentTypeCompressed)x[1]).Name.ToString(), ((DocumentTypeCompressed)x[1]).Code),
                                    InsertedDocumentCount = (int)x[2]
                                });

                                var result = dataResult.GroupBy(x => new { x.EventMonth, x.EntityTypeCode, x.EntityTypeName })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.EventMonth,
                                        EntityTypeCode = group.Key.EntityTypeCode,
                                        EntityTypeName = group.Key.EntityTypeName,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                                    }).ToList();

                                return result;
                            }
                        }

                        return GetDataByYear(null, dataSource, true);
                    }

                    if (consolidateBy == "consolidateMonth")
                    {
                        if (!isNullTypeCode)
                        {
                            if (source == "authorInactive")
                            {
                                var dataResult = dataSource
                                  .SelectList(list => list
                                    .SelectGroup(x => x.DateCreated)
                                    .SelectGroup(x => x.Author)
                                    .SelectCount(x => x.Id)
                                  )
                                  .List<object[]>()
                                  .Select(x => new
                                  {
                                      EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                                      ContentAuthor = (string)x[1],
                                      InsertedDocumentCount = (int)x[2]
                                  });

                                var result = dataResult.GroupBy(x => new { x.EventMonth, x.ContentAuthor })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.EventMonth,
                                        ContentAuthor = group.Key.ContentAuthor,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                                    }).ToList();

                                return result;
                            }
                            else
                            {
                                var dataResult = dataSource
                                    .SelectList(list => list
                                        .SelectGroup(x => x.DateCreated)
                                        .SelectGroup(x => x.DocumentTypeCompressed)
                                        .SelectCount(x => x.Id)
                                    )
                                    .List<object[]>()
                                    .Select(x => new GridType()
                                    {
                                        EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                                        EntityTypeCode = ((DocumentTypeCompressed)x[1]).Code,
                                        EntityTypeName = string.Format("{0}({1})", ((DocumentTypeCompressed)x[1]).Name.ToString(), ((DocumentTypeCompressed)x[1]).Code),
                                        InsertedDocumentCount = (int)x[2]
                                    });

                                var result = dataResult.GroupBy(x => new { Month = x.EventMonth, x.EntityTypeCode, x.EntityTypeName })
                                    .Select(group => new GridType()
                                    {
                                        EventMonth = group.Key.Month,
                                        EntityTypeCode = group.Key.EntityTypeCode,
                                        EntityTypeName = group.Key.EntityTypeName,
                                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                                    }).ToList();

                                return result;
                            }
                        }

                        return GetDataByMonth(null, dataSource, true);
                    }

                    if (!isNullTypeCode)
                    {
                        if (source == "authorInactive")
                        {
                            var dataResult = dataSource
                                  .SelectList(list => list
                                    .SelectGroup(x => x.DateCreated)
                                    .SelectGroup(x => x.Author)
                                    .SelectCount(x => x.Id)
                                  )
                                  .List<object[]>()
                                  .Select(x => new
                                  {
                                      EventMonth = ((DateTime)x[0]).ToString("yyyy/MM/dd"),
                                      ContentAuthor = (string)x[1],
                                      InsertedDocumentCount = (int)x[2]
                                  });

                            var result = dataResult.GroupBy(x => new { x.EventMonth, x.ContentAuthor })
                                .Select(group => new GridType()
                                {
                                    EventMonth = group.Key.EventMonth,
                                    ContentAuthor = group.Key.ContentAuthor,
                                    InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                                }).ToList();

                            return result;
                        }
                        else
                        {
                            var dataResult = dataSource
                                .SelectList(list => list
                                    .SelectGroup(x => x.DateCreated)
                                    .SelectGroup(x => x.DocumentTypeCompressed)
                                    .SelectCount(x => x.Id)
                                )
                                .List<object[]>()
                                .Select(x => new GridType()
                                {
                                    EventMonth = ((DateTime)x[0]).ToString("yyyy/MM/dd"),
                                    EntityTypeCode = ((DocumentTypeCompressed)x[1]).Code,
                                    EntityTypeName = string.Format("{0}({1})", ((DocumentTypeCompressed)x[1]).Name.ToString(), ((DocumentTypeCompressed)x[1]).Code),
                                    InsertedDocumentCount = (int)x[2]
                                });

                            var result = dataResult.GroupBy(x => new { Fecha = x.EventMonth, x.EntityTypeCode, x.EntityTypeName })
                                .Select(group => new GridType()
                                {
                                    EventMonth = group.Key.Fecha,
                                    EntityTypeCode = group.Key.EntityTypeCode,
                                    EntityTypeName = group.Key.EntityTypeName,
                                    InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                                }).ToList();

                            return result;
                        }
                    }

                    return GetDataByFecha(null, dataSource, true);
                }
            }
        }

        private List<GridType> GetDataByYear(IQueryOver<DocumentModuleStats, DocumentModuleStats> data, IQueryOver<DocumentCompressed, DocumentCompressed> dataInactive, bool isInactive = false)
        {
            if (!isInactive)
            {
                var dataResult = data
                    .SelectList(list => list
                    .SelectGroup(x => x.EventMonth)
                    .SelectSum(x => x.InsertedDocumentCount)
                    .SelectSum(x => x.DeletedDocumentCount)
                    .SelectSum(x => x.InsertedCaseFolderCount)
                    .SelectSum(x => x.DeletedCaseFolderCount)
                )
                .List<object[]>()
                .Select(x => new
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy"),
                    InsertedDocumentCount = (int)x[1],
                    DeletedDocumentCount = (int)x[2],
                    InsertedCaseFolderCount = (int)x[3],
                    DeletedCaseFolderCount = (int)x[4]
                });

                var result = dataResult.GroupBy(x => new { x.EventMonth })
                    .Select(group => new GridType()
                    {
                        EventMonth = group.Key.EventMonth,
                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                    }).ToList();

                return result;
            }
            else
            {
                var dataResult = dataInactive
                    .SelectList(list => list
                    .SelectGroup(x => x.DateCreated)
                    .SelectCount(x => x.Id)
                )
                .List<object[]>()
                .Select(x => new
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy"),
                    InsertedDocumentCount = (int)x[1]
                });

                var result = dataResult.GroupBy(x => new { x.EventMonth })
                    .Select(group => new GridType()
                    {
                        EventMonth = group.Key.EventMonth,
                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                    }).ToList();

                return result;
            }
        }

        private List<GridType> GetDataByMonth(IQueryOver<DocumentModuleStats, DocumentModuleStats> data, IQueryOver<DocumentCompressed, DocumentCompressed> dataInactive, bool isInactive = false)
        {
            if (!isInactive)
            {
                var dataResult = data
                    .SelectList(list => list
                    .SelectGroup(x => x.EventMonth)
                    .SelectSum(x => x.InsertedDocumentCount)
                    .SelectSum(x => x.DeletedDocumentCount)
                    .SelectSum(x => x.InsertedCaseFolderCount)
                    .SelectSum(x => x.DeletedCaseFolderCount)
                )
                .List<object[]>()
                .Select(x => new
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                    InsertedDocumentCount = (int)x[1],
                    DeletedDocumentCount = (int)x[2],
                    InsertedCaseFolderCount = (int)x[3],
                    DeletedCaseFolderCount = (int)x[4]
                });

                var result = dataResult.GroupBy(x => new { x.EventMonth })
                    .Select(group => new GridType()
                    {
                        EventMonth = group.Key.EventMonth,
                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                    }).ToList();

                return result;
            }
            else
            {
                var dataResult = dataInactive
                    .SelectList(list => list
                    .SelectGroup(x => x.DateCreated)
                    .SelectCount(x => x.Id)
                )
                .List<object[]>()
                .Select(x => new
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                    InsertedDocumentCount = (int)x[1]
                });

                var result = dataResult.GroupBy(x => new { x.EventMonth })
                    .Select(group => new GridType()
                    {
                        EventMonth = group.Key.EventMonth,
                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                    }).ToList();

                return result;
            }
        }

        private List<GridType> GetDataByFecha(IQueryOver<DocumentModuleStats, DocumentModuleStats> data, IQueryOver<DocumentCompressed, DocumentCompressed> dataInactive, bool isInactive = false)
        {
            if (!isInactive)
            {
                var dataResult = data
                .SelectList(list => list
                .SelectGroup(x => x.EventMonth)
                .SelectSum(x => x.InsertedDocumentCount)
                .SelectSum(x => x.DeletedDocumentCount)
                .SelectSum(x => x.InsertedCaseFolderCount)
                .SelectSum(x => x.DeletedCaseFolderCount)
                )
                .List<object[]>()
                .Select(x => new
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy/MM/dd"),
                    InsertedDocumentCount = (int)x[1],
                    DeletedDocumentCount = (int)x[2],
                    InsertedCaseFolderCount = (int)x[3],
                    DeletedCaseFolderCount = (int)x[4]
                });

                var result = dataResult.GroupBy(x => new { x.EventMonth })
                    .Select(group => new GridType()
                    {
                        EventMonth = group.Key.EventMonth,
                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                        DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                        InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                        DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                    }).ToList();

                return result;
            }
            else
            {
                var dataResult = dataInactive
                    .SelectList(list => list
                    .SelectGroup(x => x.DateCreated)
                    .SelectCount(x => x.Id)
                )
                .List<object[]>()
                .Select(x => new
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy/MM/dd"),
                    InsertedDocumentCount = (int)x[1]
                });

                var result = dataResult.GroupBy(x => new { x.EventMonth })
                    .Select(group => new GridType()
                    {
                        EventMonth = group.Key.EventMonth,
                        InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                    }).ToList();

                return result;
            }
        }

        public static HtmlHelper GetHtmlHelper(Controller controller)
        {
            var viewContext = new ViewContext(controller.ControllerContext, new FakeView(), controller.ViewData, controller.TempData, TextWriter.Null);
            return new HtmlHelper(viewContext, new ViewPage());
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public void ExportToExcel(string GridModel)
        {
            ExcelExport exp = new ExcelExport();

            var data = DocumentsStatsService.GetAllStatisticsQueryOver()
                .Where(x => x.ContentAuthor != "contentsMoved")
                .SelectList(list => list
                    .SelectGroup(x => x.EventMonth)
                    .SelectGroup(x => x.EntityTypeId)
                    .SelectGroup(x => x.EntityType)
                    .SelectGroup(x => x.ContentAuthor)
                    .SelectGroup(x => x.Folder)
                    .SelectGroup(x => x.FolderId)
                    .SelectSum(x => x.InsertedDocumentCount)
                    .SelectSum(x => x.DeletedDocumentCount)
                    .SelectSum(x => x.InsertedCaseFolderCount)
                    .SelectSum(x => x.DeletedCaseFolderCount)
                    )
                .List<object[]>()
                .Select(x => new GridType()
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                    EntityTypeName = ((EntityTypeBase)x[2]) != null ? string.Format("{0} ({1})", ((EntityTypeBase)x[2]).Name.ToString(), ((EntityTypeBase)x[2]).Code) : (string)x[1],
                    ContentAuthor = (string)x[3],
                    FolderName = ((Folder)x[4]) != null ? string.Format("{0} ({1})", ((Folder)x[4]).Name.ToString(), ((Folder)x[4]).Code) : (string)x[5],
                    FolderTypeName = ((Folder)x[4]) != null ? string.Format("{0} ({1})", ((Folder)x[4]).EntityType.Name.ToString(), ((Folder)x[4]).EntityType.Code) : (string)x[5],
                    InsertedDocumentCount = (int)x[6],
                    DeletedDocumentCount = (int)x[7],
                    InsertedCaseFolderCount = (int)x[8],
                    DeletedCaseFolderCount = (int)x[9]
                })
                .OrderBy(x => x.EventMonth).ToList();

            var result = data
                .GroupBy(x => new { x.EventMonth, x.EntityTypeName, x.ContentAuthor, x.FolderName, x.FolderTypeName })
                .Select(group => new GridType()
                {
                    EventMonth = group.Key.EventMonth,
                    FolderName = group.Key.FolderName,
                    FolderTypeName = group.Key.FolderTypeName,
                    EntityTypeName = group.Key.EntityTypeName,
                    ContentAuthor = group.Key.ContentAuthor,
                    InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount),
                    DeletedDocumentCount = group.Sum(item => item.DeletedDocumentCount),
                    InsertedCaseFolderCount = group.Sum(item => item.InsertedCaseFolderCount),
                    DeletedCaseFolderCount = group.Sum(item => item.DeletedCaseFolderCount)
                })
                .OrderBy(x => x.EventMonth).ToList();

            GridProperties obj = ConvertGridObject(GridModel);
            exp.Export(obj, result, "Export.xlsx", ExcelVersion.Excel2010, false, false, "flat-saffron");
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public void ExcelExportInactive(string GridModel)
        {
            ExcelExport exp = new ExcelExport();

            FolderCompressed folderCompressed = new FolderCompressed();
            folderCompressed = null;
            DocumentTypeCompressed documentTypeCompressed = new DocumentTypeCompressed();
            documentTypeCompressed = null;
            FolderTypeCompressed folderTypeCompressed = new FolderTypeCompressed();
            folderTypeCompressed = null;

            var dataResult = CompressService.FindAllDocumentsCompressedQueryOver()
                .Inner
                .JoinAlias(x => x.FolderCompressed, () => folderCompressed)
                .JoinAlias(x => x.DocumentTypeCompressed, () => documentTypeCompressed)
                .JoinAlias(x => x.FolderCompressed.FolderTypeCompressed, () => folderTypeCompressed)
                .SelectList(list => list
                    .SelectGroup(x => x.DateCreated)
                    .SelectGroup(x => x.DocumentTypeCompressed)
                    .SelectGroup(x => x.Author)
                    .SelectGroup(x => x.FolderCompressed)
                    .SelectCount(x => x.Id)
                )
                .List<object[]>()
                .Select(x => new
                {
                    EventMonth = ((DateTime)x[0]).ToString("yyyy-MM"),
                    FolderName = string.Format("{0} ({1})", ((FolderCompressed)x[3]).Name.ToString(), ((FolderCompressed)x[3]).Code),
                    FolderTypeName = string.Format("{0} ({1})", ((FolderCompressed)x[3]).FolderTypeCompressed.Name.ToString(), ((FolderCompressed)x[3]).FolderTypeCompressed.Code),
                    EntityTypeName = string.Format("{0} ({1})", ((DocumentTypeCompressed)x[1]).Name.ToString(), ((DocumentTypeCompressed)x[1]).Code),
                    ContentAuthor = (string)x[2],
                    InsertedDocumentCount = (int)x[4]
                });

            IEnumerable result = dataResult
                .GroupBy(x => new { x.EventMonth, x.EntityTypeName, x.ContentAuthor, x.FolderName, x.FolderTypeName })
                .Select(group => new GridType()
                {
                    EventMonth = group.Key.EventMonth,
                    FolderName = group.Key.FolderName,
                    FolderTypeName = group.Key.FolderTypeName,
                    EntityTypeName = group.Key.EntityTypeName,
                    ContentAuthor = group.Key.ContentAuthor,
                    InsertedDocumentCount = group.Sum(item => item.InsertedDocumentCount)
                })
                .OrderBy(x => x.EventMonth).ToList();

            GridProperties obj = ConvertGridObject(GridModel);
            exp.Export(obj, result, "Export.xlsx", ExcelVersion.Excel2010, false, false, "flat-saffron");
        }

        private GridProperties ConvertGridObject(string gridProperty)
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            IEnumerable div = (IEnumerable)serializer.Deserialize(gridProperty, typeof(IEnumerable));
            GridProperties gridProp = new GridProperties();
            foreach (KeyValuePair<string, object> ds in div)
            {
                var property = gridProp.GetType().GetProperty(ds.Key, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
                if (property != null)
                {
                    Type type = property.PropertyType;
                    string serialize = serializer.Serialize(ds.Value);
                    object value = serializer.Deserialize(serialize, type);
                    property.SetValue(gridProp, value, null);
                }
            }
            return gridProp;
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult UpdateDataDocument()
        {
            DashboardSource dashBoardDocument;

            dashBoardDocument = GetDataFile(FILEDOCUMENT);

            var documents = DocumentService.FindAllDocumentsQueryOver();

            if (!string.IsNullOrEmpty(dashBoardDocument.LastUpdateDate))
            {
                if (dashBoardDocument.Total >= 1 || dashBoardDocument.Data.Count >= 1)
                {
                    var lastItem = dashBoardDocument.Data.Last();
                    var currentDate = DateTime.Now.ToLocalTime();
                    var lastDay = DateTime.DaysInMonth(currentDate.Year, currentDate.Month);

                    var dataResult = documents.WhereRestrictionOn(x => x.DateCreated).IsBetween(lastItem.Date).And(new DateTime(currentDate.Year, currentDate.Month, lastDay))
                        .SelectList(list => list
                            .SelectGroup(x => x.DateCreated)
                            .SelectCount(x => x.Id)
                        )
                        .List<object[]>()
                        .Select(x => new
                        {
                            Date = (DateTime)x[0],
                            Total = (int)x[1]
                        });

                    var result = dataResult.GroupBy(x => new { Date = new DateTime(x.Date.Year, x.Date.Month, 1) })
                        .Select(group => new DashboardData()
                        {
                            Date = group.Key.Date,
                            DateFormat = group.Key.Date.ToString("MMMM"),
                            Total = group.Sum(x => x.Total)
                        }).ToList();

                    foreach (var item in result)
                    {
                        var find = dashBoardDocument.Data.Find(x => x.Date == item.Date);

                        if (find != null)
                        {
                            if (lastItem.Date == item.Date && lastItem.Total != item.Total)
                            {
                                dashBoardDocument.Total -= lastItem.Total;
                                dashBoardDocument.Total += item.Total;
                            }

                            find.Total = item.Total;
                        }
                        else
                        {
                            dashBoardDocument.Total += item.Total;

                            dashBoardDocument.Data.Add(new DashboardData()
                            {
                                Date = item.Date,
                                DateFormat = item.DateFormat,
                                Total = item.Total
                            });
                        }
                    }

                    GetByMonthDashboard(dashBoardDocument.Data, false);

                    dashBoardDocument.Data = dashBoardDocument.Data.OrderBy(x => x.Date).ToList();
                }
            }
            else
            {
                dashBoardDocument.Total = documents.RowCount();

                if (dashBoardDocument.Total >= 1 || dashBoardDocument.Data.Count < 1)
                {
                    var dataResult = documents
                     .SelectList(list => list
                         .SelectGroup(x => x.DateCreated)
                         .SelectCount(x => x.Id)
                     )
                     .List<object[]>()
                     .Select(x => new
                     {
                         Date = (DateTime)x[0],
                         Total = (int)x[1]
                     });

                    var result = dataResult.GroupBy(x => new { Date = new DateTime(x.Date.Year, x.Date.Month, 1) })
                        .Select(group => new DashboardData()
                        {
                            Date = group.Key.Date,
                            DateFormat = group.Key.Date.ToString("MMMM"),
                            Total = group.Sum(x => x.Total)
                        }).ToList();

                    dashBoardDocument.Data = result;

                    GetByMonthDashboard(dashBoardDocument.Data);

                    dashBoardDocument.Data = dashBoardDocument.Data.OrderBy(x => x.Date).ToList();
                }
            }

            dashBoardDocument.LastUpdateDate = DateTime.Now.ToLocalTime().ToString("yyyy-MM.dd hh:mm:ss");

            var response = CreateDataFile(FILEDOCUMENT, dashBoardDocument);

            if (!response)
            {
                TempData[MessageType.Warning] = "Ha occurido un error al intentar acutalizar los datos del dashboard(documentos,expedientes,folders,inactivos)";
            }

            return Json(new { count = dashBoardDocument.Total, lastUpdateDate = dashBoardDocument.LastUpdateDate }, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult UpdateDataCaseFolder()
        {
            DashboardSource dashBoardCaseFolder;

            dashBoardCaseFolder = GetDataFile(FILECASEFOLDER);

            var caseFolder = DocumentService.FindAllCaseFoldersQueryOver();

            if (!string.IsNullOrEmpty(dashBoardCaseFolder.LastUpdateDate))
            {
                if (dashBoardCaseFolder.Total >= 1 || dashBoardCaseFolder.Data.Count >= 1)
                {
                    var lastItem = dashBoardCaseFolder.Data.Last();
                    var currentDate = DateTime.Now.ToLocalTime();
                    var lastDay = DateTime.DaysInMonth(currentDate.Year, currentDate.Month);

                    var dataResult = caseFolder.WhereRestrictionOn(x => x.DateCreated).IsBetween(lastItem.Date).And(new DateTime(currentDate.Year, currentDate.Month, lastDay))
                     .SelectList(list => list
                         .SelectGroup(x => x.DateCreated)
                         .SelectCount(x => x.Id)
                     )
                     .List<object[]>()
                     .Select(x => new
                     {
                         Date = (DateTime)x[0],
                         Total = (int)x[1]
                     });

                    var result = dataResult.GroupBy(x => new { Date = new DateTime(x.Date.Year, x.Date.Month, 1) })
                       .Select(group => new DashboardData()
                       {
                           Date = group.Key.Date,
                           DateFormat = group.Key.Date.ToString("MMMM"),
                           Total = group.Sum(x => x.Total)
                       }).ToList();

                    foreach (var item in result)
                    {
                        var find = dashBoardCaseFolder.Data.Find(x => x.Date == item.Date);

                        if (find != null)
                        {
                            if (lastItem.Date == item.Date && lastItem.Total != item.Total)
                            {
                                dashBoardCaseFolder.Total -= lastItem.Total;
                                dashBoardCaseFolder.Total += item.Total;
                            }

                            find.Total = item.Total;
                        }
                        else
                        {
                            dashBoardCaseFolder.Data.Add(new DashboardData()
                            {
                                Date = item.Date,
                                DateFormat = item.DateFormat,
                                Total = item.Total
                            });
                        }
                    }

                    GetByMonthDashboard(dashBoardCaseFolder.Data, false);

                    dashBoardCaseFolder.Data = dashBoardCaseFolder.Data.OrderBy(x => x.Date).ToList();
                }
            }
            else
            {
                dashBoardCaseFolder.Total = caseFolder.RowCount();

                if (dashBoardCaseFolder.Total >= 1 || dashBoardCaseFolder.Data.Count < 1)
                {
                    var dataResult = caseFolder
                      .SelectList(list => list
                          .SelectGroup(x => x.DateCreated)
                          .SelectCount(x => x.Id)
                      )
                      .List<object[]>()
                      .Select(x => new
                      {
                          Date = (DateTime)x[0],
                          Total = (int)x[1]
                      });

                    var result = dataResult.GroupBy(x => new { Date = new DateTime(x.Date.Year, x.Date.Month, 1) })
                       .Select(group => new DashboardData()
                       {
                           Date = group.Key.Date,
                           DateFormat = group.Key.Date.ToString("MMMM"),
                           Total = group.Sum(x => x.Total)
                       }).ToList();

                    dashBoardCaseFolder.Data = result;

                    GetByMonthDashboard(dashBoardCaseFolder.Data);

                    dashBoardCaseFolder.Data = dashBoardCaseFolder.Data.OrderBy(x => x.Date).ToList();
                }
            }

            dashBoardCaseFolder.LastUpdateDate = DateTime.Now.ToLocalTime().ToString("yyyy-MM.dd hh:mm:ss");

            CreateDataFile(FILECASEFOLDER, dashBoardCaseFolder);

            return Json(new { count = dashBoardCaseFolder.Total, lastUpdateDate = dashBoardCaseFolder.LastUpdateDate }, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult UpdateDataFolder()
        {
            DashboardSource dashBoardFolder;

            dashBoardFolder = GetDataFile(FILEFOLDER);

            var folder = FolderService.FindAllFolderQueryOver();

            folder = folder.Where(x => x.GetType() == typeof(Folder));

            if (!string.IsNullOrEmpty(dashBoardFolder.LastUpdateDate))
            {
                if (dashBoardFolder.Total >= 1 || dashBoardFolder.Data.Count >= 1)
                {
                    var lastItem = dashBoardFolder.Data.Last();
                    var currentDate = DateTime.Now.ToLocalTime();
                    var lastDay = DateTime.DaysInMonth(currentDate.Year, currentDate.Month);

                    var dataResult = folder
                        .WhereRestrictionOn(x => x.DateCreated).IsBetween(lastItem.Date).And(new DateTime(currentDate.Year, currentDate.Month, lastDay))
                        .SelectList(list => list
                            .SelectGroup(x => x.DateCreated)
                            .SelectCount(x => x.Id)
                        )
                        .List<object[]>()
                        .Select(x => new
                        {
                            Date = (DateTime)x[0],
                            Total = (int)x[1]
                        });

                    var result = dataResult.GroupBy(x => new { Date = new DateTime(x.Date.Year, x.Date.Month, 1) })
                        .Select(group => new DashboardData()
                        {
                            Date = group.Key.Date,
                            DateFormat = group.Key.Date.ToString("MMMM"),
                            Total = group.Sum(x => x.Total)
                        }).ToList();

                    foreach (var item in result)
                    {
                        var find = dashBoardFolder.Data.Find(x => x.Date == item.Date);

                        if (find != null)
                        {
                            if (lastItem.Date == item.Date && lastItem.Total != item.Total)
                            {
                                dashBoardFolder.Total -= lastItem.Total;
                                dashBoardFolder.Total += item.Total;
                            }

                            find.Total = item.Total;
                        }
                        else
                        {
                            dashBoardFolder.Data.Add(new DashboardData()
                            {
                                Date = item.Date,
                                DateFormat = item.DateFormat,
                                Total = item.Total
                            });
                        }
                    }

                    GetByMonthDashboard(dashBoardFolder.Data, false);

                    dashBoardFolder.Data = dashBoardFolder.Data.OrderBy(x => x.Date).ToList();
                }
            }
            else
            {
                dashBoardFolder.Total = folder.RowCount();

                if (dashBoardFolder.Total >= 1 || dashBoardFolder.Data.Count < 1)
                {
                    var dataResult = folder
                    .SelectList(list => list
                        .SelectGroup(x => x.DateCreated)
                        .SelectCount(x => x.Id)
                    )
                    .List<object[]>()
                    .Select(x => new
                    {
                        Date = (DateTime)x[0],
                        Total = (int)x[1]
                    });

                    var result = dataResult.GroupBy(x => new { Date = new DateTime(x.Date.Year, x.Date.Month, 1) })
                        .Select(group => new DashboardData()
                        {
                            Date = group.Key.Date,
                            DateFormat = group.Key.Date.ToString("MMMM"),
                            Total = group.Sum(x => x.Total)
                        }).ToList();

                    dashBoardFolder.Data = result;

                    GetByMonthDashboard(dashBoardFolder.Data);

                    dashBoardFolder.Data = dashBoardFolder.Data.OrderBy(x => x.Date).ToList();
                }
            }

            dashBoardFolder.LastUpdateDate = DateTime.Now.ToLocalTime().ToString("yyyy-MM.dd hh:mm:ss");

            CreateDataFile(FILEFOLDER, dashBoardFolder);

            return Json(new { count = dashBoardFolder.Total, lastUpdateDate = dashBoardFolder.LastUpdateDate }, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public ActionResult UpdateDataDocumentInactive()
        {
            DashboardSource dashBoardDocumentInactive;

            dashBoardDocumentInactive = GetDataFile(FILEDOCUMENTINACTIVE);

            var documentInactive = CompressService.FindAllDocumentsCompressedQueryOver();

            if (!string.IsNullOrEmpty(dashBoardDocumentInactive.LastUpdateDate))
            {
                if (dashBoardDocumentInactive.Total >= 1 || dashBoardDocumentInactive.Data.Count >= 1)
                {
                    var lastItem = dashBoardDocumentInactive.Data.Last();
                    var currentDate = DateTime.Now.ToLocalTime();
                    var lastDay = DateTime.DaysInMonth(currentDate.Year, currentDate.Month);

                    var dataResult = documentInactive.WhereRestrictionOn(x => x.DateCreated).IsBetween(lastItem.Date).And(new DateTime(currentDate.Year, currentDate.Month, lastDay))
                       .SelectList(list => list
                           .SelectGroup(x => x.DateCreated)
                           .SelectCount(x => x.Id)
                       )
                       .List<object[]>()
                       .Select(x => new
                       {
                           Date = (DateTime)x[0],
                           Total = (int)x[1]
                       });

                    var result = dataResult.GroupBy(x => new { Date = new DateTime(x.Date.Year, x.Date.Month, 1) })
                        .Select(group => new DashboardData()
                        {
                            Date = group.Key.Date,
                            DateFormat = group.Key.Date.ToString("MMMM"),
                            Total = group.Sum(x => x.Total)
                        }).ToList();

                    foreach (var item in result)
                    {
                        var find = dashBoardDocumentInactive.Data.Find(x => x.Date == item.Date);

                        if (find != null)
                        {
                            if (lastItem.Date == item.Date && lastItem.Total != item.Total)
                            {
                                dashBoardDocumentInactive.Total -= lastItem.Total;
                                dashBoardDocumentInactive.Total += item.Total;
                            }

                            find.Total = item.Total;
                        }
                        else
                        {
                            dashBoardDocumentInactive.Data.Add(new DashboardData()
                            {
                                Date = item.Date,
                                DateFormat = item.DateFormat,
                                Total = item.Total
                            });
                        }
                    }

                    GetByMonthDashboard(dashBoardDocumentInactive.Data, false);

                    dashBoardDocumentInactive.Data = dashBoardDocumentInactive.Data.OrderBy(x => x.Date).ToList();
                }
            }
            else
            {
                dashBoardDocumentInactive.Total = documentInactive.RowCount();

                if (dashBoardDocumentInactive.Total >= 1 || dashBoardDocumentInactive.Data.Count < 1)
                {
                    var dataResult = documentInactive
                       .SelectList(list => list
                           .SelectGroup(x => x.DateCreated)
                           .SelectCount(x => x.Id)
                       )
                       .List<object[]>()
                       .Select(x => new
                       {
                           Date = (DateTime)x[0],
                           Total = (int)x[1]
                       });

                    var result = dataResult.GroupBy(x => new { Date = new DateTime(x.Date.Year, x.Date.Month, 1) })
                        .Select(group => new DashboardData()
                        {
                            Date = group.Key.Date,
                            DateFormat = group.Key.Date.ToString("MMMM"),
                            Total = group.Sum(x => x.Total)
                        }).ToList();

                    dashBoardDocumentInactive.Data = result;

                    GetByMonthDashboard(dashBoardDocumentInactive.Data);

                    dashBoardDocumentInactive.Data = dashBoardDocumentInactive.Data.OrderBy(x => x.Date).ToList();
                }
            }

            dashBoardDocumentInactive.LastUpdateDate = DateTime.Now.ToLocalTime().ToString("yyyy-MM.dd hh:mm:ss");

            CreateDataFile(FILEDOCUMENTINACTIVE, dashBoardDocumentInactive);

            return Json(new { count = dashBoardDocumentInactive.Total, lastUpdateDate = dashBoardDocumentInactive.LastUpdateDate }, JsonRequestBehavior.AllowGet);
        }

        [RequiresPermission("View")]
        [AcceptVerbs("POST")]
        public void UpdateDataAccessLog()
        {
            DashboardSource dashBoardAccessLog;

            dashBoardAccessLog = GetDataFile(FILEACCESSLOG);

            var accessLog = AuditService.FindAllAccessLogEntriesQueryOver();

            accessLog = accessLog.Where(x => x.Action == AccessAction.LogOn);

            if (!string.IsNullOrEmpty(dashBoardAccessLog.LastUpdateDate))
            {
                if (dashBoardAccessLog.Total >= 1)
                {
                    var lastItem = dashBoardAccessLog.Data.Last();
                    var currentDate = DateTime.Now.ToLocalTime();
                    var lastDay = DateTime.DaysInMonth(currentDate.Year, currentDate.Month);

                    var dataResult = accessLog.WhereRestrictionOn(x => x.Date).IsBetween(lastItem.Date).And(new DateTime(currentDate.Year, currentDate.Month, lastDay))
                        .SelectList(list => list
                            .SelectGroup(x => x.Date)
                            .SelectCount(x => x.Id)
                            )
                        .List<object[]>()
                        .Select(x => new
                        {
                            Date = (DateTime)x[0],
                            Total = (int)x[1]
                        });

                    var result = dataResult.GroupBy(x => new { Date = new DateTime(x.Date.Year, x.Date.Month, 1) })
                        .Select(group => new DashboardData()
                        {
                            Date = group.Key.Date,
                            DateFormat = group.Key.Date.ToString("MMMM"),
                            Total = group.Sum(x => x.Total)
                        }).ToList();

                    foreach (var item in result)
                    {
                        var find = dashBoardAccessLog.Data.Find(x => x.Date == item.Date);

                        if (find != null)
                        {
                            if (lastItem.Date == item.Date && lastItem.Total != item.Total)
                            {
                                dashBoardAccessLog.Total -= lastItem.Total;
                                dashBoardAccessLog.Total += item.Total;
                            }

                            find.Total = item.Total;
                        }
                        else
                        {
                            dashBoardAccessLog.Data.Add(new DashboardData()
                            {
                                Date = item.Date,
                                DateFormat = item.DateFormat,
                                Total = item.Total
                            });
                        }
                    }

                    GetByMonthDashboard(dashBoardAccessLog.Data, false);

                    dashBoardAccessLog.Data = dashBoardAccessLog.Data.OrderBy(x => x.Date).ToList();
                }
            }
            else
            {
                dashBoardAccessLog.Total = accessLog.RowCount();

                if (dashBoardAccessLog.Total >= 1)
                {
                    var dataResult = accessLog
                      .SelectList(list => list
                          .SelectGroup(x => x.Date)
                          .SelectCount(x => x.Id)
                      )
                      .List<object[]>()
                      .Select(x => new
                      {
                          Date = (DateTime)x[0],
                          Total = (int)x[1]
                      });

                    var result = dataResult.GroupBy(x => new { Date = new DateTime(x.Date.Year, x.Date.Month, 1) })
                        .Select(group => new DashboardData()
                        {
                            Date = group.Key.Date,
                            DateFormat = group.Key.Date.ToString("MMMM"),
                            Total = group.Sum(x => x.Total)
                        }).ToList();

                    dashBoardAccessLog.Data = result;

                    GetByMonthDashboard(dashBoardAccessLog.Data);

                    dashBoardAccessLog.Data = dashBoardAccessLog.Data.OrderBy(x => x.Date).ToList();
                }
            }

            dashBoardAccessLog.LastUpdateDate = DateTime.Now.ToLocalTime().ToString("yyyy-MM.dd hh:mm:ss");

            CreateDataFile(FILEACCESSLOG, dashBoardAccessLog);
        }

        private DashboardSource GetDataFile(string pathFile)
        {
            var serializer = new XmlSerializer(typeof(DashboardSource));

            var dashboardSource = new DashboardSource();

            if (!Directory.Exists(ROUTDASHBOARD))
            {
                Directory.CreateDirectory(ROUTDASHBOARD);
            }

            bool existsFile = System.IO.File.Exists(pathFile);

            if (existsFile)
            {
                using (var stream = new FileStream(pathFile, FileMode.Open, FileAccess.Read))
                {
                    var reader = XmlReader.Create(stream);

                    try
                    {
                        dashboardSource = serializer.Deserialize(reader) as DashboardSource;
                    }
                    catch (FormatException)
                    {
                        return dashboardSource;
                    }
                    catch (XmlException)
                    {
                        return dashboardSource;
                    }
                }
            }

            return dashboardSource;
        }

        private bool CreateDataFile(string pathFile, DashboardSource dashboardSource)
        {
            XmlConfig = new XmlDocument();
            XmlConfig.XmlResolver = null;

            if (!Directory.Exists(ROUTDASHBOARD))
            {
                Directory.CreateDirectory(ROUTDASHBOARD);
            }

            try
            {
                var xml = Serialize(dashboardSource);

                XmlConfig.LoadXml(xml);
                XmlConfig.Save(pathFile);

                return true;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (XmlException)
            {
                return false;
            }
        }

        private void GetByMonthDashboard(List<DashboardData> data, bool firstTime = true)
        {
            if (data.Count >= 1)
            {
                DateTime from;
                if (firstTime)
                {
                    from = data.First().Date;
                }
                else
                {
                    from = data.Last().Date;
                }

                var to = DateTime.Now.ToLocalTime();

                var startMonth = firstTime ? 1 : from.Month;

                for (var i = from.Year; i <= to.Year; i++)
                {
                    for (var j = startMonth; j <= 12; j++)
                    {
                        var currentDate = new DateTime(i, j, 1);
                        DashboardData current;

                        current = data.Find(x => x.Date == currentDate);

                        if (current == null)
                        {
                            if (i == to.Year && j > to.Month)
                            {
                                continue;
                            }

                            data.Add(new DashboardData()
                            {
                                Date = currentDate,
                                DateFormat = currentDate.ToString("MMMM"),
                                Total = 0
                            });
                        }
                    }

                    startMonth = 1;
                }
            }
        }

        private static string Serialize(object obj)
        {
            try
            {
                var serializer = new XmlSerializer(obj.GetType());

                using (var stringWriter = new StringWriter())
                {
                    serializer.Serialize(stringWriter, obj);
                    return stringWriter.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.Out.WriteLine("Error Serialize: " + ex.Message);
                return string.Empty;
            }
        }
    }
}
