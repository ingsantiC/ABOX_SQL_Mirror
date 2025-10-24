using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Common.Culture;
using Adapting.Common.Util;
using Adapting.Core.Web.Models;
using NHibernate;
using NHibernate.Criterion;

namespace Adapting.Archivo.Models
{
    public class ContainerFilter : INhViewFilter<Container>
    {
        public string FilterString { get; set; }
        public string Author { get; set; }
        public ContainerType ContainerType { get; set; }
        public IEnumerable AllContainerTypes { get; set; }
        public bool? IsArchived { get; set; }
        public int PageSize { get; set; }
        public bool IsActive
        {
            get { return false; }
        }
        public bool ShowFullFilter
        {
            get
            {
                return (this.ContainerType != null || this.IsArchived == true);
            }
        }
        public void Validate()
        {
            
        }
        public IEnumerable<Container> Apply(IEnumerable<Container> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x != null && x.Title.SingleString.RemoveAccentsAndLowercase().Contains(this.FilterString.RemoveAccentsAndLowercase()) || x != null && x.Code.RemoveAccentsAndLowercase().Contains(this.FilterString.RemoveAccentsAndLowercase()));
            }
            if (this.ContainerType != null)
            {
               collection = collection.Where(x => x.GetType() == typeof (Container) && (x as Container).EntityType.Code == this.ContainerType.Code);
            }

            if (this.IsArchived == true)
            {
                collection = collection.Where(x => !x.IsClosed);
            }
            return collection;
        }
        public IQueryOver<Container, Container> Apply(IQueryOver<Container, Container> query)
        {

            if (!string.IsNullOrEmpty(FilterString))
            {
                var collectionClone = query.Clone();

                var collectionSummary = collectionClone.Select(x => x.Title,
                    x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        TitleSingleString = ((CultureString)properties[0]).SingleString,
                        Id = (Guid)properties[1],
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.TitleSingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())).Select(x => x.Id);

                query = query.Where(x => x.Id.IsIn(collectionSummaryFiltered.ToArray()));
            }

            if (this.ContainerType != null)
            {
                query =
                    query.Where(
                        x =>
                        x.GetType() == typeof (Container) &&
                        (x as Container).EntityType.Code == this.ContainerType.Code);
            }

            if (this.IsArchived == false)
            {
                query = query.Where(x => !x.IsArchived);
            }

            return query;
        }
    }
}

