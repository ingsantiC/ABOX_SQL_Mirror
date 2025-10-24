using System;
using System.Collections.Generic;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services.CodeGenerators.Context;
using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Adapting.Core.Contents;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Services.CodeGenerators
{
    [CodeGenerator(typeof(Container), Name = "BasicCodeGenerator", Description = "Container_XX (donde XX = número incremental)")]
    public class ContainerCodeGenerator : ICodeGenerator
    {
        public string Prefix;
        public string Generate(ICodeGenerationContext context, bool commit)
        {
            ContainerCodeGenerationContext c = context as ContainerCodeGenerationContext;
            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var containerService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var lastCode = (from p in containerService.FindAllContainer() orderby p.DateCreated descending select p.Code).FirstOrDefault();
            var lastCodeInt = "00";
            if (lastCode != null)
            {
                lastCodeInt = lastCode.Split('_').Length > 1 ? lastCode.Split('_')[1] : "0";
            }
            var codeInt = 0;
            var containerCode = string.Format(Prefix+"_{0}", codeInt.ToString("00"));

            if (int.TryParse(lastCodeInt, out codeInt))
            {
                do
                {
                    codeInt += 1;
                    containerCode = string.Format(Prefix + "_{0}", codeInt.ToString("00"));
                } while (contentService.GetContentByCode(containerCode) != null);
                return containerCode;
            }
            return containerCode;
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
