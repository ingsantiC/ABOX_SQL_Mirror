using System;
using Adapting.Common.Culture;
using Adapting.Core.Web.Models;
using NHibernate;
using NHibernate.Criterion;

namespace Adapting.Document.Models
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using Common.Util;
    using Core.Metadata;
    using Domain;
    using Common.Interfaces;

    public class DocumentTypeFilter : INhViewFilter<DocumentType>
    {
        public string FilterString { get; set; }
        public string Code { get; set; }
        public DocumentType Parent { get; set; }
        public IList<EntityTypeBase> SelectedParentsDocumentTypes { get; set; }
        public bool CanEdit { get; set; }

        public int PageSize { get; set; }

        public bool IsActive
        {
            get
            {
                return !(string.IsNullOrEmpty(FilterString) && string.IsNullOrEmpty(Code) &&
                         Parent == null);
            }
        }

        public void Validate()
        {
        }

        public bool ShowFullFilter
        {
            get
            {
                return false;
            }
        }

        public IEnumerable<DocumentType> Apply(IEnumerable<DocumentType> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = from u in collection
                             where u.Name.ToString(Thread.CurrentThread.CurrentCulture.Name).RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())
                             select u;
            }

            if (!string.IsNullOrEmpty(Code))
            {
                collection = collection.Where(x => x.Code.RemoveAccentsAndLowercase().Contains(Code.RemoveAccentsAndLowercase()));
            }

            if (Parent != null)
            {
                collection = collection.Where(x => x.Parent == Parent);
            }

            return collection;
        }

        public IQueryOver<DocumentType, DocumentType> Apply(IQueryOver<DocumentType, DocumentType> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                var collectionClone = collection.Clone();

                var collectionSummary = collectionClone.Select(x => x.Name, x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        TitleSingleString = ((CultureString)properties[0]).SingleString,
                        Id = (Guid)properties[1]
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.TitleSingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())).Select(x => x.Id);
                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000.
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                }
                else
                {
                    throw new Exception("Messages, ImpreciseFilter");
                }
            }

            if (!string.IsNullOrEmpty(Code))
            {
                var collectionClone = collection.Clone();

                var collectionSummary = collectionClone.Select(x => x.Code,
                        x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        Code = (String)properties[0],
                        Id = (Guid)properties[1]
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.Code.RemoveAccentsAndLowercase().Contains(Code.RemoveAccentsAndLowercase())).Select(x => x.Id);
                //Se genera excepcion cuando el numero de elementos del filtro superan los 2000.
                if (collectionSummaryFiltered.Count() < 2000)
                {
                    collection = collection.WhereRestrictionOn(x => x.Id).IsIn(collectionSummaryFiltered.ToArray());
                }
                else
                {
                    throw new Exception("Messages, ImpreciseFilter");
                }
                
            }

            if (Parent != null)
            {
                collection = collection.Where(x => x.Parent.Id == Parent.Id);
            }

            return collection;
        }
    }
}