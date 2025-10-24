namespace Adapting.Network.Serializers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Common.Util;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Membership;
    using Core.Web.Util;
    using Microsoft.Practices.ServiceLocation;


    [Serializer(typeof(Contact))]
    public class ContactsExportSerializer : IExportSerializer
    {
        private readonly IList<string> ExcludedProperties = new List<string> { "Id", "Reference", "Reason", "AclCacheHierarchies", "Contents", "Parent", "NoInheritPermissions", "Children", "FieldValues", "Comments", "MetaTitle", "MetaDescription", "MetaKeyWords", "Schemas", "HasCachedAcl", "AclEntries" };
        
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
            var serializeXmlUtil = new SerializeXmlUtil<Contact>();

            return serializeXmlUtil.BuildXml(targets as IEnumerable<object>, excludedProperties);
        }

        public IEnumerable<object> FindItems()
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var users = userService.FindAllContact();

            return users;
        }

        public string ParseValue(object objValue, object item, PropertyInfo property)
        {
            var contact = item as Contact;

            var value = string.Empty;            

            return value;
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
            throw new System.NotImplementedException();
        }
    }
}
