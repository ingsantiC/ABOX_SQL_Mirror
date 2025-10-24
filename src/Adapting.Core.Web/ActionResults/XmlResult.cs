using Adapting.Common.Util;

namespace Adapting.Core.Web.ActionResults
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Adapting.Core.Web.Serializers;
    using Common.Providers;
    using Microsoft.Practices.ServiceLocation;
    using Models;
    using static Adapting.Core.Web.Util.DelegateUtils;

    public class XmlResult<T> : BaseResult
    {
        private SerializerProvider serializerProvider;
        protected IEnumerable<T> Items { get; set; }
        protected bool FilterFeaturedFields;

        public XmlResult(IEnumerable<T> items)
        {
            this.Items = items;
        }

        public XmlResult(IEnumerable<T> items, IList<string> excludedProperties)
        {
            this.Items = items;            
            this.ExcludedProperties = excludedProperties;
        }

        public XmlResult(IEnumerable<T> items, IList<string> excludedProperties, bool filterFeaturedFields)
        {
            this.Items = items;
            this.ExcludedProperties = excludedProperties;
            this.FilterFeaturedFields = filterFeaturedFields;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            
            var controllerName = context.RouteData.Values["controller"].ToString();

            if (!controllerName.IsNullOrEmpty() && controllerName.ToLower().Equals("roles"))
            {
                var excludedCsvProperties = new List<string> { "Id", "Reason", "Tasks" };
                this.ExcludedProperties = excludedCsvProperties;
            }

            var xml = this.BuildXml();

            HttpResponseBase response = context.HttpContext.Response;
            
            response.ContentType = ListFormat.Xml;
            
            response.Write(xml);
        }

        public string XmlToString()
        {
            var xml = this.BuildXml();
            return xml;
        }

        public string BuildXml()
        {
            serializerProvider = ServiceLocator.Current.GetInstance<SerializerProvider>();

            var serializer = serializerProvider.GetSerializer<T>();

            if (this.ExcludedProperties!=null)
            {
                var serializeList = new GenericSerializer();
                return serializeList.SerializeList(this.Items, this.ExcludedProperties, this.FilterFeaturedFields);
            }

            return serializer.SerializeList(this.Items);
        }

        public string BuildCasefolderXml(bool isIndexXml = false, bool includeFoliation = false, string xmlFoliation = "", bool isCheck = false)
        {
            serializerProvider = ServiceLocator.Current.GetInstance<SerializerProvider>();

            var serializer = serializerProvider.GetSerializer<T>();

            if (this.ExcludedProperties != null)
            {
                var serializeList = new GenericSerializer();
                return serializeList.SerializeCasefolderList(this.Items, this.ExcludedProperties, this.FilterFeaturedFields, isIndexXml, includeFoliation, xmlFoliation, isCheck);
            }

            return serializer.SerializeList(this.Items);
        }
        //ExportXml
        public string BuildCasefolderExportXml(DateTime? fromDate, DateTime? toDate)
        {
            serializerProvider = ServiceLocator.Current.GetInstance<SerializerProvider>();

            var serializer = serializerProvider.GetSerializer<T>();

            if (this.ExcludedProperties != null)
            {
                var serializeList = new GenericSerializer();
                return serializeList.SerializeCasefolderExportList(this.Items, this.ExcludedProperties, this.FilterFeaturedFields, fromDate, toDate);
            }

            return serializer.SerializeList(this.Items);
        }

        public string BuildFoliationXml(Guid casefolderId, string casefolderCode, GetDateClassification func, GetIsReference funcIsRef, GetFileAnnxeInServer funcAnn, bool isIndexXml = false, bool IsFoliationXml = false)
        {
            serializerProvider = ServiceLocator.Current.GetInstance<SerializerProvider>();

            var serializer = serializerProvider.GetSerializer<T>();

            if (this.ExcludedProperties != null)
            {
                var serializeList = new GenericSerializer();
                bool isCustom = false;
                return serializeList.SerializeFoliationList(this.Items, this.ExcludedProperties, this.FilterFeaturedFields, casefolderId, casefolderCode, func, funcIsRef, funcAnn, isIndexXml, isCustom, IsFoliationXml );
            }

            return serializer.SerializeList(this.Items);
        }

        public string BuildFoliationXmlCustom(Guid casefolderId, string casefolderCode, GetDateClassification func, GetIsReference funcIsRef, GetFileAnnxeInServer funcAnn, bool isIndexXml = false, bool isCustom = false)
        {

            serializerProvider = ServiceLocator.Current.GetInstance<SerializerProvider>();

            var serializer = serializerProvider.GetSerializer<T>();

            if (this.ExcludedProperties != null)
            {
                var serializeList = new GenericSerializer();
                return serializeList.SerializeFoliationList(this.Items, this.ExcludedProperties, this.FilterFeaturedFields, casefolderId, casefolderCode, func, funcIsRef, funcAnn, isIndexXml, isCustom);
            }

            return serializer.SerializeList(this.Items);
        }
    }
}