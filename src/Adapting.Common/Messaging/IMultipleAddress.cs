namespace Adapting.Common.Messaging
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Representa una dirección múltiple de envío.
    /// </summary>
    public interface IMultipleAddress : IMessageAddress
    {
        /// <summary>
        /// Obtiene la colección de direcciones a usar.
        /// </summary>
        /// <value>Las direcciones.</value>
        IEnumerable<ISingleAddress> Addresses { get; }

        /// <summary>
        /// Guids de los contenidos a notificar.
        /// </summary>
        /// <value>Contenidos.</value>
        IEnumerable<System.Guid> Contents { get; }
    }
}
