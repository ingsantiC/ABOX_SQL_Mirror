namespace Adapting.News.Services.CodeGenerators.ArticleType
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Context;
    using Domain;

    [CodeGenerator(typeof(ArticleType), Name = "BasicCodeGenerator", Description = "XX (donde XX = número incremental)")]
    public class ArticleTypeCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as ArticleTypeCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var newsService = c.NewsService;


            var lastCode = (from p in newsService.FindAllArticleType()
                            orderby p.DateCreated descending
                            select p.Code).FirstOrDefault();

            var codeInt = 1;

            if (int.TryParse(lastCode, out codeInt))
            {
                codeInt += 1;
                while (newsService.GetArticleType(codeInt.ToString()) != null)
                {
                    codeInt += 1;
                }
                return codeInt.ToString("00");
            }

            // Si el código del último tipo insertado no es entero le primer entero disponible
            // También si es el primer tipo que se inserta 
            var code = 1;
            while (newsService.GetArticleType(code.ToString()) != null)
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
