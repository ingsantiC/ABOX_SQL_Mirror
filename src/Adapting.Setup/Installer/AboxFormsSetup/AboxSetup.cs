namespace AboxFormsSetup
{
    using System;    
    using System.IO;    
    using System.Windows.Forms;
    using CommonSetup;

    /// <summary>
    /// Clase encargada de llamar a los diferentes formularios de la instalación
    /// </summary>
    public static class AboxSetup
    {
        /// <summary>
        /// Método principal de la instalación
        /// </summary>
        /// <returns>true si no ha habido ningún error durante la instalación</returns>
        public static bool Main()
        {
            Logger.Write("*******************************************");
            Logger.Write("********* Iniciando instalación ***********");

            // Configuración de la Base de Datos
            var sqlServerForm = new ConfigureSQLServerForm();

            sqlServerForm.ShowDialog();

            if (DialogResult.OK != sqlServerForm.DialogResult)
            {
                return false;
            }

            // Carga de datos de ejemplo
            var loadExampleDataForm = new LoadExampleDataForm();

            loadExampleDataForm.ShowDialog();

            if (DialogResult.OK != loadExampleDataForm.DialogResult)
            {
                return false;
            }

            // Configuración del IIS
            var iisForm = new ConfigureIISForm();

            iisForm.ShowDialog();

            if (DialogResult.OK != iisForm.DialogResult)
            {
                return false;
            }

            // Selección de los temas
            var themesForm = new ThemesForm();

            themesForm.ShowDialog();

            if (DialogResult.OK != themesForm.DialogResult)
            {
                return false;
            }

            // Fin de la instalación
            var summaryForm = new SummaryForm();

            summaryForm.ShowDialog();

            // Borramos ficheros de la instalación
            // DeleteInstallationFiles(); // se debe utilizar "desinstalar.exe"

            Logger.Write("*******************************************");
            Logger.Write("********* Fin de la instalación ***********");

            return true;
        }

        internal static void DeleteInstallationFiles()
        {
            Logger.Write("Borrando ficheros de la instalación...");

            var installationPathValue = ConfigurationSettings.GetValue("path");                   

            // Borramos subcarpetas
            foreach (var directory in Directory.GetDirectories(installationPathValue))
            {
                try
                {
                    Directory.Delete(directory, true);
                }
                catch (IOException)
                {

                }
            }

            // Borramos ficheros
            foreach (var file in Directory.GetFiles(installationPathValue))
            {
                try
                {
                    if (Path.GetFileName(file) != "AboxUninstall.exe")
                    {
                        File.Delete(file);
                    }
                }
                catch (IOException)
                {

                }
                catch (UnauthorizedAccessException)
                {
                    // .exe esta en ejecución y no se puede borrar...

                }
            }

            Logger.Write("Ficheros de la instalación borrados");
        }
    }
}
