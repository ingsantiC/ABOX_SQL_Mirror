namespace Adapting.Common.Registrars
{
    using System.ComponentModel.Composition;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Configuration;
    using Interfaces;
    using Serializers;

    /// <summary>
    /// Registrar para registrar automáticamente los serializadores <see cref="IExportSerializer" />.
    /// </summary>
   //[Registrar]
    public class SerializerRegistrar : IRegistrar
    {
        /// <summary>
        /// Contenedor Windsor de la aplicación.
        /// </summary>
        [Import]
        public IWindsorContainer Container { get; set; }

        /// <summary>
        /// Registra esta instancia. Los elementos importados deberían estar disponibles en este punto.
        /// </summary>
        public void Register()
        {
            Container.Register(Component.For(typeof (IExportSerializer)).ImplementedBy(typeof (SimpleSerializer)).Named("ExportSerializer"));
            Container.Register(Component.For(typeof(IImportSerializer)).ImplementedBy(typeof(SimpleSerializer)).Named("ImportSerializer"));
        }
    }
}
