namespace Adapting.Document.Services.CodeGenerators.DocumentGenerators
{
    using System;
    using System.Collections.Generic;
    using Common.Attributes;
    using Common.Interfaces;
    using Context;
    using Microsoft.Practices.ServiceLocation;

    [CodeGenerator(typeof(Domain.Document), Name="CodeByDateGenerator", Description = "AA.MM.XXXXX (donde A=año, M=mes, X=número aleatorio único)")]
    public class DocumentCodeByDateGenerator : ICodeGenerator
    {
        private const string Template = "{0:yy.MM.}";

        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        /// <summary>
        /// Genera un código de documento a partir de la fecha actual añadiendo un número aleatorio.
        /// </summary>
        /// <param name="context">El contexto, del tipo <see cref="DocumentCodeGenerationContext" />.</param>
        /// <param name="commit">Indica si se debe persistir en BD</param>
        /// <returns>Código generado con la estructura: AA.MM.XXXXX (donde A=año, M=mes, X=número aleatorio)</returns>
        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as DocumentCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            string randomPart;

            var datePart = String.Format(Template, DateTime.Now);

            do
            {
                // Número aleatorio
                var seed = unchecked((int)DateTime.Now.Ticks);
                var random = new Random(seed);

                randomPart = random.Next(99999).ToString("00000");

            } while (documentService.ExistDocument(datePart + randomPart));


            var code = datePart + randomPart;

            if (commit)
            {
                documentService.UpdateDocumentCodeInConfig(code);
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
