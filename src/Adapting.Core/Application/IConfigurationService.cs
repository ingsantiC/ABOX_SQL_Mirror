namespace Adapting.Core.Application
{
    using System;
    using System.Linq;
    using Adapting.Common.Interfaces;

    public interface IConfigurationService : IService
    {
        ConfigurationEntry GetConfigurationEntry(string section, string key);
        ConfigurationEntry SaveConfigurationEntry(ConfigurationEntry configurationEntry);
        ConfigurationEntry UpdateConfigurationEntry(ConfigurationEntry configurationEntry);

        /// <summary>
        /// Obtiene todas las entradas de configuración del específicas del Administrador
        /// </summary>
        /// <returns></returns>
        IQueryable<ConfigurationEntry> GetAdminConfigurationEntries();

        /// <summary>
        /// Obtiene todas las entradas de configuración del específicas del Partner
        /// </summary>
        /// <returns></returns>
        IQueryable<ConfigurationEntry> GetPartnerConfigurationEntries();

        IQueryable<ConfigurationEntry> FindAllConfigurationEntries();

        // Typed getters
        bool GetBoolValue(string section, string key);
        int GetIntValue(string section, string key);
        string GetStringValue(string section, string key);
        DateTime GetDateTimeValue(string section, string key);

        // General setter
        void SetValue(string section, string key, object value);
    }
}