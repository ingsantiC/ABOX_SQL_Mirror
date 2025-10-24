using System.Configuration;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System;

namespace Adapting.Core.Web.Util
{
    public static class FileUtils
    {
        /// <summary>
        /// Carga el archivo inicial de configuración.
        /// </summary>
        /// <returns>Un objeto diccionario con los datos de archivo.</returns>
        public static Dictionary<string, string> LoadPrintConfig(string printSettinsFileName="")
        {
            var initialConfig = new Dictionary<string, string>();
            var path = GetPrintConfigPath(printSettinsFileName);
            foreach (string line in File.ReadAllLines(path))
            {
                if ((!string.IsNullOrEmpty(line)) &&
                    (!line.StartsWith("#")) &&
                    (!line.StartsWith("!")) &&
                    (line.Contains('='.ToString())))
                {
                    int index = line.IndexOf('=');
                    string key = line.Substring(0, index).Trim();
                    string value = line.Substring(index + 1).Trim();
                    initialConfig.Add(key, value);
                }
            }

            return initialConfig;
        }

        private static string GetPrintConfigPath(string printSettinsFileName)
        {
            const string printConfig = "printConfig";

            string fileName = "printSettins.properties";

            if(!string.IsNullOrEmpty(printSettinsFileName))
            {
                fileName = string.Format("{0}.properties", printSettinsFileName);
            }

            var appSettings = ConfigurationManager.AppSettings;
            if (!appSettings.HasKeys())
            {
                throw new ConfigurationErrorsException("No existen entradas de configuración");
            }

            string[] dataPathValues = appSettings.GetValues(printConfig);

            if (dataPathValues == null)
            {
                throw new ConfigurationErrorsException(string.Format("No existe una entrada de configuración en appSettings.config para la clave \"{0}\"", printConfig));
            }

            var pathWithFileName = string.Empty;

            if (dataPathValues.Count() == 1)
            {
                var customSetting = dataPathValues[0];
                if (customSetting == null)
                {
                    throw new ConfigurationErrorsException(string.Format("No existe una entrada de configuración en appSettings.config para la clave {0}", printConfig));
                }

                var dataFolderPath = customSetting.Replace("~", AppDomain.CurrentDomain.BaseDirectory.Substring(0, AppDomain.CurrentDomain.BaseDirectory.Count() - 1));
                pathWithFileName = string.Concat(dataFolderPath, fileName);
            }

            if (!File.Exists(pathWithFileName))
            {
                throw new FileNotFoundException("El fichero de configuración no existe en Config", fileName);
            }

            return pathWithFileName;
        }
    }
}
