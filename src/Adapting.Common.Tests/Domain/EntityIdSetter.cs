namespace Adapting.Common.Tests.Domain
{
    using System.Reflection;
    using Common.Domain;

    /// <summary>
    /// De S#arp Architecture
    /// </summary>
    public static class EntityIdSetter
    {
        /// <summary>
        /// Uses reflection to set the Id of a <see cref="PersistentObjectWithTypedId{TId}" />.
        /// </summary>
        public static void SetIdOf<TId>(IEntityWithTypedId<TId> entity, TId id)
        {
            // Set the data property reflectively
            PropertyInfo idProperty = entity.GetType().GetProperty("Id",
                BindingFlags.Public | BindingFlags.Instance);

            //Check.Ensure(idProperty != null, "idProperty could not be found");

            idProperty.SetValue(entity, id, null);
        }

        /// <summary>
        /// Uses reflection to set the Id of a <see cref="EntityWithTypedId{TId}" />.
        /// </summary>
        public static IEntityWithTypedId<TId> SetIdTo<TId>(this IEntityWithTypedId<TId> entity, TId id)
        {
            SetIdOf(entity, id);
            return entity;
        }
    }
}
