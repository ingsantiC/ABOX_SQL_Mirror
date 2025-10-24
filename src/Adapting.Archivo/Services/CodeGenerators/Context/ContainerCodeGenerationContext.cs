using Adapting.Archivo.Domain;
using Adapting.Common.Interfaces;

namespace Adapting.Archivo.Services.CodeGenerators.Context
{

    public class ContainerCodeGenerationContext : ICodeGenerationContext
    {
        public IArchivoService ArchivoService { get; set; }
        public ContainerType ContainerType { get; set; }
        public Container Container { get; set; }
        public ContainerCodeGenerationContext(IArchivoService archivoService)
        {
            ArchivoService = archivoService;
        }
        public ContainerCodeGenerationContext(ContainerType containerType, Container container)
        {
          this.ContainerType = containerType;
          this.Container = container;
        }
    }
}
