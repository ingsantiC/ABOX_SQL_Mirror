namespace Adapting.Network.Services.CodeGenerators.FieldCodeGenerators
{
    using System;
    using System.Linq;
    using Common.Interfaces;
    using Common.Attributes;
    using Core.Metadata;
    using Context;
    using System.Collections.Generic;

    [CodeGenerator(typeof(Field), Name = "BasicCodeGenerator", Description = "YY.XX (donde YY=código del esquema, XX=número incremental)")]
    public class FieldBasicCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as FieldCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var customFieldService = c.CustomFieldService;
            var schema = c.Schema;

            var code = string.Empty;
            int intCode = 0;

            // Si hay esquema, concateno el código del esquema con el del campo
            if (schema != null)
            {
                // Nos basamos en el código del último campo insertado para generar el siguiente
                var lastCode = (from p in customFieldService.FindFieldsBySection(schema.Code)
                                orderby p.DateCreated descending
                                select p.Code).FirstOrDefault();

                if (lastCode != null && lastCode.IndexOf(".") > 0)
                {
                    lastCode = lastCode.Substring(lastCode.LastIndexOf(".") + 1, lastCode.Length - lastCode.LastIndexOf(".") - 1);
                }                
          
                if(int.TryParse(lastCode, out intCode))
                {
                    // Si es entero incremento en 1
                    do
                    {
                        intCode += 1;          
                        code = string.Format("{0}.{1}", schema.Code, intCode.ToString("00"));
                    } while (customFieldService.ExistsField(code));
                }
                else
                {
                    if (string.IsNullOrEmpty(lastCode))
                    {
                        code = string.Format("{0}.01", schema.Code);

                        while (customFieldService.ExistsField(code))
                        {
                            // Número aleatorio
                            var seed = unchecked((int)DateTime.Now.Ticks);
                            var random = new Random(seed);

                            code = string.Format("{0}.{1}", schema.Code, random.Next(999).ToString("000"));
                        } 
                    }
                    else
                    {
                        // Si no es utilizo un número aleatorio
                        do
                        {
                            // Número aleatorio
                            var seed = unchecked((int) DateTime.Now.Ticks);
                            var random = new Random(seed);

                            code = string.Format("{0}.{1}", schema.Code, random.Next(999).ToString("000"));
                        } while (customFieldService.ExistsField(code));
                    }
                }                                                       
            }
            else
            {
                var lastCode = (from p in customFieldService.FindAllFields()
                                orderby p.DateCreated descending
                                select p.Code).FirstOrDefault();

                if(int.TryParse(lastCode, out intCode))
                {
                    do
                    {
                        intCode += 1;
                        code = intCode.ToString("00");
                    } while (customFieldService.ExistsField(code));
                }
                else
                {
                    if (string.IsNullOrEmpty(lastCode))
                    {
                        code = "01";
                    }
                    else
                    {
                        do
                        {
                            // Número aleatorio
                            var seed = unchecked((int) DateTime.Now.Ticks);
                            var random = new Random(seed);

                            code = random.Next(99).ToString("00");
                        } while (customFieldService.ExistsField(code));
                    }
                }
            }

            return code;
        }

        public List<string> GenerateMultiple(int count, ICodeGenerationContext context, bool commit = true)
        {
            throw new NotImplementedException();
        }

        public Tuple<int, int> GetEvaluatorForMultiple(string Entity, string Class, string Mode, int Increment)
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
