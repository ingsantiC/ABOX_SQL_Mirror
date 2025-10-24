namespace Adapting.Document.Services.CodeGenerators.CaseFolderGenerators
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Context;
    using Microsoft.Practices.ServiceLocation;

    [CodeGenerator(typeof(Domain.CaseFolder), Name = "CodeByDateGenerator", Description = "ECCC.XX.YYY (donde C=código del tipo, X=Año en el que se genera el código, Y=número incremental)")]
    public class CaseFolderCodeByDateGenerator : ICodeGenerator
    {
        private readonly DateTime firstDayOfYear = new DateTime(DateTime.Now.Year, 1, 1);
        private readonly DateTime lastDayOfYear = new DateTime(DateTime.Now.AddYears(1).Year, 1, 1, 0, 0, 59).AddMinutes(-1);

        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var ctx = context as CaseFolderCodeGenerationContext;

            if (ctx == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var caseFolderType = ctx.CaseFolderType;

            if (documentService != null && caseFolderType != null)
            {
                var lastCode = (from p in documentService.FindAllCaseFolders()
                                where p.EntityType == caseFolderType && p.DateCreated >= firstDayOfYear && p.DateCreated <= lastDayOfYear
                                orderby p.DateCreated descending
                                select p.Code).FirstOrDefault();

                var codeInt = 1;

                if (lastCode != null && int.TryParse(lastCode.Substring(lastCode.LastIndexOf('.') + 1), out codeInt))
                {
                    codeInt += 1;
                }

                var code = string.Format("E-{0}.{1}.{2}", caseFolderType.Code, DateTime.Now.Year.ToString().Substring(2, 2), codeInt.ToString("000"));

                return code;
            }

            return string.Empty;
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

        public void OnCommit(string code)
        {
            
        }

        public bool SetEvaluatorMultiple(string Entity, string Class, string Mode, string Id, int Last, int New)
        {
            throw new NotImplementedException();
        }
    }
}
