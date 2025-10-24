namespace Adapting.Core.Web.Models
{
    using System.Collections.Generic;
    using System.Web.Routing;
    using Common.Interfaces;
    using MvcContrib.Pagination;

    public abstract class ListViewModel<T> : BaseViewModel
    {
        public IViewFilter<T> Filter { get; set; }

        public ListInfo ListInfo { get; set; }

        public string BaseUrl { get; set; }

        public bool Render { get; set; }

        /// <summary>
        /// Indica si se va a exportar el resultado del listado.
        /// </summary>
        public virtual bool Export
        {
            get
            {
                if (this.ListInfo != null)
                {
                    return !string.IsNullOrEmpty(this.ListInfo.Format);
                }

                return false;
            }
        }

        public IEnumerable<T> Items { get; set; }


        public virtual RouteValueDictionary GetListRouteValues()
        {
            return new RouteValueDictionary();
        }

        /// <summary>
        /// Obtiene o establece los items que se van a mostrar en la vista ya paginados
        /// </summary>
        public IPagination<T> PagedItems { get; set; }

        /// <summary>
        /// Indica si el listado es seleccionable
        /// </summary>
        public bool IsSelectable = true;
    }
}