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


    [Serializer(typeof(User))]
    public class UsersExportSerializer : IExportSerializer
    {
        private readonly IList<string> ExcludedProperties = new List<string> { "Id", "Content", "Name", "Reason", "Schemas", "Password", "Salt", "Photo", "FullName", "Hidden", "LastLogOnDate", "IsProtected", "AclCacheHierarchies", "FilesDownloaded" };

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
            var serializeXmlUtil = new SerializeXmlUtil<User>();

            return serializeXmlUtil.BuildXml(targets as IEnumerable<object>, excludedProperties);
        }

        public IEnumerable<object> FindItems()
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var users = userService.FindAllUsers().Where(x => !x.Roles.Contains(userService.GetRole(Role.SuperUser)) && !x.Roles.Contains(userService.GetRole(Role.Partner)));

            return users;
        }

        public string ParseValue(object objValue, object item, PropertyInfo property)
        {
            var user = item as User;

            var value = string.Empty;

            if (user != null && objValue != null)
            {
                if (property.Name == "Roles")
                {
                    var propertyCode = objValue.GetType().GetProperty("Code");

                    if (propertyCode != null && propertyCode.GetValue(objValue, null) != null)
                    {
                        var roleCode = propertyCode.GetValue(objValue, null).ToString();

                        value = !roleCode.Substring(1).IsGuid() ? roleCode : "#NO#";
                    }
                }

            }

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

        public IQueryable<object> GetItems(Dictionary<string, string> filters)
        {
            throw new System.NotImplementedException();
        }
    }
}
