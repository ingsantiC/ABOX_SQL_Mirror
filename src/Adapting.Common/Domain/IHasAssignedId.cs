namespace Adapting.Common.Domain
{
    /// <summary>
    /// Se usa para indicar que un objeto tiene un Id asignado y no autogenerado por el sistema.
    /// En abox no debe usarse esta interfaz por norma general.
    /// </summary>
    /// <typeparam name="TId"></typeparam>
    public interface IHasAssignedId<TId>
    {
        /// <summary>
        /// Enables developer to set the assigned Id of an object. This is not part of
        /// <see cref="PersistentObject" /> since most entities do not have assigned
        /// Ids and since business rules will certainly vary as to what constitutes a valid,
        /// assigned Id for one object but not for another.
        /// </summary>
        void SetAssignedIdTo(TId assignedId);
    }
}
