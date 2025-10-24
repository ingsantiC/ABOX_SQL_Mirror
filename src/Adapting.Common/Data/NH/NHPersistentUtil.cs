namespace Adapting.Common.Data.NH
{
    using Adapting.Common.Interfaces;

    /// <summary>
    /// Utilidades de persistencia de datos de NHibernate
    /// </summary>
    public class NHPersistentUtil : IPersistentUtil
    {
        /// <summary>
        /// Inicializa
        /// </summary>
        public void Inicialize(object obj)
        {
            NHibernate.NHibernateUtil.Initialize(obj);
        }
    }
}
