namespace Adapting.News.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Culture;
    using Common.Util;
    using Core.Contents;
    using Core.Metadata;
    using Core.Web.Models;
    using Domain;
    using NHibernate;
    using NHibernate.Criterion;

    public class ArticleFilter : INhViewFilter<Article>
    {
        public int PageSize { get; set; }

        public bool IsActive
        {
            get
            {
                return !(string.IsNullOrEmpty(FilterString) &&
                         this.Category == null &&
                         this.EntityType == null &&
                         string.IsNullOrEmpty(State) &&
                         !IsArchived && this.StartDate == null &&
                         this.EndDate == null && this.Expired==null);
            }
        }

        public bool ShowFullFilter
        {
            get
            {
                return !(this.StartDate == null &&
                         this.EndDate == null && !IsArchived && this.Expired==null);
            }
        }

        /// <summary>
        /// Obtiene o establece el filtro para el listado de noticias
        /// </summary>
        public string FilterString { get; set; }
        public bool IsArchived { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public StaticContentCategory Category { get; set; }
        public string State { get; set; }
        public EntityTypeBase EntityType { get; set; }

        public SelectList States { get; set; }
        public SelectList Categories { get; set; }
        public IEnumerable<EntityTypeBase> AllTypes { get; set; }
        /// <summary>
        /// Obtiene o establece si se van a mostrar las noticias caducadas.
        /// </summary>
        public bool? Expired { get; set; }

        public SelectList ExpiredValues { get; set; }

        public void Validate()
        {
            if (this.StartDate.HasValue && this.EndDate.HasValue && StartDate > EndDate)
            {
                //searchStartDate = La fecha de inicio debe ser menor que la fecha de fin
            }        
        }

        public IQueryOver<Article, Article> Apply(IQueryOver<Article, Article> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                var collectionClone = collection.Clone();

                var collectionSummary = collectionClone.Select(x => x.Title,
                    x => x.Id, x => x.Code).List<object[]>()
                    .Select(properties => new
                    {
                        TitleSingleString = ((CultureString)properties[0]).SingleString,
                        Id = (Guid)properties[1],
                        Code = (String)properties[2]
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.TitleSingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())
                    || x.Code.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())).Select(x => x.Id);

                collection = collection.Where(x => x.Id.IsIn(collectionSummaryFiltered.ToArray()));
            }

            if (this.IsArchived == false)
            {
                collection = collection.Where(x => !x.IsArchived);
            }

            if(Category != null)
            {
                collection = collection.Where(a => a.Parent == Category);
            }

            if (EntityType!=null)
            {
                collection = collection.Where(x => x.EntityType == EntityType);
            }
            
            if(StartDate!=null)
            {
                collection = collection.Where(a => a.PublishDate >= this.StartDate.Value.ToUniversalTime());
            }

            if (EndDate != null)
            {
                collection = collection.Where(a => a.PublishDate <= this.EndDate.Value.ToUniversalTime());
            }

            if(!string.IsNullOrEmpty(State))
            {
                collection = collection.Where(x => x.WorkflowState == State);
            }

            if (this.Expired.HasValue)
            {
                //Aplica el filtro de noticias expiradas #3229

                // Inicio del dia, osea las 0:00:00 de hoy.
                var today = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);

                collection = this.Expired.Value
                                 ? collection.Where(x => x.ExpirationDate < today)
                                 : collection.Where(x => x.ExpirationDate >= today);
            }
            return collection;
        }

        public IEnumerable<Article> Apply(IEnumerable<Article> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                FilterString = FilterString.ToLower();
                collection = from a in collection
                             where a.Title.SingleString.ToLower().Contains(this.FilterString) || a.Summary.SingleString.ToLower().Contains(FilterString)
                             select a;
            }

            if (this.IsArchived == false)
            {
                collection = collection.Where(x => !x.IsArchived);
            }

            if (Category != null)
            {
                collection = collection.Where(a => a.Category.Id == Category.Id);
            }

            if (EntityType != null)
            {
                collection = collection.Where(x => x.EntityType == EntityType);
            }

            if (StartDate.HasValue)
            {
                collection = collection.Where(a => a.PublishDate.HasValue && DateTime.Parse(a.PublishDate.Value.ToShortDateString()) >= DateTime.Parse(StartDate.Value.ToShortDateString()));
            }

            if (EndDate.HasValue)
            {
                collection = collection.Where(a => a.PublishDate.HasValue && DateTime.Parse(a.PublishDate.Value.ToShortDateString()) <= DateTime.Parse(EndDate.Value.ToShortDateString()));
            }
            
            if (!string.IsNullOrEmpty(State))
            {
                collection = collection.Where(x => x.WorkflowState == State);
            }

            return collection;
        }
    }
}
