namespace Adapting.Core.Web.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Common.Attributes;
    using Common.Interfaces;
    using Util;
    using static Adapting.Core.Web.Util.DelegateUtils;

    [Serializer(null)]
    public class GenericSerializer : IExportSerializer
    {
        public string Serialize(object target)
        {
            return string.Empty;
        }

        public string SerializeList(object targets)
        {
            return SerializeList(targets, new List<string>());
        }

        public string SerializeList(object targets, IList<string> excludedProperties)
        {
            return SerializeList(targets, excludedProperties, false);
        }

        public string SerializeList(object targets, IList<string> excludedProperties, bool filterFeaturedFields)
        {
            var serializeXmlUtil = new SerializeXmlUtil();

            return serializeXmlUtil.BuildXml(targets as IEnumerable<object>, excludedProperties, string.Empty, filterFeaturedFields);

        }

        public string SerializeCasefolderList(object targets, IList<string> excludedProperties, bool filterFeaturedFields, bool isIndexXml = false, bool includeFoliation = false, string xmlFoliation = "", bool isCheck = false)
        {
            var serializeXmlUtil = new SerializeXmlUtil();

            return serializeXmlUtil.BuildCasefolderXml(targets as IEnumerable<object>, excludedProperties, string.Empty, filterFeaturedFields, isIndexXml, includeFoliation, xmlFoliation, isCheck);
        }
        //ExportXml
        public string SerializeCasefolderExportList(object targets, IList<string> excludedProperties, bool filterFeaturedFields, DateTime? fromDate, DateTime? toDate)
        {
            var serializeXmlUtil = new SerializeXmlUtil();

            return serializeXmlUtil.BuildCasefolderExportXml(targets as IEnumerable<object>, excludedProperties, string.Empty, filterFeaturedFields , fromDate, toDate);
        }


        public string SerializeFoliationList(object targets, IList<string> excludedProperties, bool filterFeaturedFields, Guid casefolderId, string casefolderCode, GetDateClassification func, GetIsReference funcIsRef, GetFileAnnxeInServer funcAnn, bool isIndexXml = false, bool isCustom = false, bool IsFoliationXml = false)
        {
            var serializeXmlUtil = new SerializeXmlUtil();

            return serializeXmlUtil.BuildFoliationXml(targets as IEnumerable<object>, excludedProperties, string.Empty, filterFeaturedFields, casefolderId, casefolderCode, func, funcIsRef, funcAnn, isIndexXml, isCustom, IsFoliationXml);
        }

        public string SerializeFoliationList(object targets, IList<string> excludedProperties, bool filterFeaturedFields, Guid casefolderId, string casefolderCode, GetDateClassification func, GetIsReference funcIsRef, GetFileAnnxeInServer funcAnn, bool isIndexXml = false, bool isCustom=false)
        {
            var serializeXmlUtil = new SerializeXmlUtil();

            return serializeXmlUtil.BuildFoliationXml(targets as IEnumerable<object>, excludedProperties, string.Empty, filterFeaturedFields, casefolderId, casefolderCode, func, funcIsRef, funcAnn, isIndexXml, isCustom);
        }

        public IEnumerable<object> FindItems()
        {
            return null;
        }

        public string ParseValue(object objValue, object item, PropertyInfo property)
        {
            return null;
        }

        public string XmlLabelName(PropertyInfo property)
        {
            return null;
        }

        ///<summary>
        /// Añade Filtros una vez realizadas las busquedas
        ///</summary>
        ///<param name="items"></param>
        public IEnumerable<object> Filter(IEnumerable<object> items)
        {
            return items;
        }

        public IEnumerable<object> FindReferences(string caseFolderCode)
        {
            return null;
        }

        public IQueryable<object> GetItems(Dictionary<string, string> filters)
        {
            throw new NotImplementedException();
        }
    }
}
