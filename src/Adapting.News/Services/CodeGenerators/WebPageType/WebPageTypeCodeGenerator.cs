namespace Adapting.News.Services.CodeGenerators.WebPageType
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Common.Attributes;
    using Adapting.Common.Interfaces;
    using Adapting.News.Services.CodeGenerators.Context;
    using Domain;

    [CodeGenerator(typeof(WebPageType), Name = "BasicCodeGenerator", Description = "XX (donde XX = número incremental)")]
    public class WebPageTypeCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as WebPageTypeCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var webManagerService = c.WebManagerService;


            var lastCode = (from p in webManagerService.FindAllWebPageType()
                            orderby p.DateCreated descending
                            select p.Code).FirstOrDefault();

            if (int.TryParse(lastCode, out var codeInt))
            {
                codeInt += 1;
                while (webManagerService.GetWebPageType(codeInt.ToString()) != null)
                {
                    codeInt += 1;
                }
                return codeInt.ToString("00");
            }

            // Si el código del último tipo insertado no es entero le primer entero disponible
            // También si es el primer tipo que se inserta 
            var code = 1;
            while (webManagerService.GetWebPageType(code.ToString()) != null)
            {
                code += 1;
            }

            return code.ToString("00");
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
