namespace Adapting.Network.Services.CodeGenerators.Context
{
    using Common.Interfaces;
    using Core.Metadata;

    public class SchemaCodeGenerationContext : ICodeGenerationContext
    {
        public ICustomFieldService CustomFieldService { get; set; }

        public SchemaCodeGenerationContext(ICustomFieldService customFieldService)
        {
            this.CustomFieldService = customFieldService;
        }
    }
}
