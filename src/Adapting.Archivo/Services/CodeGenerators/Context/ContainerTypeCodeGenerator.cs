using System;
using System.Linq;
using Adapting.Archivo.Domain;
using Adapting.Common.Attributes;
using Adapting.Common.Interfaces;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Services
{
    [CodeGenerator(typeof(ContainerType), Name = "BasicCodeGenerator", Description = "ContainerType_02")]
    public class ContainerTypeCodeGenerator: ICodeGenerator
    {

        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as ContainerTypeCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException("context");
            }

            var containerService = ServiceLocator.Current.GetInstance<IArchivoService>();

            var containerTypeService = c.ContainerTypeService;

            var lastCode = (from p in containerTypeService.FindAllContainerTypes()
                            orderby p.DateCreated descending
                            select p.Code).FirstOrDefault();

            var lastCodeInt = "00";

            if (lastCode != null)
            {
                lastCodeInt = lastCode.Split('_').Length > 1 ? lastCode.Split('_')[1] : "0";
            }
            
            var codeInt = 0;
            var containerTypeCode = string.Format("containerType_{0}", codeInt.ToString("00"));

            if (int.TryParse(lastCodeInt, out codeInt))
            {

                do
                {
                    codeInt += 1;
                    containerTypeCode = string.Format("containerType_{0}", codeInt.ToString("00"));
                } while (containerService.GetContainerType(containerTypeCode) != null);

                return containerTypeCode;
            }

            return containerTypeCode;
        }

        public bool IsEditable()
        {
            return false;
        }
    }
}
