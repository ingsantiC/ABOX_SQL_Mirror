namespace Adapting.Document.Serializers
{
    using Common.Interfaces;
    using Common.Attributes;
    using Domain;
    using System.Collections.Generic;
    using System.Reflection;
    using Core.Web.Util;
    using Services;
    using Microsoft.Practices.ServiceLocation;

    [Serializer(typeof(Keyword))]
    class KeywordExportSerializer : IExportSerializer
    {
        private readonly IList<string> ExcludedProperties = new List<string>();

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
            var serializeXmlUtil = new SerializeXmlUtil<Keyword>();

            return serializeXmlUtil.BuildXml(targets as IEnumerable<object>, excludedProperties);
        }

        public IEnumerable<object> FindItems()
        {
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var keywords = documentService.FindAllKeywordsQueryable();

            return keywords;
        }

        public IEnumerable<object> Filter(IEnumerable<object> items)
        {
            //no es necesario los filtros
            return items;
        }

        public string ParseValue(object objValue, object item, PropertyInfo property)
        {
            return null;
        }

        public string XmlLabelName(PropertyInfo property)
        {
            return null;
        }
        public IEnumerable<object> FindReferences(string caseFolderCode)
        {
            return null;
        }

        public System.Linq.IQueryable<object> GetItems(Dictionary<string, string> filters)
        {
            throw new System.NotImplementedException();
        }
    }
}
