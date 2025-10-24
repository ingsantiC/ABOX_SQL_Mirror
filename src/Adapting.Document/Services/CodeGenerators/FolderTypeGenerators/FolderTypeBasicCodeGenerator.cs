namespace Adapting.Document.Services.CodeGenerators.FolderTypeGenerators
{
    using System;
    using System.Collections.Generic;
    using Adapting.Common.Attributes;
    using Adapting.Common.Interfaces;
    using Adapting.Document.Domain;
    using Adapting.Document.Services.CodeGenerators.Context;
    using Microsoft.Practices.ServiceLocation;

    [CodeGenerator(typeof(FolderType), Name = "BasicCodeGenerator", Description = "XX.YY (donde XX = código del padre, YY=número incremental)")]
    public class FolderTypeBasicCodeGenerator: ICodeGenerator 
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as FolderTypeCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var parentFolderType = c.ParentFolderType;


            var code = string.Empty;
            if (parentFolderType == null || parentFolderType.Code == FolderType.RootCode)
            {
                var rootFolderType = documentService.GetFolderType(FolderType.RootCode);

                if (rootFolderType != null)
                {
                    code = this.GetNextChildFolderTypeCode(rootFolderType);
                }
            }
            else
            {
                code = string.Format("{0}.{1}", parentFolderType.Code, this.GetNextChildFolderTypeCode(parentFolderType));
            }

            return code;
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

        private string GetNextChildFolderTypeCode(FolderType folderType)
        {
            int auxCode = 0;

            foreach (var folType in folderType.Children)
            {
                var code = folType.Code;
                var finalCode = string.Empty;

                if (code.IndexOf(".") > 0)
                {
                    finalCode = code.Substring(code.LastIndexOf(".") + 1, code.Length - code.LastIndexOf(".") - 1);
                }
                else
                {
                    finalCode = code;
                }

                int codeInt;

                if (int.TryParse(finalCode, out codeInt) && codeInt > auxCode)
                {
                    auxCode = codeInt;
                }
            }

            auxCode++;
            return auxCode.ToString("00");
        }
    }
}
