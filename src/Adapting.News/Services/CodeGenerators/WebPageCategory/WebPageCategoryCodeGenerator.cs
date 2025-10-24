namespace Adapting.News.Services.CodeGenerators.WebPageCategory
{
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Context;
    using Core.Contents;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using System;
    using System.Collections.Generic;

    [CodeGenerator(typeof(WebPageCategory), Name = "BasicCodeGenerator", Description = "XX (donde XX = número incremental)")]
    public class WebPageCategoryCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as WebPageCategoryCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var categoryservice = ServiceLocator.Current.GetInstance<ICategoryService>();

            var lastWebPageCategory = categoryservice.FindAllNotRootCategories<WebPageCategory>().OrderByDescending(x => x.Code).FirstOrDefault();

            var lastCodeInt = "00";

            if (lastWebPageCategory != null)
            {
                lastCodeInt = lastWebPageCategory.Code.Split('_').Length > 1 ? lastWebPageCategory.Code.Split('_')[1] : "1";
            }

            var codeInt = 0;
            var webPageCategoryCode = string.Format("wPcat_{0}", codeInt.ToString("00"));

            if (int.TryParse(lastCodeInt, out codeInt))
            {
                codeInt += 1;
                webPageCategoryCode = string.Format("wPcat_{0}", codeInt.ToString("00"));
                while (contentService.GetContentByCode(webPageCategoryCode) != null)
                {
                    webPageCategoryCode = string.Format("wPcat_{0}", codeInt.ToString("00"));
                    codeInt += 1;
                }
                return webPageCategoryCode;
            }

            return webPageCategoryCode;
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
