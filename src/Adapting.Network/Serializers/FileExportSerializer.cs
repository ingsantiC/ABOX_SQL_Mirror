using System.Reflection;
using Adapting.Core.Web.Util;

namespace Adapting.Network.Serializers
{
    using Adapting.Common.Interfaces;
    using Common.Attributes;
    using Core.Contents;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    [Serializer(typeof(File))]
    public class FileExportSerializer : IExportSerializer
    {
        private readonly IList<string> ExcludedProperties = new List<string> { "Hash", "HasCachedAcl", "ActionNames", "Language", "NoInheritPermissions", "Contents", 
            "Children", "FieldValues", "Comments", "MetaTitle", "MetaDescription", "MetaKeyWords","Schemas","AclEntries","IsRemoved" ,"DateCreated","DateModified","DownloadedUsers"};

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
            var serializeXmlUtil = new SerializeXmlUtil<File>();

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
            var value = string.Empty;
            var menuEntry = item as File;

            return value;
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
            throw new NotImplementedException();
        }
    }
}
