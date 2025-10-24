namespace Adapting.Core.Web.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Web.Mvc;
    using Adapting.Common;
    using Adapting.Core.Web.Extensions;
    using Membership;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Criterion;

    public static class OrganizationDataBaseLinkHelper
    {
        public static MvcHtmlString TextBox(string name, string value, string size, string defaultValue)
        {
            return TextBoxNotEditable(name, value, size, defaultValue, false);
        }
        public static MvcHtmlString TextBoxNotEditable(string name, string value, string size, string defaultValue, bool notEditable)
        {
            var val = string.Empty;

            if(string.IsNullOrEmpty(value))
            {
                val = defaultValue;
            }
            else
            {
                val = value;
            }

            return MvcHtmlString.Create(string.Format("<input id=\"{0}\" name=\"{0}\" type=\"text\" value=\"{1}\" size=\"{2}\" {3}>", name, val, size, notEditable ? "readonly" : ""));
        }
        public static MvcHtmlString GetOrganizations(this HtmlHelper helper, string value, string mainFieldName)
        {
            var result = string.Empty;

            if (value != null)
            {
                var rolesString = value.Split(',');

                CreateOrganizationsByEntity<Organization>(mainFieldName, rolesString, "organization", "o", helper.Resource("Core, Organization") + " desconocida", ref result, role => role.Name, (x, y) => x.Code == y);
            }
            return MvcHtmlString.Create(result);
        }

        private static void CreateOrganizationsByEntity<T>(string mainFieldName, IEnumerable<string> orgString, string label, string labelId, string unknownLabel, ref string result, Func<T, string> defineName, Func<T, string, bool> criteria)
        {
            var orgEntity = orgString.Where(x => x.StartsWith(labelId + "_"));
            if (orgEntity.Count() == 0) return;

            List<string> codes = new List<string>();
            List<Guid> guids = new List<Guid>();

            foreach (var org in orgEntity)
            {
                var id = Regex.Replace(org, "^" + labelId + "_", "");
                Guid guid;
                if (Guid.TryParse(id, out guid))
                {
                    if (!guids.Contains(guid))
                    {
                        guids.Add(guid);
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(id) && id.StartsWith("__"))
                    {
                        codes.Add(id);
                    }
                }
            }

            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var retrievedEntities = new List<T>();

            
            if (typeof(T) == typeof(Organization))
            {
                retrievedEntities = GetOrganizationList(guids, codes, userService) as List<T>;
            }
            
            foreach (var org in orgEntity)
            {
                var id = Regex.Replace(org, "^" + labelId + "_", "");
                Guid guid;
                var entityRetrieved = default(T);
                if (Guid.TryParse(id, out guid))
                {
                    entityRetrieved = retrievedEntities.FirstOrDefault(x => ((PersistentObjectWithTypedId<Guid>)((object)x)).Id == new Guid(id));
                }
                else
                {
                    if (!string.IsNullOrEmpty(id) && id.StartsWith("__"))
                    {
                        entityRetrieved = retrievedEntities.FirstOrDefault(x => criteria(x, id));
                    }
                }

                var entityName = entityRetrieved != null ? defineName(entityRetrieved) : unknownLabel;
                result += "<span onclick=\"organizationDataBaseLinkFieldForSearch.deleteOrgElement('" + id + "','"+mainFieldName + "','" + mainFieldName + "');\"" +
                          " class=\"row tagOrg\" container=\""+mainFieldName+"\" paramId=\""+id+"\" id=\"target-" + mainFieldName +"_"+ id + "\">" + entityName + " </span>";
            }
        }

        private static IList<Organization> GetOrganizationList(List<Guid> guids, List<string> codes, IUserService userService)
        {
            var query = userService.FindAllQueryOrganizations();
            if (guids.Any() && codes.Any())
            {
                query = query.Where(x => x.Id.IsIn(guids) || x.Code.IsIn(codes));
            }
            else if (guids.Any())
            {
                query = query.Where(x => x.Id.IsIn(guids));
            }
            else if (codes.Any())
            {
                query = query.Where(x => x.Code.IsIn(codes));
            }
            else
            {
                return new List<Organization>();
            }
            return query.List();
        }

        public static Organization GetSelectedParentOrganization(string guid)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            Organization parentOrganization = null;
            Guid resultGuid;

            if (!string.IsNullOrEmpty(guid) && Guid.TryParse(guid, out resultGuid))
            {
                parentOrganization = userService.GetOrganization(resultGuid);
            }

            if(parentOrganization == null)
            {
                parentOrganization = userService.GetOrganization(Organization.RootCode);
            }

            return parentOrganization;
        }
    }
}
