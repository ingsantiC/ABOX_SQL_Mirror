namespace Adapting.Network.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Data;
    using Core.Application;

    public class ConfigurationService : IConfigurationService
    {
        private const string CacheKeyFormat = "{0}.{1}";

        private Dictionary<string, ConfigurationEntry> ConfigurationCache
        {
            get
            {
                return (from e in ConfigurationRepository.FindBySpec(null)
                        select e)
                    .ToDictionary(e => string.Format(CacheKeyFormat, e.Section.ToLowerInvariant(), e.Keyword.ToLowerInvariant()), e => e);
            }
        }
        
        public ConfigurationService(IRepository<ConfigurationEntry> configurationRepository)
        {
            this.ConfigurationRepository = configurationRepository;
        }

        private IRepository<ConfigurationEntry> ConfigurationRepository { get; set; }

        public ConfigurationEntry GetConfigurationEntry(string section, string key)
        {
            // Se pasa a minúsculas porque hay claves en la BD que no coinciden exactamente
            var cacheKey = string.Format(CacheKeyFormat, section.ToLowerInvariant(), key.ToLowerInvariant());

            if (!ConfigurationCache.ContainsKey(cacheKey))
            {
                throw new KeyNotFoundException(string.Format("No se encuentra la clave {0}:{1} en la configuración. Revise la instalación.", section, key));                
            }
            
            return this.ConfigurationCache[cacheKey];
        }

        public ConfigurationEntry SaveConfigurationEntry(ConfigurationEntry configurationEntry)
        {
            var result = this.ConfigurationRepository.SaveOrUpdate(configurationEntry);

            return result;
        }

        public ConfigurationEntry UpdateConfigurationEntry(ConfigurationEntry configurationEntry)
        {
            var result = this.ConfigurationRepository.SaveOrUpdate(configurationEntry);

            return result;
        }

        public IQueryable<ConfigurationEntry> FindAllConfigurationEntries()
        {
            return this.ConfigurationRepository.FindAll();
        }

        public IQueryable<ConfigurationEntry> GetAdminConfigurationEntries()
        {
            return (from entry in this.FindAllConfigurationEntries()
                    where entry.Admin
                    select entry);
        }

        public IQueryable<ConfigurationEntry> GetPartnerConfigurationEntries()
        {
            return (from entry in this.FindAllConfigurationEntries()
                    where entry.Partner
                    select entry);
        }

        public void Initialize()
        {
            throw new System.NotImplementedException();
        }

        public bool GetBoolValue(string section, string key)
        {
            var entry = this.GetConfigurationEntry(section, key);

            return entry.GetValueAsBool();
        }

        public int GetIntValue(string section, string key)
        {
            var entry = this.GetConfigurationEntry(section, key);

            return entry.GetValueAsInt();
        }

        public string GetStringValue(string section, string key)
        {
            var entry = this.GetConfigurationEntry(section, key);

            return entry.GetValueAsString();
        }

        public DateTime GetDateTimeValue(string section, string key)
        {
            var entry = this.GetConfigurationEntry(section, key);

            return entry.GetValueAsDateTime();
        }

        public void SetValue(string section, string key, object value)
        {
            var entry = this.GetConfigurationEntry(section, key);

            entry.Value = value.ToString();

            UpdateConfigurationEntry(entry);
        }
    }
}