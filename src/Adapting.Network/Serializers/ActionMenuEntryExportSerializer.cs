namespace Adapting.Network.Serializers
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Portal;
    using Core.Web.Util;
    using Core.Membership;
    using Microsoft.Practices.ServiceLocation;
    using System.Linq;

    [Serializer(typeof(ActionMenuEntry))]
    public class ActionMenuEntryExportSerializer : IExportSerializer
    {
        private readonly IList<string> ExcludedProperties = new List<string> { "ChildEntries" };

        private ISiteService siteService;

        private ISiteService SiteService
        {
            get
            {
                if (this.siteService == null)
                {
                    this.siteService = ServiceLocator.Current.GetInstance<ISiteService>();
                }

                return this.siteService;
            }
        }

        private IUserService userService;

        private IUserService Userservice
        {
            get
            {
                return userService ?? (userService = ServiceLocator.Current.GetInstance<IUserService>());
            }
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
            var serializeXmlUtil = new SerializeXmlUtil<ActionMenuEntry>();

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
            var menuEntry = item as ActionMenuEntry;


            if (menuEntry != null && objValue != null)
            {
                if (property.Name == "Parent" && menuEntry.Parent != null)
                {
                    if (menuEntry.Parent.Parent == null)
                    {
                        var menu = SiteService.GetMenu(menuEntry);
                        if (menu != null)
                            return menu.Code;
                    }
                        
                    return string.IsNullOrEmpty(menuEntry.Parent.Code) ? menuEntry.Parent.Id+"": menuEntry.Parent.Code;
                }

                if (property.Name == "StaticContent")
                {
                    var staticContent = menuEntry.StaticContent;
                    if (staticContent!=null)
                    {
                        return staticContent.Code;
                    }
                    return string.Empty;
                }

                if(property.Name == "ViewRoles")
                {
                    var role = objValue as Role;
                    if (role != null)
                    {
                      switch (role.RoleType.Name)
                      {
                          case "Role":
                              return "r_" + role?.Code;
                          case "User":
                              var user = Userservice.GetUser(new Guid(role.Code.Substring(1)));
                              return "u_" + user?.UserName;
                          case "Organization":
                              var organization = Userservice.GetOrganization(new Guid(role.Code.Substring(1)));
                              return "o_" + organization?.Code;
                      }
                    } 
                    
                }
            }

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
