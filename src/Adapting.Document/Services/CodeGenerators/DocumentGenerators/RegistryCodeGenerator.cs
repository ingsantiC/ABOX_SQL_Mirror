namespace Adapting.Document.Services.CodeGenerators.DocumentGenerators
{
    using System;
    using System.Collections.Generic;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Context;
    using Core.Application;
    using Domain;
    using Microsoft.Practices.ServiceLocation;

    [CodeGenerator(typeof(Document), Name = "RegistryCodeGenerator", Description = "IN/OUT.AAAA.NNNNN (donde A=año, N=número incremental), el registro normal seguirá el formato AA.MM.XXXXX (donde A=año, X=número aleatorio")]
    public class RegistryCodeGenerator : ICodeGenerator
    {
        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        public string Generate(ICodeGenerationContext contextGenerator, bool commit)
        {
            var context = contextGenerator as DocumentCodeGenerationContext;

            if (context == null)
            {
                throw new ArgumentNullException("context");
            }
            
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            if (context.Mode == DocumentRegistryMode.Normal)
            {
                const string template = "{0:yy.MM.}";

                string randomPart;

                var datePart = String.Format(template, DateTime.Now);

                do
                {
                    // Número aleatorio
                    var seed = unchecked((int)DateTime.Now.Ticks);
                    var random = new Random(seed);

                    randomPart = random.Next(99999).ToString("00000");

                } while (documentService.ExistDocument(datePart + randomPart));


                var normalCode = datePart + randomPart;

                if (commit)
                {                    
                    documentService.UpdateDocumentCodeInConfig(normalCode);
                }

                return normalCode;
            }          


            //******* Generación del código para Registro de E/S **********//
            var configurationService = ServiceLocator.Current.GetInstance<IConfigurationService>();

            var keyword = string.Format("LastSequentialCodeFor{0}", context.Mode);

            // Obtenemos último código
            ConfigurationEntry lastCodeEntry;
            try
            {
                lastCodeEntry = configurationService.GetConfigurationEntry("Document", keyword);
            }
            catch (KeyNotFoundException)
            {
                lastCodeEntry = null;
            }            

            if (lastCodeEntry == null)
            {            
                // Si es el primero
                lastCodeEntry = new ConfigurationEntry
                {
                    Admin = false,
                    Partner = false,
                    Format = "String",
                    Keyword = keyword,
                    Section = "document",
                    Value = GetRegistryCodeFormat(1, context.Mode)
                };

                if (commit)
                {
                    configurationService.UpdateConfigurationEntry(lastCodeEntry);
                }
                                
                return lastCodeEntry.Value;
            }

            // Obtenemos el último código de BD
            var lastCode = lastCodeEntry.GetValueAsString();
            
            string nextCode;

            if (string.IsNullOrEmpty(lastCode))
            {
                nextCode = GetRegistryCodeFormat(1, context.Mode);
            }
            else
            {
                var lastCodeSplit = lastCode.Split('.');

                if (lastCodeSplit.Length != 3) // modo, año y número incremental
                {
                    throw new InvalidContentCodeGenerationException("No es posible generar el siguiente código debido al formato incorrecto del código anterior"); 
                }

                var lastYear = lastCodeSplit[1];

                // Si el año ha cambiado, reiniciamos el contador
                if (lastYear != DateTime.Now.Year.ToString())
                {
                    nextCode = GetRegistryCodeFormat(1, context.Mode);
                }
                else
                {
                    // Aumentamos el contador
                    var incrementalNumber = lastCodeSplit[2];

                    int incrementalNumberInt;

                    if (!int.TryParse(incrementalNumber, out incrementalNumberInt))
                    {
                        throw new InvalidContentCodeGenerationException("No es posible generar el siguiente código debido al formato incorrecto del código anterior"); 
                    }

                    nextCode = GetRegistryCodeFormat(incrementalNumberInt + 1, context.Mode);
                }
            }

            if (commit)
            {
                lastCodeEntry.Value = nextCode;

                configurationService.UpdateConfigurationEntry(lastCodeEntry);
            }

            return nextCode;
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

        private string GetRegistryCodeFormat(int incrementalNumber, DocumentRegistryMode? mode)
        {
            string upperMode = null;

            if (mode != null)
            {
                upperMode = mode.ToString().ToUpper();
            }

            return string.Format("{0}.{1}.{2}", upperMode, DateTime.Now.Year, incrementalNumber.ToString("00000"));
        }
    }
}
