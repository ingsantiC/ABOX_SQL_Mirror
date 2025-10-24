namespace Adapting.Core.Contents
{
    using System;
    using System.Collections.Generic;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Providers;
    using Common.Util;

    public class StaticContentCodeGenerator
    {
        public IContentService ContentService { get; set; }

        public CodeGenerationProvider CodeGenerationProvider { get; set; }        

        public string Generate(Type contentType, ICodeGenerationContext context)
        {
            return Generate(contentType, string.Empty, context);
        }

        public string Generate(Type contentType, string generatorName, ICodeGenerationContext context)
        {
            return Generate(contentType, generatorName, context, false);
        }

        public string Generate(Type contentType, string generatorName, ICodeGenerationContext context, bool commit)
        {
            return Generate(contentType, generatorName, context, commit, true);
        }

        public string Generate(Type contentType, string generatorName, ICodeGenerationContext context, bool commit, bool withProtection)
        {
            return Generate(contentType, generatorName, context, commit, ContentService.CountContentsByCode);
        }

        public string Generate(Type contentType, string generatorName, ICodeGenerationContext context, bool commit, Func<string,int> countContent)
        {
            var code = string.Empty;

            var generator = !string.IsNullOrEmpty(generatorName) ? this.CodeGenerationProvider.GetGenerator(contentType, generatorName) : this.CodeGenerationProvider.GetGenerator(contentType);

            if (generator != null)
            {
                const int iterations = 20;
                var newCodeFound = false;
                var count = 0;

                while (!newCodeFound && count < iterations)
                {
                    code = generator.Generate(context, commit);
                    if (commit)
                    {
                        newCodeFound = countContent(code) <= 0;
                        count++;
                    }
                    else
                    {
                        newCodeFound = true;
                    }
                }

                if (!newCodeFound)
                {
                    throw new InvalidContentCodeGenerationException(contentType, generator.GetType(), iterations);
                }
            }

            return code.SanitizeUrlParam();
        }
        public List<string> GenerateMultiple(Type contentType, string generatorName, ICodeGenerationContext context, bool commit, int Count)
        {
            try
            {
                var code = new List<string>();

                var generator = !string.IsNullOrEmpty(generatorName) ? this.CodeGenerationProvider.GetGenerator(contentType, generatorName) : this.CodeGenerationProvider.GetGenerator(contentType);
                if (generator != null)
                {
                    return generator.GenerateMultiple(Count, context, commit);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
        public Tuple<int,int> GetEvaluatorForMultiple(string Entity, string Class,string Mode, Type contentType, string generatorName, int Increment)
        {
            var generator = !string.IsNullOrEmpty(generatorName) ? this.CodeGenerationProvider.GetGenerator(contentType, generatorName) : this.CodeGenerationProvider.GetGenerator(contentType);
            if (generator != null)
            {
                return generator.GetEvaluatorForMultiple(Entity, Class, Mode, Increment);
            }
            
            
            return null;
        }
        public bool SetEvaluatorMultiple(string Entity, string Class, string Mode, string Id, int Last, int New, Type contentType, string generatorName)
        {
            var generator = !string.IsNullOrEmpty(generatorName) ? this.CodeGenerationProvider.GetGenerator(contentType, generatorName) : this.CodeGenerationProvider.GetGenerator(contentType);
            if (generator != null)
            {
                return generator.SetEvaluatorMultiple(Entity, Class, Mode, Id, Last, New);
            }
            return false;
        }
    }
}
