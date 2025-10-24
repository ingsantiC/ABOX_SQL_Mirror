namespace Adapting.Network.Web.Models.Portal
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using Adapting.Core.Application;
    using Adapting.Core.Membership;
    using Common.Interfaces;
    using Common.Util;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate;
    using NHibernate.Criterion;

    public class AccessLogFilter : IViewFilter<AccessLog>
    {
        public bool IsActive
        {
            get
            {
                return !(string.IsNullOrEmpty(FilterString) &&
                         this.StartDate == null &&
                         this.EndDate == null &&
                         !this.ShowFullFilter);
            }
        }

        public int PageSize { get; set; }

        public bool ShowFullFilter
        {
            get
            {
                return !(this.Role == null &&
                         this.Organization == null &&
                         this.UserGroup == null);
            }
        }

        /// <summary>
        /// Obtiene o establece el filtro para el listado de noticias
        /// </summary>
        public string FilterString { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Role Role { get; set; }
        public UserGroup UserGroup { get; set; }
        public Organization Organization { get; set; }

        public IList<Role> Roles { get; set; }
        public IList<Organization> Organizations { get; set; }
        public IList<UserGroup> UserGroups { get; set; }

        public bool HasOrganizations { get; set; }
        public bool HasUserGroups { get; set; }



        public string ErrorMessage { get; set; }
        private IUserService _userService { get; set; }

        private IUserService UserService
        {
            get { return _userService ?? ServiceLocator.Current.GetInstance<IUserService>(); }
        }

        public void Validate()
        {
        }

        public IEnumerable<AccessLog> Apply(IEnumerable<AccessLog> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                FilterString = FilterString.RemoveAccentsAndLowercase();
                collection = collection.Where(x => x.User != null && x.User.FullName.RemoveAccentsAndLowercase().Contains(this.FilterString));                             
            }

            if (StartDate.HasValue)
            {
                collection = collection.Where(a => a.Date > StartDate);
            }

            if (EndDate.HasValue)
            {
                collection = collection.Where(a => a.Date < EndDate);
            }
            
            if (Role != null)
            {
                collection = collection.Where(x => x.User != null && x.User.Roles != null && x.User.Roles.Contains(Role));
            }

            if (UserGroup != null)
            {
                collection = collection.Where(x => x.User != null && x.User.UserGroups != null && x.User.UserGroups.Contains(UserGroup));
            }

            if (Organization != null)
            {
                collection = collection.Where(x => x.User != null && x.User.Organizations != null && x.User.Organizations.Contains(Organization));
            }

            return collection;
        }


        public IQueryOver<AccessLog, AccessLog> Apply(IQueryOver<AccessLog, AccessLog> collection)
        {
            var contentIdAlias = Projections.SqlProjection("Id as Id", new[] { "Id" }, new NHibernate.Type.IType[] { NHibernateUtil.Guid });

            if (StartDate.HasValue)
            {
                collection = collection.Where(a => a.Date > StartDate.Value.ToUniversalTime());
            }

            if (EndDate.HasValue)
            {
                collection = collection.Where(a => a.Date < EndDate.Value.ToUniversalTime());
            }


            if (!string.IsNullOrEmpty(this.FilterString))
            {
                FilterString = FilterString.RemoveAccentsAndLowercase();
                var usersList = UserService.FindAllUsers().Where(x => x != null && x.UserName.ToLowerInvariant().Contains(FilterString)).ToList();

                var topicSubQuery = QueryOver.Of<AccessLog>()
                                     .Where(x => x.User.IsIn(usersList))
                                     .Select(contentIdAlias);

                collection = collection
                            .WithSubquery
                            .WhereProperty(x => x.Id)
                            .In(topicSubQuery);

            }

            if (Role != null)
            {

                var usersList = UserService.FindUsersByRole(Role).ToList();


                var topicSubQuery = QueryOver.Of<AccessLog>()
                                     .Where(x => x.User.IsIn(usersList))
                                     .Select(contentIdAlias);

                collection = collection
                            .WithSubquery
                            .WhereProperty(x => x.Id)
                            .In(topicSubQuery);


            }


            if (UserGroup != null)
            {

                var usersList = UserService.FindAllUsers().Where(x=>x.UserGroups.Contains(UserGroup)).ToList();


                var topicSubQuery = QueryOver.Of<AccessLog>()
                                     .Where(x => x.User.IsIn(usersList))
                                     .Select(contentIdAlias);

                collection = collection
                            .WithSubquery
                            .WhereProperty(x => x.Id)
                            .In(topicSubQuery);


            }

            if (Organization != null)
            {
                var usersList = UserService.FindUsersByOrganization(Organization).ToList();


                var topicSubQuery = QueryOver.Of<AccessLog>()
                                     .Where(x => x.User.IsIn(usersList))
                                     .Select(contentIdAlias);

                collection = collection
                            .WithSubquery
                            .WhereProperty(x => x.Id)
                            .In(topicSubQuery);
            }


            return collection.TransformUsing(NHibernate.Transform.Transformers.DistinctRootEntity); 
        }

    }
}
