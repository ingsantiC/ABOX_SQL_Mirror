using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Adapting.Common.Interfaces;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Util;

namespace Adapting.Network.Serializers
{
    class MasterListElementsExportSerializer : IExportSerializer
    {
        private readonly IList<string> ExcludedProperties = new List<string> {};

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
            var serializeXmlUtil = new SerializeXmlUtil<MasterListElement>();
            
            return serializeXmlUtil.BuildXml(targets as IEnumerable<object>, excludedProperties);
        }

        public IEnumerable<object> FindItems()
        {
            return null;
        }
        public IEnumerable<object> FindReferences(string caseFolderCode)
        {
            return null;
        }
        public IEnumerable<object> Filter(IEnumerable<object> items)
        {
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

        public IQueryable<object> GetItems(Dictionary<string, string> filters)
        {
            throw new NotImplementedException();
        }
    }
}
