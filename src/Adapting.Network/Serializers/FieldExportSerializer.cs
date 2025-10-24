namespace Adapting.Network.Serializers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Metadata;
    using Core.Web.Util;
    
    [Serializer(typeof(Field))]
    public class FieldExportSerializer : IExportSerializer
    {
        private readonly IList<string> ExcludedProperties = new List<string> { "Id, FieldValues" };
        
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
            var serializeXmlUtil = new SerializeXmlUtil<Field>();

            return serializeXmlUtil.BuildXml(targets as IEnumerable<object>, excludedProperties, "field");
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
