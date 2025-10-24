using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Adapting.Core.Web.Util;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Serializers
{
    [Serializer(typeof(Container))]
    public class ContainerExportSerializer : IExportSerializer
    {
        private readonly IList<string> ExcludedProperties = new List<string> { "Id", "Title", "Documents", "DocumentName", "IsLabeled", "LabeledDate",  "Reference", "Reason", "AclCacheHierarchies", "CodeAndName", "IsProtected", "IsClosed", "IsArchived", "Keywords", "Children", "AllChildren", "ActionNames", "NoInheritPermissions", "Contents", "Children", "FieldValues", "Comments", "Schemas", "HasCachedAcl", "AclEntries" };
        public string Serialize(object target)
        {
            return string.Empty;
        }
        public IEnumerable<object> FindReferences(string caseFolderCode)
        {
            return null;
        }
        public string SerializeList(object targets)
        {
            return SerializeList(targets, ExcludedProperties);
        }

        public string SerializeList(object targets, IList<string> excludedProperties)
        {
            var serializeXmlUtil = new SerializeXmlUtil<Container>();

            return serializeXmlUtil.BuildXml(targets as IEnumerable<object>, excludedProperties);
        }

        public IEnumerable<object> FindItems()
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var contenedores = archivoService.FindAllContainer();
            return contenedores;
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
