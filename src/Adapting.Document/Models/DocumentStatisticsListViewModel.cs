using System;
using System.Collections.Generic;

namespace Adapting.Document.Models
{
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Document.Domain;
    using Adapting.Document.Services;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;
    using Syncfusion.JavaScript;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using System.Xml.Serialization;

    public class DocumentStatisticsListViewModel : ListViewModel<DocumentModuleStats>
    {
        private IDocumentStatisticsService _DocumentsStatsService;
        private IDocumentStatisticsService DocumentsStatsService
        {
            get { return _DocumentsStatsService ?? (_DocumentsStatsService = ServiceLocator.Current.GetInstance<IDocumentStatisticsService>()); }
        }

        public string OptionSelected { get; set; }
        public string PlaceholderOptionSelected { get; set; }
        public List<GridType> DataGrid { get; set; }
        public string LastDateTime { get; set; }
        public List<SelectListItem> EntityTypes { get; set; }
        public List<SelectListItem> GroupBy { get; set; }
        public List<SelectListItem> ConsolidateBy { get; set; }
        public List<SelectListItem> StateContent { get; set; }
        public DashboardData Dashboard { get; set; }
        public DashboardSource DashBoardDocument { get; set; }
        public DashboardSource DashBoardCaseFolder { get; set; }
        public DashboardSource DashBoardFolder { get; set; }
        public DashboardSource DashBoardDocumentInactive { get; set; }
        public DashboardSource DashBoardContainer { get; set; }
        public DashboardSource Document { get; set; }
        public IList<FolderType> Types { get; set; }
        public List<SelectListItem> ChartTypes
        { get
            {
                return new List<SelectListItem>()
                {
                    new SelectListItem() { Text = "Column Chart", Value = "ColumnChart" },
                    new SelectListItem() { Text = "Line Chart", Value = "LineChart" },
                    new SelectListItem() { Text = "Stacked Column Chart", Value = "StackedColumnChart" },
                    new SelectListItem() { Text = "Bar Chart", Value = "BarChart" },
                    new SelectListItem() { Text = "Spline Chart", Value = "SplineChart" },
                    new SelectListItem() { Text = "Pie Chart", Value = "PieChart" },
                    new SelectListItem() { Text = "Doughnut Chart", Value = "DoughnutChart" },
                    new SelectListItem() { Text = "Multiple Pie Chart", Value = "MultiplePieChart" }

                };
            }
        }

        public bool ExistsIdInEntityTypesToStats(Guid id)
        {
            var type = DocumentsStatsService.GetAllEntityTypesToStats().FirstOrDefault(x => x.EntityTypeId == id);

            return type != null;
        }

        public bool CanEdit()
        {
            var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();
            var user = HttpContext.Current.User;

            return user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner) || authorizationService.CheckAccess(user, new[] { "DocumentStatistics_Edit" });
        }
    }

    public class ChartFilter
    {
        public DateTime To { get; set; }
        public DateTime From { get; set; }
        public string GroupBy { get; set; }
        public string Source { get; set; }
        public string TypeCode { get; set; }
        public string ConsolidateBy { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
    }

    public class GridType
    {
        [Display(Name = "NOMBRE CARPETA/EXPEDIENTE")]
        public string FolderName { get; set; }

        [Display(Name = "CODIGO C/E")]
        public string FolderCode { get; set; }

        [Display(Name = "TIPO DE CARPETA/EXPEDIENTE")]
        public string FolderTypeName { get; set; }

        [Display(Name = "CODIGO TIPO C/E")]
        public string FolderTypeCode { get; set; }

        [Display(Name = "MES")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM}")]
        public string EventMonth { get; set; }

        [Display(Name = "AUTOR")]
        public string ContentAuthor { get; set; }

        [Display(Name = "TIPO DOCUMENTAL")]
        public string EntityTypeName { get; set; }

        [Display(Name = "CODIGO TIPO DOCUMENTAL")]
        public string EntityTypeCode { get; set; }
        public int InsertedDocumentCount { get; set; }
        public int DeletedDocumentCount { get; set; }
        public int InsertedCaseFolderCount { get; set; }
        public int DeletedCaseFolderCount { get; set; }

    }

    public class DataGridFilter
    {
        public int Skip { get; set; }
        public int Take { get; set; }
        public string antiForgery { get; set; }
        public bool RequiresCounts { get; set; }
        public string Table { get; set; }
        public List<string> Group { get; set; }
        public List<string> Select { get; set; }
        public List<string> Expand { get; set; }
        public List<Sort> Sorted { get; set; }
        public List<SearchFilter> Search { get; set; }
        public List<CustomWhereFilter> Where { get; set; }
        public List<Aggregate> Aggregates { get; set; }
    }

    public class CustomWhereFilter
    {
        public string Field { get; set; }
        public bool IgnoreCase { get; set; }
        public bool IsComplex { get; set; }
        public string Operator { get; set; }
        public string Condition { get; set; }
        public string value { get; set; }
        public List<CustomWhereFilter> predicates { get; set; }
    }

    [Serializable]
    [XmlRoot("xml")]
    public class DashboardSource
    {
        [XmlElement("total")]
        public int Total { get; set; }
        [XmlElement("lastUpdateDate")]
        public string LastUpdateDate  { get; set; }
        [XmlArrayItem("data")]
        public List<DashboardData> Data { get; set; }
    }
    [Serializable]
    public class DashboardData
    {
        [XmlElement("date")]
        public DateTime Date { get; set; }

        [XmlElement("dateFormat")]
        public string DateFormat { get; set; }

        [XmlElement("total")]
        public int Total { get; set; }
    }


    public class ChartAccessOfLogin
    {
        public string MonthFormat { get; set; }
        public int Month { get; set; }
        public int TotalAccess { get; set; }
    }
}
