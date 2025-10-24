namespace Adapting.Network.Models.Membership
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Common.Interfaces;
    using Core.Membership;
    using System.Linq;
    using Common.Util;
    using NHibernate;
    using Adapting.Core.Web.Models;
    using System;
    using Adapting.Common.Culture;

    public class OrganizationsFilter : INhViewFilter<Organization>
    {

        public string FilterString { get; set; }
        public bool? Enabled { get; set; }
        public OrganizationType OrganizationType { get; set; }
        public IList<OrganizationType> OrganizationTypes { get; set; }
        public OrganizationGroup OrganizationGroup { get; set; }
        public IList<OrganizationGroup> OrganizationGroups { get; set; }
        public Organization Parent { get; set; }
        public string ErrorMessage { get; set; }
        public bool HideParentOrganization { get; set; }
        
        public IList<Organization> SelectedParentsOrganizations { get; set; }
        
        public SelectList States { get; set; }
        public string State { get; set; }
        public IList<Organization> Organizations { get; set; }

        public int PageSize { get; set; }

        public string LabelName { get; set; }

        public bool DefaultOrganizationType { get; set; }
        public bool ShowFullFilter
        {
            get
            {
                return !(OrganizationGroup == null && Parent==null);
            }
        }
        public void Validate()
        {
        }

        public IEnumerable<Organization> Apply(IEnumerable<Organization> collection)
        {
            var queryableCollection = collection.AsQueryable();

            if (!string.IsNullOrEmpty(FilterString))
            {
                queryableCollection =
                    queryableCollection.Where(
                        x => x.Name.ToLower().Contains(FilterString.RemoveAccentsAndLowercase())
                        || x.Code.ToLower().Contains(FilterString.RemoveAccentsAndLowercase()));
            }

            if (OrganizationType!=null)
            {
                queryableCollection = queryableCollection.Where(x => x.OrganizationType == OrganizationType);
            }

            if (Enabled!=null)
            {
                queryableCollection = queryableCollection.Where(x => x.Enabled == Enabled);
            }

            if (OrganizationGroup != null)
            {
                queryableCollection = queryableCollection.Where(x => x.OrganizationGroups.Contains(OrganizationGroup));
            }

            if (Parent!=null)
            {
                queryableCollection = queryableCollection.Where(x => x.Parent == Parent);
            }

            return queryableCollection;
        }

        public IQueryOver<Organization, Organization> Apply(IQueryOver<Organization, Organization> query)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                var queryClone = query.Clone();

                var querySummary = queryClone.Select(x => x.Name, x => x.Code, x => x.Id)
                                .List<object[]>() .Select(properties => new
                                    {
                                        TitleSingleString = (String)properties[0],
                                        Code = (String)properties[1],
                                        Id = (Guid)properties[2]
                                });

                var collectionSummaryFiltered = 
                    querySummary.Where(x => x.TitleSingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())
                    || x.Code.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())).Select(x => x.Id);

                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000. Ver tiquet #4951
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    query = query.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                }
                else
                {
                    ErrorMessage = "Messages, ImpreciseFilter";
                    query = query.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.Take(2000).ToArray());
                }
                
            }

            if (OrganizationType != null)
            {
                query = query.Where(x => x.OrganizationType == OrganizationType);
            }

            if (Enabled != null)
            {
                query = query.Where(x => x.Enabled == Enabled);
            }

            if (OrganizationGroup != null)
            {
                query = query.Where(x => x.OrganizationGroups.Contains(OrganizationGroup));
            }

            if (Parent != null)
            {
                query = query.Where(x => x.Parent == Parent);
            }

            return query;
        }

        public bool IsActive
        {
            get { return (!string.IsNullOrEmpty(FilterString)  || OrganizationType!=null || OrganizationGroup != null || Parent!=null || (!string.IsNullOrEmpty(State))); }
        }
    }
}
