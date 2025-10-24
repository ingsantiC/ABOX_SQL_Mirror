
namespace Adapting.Core.Web.Models
{
    using Common.Interfaces;
    using NHibernate;

    /// <summary>
    /// Filtro para usar en caso de querer filtrar usando QueryOver de NHibernate
    /// </summary>
    public interface INhViewFilter<T> : IViewFilter<T>
    {
        IQueryOver<T, T> Apply(IQueryOver<T, T> query);


    }
}
