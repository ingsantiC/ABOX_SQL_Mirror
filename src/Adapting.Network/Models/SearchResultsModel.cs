using MvcContrib.Pagination;

namespace Adapting.Network.Web.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common;
    using Core.Web.Models;

    public class SearchResultsModel : BaseViewModel
    {       
        public string ResultViewName { get; set; }

        public int Page { get; set; }

        public int PageSize { get; set; }        

        public double Time { get; set; }

        public string Criterions { get; set; }

        public string Operations { get; set; }

        public string Values { get; set; }

        public string Module { get; set; }

        public string Entity { get; set; }

        public bool AllModuleResult { get; set; }

        public string OperatorValue { get; set; }

        public string DrwMetadata { get; set; }

        public string DrwSpecificMetadata { get; set; }

        public string DrwTypesSpecificMetadata { get; set; }

        public bool Advanced { get; set; }

        public string Query { get; set; }

        public int Total { get; set; }


    }

    /// <summary>
    /// Representa varios resultados de búsqueda sobre una misma consulta
    /// </summary>
    public class GlobalSearchResultsModel : BaseViewModel
    {
        public IList<SearchResultsModel> SearchResultModels { get; set; }

        public string Module { get; set; }

        public string Entity { get; set; }

        private string entities;

        /// <summary>
        /// Nombre de las entidades de cada modelo separados por comas
        /// </summary>
        public string Entities
        {
            get
            {
                entities = SearchResultModels.Aggregate(string.Empty, (current, model) => current + (model.Entity + ","));

                return entities.TrimEnd(',');
            }
            set { entities = value; }
        }

    }

    public class SearchResultsModel<T> : SearchResultsModel where T : PersistentObject
    {
        public IList<T> Results { get; set; }
        private IPagination<T> _pagedItems;
        public IPagination<T> PagedItems
        {
            get
            {
                if(_pagedItems == null)
                {
                    return new CustomPagination<T>(new List<T>(), 1, 10, 0);
                }
                return _pagedItems;
            } 
            set { _pagedItems = value; }
        }

    }

    public class SearchResultsModel<T, TId> : SearchResultsModel where T : PersistentObjectWithTypedId<TId>
    {
        public IList<T> Results { get; set; }
        private IPagination<T> _pagedItems;
        public IPagination<T> PagedItems
        {
            get
            {
                if (_pagedItems == null)
                {
                    return new CustomPagination<T>(new List<T>(), 1, 10, 0);
                }
                return _pagedItems;
            }
            set { _pagedItems = value; }
        }
    }
}
