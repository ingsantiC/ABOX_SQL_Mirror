using Adapting.Common.Interfaces;

namespace Adapting.Archivo.Services.CodeGenerators.Context
{
    
    public class ContainerTypeCodeGenerationContext : ICodeGenerationContext
    {
        public ArchivoService ContainerTypeService { get; set; }
        public IArchivoService ArchivoService { get; set; }
        public ContainerTypeCodeGenerationContext(IArchivoService archivoService)
        {
            ArchivoService = archivoService;
        }
    }
}
