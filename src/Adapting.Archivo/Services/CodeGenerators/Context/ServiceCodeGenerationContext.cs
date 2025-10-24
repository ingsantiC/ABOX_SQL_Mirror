using Adapting.Common.Interfaces;
using Adapting.Core.Metadata;

namespace Adapting.Archivo.Services.CodeGenerators.Context
{
    public class ServiceCodeGenerationContext: ICodeGenerationContext
    {
        public ServiceService ServiceTypeService { get; set; }
        public EntityTypeBase EntityType { get; set; }
        public IServiceService ServiceService { get; set; }
        public ServiceCodeGenerationContext(IServiceService serviceService,EntityTypeBase entityType)
        {
            ServiceService = serviceService;
            EntityType = entityType;
        }
    }
}