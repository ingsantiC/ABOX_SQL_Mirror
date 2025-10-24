namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// 
    /// </summary>
    public interface IPersistentUtil
    {
        /// <summary>
        /// Force initialization of a proxy or persistent collection.
        /// </summary>
        /// <param name="obj">a persistable object, proxy, persistent collection or null</param>
        void Inicialize(object obj);

    }
}
