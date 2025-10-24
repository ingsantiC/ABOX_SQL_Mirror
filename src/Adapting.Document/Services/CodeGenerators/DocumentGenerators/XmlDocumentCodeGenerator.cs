namespace Adapting.Document.Services.CodeGenerators.DocumentGenerators
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Xml;
    using System.Xml.Serialization;
    using Common.Attributes;
    using Common.Exceptions;
    using Common.Interfaces;
    using Context;
    using Core.Application;
    using Core.Contents;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using XmlSerialization;
    using File = System.IO.File;

    [CodeGenerator(typeof(Document), Name = "XmlCodeGenerator", Description = "Generación de código a partir de un xml de configuración")]
    public class XmlDocumentCodeGenerator : ICodeGenerator
    {
        private IConfigurationService configurationService;

        public IConfigurationService ConfigurationService
        {
            get
            {
                if (configurationService == null)
                {
                    return ServiceLocator.Current.GetInstance<IConfigurationService>();
                }
                
                return configurationService;                
            }
        }

        /// <summary>
        /// Contiene las entradas de configuración a actualizar al hacer el commit
        /// </summary>
        private IList<ConfigurationEntry> ConfigurationEntriesToUpdate;

        private string LastSequentialNumber = string.Empty;

        public string Generate(ICodeGenerationContext context, bool commit)
        {
            var generationContext = context as DocumentCodeGenerationContext;

            if (generationContext == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            ConfigurationEntriesToUpdate = new List<ConfigurationEntry>();

            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();

            var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

            var documentRepository = repositoryService.GetRepository(DocumentModule.DocumentRepository);

            var xmlCodeGeneratorPath = Path.Combine(documentRepository.RootPath, "DocumentCodeConfiguration.xml");

            if (!File.Exists(xmlCodeGeneratorPath))
            {
                throw new ResourceNotFoundException("No se encuentra el xml de configuración del generador de códigos de documentos.");
            }

            XmlCodeGeneratorConfiguration config;

            using (var stream = new FileStream(xmlCodeGeneratorPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                var serializer = new XmlSerializer(typeof(XmlCodeGeneratorConfiguration));
                var reader = XmlReader.Create(stream);

                config = serializer.Deserialize(reader) as XmlCodeGeneratorConfiguration;
            }

            if (config == null)
            {
                throw new NullReferenceException("No se ha podido interpretar el xml de configuración del generador de códigos de documentos.");
            }

            var code = GetCode(generationContext, config, commit);

            // Comprobamos que el código no exista ya
            var validCode = CheckValidCode(code, documentService);

            if (commit)
            {
                foreach (var configurationEntry in ConfigurationEntriesToUpdate)
                {
                    this.ConfigurationService.UpdateConfigurationEntry(configurationEntry);
                }

                documentService.UpdateDocumentCodeInConfig(validCode);
            }

            return validCode;
        }

        /// <summary>
        /// Valida que el código no exista en BD
        /// </summary>   
        private string CheckValidCode(string code, IDocumentService documentService)
        {
            if (!string.IsNullOrEmpty(LastSequentialNumber))
            {
                // En caso de existir una regla de tipo secuencial, y el código ya exista, vamos incrementando
                var attempts = 0;
                var originalNumber = LastSequentialNumber;
                if(code.Contains(originalNumber))
                {
                    while (documentService.ExistDocument(code) && attempts < 5)
                    {
                        int nextNumber;
                        if (int.TryParse(LastSequentialNumber, out nextNumber))
                        {
                            nextNumber += 1;

                            var format = string.Empty;
                            for (int i = 0; i < LastSequentialNumber.Length; i++)
                            {
                                format += "0";
                            }

                            var nextNumberString = nextNumber.ToString(format);

                            LastSequentialNumber = nextNumberString;

                            code = code.Replace(originalNumber, nextNumberString);

                            originalNumber = nextNumberString;
                        }

                        attempts += 1;
                    }
                }
            }
            
            // Si todavía continúa existiendo añadimos un random
            if (documentService.ExistDocument(code))
            {
                var seed = unchecked((int)DateTime.Now.Ticks);
                var random = new Random(seed);

                code = code + "_" + random.Next(9999).ToString("0000");
            }   
                        
            return code;
        }

        private string GetCode(DocumentCodeGenerationContext context, XmlCodeGeneratorConfiguration config, bool commit)
        {
            var code = string.Empty;

            foreach (var rule in config.Rules)
            {
                var partCode = string.Empty;

                RuleType ruleType;

                if (!Enum.TryParse(rule.Name, true, out ruleType)) continue;

                switch (ruleType)
                {
                    case RuleType.Constant:
                        partCode = rule.Value;
                        break;
                    case RuleType.DateTime:
                        partCode = DateTime.Now.ToString(rule.Value);
                        break;
                    case RuleType.DocumentType:
                        partCode = ApplyDocumentTypeRule(rule, context.DocumentType);
                        break;
                    case RuleType.IncrementalNumber:
                        partCode = ApplySequentialNumberRule(rule, context.DocumentType, commit);

                        LastSequentialNumber = partCode;

                        break;
                    case RuleType.Mode:
                        if (context.Mode != null)
                        {
                            partCode = ApplyModeRule(rule, context.Mode.Value);
                        }
                        break;
                }

                code += partCode;
            }
            return code;
        }

        public string Generate(ICodeGenerationContext context)
        {
            return Generate(context, false);
        }

        private string ApplyModeRule(XmlCodeGeneratorRule rule, DocumentRegistryMode mode)
        {
            switch (mode)
            {
                case DocumentRegistryMode.In:
                    return rule.InputMode;

                case DocumentRegistryMode.Out:
                    return rule.OutputMode;

                default:
                    return rule.NormalMode;
            }
        }

        private string ApplySequentialNumberRule(XmlCodeGeneratorRule rule, DocumentType documentType, bool commit)
        {
            foreach (var docType in rule.DocumentTypes)
            {                
                if ((!string.IsNullOrEmpty(docType.Code) && docType.Code == documentType.Code) || string.IsNullOrEmpty(docType.Code))
                {
                    int nextCode;

                    var key = DocumentType.RootCode;

                    if (!string.IsNullOrEmpty(docType.Code))
                    {
                        key = docType.Code;
                    }

                    var keyword = string.Format("LastSequentialCodeFor{0}", key);
                  
                    // Obtenemos último código
                    ConfigurationEntry lastCode;
                    try
                    {
                        lastCode = ConfigurationService.GetConfigurationEntry("Document", keyword);
                    }
                    catch(KeyNotFoundException)
                    {
                        lastCode = null;
                    }

                    if (lastCode == null)
                    {
                        int.TryParse(docType.InitialNumber, out nextCode);

                        var configurationEntry = new ConfigurationEntry
                        {
                            Admin = false,
                            Partner = false,
                            Format = "String",
                            Keyword = keyword,
                            Section = "document",
                            Value = nextCode.ToString()
                        };

                        ConfigurationEntriesToUpdate.Add(configurationEntry);                        

                        string format = FormatNumber(docType);

                        return nextCode.ToString(format);
                    }
                    
                    var lastIntCode = lastCode.GetValueAsInt();

                    if (lastIntCode == 0)
                    {
                        int.TryParse(docType.InitialNumber, out nextCode);
                    }
                    else
                    {
                        nextCode = lastIntCode + 1;
                    }                    
                    
                    if (commit)
                    {
                        lastCode.Value = nextCode.ToString();

                        ConfigurationEntriesToUpdate.Add(lastCode);
                    }

                    return nextCode.ToString(FormatNumber(docType));
                }
            }

            return string.Empty;
        }

        private string FormatNumber(DocumentTypeNode docType)
        {
            string format = string.Empty;

            int numberOfDigits;
            if (int.TryParse(docType.NumberOfDigits, out numberOfDigits))
            {
                for(int i = 0; i < numberOfDigits; i++)
                {
                    format += "0";
                }
            }
            return format;
        }

        private string ApplyDocumentTypeRule(XmlCodeGeneratorRule rule, DocumentType documentType)
        {
            foreach (var docType in rule.DocumentTypes)
            {
                if (docType.Code == documentType.Code)
                {
                    return docType.Value;
                }

                // Caso genérico para todos los tipos
                if (docType.Code == null)
                {                    
                    return docType.Value;
                }
            }

            return string.Empty;
        }

        public bool IsEditable()
        {
            return false;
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


    internal enum RuleType
    {
        IncrementalNumber,
        DocumentType,
        Constant,
        DateTime,
        Mode
    }
}
