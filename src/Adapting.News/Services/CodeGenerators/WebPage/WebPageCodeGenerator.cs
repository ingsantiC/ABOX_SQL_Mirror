namespace Adapting.News.Services.CodeGenerators.WebPage
{
    using System;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Contents;
    using Domain;
    using Context;
    using Microsoft.Practices.ServiceLocation;
    using System.Collections.Generic;

    [CodeGenerator(typeof(WebPage), Name = "BasicCodeGenerator", Description = "w-XX (donde XX = número incremental)")]
    public class WebPageCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as WebPageCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var webManagerService = c.WebManagerService;


            var lastCode = (from p in webManagerService.FindAllWebPage()
                            orderby p.DateCreated descending
                            select p.Code).FirstOrDefault();

            var lastCodeInt = "00";

            if (lastCode != null)
            {
                lastCodeInt = lastCode.Split('_').Length > 1 ? lastCode.Split('_')[1] : "0";
            }


            var codeInt = 0;
            var webPageCode = string.Format("wp_{0}", codeInt.ToString("00"));

            if (int.TryParse(lastCodeInt, out codeInt))
            {

                do
                {
                    codeInt += 1;
                    webPageCode = string.Format("wp_{0}", codeInt.ToString("00"));
                } while (contentService.GetContentByCode(webPageCode) != null);

                return webPageCode;
            }
            
            return webPageCode;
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
            return false;
        }

        public bool SetEvaluatorMultiple(string Entity, string Class, string Mode, string Id, int Last, int New)
        {
            throw new NotImplementedException();
        }
    }
}
