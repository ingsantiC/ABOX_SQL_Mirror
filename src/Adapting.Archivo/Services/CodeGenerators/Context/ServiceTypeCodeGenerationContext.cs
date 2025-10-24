using Adapting.Common.Interfaces;

namespace Adapting.Archivo.Services.CodeGenerators.Context
{
    public class ServiceTypeCodeGenerationContext : ICodeGenerationContext
    {
        public ServiceService ServiceTypeService { get; set; }
        public IServiceService ServiceService { get; set; }
        public ServiceTypeCodeGenerationContext(IServiceService serviceServiceService)
        {
            ServiceService = serviceServiceService;
        }
    }
}
