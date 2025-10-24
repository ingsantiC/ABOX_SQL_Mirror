namespace Adapting.Document.Services
{
    using System;
    using System.Collections.Generic;
    using Common.Data;
    using Common.Exceptions;
    using Core.Application;
    using Domain;

    public class RegistryService : IRegistryService
    {
        public IRepository<ConfigurationEntry> ConfigurationEntryRepository { get; set; }
        public IConfigurationService ConfigurationService;

        public void Initialize()
        {
            
        }

        public RegistryService(IRepository<ConfigurationEntry> configurationEntryRepository)
        {
            this.ConfigurationEntryRepository = configurationEntryRepository;
        }

        public string GetRegistryCode(DocumentRegistryMode? mode, bool commit)
        {            
            var keyword = string.Format("LastSequentialCodeFor{0}", mode);

            // Obtenemos último código
            ConfigurationEntry lastCodeEntry;
            try
            {
                lastCodeEntry = ConfigurationService.GetConfigurationEntry("Document", keyword);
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
                    Value = GetRegistryCodeFormat(1, mode)
                };

                if (commit)
                {
                    ConfigurationService.UpdateConfigurationEntry(lastCodeEntry);
                }

                return lastCodeEntry.Value;
            }

            // Obtenemos el último código de BD
            var lastCode = lastCodeEntry.GetValueAsString();

            string nextCode;

            if (string.IsNullOrEmpty(lastCode))
            {
                nextCode = GetRegistryCodeFormat(1, mode);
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
                    nextCode = GetRegistryCodeFormat(1, mode);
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

                    nextCode = GetRegistryCodeFormat(incrementalNumberInt + 1, mode);
                }
            }

            if (commit)
            {
                lastCodeEntry.Value = nextCode;

                ConfigurationService.UpdateConfigurationEntry(lastCodeEntry);
            }
            
            return nextCode;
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
