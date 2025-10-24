using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.Services.CodeGenerators.DocumentTypeGenerators
{
    using System;
    using Common.Attributes;
    using Common.Interfaces;
    using Context;
    using Domain;
    using Microsoft.Practices.ServiceLocation;

    [CodeGenerator(typeof(DocumentType), Name = "BasicCodeGenerator", Description = "XX.YY (donde XX = código del padre, YY=número incremental)")]
    public class DocumentTypeBasicCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var c = context as DocumentTypeCodeGenerationContext;

            if (c == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var parentDocumentType = c.ParentDocumentType;

            
            var code = string.Empty;
            if (parentDocumentType == null || parentDocumentType.Code == DocumentType.RootCode)
            {
                var rootDocumentType = documentService.GetDocumentType(DocumentType.RootCode);

                if (rootDocumentType != null)
                {
                    code = this.GetNextChildDocumentTypeCode(rootDocumentType);
                }
            }
            else
            {
                code = string.Format("{0}.{1}", parentDocumentType.Code, this.GetNextChildDocumentTypeCode(parentDocumentType));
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

        /// <summary>
        /// Obtiene el código más alto de aquellos DocumentTypes hijos del que se pasan como parámetro
        /// </summary>
        /// <param name="documentType"></param>
        /// <returns></returns>
        private string GetNextChildDocumentTypeCode(DocumentType documentType)
        {
            return GetNextCode(documentType.Code, documentType.Children.Select( x => x.Code).ToList());            
        }

        private string GetNextCode(string parentCode, List<string> codes)
        {
            int higher = 0;
            foreach (var code in codes)
            {
                var sb = new StringBuilder();
                var indexOf = code.IndexOf(parentCode + ".");
                if (indexOf != -1)
                {
                    var toSearchNum = code.Substring(indexOf + parentCode.Length + 1);
                    foreach (var t in toSearchNum)
                    {
                        if (int.TryParse(t.ToString(), out var numToAdd))
                        {
                            sb.Append(numToAdd);
                        }
                        else
                        {
                            break;
                        }
                    }

                    if (int.TryParse(sb.ToString(), out var num) && num > higher)
                    {
                        higher = num;
                    }
                }
            }
            return (higher + 1).ToString("00");
        }
    }
}
