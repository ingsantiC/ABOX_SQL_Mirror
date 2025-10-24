using System;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Adapting.Core.Contents;
using Microsoft.Practices.ServiceLocation;
using Adapting.Archivo.Services.CodeGenerators.Context;
using System.Collections.Generic;

namespace Adapting.Archivo.Services.CodeGenerators
{
    [CodeGenerator(typeof(ServiceType), Name = "BasicCodeGenerator", Description = "ServiceType_XX (donde XX = número incremental)")]
    public class ServiceTypeCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context, bool commit)
        {
            ServiceTypeCodeGenerationContext s = context as ServiceTypeCodeGenerationContext;
            if (s == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var contentService = ServiceLocator.Current.GetInstance<IContentService>();
            var serviceTypeService = ServiceLocator.Current.GetInstance<IServiceService>();
            var lastCode = (from p in serviceTypeService.FindAllServiceType() orderby p.DateCreated descending select p.Code).FirstOrDefault();
            var lastCodeInt = "00";

            if (lastCode != null)
            {
                lastCodeInt = lastCode.Split('_').Length > 1 ? lastCode.Split('_')[1] : "0";
            }
            var codeInt = 0;
            var serviceTypeCode = string.Format("serviceType_{0}", codeInt.ToString("00"));

            if (int.TryParse(lastCodeInt, out codeInt))
            {
                do
                {
                    codeInt += 1;
                    serviceTypeCode = string.Format("serviceType_{0}", codeInt.ToString("00"));
                } while (contentService.GetContentByCode(serviceTypeCode) != null);
                return serviceTypeCode;
            }
            return serviceTypeCode;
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
