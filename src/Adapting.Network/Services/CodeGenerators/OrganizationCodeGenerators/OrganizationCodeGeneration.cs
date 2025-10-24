namespace Adapting.Network.Services.CodeGenerators.OrganizationCodeGenerators
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Contexts.CodeGenerators;
    using Core.Membership;

    [CodeGenerator(typeof(Organization), Name = "BasicCodeGenerator", Description = "XX (donde XX = número incremental)")]
    public class OrganizationCodeGeneration : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as OrganizationCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var userService = c.UserService;

            if(c.Parent != null)
            {
                return GenerateWithParent(userService, c.Parent);
            }
            else
            {
                return GenerateWithoutParent(userService);
            }

        }

        public string GenerateWithParent(IUserService userService, Organization parent)
        {
            // Si el código del último tipo insertado no es entero le primer entero disponible
            // También si es el primer tipo que se inserta 
            var code = 1;
            while (userService.GetOrganization(parent.Code +"."+code.ToString("00")) != null)
            {
                code += 1;
            }
            return parent.Code+"."+code.ToString("00");
        }

        public string GenerateWithoutParent(IUserService userService)
        {
            var lastCode = (from p in userService.FindAllOrganizations()
                            orderby p.DateCreated descending
                            select p.Code).FirstOrDefault();

            int codeInt;
            if (int.TryParse(lastCode, out codeInt))
            {
                codeInt += 1;
                while (userService.GetOrganization(codeInt.ToString()) != null)
                {
                    codeInt += 1;
                }
                return codeInt.ToString("00");
            }

            // Si el código del último tipo insertado no es entero le primer entero disponible
            // También si es el primer tipo que se inserta 
            var code = 1;
            while (userService.GetOrganization(code.ToString("00")) != null)
            {
                code += 1;
            }
            return code.ToString("00");
        }

        public bool IsEditable()
        {
            return true;
        }

        public List<string> GenerateMultiple(int count, ICodeGenerationContext context, bool commit = true)
        {
            throw new NotImplementedException();
        }

        public Tuple<int, int> GetEvaluatorForMultiple(string Entity, string Class, string Mode, int Increment)
        {
            throw new NotImplementedException();
        }

        public bool SetEvaluatorMultiple(string Entity, string Class, string Mode, string Id, int Last, int New)
        {
            throw new NotImplementedException();
        }
    }
}
