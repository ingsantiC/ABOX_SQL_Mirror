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

    [CodeGenerator(typeof(DownloadFile), Name = "BasicCodeGenerator", Description = "file_XX (donde XX = número incremental)")]
    public class DowloadsCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as DownloadsCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var fileService = c.FileService;

            var lastdownloadFile = fileService.FindAllDownloads().OrderByDescending(x => x.Code).FirstOrDefault();

            var lastCodeInt = "00";

            if (lastdownloadFile != null)
            {
                lastCodeInt = lastdownloadFile.Code.Split('_').Length > 1 ? lastdownloadFile.Code.Split('_')[1] : "1";
            }

            var codeInt = 0;
            var fileCode = string.Format("file_{0}", codeInt.ToString("00"));

            if (int.TryParse(lastCodeInt, out codeInt))
            {
                codeInt += 1;
                fileCode = string.Format("file_{0}", codeInt.ToString("00"));
                while (contentService.GetContentByCode(fileCode) != null)
                {
                    codeInt += 1;
                }
                return fileCode;
            }

            return fileCode;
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
