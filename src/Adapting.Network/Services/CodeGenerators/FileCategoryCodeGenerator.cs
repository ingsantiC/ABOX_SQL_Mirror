namespace Adapting.Network.Services.CodeGenerators
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Contexts.CodeGenerators;
    using Microsoft.Practices.ServiceLocation;

    [CodeGenerator(typeof(FileCategory), Name = "BasicCodeGenerator", Description = "cat_XX (donde XX = número incremental)")]
    public class FileCategoryCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as DownloadsCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var categoryservice = ServiceLocator.Current.GetInstance<ICategoryService>();

            var rootCategory = categoryservice.GetCategory(FileCategory.FileCategoryRoot);

            var lastCategory = categoryservice.FindAllCategories<FileCategory>().ToList().Except(new[] { rootCategory }).OrderByDescending(x => x.Code).FirstOrDefault();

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
                categoryCode = string.Format("FileCat_{0}", codeInt.ToString("00"));

                while (contentService.GetContentByCode(categoryCode) != null)
                {
                    codeInt += 1;
                }
                return categoryCode;
            }

            return categoryCode;
        }

        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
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
