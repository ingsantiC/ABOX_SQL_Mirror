namespace Adapting.Network.Services.CodeGenerators.Context
{
    using Common.Interfaces;
    using Core.Metadata;

    public class FieldCodeGenerationContext : ICodeGenerationContext
    {
        public ICustomFieldService CustomFieldService { get; set; }

        /// <summary>
        /// Esquema de metadatos al que pertenece el campo
        /// </summary>
        public Schema Schema { get; set; }

        public FieldCodeGenerationContext(ICustomFieldService customFieldService, Schema schema)
        {
            this.CustomFieldService = customFieldService;
            this.Schema = schema;
        }
    }
}
