namespace Adapting.Network.Models.Contents
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Culture;
    using Common.Util;
    using Core.Contents;
    using Core.Web.Models;
    using NHibernate;
    using NHibernate.Criterion;

    public class DownloadsFilter : INhViewFilter<DownloadFile>
    {
        /// <summary>
        /// Valida los datos del filtro.
        /// </summary>
        public void Validate()
        {

        }

        /// <summary>
        /// Aplica el filtro a la colección especificada.
        /// </summary>
        /// <param name="collection">The collection.</param>
        /// <returns>La colección filtrada.</returns>
        public IEnumerable<DownloadFile> Apply(IEnumerable<DownloadFile> collection)
        {
            if (this.Category != null)
            {
                collection = collection.Where(x => x.Parent == this.Category);
            }

            if (!string.IsNullOrEmpty(this.FilterString))
            {

                collection =
                    collection.Where(
                        x =>
                        x.Code.RemoveAccentsAndLowercase().Contains(this.FilterString.RemoveAccentsAndLowercase()) ||
                        x.Title.SingleString.RemoveAccentsAndLowercase().Contains(
                            this.FilterString.RemoveAccentsAndLowercase()) ||
                        x.Alt.SingleString.RemoveAccentsAndLowercase().Contains(
                            this.FilterString.RemoveAccentsAndLowercase()));

            }

            return collection;
        }

        /// <summary>
        /// Devuelve un valor indicando si el filtro está activo.
        /// </summary>
        /// <value><c>true</c> si está activo; de lo contrario, <c>false</c>.</value>
        public bool IsActive
        {
            get { return (!string.IsNullOrEmpty(this.FilterString) || this.Category != null); }
        }

        /// <summary>
        /// Indica el tamaño del paginador, para conservarlo tras aplicar el filtro
        /// </summary>
        public int PageSize { get; set; }

        public IList<StaticContentCategory> Categories { get; set; }

        public StaticContentCategory Category { get; set; }

        public string FilterString { get; set; }
        
        
        public IQueryOver<DownloadFile, DownloadFile> Apply(IQueryOver<DownloadFile, DownloadFile> collection)
        {
            if (!string.IsNullOrEmpty(FilterString))
            {
                var collectionClone = collection.Clone();

                var collectionSummary = collectionClone.Select(x => x.Title,
                    x => x.Id).List<object[]>()
                    .Select(properties => new
                    {
                        TitleSingleString = ((CultureString)properties[0]).SingleString,
                        Id = (Guid)properties[1],
                    });

                var collectionSummaryFiltered = collectionSummary.Where(x => x.TitleSingleString.RemoveAccentsAndLowercase().Contains(FilterString.RemoveAccentsAndLowercase())).Select(x => x.Id);

                collection = collection.Where(x => x.Id.IsIn(collectionSummaryFiltered.ToArray()));
            }

           

            if (Category != null)
            {
                collection = collection.Where(a => a.Parent == Category);
            }
            
            return collection;
        }
    }
}
