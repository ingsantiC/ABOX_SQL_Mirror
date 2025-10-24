namespace Adapting.Network.Services.CodeGenerators.SchemaCodeGenerators
{
    using System;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Metadata;
    using Context;
    using System.Collections.Generic;

    [CodeGenerator(typeof(Schema), Name = "BasicCodeGenerator", Description = "XXX (donde X=número incremental)")]
    public class SchemaBasicCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as SchemaCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var customFieldService = c.CustomFieldService;
            
            var olderSchema = (from p in customFieldService.FindAllSchemas()
                               orderby p.DateCreated descending
                               select p).FirstOrDefault();

            var code = string.Empty;

            if (olderSchema == null)
            {
                // No existen todavía ningún esquema
                return "01";
            }

            // Si el código es entero, sumamos uno
            int lastCode;
            if (int.TryParse(olderSchema.Code, out lastCode))
            {
                do
                {
                    lastCode += 1;
                    code = lastCode.ToString("00");

                } while (customFieldService.ExistsSchema(code));                
            }
            else
            {
                do
                {
                    // Número aleatorio
                    var seed = unchecked((int)DateTime.Now.Ticks);
                    var random = new Random(seed);

                    code = random.Next(99).ToString("00");

                } while (customFieldService.ExistsSchema(code)); // Comprobamos que no existe el código
            }

            return code;

        }

        public List<string> GenerateMultiple(int count, ICodeGenerationContext context, bool commit = true)
        {
            throw new NotImplementedException();
        }

        public Tuple<int, int> GetEvaluatorForMultiple(string Entity, string Class, string Mode,int Increment)
        {
            throw new NotImplementedException();
        }

        public bool IsEditable()
        {
            return true;
        }

        public bool SetEvaluatorMultiple(string Entity, string Class, string Mode, string Id, int Last, int New)
        {
            throw new NotImplementedException();
        }
    }
}
