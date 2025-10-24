namespace Adapting.Network.Services.CodeGenerators.ContactCodeGenerators
{
    using System;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Core.Membership;
    using Context;
    using System.Collections.Generic;

    [CodeGenerator(typeof(Contact), Name = "BasicCodeGenerator", Description = "XX (donde XX = número incremental)")]
    public class ContactCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as ContactCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var userService = c.UserService;


            var lastCode = (from p in userService.FindAllContact()
                            orderby p.DateCreated descending
                            select p.Code).FirstOrDefault();

            int codeInt;
            if (int.TryParse(lastCode, out codeInt))
            {
                codeInt += 1;
                while (userService.GetContact(codeInt.ToString()) != null)
                {
                    codeInt += 1;
                }
                return codeInt.ToString("00");
            }

            // Si el código del último tipo insertado no es entero le primer entero disponible
            // También si es el primer tipo que se inserta 
            var code = 1;
            while (userService.GetContact(code.ToString()) != null)
            {
                code += 1;
            }

            return code.ToString("00");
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
