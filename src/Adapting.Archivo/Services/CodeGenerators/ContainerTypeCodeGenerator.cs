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
    [CodeGenerator(typeof(ContainerType), Name = "BasicCodeGenerator", Description = "ContainerType_XX (donde XX = número incremental)")]
    public class ContainerTypeCodeGenerator : ICodeGenerator
    {
       
        public string Generate(ICodeGenerationContext context, bool commit)
        {
            ContainerTypeCodeGenerationContext c = context as ContainerTypeCodeGenerationContext;
            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var containerTypeService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var lastCode = (from p in containerTypeService.FindAllContainerTypes() orderby p.DateCreated descending select p.Code).FirstOrDefault();
            var lastCodeInt = "00";

            if (lastCode != null)
            {
                lastCodeInt = lastCode;
            }
            var codeInt = 0;
            var containerTypeCode =  codeInt.ToString("00");

            if (int.TryParse(lastCodeInt, out codeInt))
            {
                do
                {
                    codeInt += 1;
                    containerTypeCode = codeInt.ToString("00");
                } while (contentService.GetContentByCode(containerTypeCode) != null);
                return containerTypeCode;
            }
            return containerTypeCode;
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
