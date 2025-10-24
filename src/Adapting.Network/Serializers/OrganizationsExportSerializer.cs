namespace Adapting.Network.Serializers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Membership;
    using Core.Web.Util;

    [Serializer(typeof(Organization))]
    public class OrganizationsExportSerializer : IExportSerializer
    {
        private readonly IList<string> ExcludedProperties = new List<string> { "Id", "Content", "Reason", "Schemas", "Children", "Roles" };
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
            var serializeXmlUtil = new SerializeXmlUtil<Organization>();

            return serializeXmlUtil.BuildXml(targets as IEnumerable<object>, excludedProperties);
        }

        public IEnumerable<object> FindItems()
        {
            return null;
        }

        public string ParseValue(object objValue, object item, PropertyInfo property)
        {
            if (objValue as User != null)
            {
                var propertyCode = objValue.GetType().GetProperty("UserName");

                if (propertyCode != null && propertyCode.GetValue(objValue, null) != null)
                {
                    return propertyCode.GetValue(objValue, null).ToString();
                }
            }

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
