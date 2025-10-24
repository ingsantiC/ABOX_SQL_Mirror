using Adapting.Network.Services;

namespace Adapting.Network.Web.Models.Membership
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Culture;
    using Core.Membership;
    using Common.Util;
    using Core.Web.Models;
    using NHibernate;
    using NHibernate.Criterion;
    using FluentNHibernate.Conventions;

    public class UserFilter : INhViewFilter<User>
    {        
        public bool IsActive
        {
            get
            {
                return (!string.IsNullOrEmpty(FilterString) || !string.IsNullOrEmpty(FilterEmail) || this.Disabled.HasValue || this.RolesForFilter != null || this.Role != null
                    || this.Organization != null || this.UserGroup != null || this.UserType != null);

            }
        }

        public int PageSize { get; set; }

        public bool ShowFullFilter
        {
            get
            {
                return !(this.Role == null &&
                         this.Organization == null &&
                         this.UserGroup == null &&
                         this.UserType == null);
            }
        }

        public string FilterString { get; set; }

        public string FilterEmail { get; set; }

        public Organization Organization { get; set; }

        public Role Role { get; set; }

        public UserGroup UserGroup { get; set; }

        public UserType UserType { get; set; }

        public bool? Disabled { get; set; }

        public bool HasUserTypes { get; set; }

        public bool HasUserGroups { get; set; }

        public bool HasOrganizations { get; set; }

        public IList<Role> Roles { get; set; }

        public IList<Role> RolesForFilter { get; set; }

        public IList<Organization> Organizations { get; set; }

        public IList<UserGroup> UserGroups { get; set; }

        public IQueryable<UserType> UserTypes { get; set; }

        public IList<Organization> RootOrganizations { get; set; }

        public string State { get; set; }

        public SelectList States { get; set; }

        public string LabelName { get; set; }

        public bool DefaultOrganization { get; set; }
        public bool DefaultUserType { get; set; }
        public string RoleLinkFilter { get; set; }
        public List<Organization> OrganizationsForRoleLinkFilter { get; set; }
        public List<Role> RolesForRoleLinkFilter { get; set; }

        public void Validate()
        {

        }

        public IEnumerable<User> Apply(IEnumerable<User> collection)
        {
          return collection;
        }

        public IQueryOver<User, User> Apply(IQueryOver<User, User> collection)
        {
            if (collection != null)
            {
                if (this.RolesForFilter != null && this.RolesForFilter.Any())
                {
                    var ids = new List<Guid>();
                    foreach (var role in RolesForFilter)
                    {
                        if (role.Users.Any())
                        {
                            ids.AddRange(role.Users.Select(u => u.Id));
                        }
                    }

                    if (ids.Any())
                    {
                        collection.Where((x => x.Id.IsIn(ids.ToArray())));
                    }


                }

                if (this.Disabled != null)
                {
                    collection = from u in collection where u.Enabled != this.Disabled select u;
                }

                if (!string.IsNullOrEmpty(FilterString))
                {
                    var collectionClone = collection.Clone();

                    var collectionSummary = collectionClone.Select(x => x.FullName,
                                                                   x => x.Id, x => x.UserName).List<object[]>()
                        .Select(properties => new
                                                  {
                                                      FullName = (string) properties[0],
                                                      Id = (Guid) properties[1],
                                                      UserName = (String) properties[2]
                                                  });

                    var collectionSummaryFiltered =
                        collectionSummary.Where(
                            x =>
                            x.FullName.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())
                            || x.UserName.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())).
                            Select(x => x.Id);

                    collection = collection.Where(x => x.Id.IsIn(collectionSummaryFiltered.ToArray()));
                }

                //Filtro por Email
                if (!string.IsNullOrEmpty(FilterEmail))
                {
                    var collectionClone = collection.Clone();

                    var collectionSummary = collectionClone.Select(x => x.Email, x=> x.Id).List<object[]>()
                                                           .Select(prop => new { Email = (string)prop[0], Id=(Guid)prop[1] });

                    var collectionFiltered = collectionSummary.Where(
                        x => x.Email.RemoveAccentsAndLowercase().Contains(FilterEmail.RemoveAccentsAndLowercase())).Select(x => x.Id);

                    collection = collection.Where(x => x.Id.IsIn(collectionFiltered.ToArray()));
                }

                if (this.Organization != null && string.IsNullOrEmpty(this.RoleLinkFilter))
                {
                    collection.JoinQueryOver<Organization>(x => x.Organizations).Where(c => c.Id == this.Organization.Id);
                }

                if (this.Role != null && string.IsNullOrEmpty(this.RoleLinkFilter))
                {
                    collection.JoinQueryOver<Role>(x => x.Roles).Where(c => c.Id == this.Role.Id);
                }

                if (this.UserGroup != null)
                {
                    collection.JoinQueryOver<UserGroup>(x => x.UserGroups).Where(c => c.Id == this.UserGroup.Id);
                }

                if (this.UserType != null)
                {
                    collection = from u in collection where u.UserType == this.UserType select u;
                }

                if (!string.IsNullOrEmpty(this.RoleLinkFilter))
                {
                    if (this.Organization != null && this.OrganizationsForRoleLinkFilter != null)
                    {
                        this.OrganizationsForRoleLinkFilter.Add(this.Organization); //Se agrega la organización del filtro organización
                    }

                    if (this.Role != null && this.RolesForRoleLinkFilter != null)
                    {
                        this.RolesForRoleLinkFilter.Add(this.Role); //Se agrega el rol del filtro rol
                    }

                    //Filtrar usuarios por las organizaciones del metadato Rolelink
                    if (this.OrganizationsForRoleLinkFilter != null && this.OrganizationsForRoleLinkFilter.Count > 0)
                    {
                        collection.JoinQueryOver<Organization>(x => x.Organizations).Where(c => c.Id.IsIn(this.OrganizationsForRoleLinkFilter.Distinct().Select(y => y.Id).ToArray()));
                    }

                    //Filtrar usuarios por los roles del metadato Rolelink
                    if (this.RolesForRoleLinkFilter != null && this.RolesForRoleLinkFilter.Count > 0)
                    {
                        collection.JoinQueryOver<Role>(x => x.Roles).Where(c => c.Id.IsIn(this.RolesForRoleLinkFilter.Distinct().Select(y => y.Id).ToArray()));
                    }
                }
            }

            return collection;
        }
    }
}
