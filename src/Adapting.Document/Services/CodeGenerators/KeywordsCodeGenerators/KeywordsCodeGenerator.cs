namespace Adapting.Document.Services.CodeGenerators.KeywordsCodeGenerators
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Common.Attributes;
    using Adapting.Common.Interfaces;
    using Adapting.Document.Domain;
    using Adapting.Document.Services.CodeGenerators.Context;
    using Microsoft.Practices.ServiceLocation;

    [CodeGenerator(typeof(Keyword), Name = "BasicCodeGenerator", Description = "XX (donde XX = número incremental)")]
    public class KeywordsCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as KeywordsCodeCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>(); ;

            var lastKeyword = documentService.FindAllKeywords().OrderByDescending(x => x.DateCreated).FirstOrDefault();

            var lastCodeInt = "00";

            if (lastKeyword != null)
            {
                lastCodeInt = lastKeyword.Code.Split('_').Length > 1 ? lastKeyword.Code.Split('_')[1] : "1";
            }

            var codeInt = 0;
            var keywordCode = string.Format("K0000_{0}", codeInt.ToString("00"));

            if (int.TryParse(lastCodeInt, out codeInt))
            {
                codeInt += 1;
                keywordCode = string.Format("K0000_{0}", codeInt.ToString("00"));
                while (documentService.GetKeyword(keywordCode) != null)
                {
                    codeInt += 1;
                    break;
                }
                return keywordCode;
            }

            return keywordCode;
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
