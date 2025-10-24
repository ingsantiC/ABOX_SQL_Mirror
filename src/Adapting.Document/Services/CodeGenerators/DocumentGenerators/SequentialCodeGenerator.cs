namespace Adapting.Document.Services.CodeGenerators.DocumentGenerators
{
    using System.Collections.Generic;
    using System.Text.RegularExpressions;
    using Common.Attributes;
    using Common.Interfaces;
    using Context;
    using Microsoft.Practices.ServiceLocation;

    [CodeGenerator(typeof(Domain.Document), Name = "SequentialCodeGenerator", Description = "DOCXXXXX (donde X=número incremental)")]
    public class SequentialCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        /// <summary>
        /// Genera un código de documento secuencial
        /// </summary>
        /// <param name="contextGenerator">Contexto, ver <see cref="SequentialCodeGenerator" />.</param>
        /// <returns>Código generado con la estructura: DOCXXXX (donde X=número incremental)</returns>
        public string Generate(ICodeGenerationContext contextGenerator, bool commit)
        {
            var context = contextGenerator as DocumentCodeGenerationContext;
            
            var code = DocumentSettings.Current.LastDocumentCode;

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (string.IsNullOrEmpty(code) || !CheckFormat(code))
            {
                var firstCode = "DOC0001";                                              

                while (documentService.ExistDocument(firstCode))                
                {
                    firstCode = GetNextCode(firstCode);
                }

                if (commit)
                {
                    documentService.UpdateDocumentCodeInConfig(code);
                }

                return firstCode;
            }

            code = GetNextCode(code);

            while (documentService.ExistDocument(code))
            {
                code = GetNextCode(code);
            }

            if (commit)
            {
                documentService.UpdateDocumentCodeInConfig(code);
            }

            return code;
        }

        private string GetNextCode(string lastCode)
        {
            var num = lastCode.Remove(0, 3);
            
            int code = 0;
            
            if (int.TryParse(num, out code))
            {
                code += 1;
            }

            return string.Format("DOC{0}", code.ToString("0000"));
        }

        private bool CheckFormat(string code)
        {
            //^[a-zA-Z]{3}\d{4}$
            return Regex.IsMatch(code, @"^DOC\d{4}$");       // Empieza por DOC y acaba con 4 dígitos     
        }

        public bool IsEditable()
        {
            return true;
        }

        public List<string> GenerateMultiple(int count, ICodeGenerationContext context, bool commit = true)
        {
            throw new System.NotImplementedException();
        }

        public System.Tuple<int, int> GetEvaluatorForMultiple(string Entity, string Class, string Mode, int Increment)
        {
            throw new System.NotImplementedException();
        }

        public bool SetEvaluatorMultiple(string Entity, string Class, string Mode, string Id, int Last, int New)
        {
            throw new System.NotImplementedException();
        }
    }
}