namespace Adapting.Common.Domain
{
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Reflection;

    /// <summary>
    /// This serves as a base interface for <see cref="PersistentObjectWithTypedId{TId}"/> and
    /// <see cref="PersistentObject"/>. Also provides a simple means to develop your own base entity.
    /// </summary>
    public interface IEntityWithTypedId<TId>
    {
        /// <summary>
        /// Id de la entidad
        /// </summary>
        TId Id { get; }

        /// <summary>
        /// Comprueba si el objeto es persistente en base de datos o no (si no tiene el Id por defecto)
        /// </summary>
        /// <returns>Devuelve true si el objeto no es persistente (transitorio).</returns>
        bool IsTransient();

        /// <summary>
        /// Obtiene las propiedades específicas de la entidad si las hay marcadas con el
        /// atributo <see cref="DomainSignatureAttribute" />.
        /// </summary>
        /// <returns>Una colección de las propiedades específicas.</returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        IEnumerable<PropertyInfo> GetSignatureProperties();
    }
}
