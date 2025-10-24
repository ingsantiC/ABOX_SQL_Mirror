namespace Adapting.Document.Services.CodeGenerators.FolderGenerators
{
    using System;
    using Common.Attributes;
    using Context;
    using Domain;
    using Common.Interfaces;
    using Microsoft.Practices.ServiceLocation;
    using System.Collections.Generic;

    [CodeGenerator(typeof(Folder), Name = "BasicCodeGenerator", Description = "XX.YY (donde XX = código del padre, YY=número incremental)")]
    public class FolderBasicCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as FolderCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var parentFolder = c.ParentFolder;            

            var code = string.Empty;
            if (parentFolder == null || parentFolder.Code == Folder.RootCode)
            {
                var rootFolder = documentService.GetFolder(Folder.RootCode);

                if (rootFolder != null)
                {                    
                    code = documentService.GetNextChildStaticContentCode(rootFolder);

                    var count = 0;
                    while (documentService.GetFolder(code) != null)
                    {
                        int newCode;
                        if(int.TryParse(code, out newCode))
                        {
                            newCode += 1;
                            code = newCode.ToString("00");
                        }
                        else
                        {
                            count += 1;
                            code = count.ToString("00");
                        }
                    }
                }
            }
            else
            {
                var nextChildCode = documentService.GetNextChildStaticContentCode(parentFolder);
                
                code = string.Format("{0}.{1}", parentFolder.Code, nextChildCode);

                var count = 0;
                while (documentService.GetFolder(code) != null)
                {
                    int newCode;
                    if (int.TryParse(nextChildCode, out newCode))
                    {
                        newCode += 1;
                        nextChildCode = newCode.ToString("00");
                        code = string.Format("{0}.{1}", parentFolder.Code, nextChildCode);
                    }
                    else
                    {
                        count += 1;
                        nextChildCode = count.ToString("00");
                        code = string.Format("{0}.{1}", parentFolder.Code, nextChildCode);
                    }
                }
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
    }
}
