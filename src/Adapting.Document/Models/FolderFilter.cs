namespace Adapting.Document.Models
{
    using System;
    using System.Collections.Generic;
    using Common.Culture;
    using Core.Web.Models;
    using Domain;
    using Common.Interfaces;
    using System.Linq;
    using Common.Util;
    using NHibernate;
    using NHibernate.Criterion;

    public class FolderFilter : INhViewFilter<Folder>
    {
        public string FilterString { get; set; }
        public string Author { get; set; }
        public CaseFolderType CaseFolderType { get; set; }

        public bool? IsArchived { get; set; }

        public int PageSize { get; set; }

        public DateTime? MinimumCreationDate { get; set; }

        public DateTime? MaximumCreationDate { get; set; }

        public bool IsActive
        {
            get { return false; }
        }

        public bool ShowFullFilter
        {
            get
            {
                return (this.CaseFolderType != null || this.IsArchived == true);
            }
        }


        public void Validate()
        {
        }

        public IEnumerable<Folder> Apply(IEnumerable<Folder> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                collection = collection.Where(x => x != null && x.Title.SingleString.RemoveAccentsAndLowercase().Contains(this.FilterString.RemoveAccentsAndLowercase()) || x != null && x.Code.RemoveAccentsAndLowercase().Contains(this.FilterString.RemoveAccentsAndLowercase()));
            }

            if (!string.IsNullOrEmpty(Author))
            {
                collection = collection.Where(x => x.Author.Equals(Author));
            }

            if (this.CaseFolderType != null)
            {
               collection = collection.Where(x => x.GetType() == typeof (CaseFolder) && (x as CaseFolder).EntityType.Code == this.CaseFolderType.Code);
            }

            if (MinimumCreationDate != null)
            {
                collection = collection.Where(x => x != null && x.DateCreated >= this.MinimumCreationDate.Value.ToUniversalTime());
            }

            if (MaximumCreationDate != null)
            {
                collection = collection.Where(x => x != null && x.DateCreated <= this.MaximumCreationDate.Value.ToUniversalTime());
            }

            if (this.IsArchived == false)
            {
                collection = collection.Where(x => !x.IsArchived);
            }

            return collection;
        }

        public IQueryOver<Folder, Folder> Apply(IQueryOver<Folder, Folder> query)
        {

            if (!string.IsNullOrEmpty(FilterString))
            {
                var collectionClone = query.Clone();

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

                query = query.Where(x => x.Id.IsIn(collectionSummaryFiltered.ToArray()));
            }

            if (!string.IsNullOrEmpty(Author))
            {
                var collectionClone = query.Clone();

                var collectionSummary = collectionClone.Select(x => x.Author,
                    x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        Author = ((string)properties[0]),
                        Id = (Guid)properties[1],
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.Author.RemoveAccentsAndLowercase().Contains(this.Author.RemoveAccentsAndLowercase())).Select(x => x.Id);

                query = query.Where(x => x.Id.IsIn(collectionSummaryFiltered.ToArray()));
            }

            if (this.MinimumCreationDate != null)
            {
                query = query.Where(x => x.DateCreated >= this.MinimumCreationDate.Value.ToUniversalTime());
            }

            if (MaximumCreationDate != null)
            {
                query = query.Where(x => x.DateCreated <= this.MaximumCreationDate.Value.ToUniversalTime());
            }

            if (this.CaseFolderType != null)
            {
                query = query.Where(x => x.EntityType == this.CaseFolderType);
            }

            if (this.IsArchived == false)
            {
                query = query.Where(x => !x.IsArchived);
            }


            return query;
        }
    }
}