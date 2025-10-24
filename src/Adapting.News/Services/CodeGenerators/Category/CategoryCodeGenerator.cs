namespace Adapting.News.Services.CodeGenerators.Category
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

    [CodeGenerator(typeof(Category), Name = "BasicCodeGenerator", Description = "XX (donde XX = número incremental)")]
    public class CategoryCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as CategoryCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var categoryservice = ServiceLocator.Current.GetInstance<ICategoryService>();

            var lastCategory = categoryservice.FindAllNotRootCategories<Category>().OrderByDescending(x => x.Code).FirstOrDefault();

            var lastCodeInt = "00";

            if (lastCategory != null)
            {
                lastCodeInt = lastCategory.Code.Split('_').Length > 1 ? lastCategory.Code.Split('_')[1] : "1";
            }

            var codeInt = 0;
            var categoryCode = string.Format("cat_{0}", codeInt.ToString("00"));

            if (int.TryParse(lastCodeInt, out codeInt))
            {
                codeInt += 1;
                categoryCode = string.Format("cat_{0}", codeInt.ToString("00"));
                while (contentService.GetContentByCode(categoryCode) != null)
                {
                    categoryCode = string.Format("cat_{0}", codeInt.ToString("00"));
                    codeInt += 1;
                }
                return categoryCode;
            }

            return categoryCode;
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
