namespace Adapting.Core.Web.Models
{
    using System.Collections.Generic;
    using Common.Interfaces;
    using MvcContrib.Pagination;

    public abstract class DialogViewModelBase<T>
    {
        public IEnumerable<T> All { get; set; }
        /// <summary>
        /// Obtiene o establece los items que se van a mostrar en la vista ya paginados
        /// </summary>
        public IPagination<T> PagedItems { get; set; }

        public IList<T> Selected { get; set; }

        public IViewFilter<T> Filter { get; set; }

        public INhViewFilter<T> NhFilter { get; set; }

        public ListInfo ListInfo { get; set; }

        
    }
}
