using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Web.Util;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Network.Serializers
{
    [Serializer(typeof(AclCacheEntry))]
    public class AclCacheEntryExportSerializer : IExportSerializer
    {
        private readonly IList<string> ExcludedProperties = new List<string> { "Id"};
        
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
            var serializeXmlUtil = new SerializeXmlUtil<AclCacheEntry>();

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
            var aclCacheEntry = item as AclCacheEntry;
            var us = ServiceLocator.Current.GetInstance<IUserService>();
            var value = string.Empty;

            if (aclCacheEntry != null && objValue != null)
            {
                if (property.Name == "Role")
                {
                    var role = aclCacheEntry.Role;
                    if (role.Hidden)
                    {
                        if (role.Code.StartsWith("u"))
                        {
                            Guid userid;
                            if (Guid.TryParse(role.Code.Substring(1), out userid))
                            {
                                return "u_" + us.GetUser(userid).UserName;
                            }
                        }
                        if (role.Code.StartsWith("o"))
                        {
                            Guid orgId;
                            if (Guid.TryParse(role.Code.Substring(1), out orgId))
                            {
                                return "o_" + us.GetOrganization(orgId).Code;
                            }
                        }
                    }
                    return "r_" + role.Code;
                }
            }

            return value;
        }

        public string XmlLabelName(PropertyInfo property)
        {
            if (property.Name.Equals("Content")) 
                return "Code";
            if (property.Name.Equals("ViewPermission"))
                return "View";
            if (property.Name.Equals("EditPermission"))
                return "Edit";
            if (property.Name.Equals("DeletePermission"))
                return "Delete";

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
