using Adapting.Archivo.Domain;
using Adapting.Archivo.Services.CodeGenerators.Context;

namespace Adapting.Archivo.Services.CodeGenerators

{
    using System;
    using System.Collections.Generic;
    using Adapting.Common.Attributes;
    using Adapting.Common.Interfaces;
    using Microsoft.Practices.ServiceLocation;

    [CodeGenerator(typeof(Service), Name = "MonthYearCodeGenerator", Description = "CT-XXXXX-AAAA (donde CT=Cod.Tipo, A=año, M=mes, X=número unico consecutivo)")]
    public class ServiceCodeGenerator : ICodeGenerator
    {
        private int count;
        private const string Template = "{0}-{2}-{1}";
        private const string DateTemplate = "{0:yyyy}";

        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public bool IsEditable()
        {
            return false;
        }

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            ServiceCodeGenerationContext c = context as ServiceCodeGenerationContext;
            var serviceService = ServiceLocator.Current.GetInstance<IServiceService>();

            if (c == null)
            {
                throw new ArgumentException("El contexto no es del tipo correcto");
            }
            count = 1;
            var lastService = serviceService.LastServiceInYear(DateTime.Now.Year, c.EntityType.Code);
           
            if (lastService != null)
            {
                // Si hay documentos.
                if (string.IsNullOrEmpty(lastService.Code))
                {
                    // Lanza una exepción en caso que el servicio no tenga código.
                    throw new ArgumentNullException(nameof(context), "No existe un servicio válido");
                }

                var codeSplit = lastService.Code.Split('-');
                if (codeSplit.Length != 3)
                {
                    // Lanza una exepción en caso de que el código de el ultimo documento no tenga 
                    // un formato valido. CodTipo-####-AAAA.
                    throw new Exception("El código del ultimo servicio no tiene un formato válido");
                }

                int lastServiceNumber;
                // Intenta convertir a tipo entero los cinco ultimo digitos del código del ultimo documento.
                if (int.TryParse(codeSplit[1], out lastServiceNumber))
                {
                    // Si puede convertirlo le suma 1    
                    count = lastServiceNumber + 1;
                }
            }

            string code;
            string datePart = String.Format(DateTemplate, DateTime.Now);

            // Ejecuta este bucle mientras que existan un documento con el mismo código generado. En cada
            // iteración se sumara 1 a los ultimos 5 digitos del código para volver a evaluar la condición
            do
            {
                code = string.Format(Template, c.EntityType.Code, datePart, count.ToString("0000"));
                count++;
            } while (serviceService.ExistService(code));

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

        public bool SetEvaluatorMultiple(string Entity, string Class, string Mode, string Id, int Last, int New)
        {
            throw new NotImplementedException();
        }
    }
}