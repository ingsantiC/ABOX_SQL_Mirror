namespace Adapting.Network.Web.Models.Portal
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Adapting.Common.Util;
    using Adapting.Core.Application;
    using Adapting.Core.Contents;
    using Adapting.Core.Data;
    using Adapting.Core.Membership;
    using Adapting.Core.Web.Models;
    using Common.Interfaces;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate;
    using NHibernate.Criterion;

    public class StaticContentLogFilter : INhViewFilter<StaticContentLog>
    {
        public bool IsActive
        {
            get
            {
                return !(string.IsNullOrEmpty(FilterString) &&
                         this.StartDate == null &&
                         this.EndDate == null && 
                         /*this.Module == string.Empty &&*/
                         this.Entity == string.Empty &&
                         !this.ShowFullFilter);
            }
        }

        public int PageSize { get; set; }

        public bool ShowFullFilter
        {
            get
            {
                return false;
            }
        }

        /// <summary>
        /// Obtiene o establece el filtro para el listado de noticias
        /// </summary>
        public string FilterString { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Entity { get; set; }

        public IDictionary<string, string> Entities { get; set; }

        public string ErrorMessage { get; set; }

        private IContentService _contentService { get; set; }

        private IContentService ContentService
        {
            get { return _contentService ?? ServiceLocator.Current.GetInstance<IContentService>(); }
        }

        private IAuditService _auditService { get; set; }

        private IAuditService AuditService
        {
            get { return _auditService ?? ServiceLocator.Current.GetInstance<IAuditService>(); }
        }

        public void Validate()
        {
            
        }

        public IEnumerable<StaticContentLog> Apply(IEnumerable<StaticContentLog> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                FilterString = FilterString.ToLower();
                collection = collection.Where(x => ((x.User != null && x.User.FullName != null) ? x.User.FullName.ToLower().Contains(this.FilterString) : false) || 
                    x.StaticContent.Name.ToLower().Contains(this.FilterString) || 
                    x.StaticContent.Code.ToLower().Contains(this.FilterString));
            }

            if (StartDate.HasValue)
            {
                collection = collection.Where(a => a.Date >= StartDate);
            }

            if (EndDate.HasValue)
            {
                collection = collection.Where(a => a.Date <= EndDate);
            }

            if (!string.IsNullOrEmpty(Entity))
            {                
                collection = collection.Where(x => x.Target.Name.ToLower() == Entity);
            }

            return collection;
        }

        public IQueryOver<StaticContentLog, StaticContentLog> Apply(IQueryOver<StaticContentLog, StaticContentLog> collection)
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

                var subQuerySC = QueryOver.Of<StaticContent>()
                                .Where(x => x.Name.IsInsensitiveLike($"%{FilterString}%") || x.Code.IsInsensitiveLike($"%{FilterString}%")).Select(contentIdAlias);

                //var subQueryUser = QueryOver.Of<User>()
                //              .Where(x => x.FullName.IsInsensitiveLike($"%{FilterString}%"));


                var topicSubQuery = QueryOver.Of<StaticContentLog>().WithSubquery
                        .WhereProperty(x => x.StaticContent.Id).In(subQuerySC).Select(contentIdAlias);



                collection = collection
                           .WithSubquery
                           .WhereProperty(x => x.Id)
                           .In(topicSubQuery);

                //var collectionClone = collection.Clone();

                //var collectionSummary = collectionClone.Select(x => x.User,
                //        x => x.StaticContent, x => x.Id).List<object[]>()
                //    .Select(properties => new
                //    {
                //        User = (Core.Membership.User)properties[0],
                //        StaticContent = (StaticContent)properties[1],
                //        Id = (int)properties[2]
                //    });

                //var collectionSummaryFiltered = collectionSummary.Where(x => ((x.User != null && x.User.FullName != null) ? x.User.FullName.ToLower().Contains(this.FilterString) : false) ||
                //    x.StaticContent.Name.ToLower().Contains(this.FilterString) ||
                //    x.StaticContent.Code.ToLower().Contains(this.FilterString)).Select(x => x.Id);

                ////Se genera excepcion cuando el numero de elementos del filtro superan los 2000.
                //if (collectionSummaryFiltered.Count() < 2000)
                //{
                //    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                //}
                //else
                //{
                //    ErrorMessage = "Messages, ImpreciseFilter";
                //    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.Take(2000).ToArray());
                //}


            }


            if (!string.IsNullOrEmpty(this.Entity))
            {
                var collectionClone = collection.Clone();

                var collectionSummary = collectionClone.Select(x => x.Target,
                        x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        Target = (Type)properties[0],
                        Id = (int)properties[1]
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.Target != null && x.Target.Name.RemoveAccentsAndLowercase() == this.Entity).Select(x => x.Id);

                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000.
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                }
                else
                {
                    ErrorMessage = "Messages, ImpreciseFilter";
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.Take(2000).ToArray());
                }

            }



            return collection.TransformUsing(NHibernate.Transform.Transformers.DistinctRootEntity);
        }

        private object GetPropertyValue(PropertyInfo[] properties, object item, string propertyName)
        {
            var property = properties.FirstOrDefault(x => x.Name == propertyName);

            if (property != null)
            {
                return property.GetValue(item, null);
            }

            return null;
        }
    }
}
