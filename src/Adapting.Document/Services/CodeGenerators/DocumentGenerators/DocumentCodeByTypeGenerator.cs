namespace Adapting.Document.Services.CodeGenerators.DocumentGenerators
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Attributes;
    using Common.Interfaces;
    using Context;
    using Microsoft.Practices.ServiceLocation;

    [CodeGenerator(typeof(Domain.Document), Name = "CodeByTypeGenerator", Description = "CCC.XXXXX (donde C=código del tipo, X=número incremental)")]
    public class DocumentCodeByTypeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        /// <summary>
        /// Genera un código de documento a partir del tipo documental
        /// </summary>
        /// <param name="context">Contexto, ver <see cref="DocumentCodeGenerationContext" />.</param>
        /// <param name="type"></param>
        /// <returns>Código generado con la estructura: CCC.XXXXX (donde C=código del tipo, X=número incremental)</returns>
        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as DocumentCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var type = c.DocumentType;

            // Obtengo el último documento insertado del tipo indicado
            var lastDocument = (from p in documentService.FindAllDocuments()
                                where p.EntityType == type
                                orderby p.DateCreated descending
                                select p).FirstOrDefault();

            string rootCode = string.Empty;
            string finalCode = string.Empty;

            if (lastDocument != null)
            {
                rootCode = lastDocument.EntityType.Code;
                finalCode = lastDocument.Code.Substring(rootCode.Length + 1,
                                                        lastDocument.Code.Length - rootCode.Length - 1);
            }

            string auxCode;

            // Si el código es entero, sumamos uno
            int lastCode;

            if (int.TryParse(finalCode, out lastCode))
            {
                auxCode = (lastCode + 1).ToString("00000");
            }
            else
            {
                do
                {
                    // Número aleatorio
                    var seed = unchecked((int)DateTime.Now.Ticks);
                    var random = new Random(seed);

                    auxCode = random.Next(99999).ToString("00000");

                } while (documentService.ExistDocument(type.Code + "." + auxCode)); // Comprobamos que no existe el código
            }

            var code = type.Code + "." + auxCode;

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
