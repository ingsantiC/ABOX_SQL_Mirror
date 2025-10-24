namespace Adapting.AboxReport.Serializers
{
    using System.Text;
    using System.Linq;
    using Services;
    using Core.Web.Util;
    using Network.Services;
    using Microsoft.Practices.ServiceLocation;
    using System.Collections.Generic;
    using System.Reflection;
    using Common.Attributes;
    using Common.Interfaces;
    using Domain;

    [Serializer(typeof(AboxReport))]
    public class AboxReportExportSerializer : IExportSerializer
    {

        private IAboxReportsService aboxReportService;

        private IAboxReportsService AboxReportService
        {
            get { if (this.aboxReportService == null) { this.aboxReportService = ServiceLocator.Current.GetInstance<IAboxReportsService>(); } return this.aboxReportService; }
        }

        private readonly IList<string> ExcludedProperties = new List<string> { "Groups", "Columns", "GroupColumn", "GroupsList", "ContentAmount", "MinDate", "MaxDate", "ObjectWithProperties", "Contents" };

        public string Serialize(object target)
        {
            return string.Empty;
        }

        public string SerializeList(object targets)
        {
            return SerializeList(targets, ExcludedProperties);
        }

        public string SerializeList(object targets, IList<string> excludedProperties)
        {
            var serializeXmlUtil = new SerializeXmlUtil<AboxReport>();

            return serializeXmlUtil.BuildXml(targets as IEnumerable<object>, excludedProperties);
        }

        public IEnumerable<object> FindItems()
        {
            return null;
        }

        public IEnumerable<object> Filter(IEnumerable<object> items)
        {
            return items;
        }

        public string ParseValue(object objValue, object item, PropertyInfo property)
        {
            var aboxReport = item as AboxReport;

            var value = string.Empty;

            if (aboxReport != null && objValue != null)
            {
                switch (property.Name)
                {
                    case "SavedSearchId":
                        value = aboxReport.SavedSearch.Code;
                        break;

                    case "AboxReportTypeId":
                        value = aboxReport.AboxReportType.Code;
                        break;

                    case "DocumentTypeId":
                        value = aboxReport.DocumentType.Code;
                        break;

                    case "AboxReportCategoryId":
                        value = aboxReport.AboxReportCategory.Code;                        
                        break;
                    case "RowsOrder":
                        var val = new StringBuilder();
                        List<RowOrder> orders = AboxReportService.FindAllRowsOrder().Where(x=> x.AboxReport.Id == aboxReport.Id).ToList();
                        foreach (var rowOrder in orders)
                        {
                            if (rowOrder != null)
                            {
                                val.Append("[");
                                //se agrega el OrderName
                                val.Append(string.Format("{0},", rowOrder.OrderName));
                                val.Append(string.Format("{0},", rowOrder.SortType));
                                rowOrder.AboxReportTypeField = AboxReportService.GetAboxReportType(aboxReport.AboxReportType.Id).AboxReportTypeFields.FirstOrDefault(x => x.Field.Id == rowOrder.AboxReportTypeField.Field.Id);
                                val.Append(rowOrder.AboxReportTypeField != null
                                        ? rowOrder.AboxReportTypeField.Field.Name.SingleString
                                        : string.Empty);
                                val.Append("]");
                            }
                        }
                        value = string.IsNullOrEmpty(val.ToString()) ? "#NO#" : val.ToString();
                        break;
                }
            }

            return value;
        }

        public string XmlLabelName(PropertyInfo property)
        {
            if (property.Name.Equals("AboxReportId"))
                return "Id";
            if (property.Name.Equals("Code"))
                return "Code";
            if (property.Name.Equals("Name"))
                return "Name";
            if (property.Name.Equals("CheckPermissions"))
                return "CheckPermissions";
            if (property.Name.Equals("AllowSelection"))
                return "AllowSelection";
            if (property.Name.Equals("Description"))
                return "Description";
            if (property.Name.Equals("SavedSearchId"))
                return "SavedSearchId";
            if (property.Name.Equals("AboxReportTypeId"))
                return "AboxReportTypeId";
            if (property.Name.Equals("DocumentTypeId"))
                return "DocumentTypeId";
            if (property.Name.Equals("AboxReportCategoryId"))
                return "AboxReportCategoryId";
            if (property.Name.Equals("AutomaticGenerate"))
                return "AutomaticGenerate";
            if (property.Name.Equals("DayWeek"))
                return "DayWeek";
            if (property.Name.Equals("DayMonth"))
                return "DayMonth";
            if (property.Name.Equals("TypeAnnex"))
                return "TypeAnnex";
            if (property.Name.Equals("EditSearch"))
                return "EditSearch";

            return null;
        }

        public IEnumerable<object> FindReferences(string caseFolderCode)
        {
            return null;
        }

        public IQueryable<object> GetItems(Dictionary<string, string> filters)
        {
            throw new System.NotImplementedException();
        }
    }
}
