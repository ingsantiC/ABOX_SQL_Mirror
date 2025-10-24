namespace Adapting.Common.Providers
{
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using Attributes;
    using Interfaces;
    using Messaging;

    /// <summary>
    /// Proveedor de transportes de mensaje de tipo <see cref="IMessageTransport" />.
    /// </summary>
    [Provider]
    public class MessagingTransportProvider : IProvider
    {
        /// <summary>
        /// <see cref="IMessageTransport" /> registrados e importados por MEF.
        /// </summary>
        [ImportMany(typeof(IMessageTransport))]
        public IEnumerable<IMessageTransport> Transports { get; set; }

        /// <summary>
        /// Añadir <see cref="IMessageTransport" /> al registro
        /// </summary>
        /// <param name="transport"></param>
        public void AddTransport(IMessageTransport transport)
        {
            if (this.Transports == null)
            {
                this.Transports = new List<IMessageTransport>();
            }

            this.Transports = this.Transports.Concat(new[] { transport });
        }

        /// <summary>
        /// Eliminar <see cref="IMessageTransport" /> del registro.
        /// </summary>
        /// <param name="transport"></param>
        public void RemoveTransport(IMessageTransport transport)
        {
            this.Transports = this.Transports.Except(new[] { transport });
        }

        /// <summary>
        /// Nombre de los <see cref="IMessageTransport" /> registrados.
        /// </summary>
        public IEnumerable<string> TransportNames
        {
            get
            {
                return from t in this.Transports select t.Name;
            }
        }

        /// <summary>
        /// El <see cref="IMessageTransport" /> por defecto.
        /// </summary>
        public IMessageTransport DefaultTransport
        {
            get
            {
                var transport = (from t in this.Transports select t).FirstOrDefault();

                return transport;
            }
        }

        /// <summary>
        /// Obtiene un <see cref="IMessageTransport" /> con el nombre especificado.
        /// </summary>
        /// <param name="transportName">Nombre del <see cref="IMessageTransport" /> a obtener.</param>
        /// <returns>El <see cref="IMessageTransport" /> especificad.</returns>
        /// <exception cref="KeyNotFoundException">Si no encuentra el <see cref="IMessageTransport" /> especificado.</exception>
        public IMessageTransport GetTransport(string transportName)
        {
            var transport = (from t in this.Transports where t.Name == transportName select t).FirstOrDefault();

            if (transport == null)
            {
                throw new KeyNotFoundException("No se ha registrado ningún IMessageTransport con ese nombre.");
            }

            return transport;
        }
    }
}
