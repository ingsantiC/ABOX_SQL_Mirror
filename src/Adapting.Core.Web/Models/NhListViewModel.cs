namespace Adapting.Core.Web.Models
{
    using NHibernate;

    public class NhListViewModel<T> : ListViewModel<T>
    {
        public IQueryOver<T, T> QueryItems { get; set; }
    }
}
