namespace Adapting.Common.Windsor
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition.Hosting;
    using System.ComponentModel.Composition.Primitives;
    using System.Linq;
    using Castle.Windsor;

    /// <summary>
    /// Proveedor de exportación de MEF a través de Castle.
    /// Ver: http://codepaste.net/s6w6az
    /// </summary>
    public class CastleExportProvider : ExportProvider
    {
        private readonly IWindsorContainer container;

        /// <summary>
        /// Crea una nueva instancia de la clase <see cref="CastleExportProvider" />.
        /// </summary>
        /// <param name="container">Contenedor de Windsor.</param>
        public CastleExportProvider(IWindsorContainer container)
        {
            this.container = container;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="definition"></param>
        /// <param name="atomicComposition"></param>
        /// <returns></returns>
        protected override IEnumerable<Export> GetExportsCore(ImportDefinition definition, AtomicComposition atomicComposition)
        {
            var contractDefinition = definition as ContractBasedImportDefinition;

            if (contractDefinition != null)
            {
                string contractName = contractDefinition.ContractName;

                if (!string.IsNullOrEmpty(contractName))
                {
                    if (definition.Cardinality == ImportCardinality.ExactlyOne)
                    {
                        contractName = contractName.Replace("(", "`[").Replace(")", "]");

                        var type = Type.GetType(contractName);

                        var o = container.Resolve(type);

                        if (o != null)
                        {
                            var export = new Export(contractName, () => o);

                            return new List<Export> {export};
                        }
                    }
                }
            }

            return Enumerable.Empty<Export>();
        }
    }
}
