namespace Adapting.News.Services.CodeGenerators.Article
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Context;
    using Core.Contents;
    using Domain;
    using Microsoft.Practices.ServiceLocation;

    [CodeGenerator(typeof(Article), Name = "BasicCodeGenerator", Description = "XX (donde XX = número incremental)")]
    public class ArticleCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as ArticleCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var newsService = c.NewsService;


            var lastCode = (from p in newsService.FindAllArticles()
                            orderby p.DateCreated descending 
                            select p.Code).FirstOrDefault();

            var lastCodeInt = "00";

            if (lastCode != null)
            {
                lastCodeInt = lastCode.Split('_').Length > 1 ? lastCode.Split('_')[1] : "0";
            }


            var codeInt = 0;
            var articleCode = string.Format("post_{0}", codeInt.ToString("00"));

            if (int.TryParse(lastCodeInt, out codeInt))
            {

                do
                {
                    codeInt += 1;
                    articleCode = string.Format("post_{0}", codeInt.ToString("00"));
                } while (contentService.GetContentByCode(articleCode) != null);

                return articleCode;
            }



            return articleCode;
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
