namespace Adapting.Common.Providers
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using Attributes;
    using Interfaces;

    /// <summary>
    /// Proveedor de MEF que importa todos los generadores de código y los indexa por tipo
    /// </summary>
    [Provider]
    public class CodeGenerationProvider : IProvider
    {
        /// <summary>
        /// Colección de generadores de código registrados (importados por MEF)
        /// </summary>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [ImportMany]
        public IEnumerable<Lazy<ICodeGenerator, ICodeGeneratorMetadata>> Generators { get; set; }

        /// <summary>
        /// Obtiene el generador de códigos para el tipo indicado (el primero que encuentre)
        /// </summary>
        /// <param name="targetType"></param>
        /// <returns></returns>
        public ICodeGenerator GetGenerator(Type targetType)
        {
            var generator =
                (from g in Generators where g.Metadata.TargetType == targetType select g.Value).FirstOrDefault();

            return generator;
        }


        /// <summary>
        /// Obtiene el generador de código con el nombre y tipo indicados
        /// </summary>
        /// <param name="targetType"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public ICodeGenerator GetGenerator(Type targetType, string name)
        {
            var generator =
                (from g in Generators
                 where g.Metadata.TargetType == targetType && g.Metadata.Name == name
                 select g.Value).FirstOrDefault();

            return generator;
        }
    }
}
