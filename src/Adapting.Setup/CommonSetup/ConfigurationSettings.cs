namespace CommonSetup
{
    using System.Collections.Generic;
    using System.Linq;

    public static class ConfigurationSettings
    {
        /// <summary>
        /// Contiene todos los parámetros de configuración de la instalación/actualización
        /// </summary>
        private static IList<InstallArg> InstallArgs;
       
        /// <summary>
        /// Obtiene el valor de la entrada de configuración indicada
        /// </summary>
        public static string GetValue(string configurationEntryName)
        {
            if (InstallArgs == null) return string.Empty;

            var entry = InstallArgs.Where(x => x.Name == configurationEntryName.ToLower()).FirstOrDefault();

            return entry == null ? string.Empty : entry.Value.TrimEnd(' ');           
        }

        public static void SetValue(string configurationEntryName, string configurationEntryValue)
        {            
            if (InstallArgs == null)
            {
                InstallArgs = new List<InstallArg>();
            }
            
            var arg = InstallArgs.Where(x => x.Name == configurationEntryName.ToLower()).SingleOrDefault();
            if (arg != null)
            {
                // Si ya existía la actualizo
                arg.Value = configurationEntryValue;
            }
            else
            {
                var installArg = new InstallArg(configurationEntryName.ToLower(), configurationEntryValue);
                InstallArgs.Add(installArg);
            }            
        }
    }
}
