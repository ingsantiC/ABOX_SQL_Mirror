namespace Adapting.Mailing.Services.CodeGenerators.Mailing
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Adapting.Common.Attributes;
    using Adapting.Common.Interfaces;
    using Adapting.Mailing.Services.CodeGenerators.Context;
    using Domain;

    [CodeGenerator(typeof(Mailing), Name = "BasicCodeGenerator", Description = "m-XX (donde XX = número incremental)")]
    public class MailingCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as MailingCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var mailingService = c.MailingService;


            var lastCode = (from p in mailingService.FindAllMailings()
                            orderby p.DateCreated descending
                            select p.Code).FirstOrDefault();

            var lastCodeInt = "00";

            if (lastCode != null)
            {
                lastCodeInt = lastCode.Split('-').Length > 1 ? lastCode.Split('-')[1] : "1";
            }

            var codeInt = 1;

            var mailingCode = string.Format("m-{0}", codeInt);

            if (int.TryParse(lastCodeInt, out codeInt))
            {
                do
                {
                    codeInt += 1;
                    mailingCode = string.Format("m-{0}", codeInt.ToString("00"));
                } while (mailingService.GetMailing(mailingCode) != null);

                return mailingCode;
            }

            return mailingCode;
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
