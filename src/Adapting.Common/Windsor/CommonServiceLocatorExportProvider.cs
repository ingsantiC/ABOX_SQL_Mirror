namespace Adapting.Common.Windsor
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.ComponentModel.Composition.Primitives;
    using System.Linq;
    using Microsoft.Practices.ServiceLocation;

    /// <summary>
    /// Proveedor MEF para usar CSL como núcleo donde se registran los elementos.
    /// http://codepaste.net/s6w6az
    /// </summary>
    public class CommonServiceLocatorExportProvider : ExportProvider
    {
        private readonly IServiceLocator serviceLocator;
        private readonly IDictionary<string, Type> contractMapping;

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="CommonServiceLocatorExportProvider" />.
        /// </summary>
        /// <param name="serviceLocator"><see cref="IServiceLocator" /> que apunta al contenedor de la aplicación.</param>
        public CommonServiceLocatorExportProvider(IServiceLocator serviceLocator)
        {
            this.contractMapping = new Dictionary<string, Type>();
            this.serviceLocator = serviceLocator;
        }

        /// <summary>
        /// The IoC container needs to call this in order to tell MEF how to call it back.
        /// </summary>
        /// <param name="type">Tipo a registrar.</param>
        public void RegisterType(Type type)
        {
            contractMapping.Add(AttributedModelServices.GetContractName(type), type);
        }

        /// <summary>
        /// Returns a lazy reference to a service coming out of the IoC
        /// </summary>
        /// <param name="definition">Definición de un import de MEF</param>
        /// <param name="atomicComposition">Operación de composición.</param>
        /// <returns>Una colección de elementos exportados que coinciden con la definición.</returns>
        protected override IEnumerable<Export> GetExportsCore(ImportDefinition definition, AtomicComposition atomicComposition)
        {
            if (definition.ContractName != null)
            {
                Type contractType;
                if (contractMapping.TryGetValue(definition.ContractName, out contractType))
                {
                    if (definition.Cardinality == ImportCardinality.ExactlyOne || definition.Cardinality == ImportCardinality.ExactlyOne)
                    {
                        var export = new Export(definition.ContractName, () => serviceLocator.GetInstance(contractType));
                        return new List<Export> { export };
                    }

                }
            }

            return Enumerable.Empty<Export>();
        }
    }
}
