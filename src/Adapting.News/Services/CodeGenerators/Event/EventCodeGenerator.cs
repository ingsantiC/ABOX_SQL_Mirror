namespace Adapting.News.Services.CodeGenerators.Event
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

    [CodeGenerator(typeof(Event), Name = "BasicCodeGenerator", Description = "XX (donde XX = número incremental)")]
    public class EventCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as EventCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var newsService = c.NewsService;
            var article = c.Article;


            var lastCode = (from p in newsService.FindAllEventsByArticle(article)
                            orderby p.DateCreated descending
                            select p.Code).FirstOrDefault();

            var lastCodeInt = "00";

            if (lastCode != null)
            {
                lastCodeInt = lastCode.Substring(lastCode.LastIndexOf('-')+1);
            }
            
            var codeInt = 0;
            var eventCode = string.Format("{1}_eve-{0}", lastCodeInt, article.Code);

            if (int.TryParse(lastCodeInt, out codeInt))
            {
                codeInt += 1;
                eventCode = string.Format("{1}_eve-{0}", codeInt, article.Code);
                while (contentService.GetContentByCode(eventCode) != null)
                {
                    codeInt += 1;
                }
                return eventCode;
            }

            return eventCode;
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
