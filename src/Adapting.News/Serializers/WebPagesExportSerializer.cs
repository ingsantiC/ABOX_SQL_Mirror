namespace Adapting.News.Serializers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    using Adapting.News.Domain;

    using Common.Attributes;
    using Common.Interfaces;
    using Core.Web.Util;  

    [Serializer(typeof(WebPage))]
    public class WebPagesExportSerializer : IExportSerializer
    {
        /// <summary>
        /// Propiedades que no se incluirán en la exportación
        /// </summary>
        private readonly IList<string> ExcludedProperties = new List<string>
            {
                "Id",
                "Reference",
                "Reason",
                "AclCacheHierarchies",
                "Children",
                "ActionNames",
                "NoInheritPermissions",
                "Contents",
                "Children",
                "FieldValues",
                "Comments",
                "Schemas",
                "HasCachedAcl",
                "AclEntries",
                "BodyBackup"
            };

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
            var serializeXmlUtil = new SerializeXmlUtil<WebPage>();

            return serializeXmlUtil.BuildXml(targets as IEnumerable<object>, excludedProperties);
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

        public IQueryable<object> GetItems(Dictionary<string, string> filters)
        {
            throw new System.NotImplementedException();
        }
    }
}
