namespace Adapting.Core.Serializers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Common.Attributes;
    using Common.Interfaces;
    using Search;
    using Web.Util;

    [Serializer(typeof(SavedSearch))]
    public class SavedSearchExportSerializer : IExportSerializer
    {
        private readonly IList<string> ExcludedProperties = new List<string> {  };
        public IEnumerable<object> FindReferences(string caseFolderCode)
        {
            return null;
        }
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
            var serializeXmlUtil = new SerializeXmlUtil<SavedSearch>();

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
            return string.Empty;
        }

        public string XmlLabelName(PropertyInfo property)
        {
            return null;
        }

        public IQueryable<object> GetItems(Dictionary<string, string> filters)
        {
            throw new System.NotImplementedException();
        }
    }
}
