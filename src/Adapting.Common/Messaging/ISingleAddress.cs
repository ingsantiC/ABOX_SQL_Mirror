namespace Adapting.Common.Messaging
{
    /// <summary>
    /// Representa una dirección de envio simple
    /// </summary>
    public interface ISingleAddress : IMessageAddress
    {
        /// <summary>
        /// Devuelve el nombre asociado a esta dirección.
        /// </summary>
        /// <value>Nombre de la dirección.</value>
        string Name { get; }

        /// <summary>
        /// Devuelve la dirección. Debe ser consistente con el transporte.
        /// </summary>
        /// <value>Dirección asociada.</value>
        string Address { get; }


    }
}
