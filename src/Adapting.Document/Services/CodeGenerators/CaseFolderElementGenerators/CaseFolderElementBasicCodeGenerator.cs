namespace Adapting.Document.Services.CodeGenerators.CaseFolderElementGenerators
{
    using Common.Attributes;
    using Common.Interfaces;
    using Context;
    using Domain;
    using System.Collections.Generic;

    [CodeGenerator(typeof(CaseFolderElement), Name = "BasicCodeGenerator", Description = "XX (donde XX=número incremental)")]
    public class CaseFolderElementBasicCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var currentContext = context as CaseFolderElementCodeGenerationContext;

            if (currentContext == null)
            {
                return string.Empty;
            }

            var maxCode = 0;

            foreach (var caseFolderElement in currentContext.CaseFolderType.CaseFolderElements)
            {
                int currentCode;
                if (int.TryParse(caseFolderElement.Code.Replace(string.Format("{0}.item", currentContext.CaseFolderType.Code), string.Empty), out currentCode))
                {
                    if (currentCode > maxCode)
                    {
                        maxCode = currentCode;
                    }
                }
            }

            maxCode += 1;

            return string.Format("{0}.{1}{2}", currentContext.CaseFolderType.Code, "item", maxCode.ToString("00"));
        }

        public List<string> GenerateMultiple(int count, ICodeGenerationContext context, bool commit = true)
        {
            throw new System.NotImplementedException();
        }

        public System.Tuple<int, int> GetEvaluatorForMultiple(string Entity, string Class, string Mode, int Increment)
        {
            throw new System.NotImplementedException();
        }

        public bool IsEditable()
        {
            return true;
        }

        public bool SetEvaluatorMultiple(string Entity, string Class, string Mode, string Id, int Last, int New)
        {
            throw new System.NotImplementedException();
        }
    }
}
