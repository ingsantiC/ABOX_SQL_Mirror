namespace AboxFormsUpdater
{
    using System.IO;
    using System.Windows.Forms;
    using System.Xml;
    using CommonSetup;
    using CommonSetup.Services;    
    using Forms;

    /// <summary>
    /// Clase encargada de llamar a los diferentes formularios de la actualización
    /// </summary>
    public class AboxUpdater
    {
        /// <summary>
        /// Obtiene el path de instalación
        /// </summary>
        private static string UpdaterPath
        {
            get { return ConfigurationSettings.GetValue(UpdaterArguments.UpdaterPath.ToString()); }
        }

        /// <summary>
        /// Xml para guardar info de la instalación (saber en que punto se ha quedado la actualización si ha fallado)     
        /// </summary>
        private static string UpdateInfoXmlPath
        {
            get { return Path.Combine(Path.GetTempPath(), "updateInfo.xml"); }
        }

        /// <summary>
        /// Método principal de la instalación
        /// </summary>
        public static bool Main()
        {
            var dialogResult = MessageBox.Show("Antes de realizar una actualización se debe realizar un backup del proyecto a actualizar. \n\nPara información sobre como realizar una copia de seguridad consulte http://manuals.adapting.net/installation/ \n\nRecuerde que si ha modificado ficheros debe tener una copia de los mismos con la extensión .custom (View.custom.aspx)\n\nSi ya la ha realizado pulse Aceptar para continuar con la actualización.", "Copia de seguridad", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (dialogResult != DialogResult.OK)
            {
                return false;
            }

            if (!File.Exists(Path.Combine(Path.GetTempPath(), "updateInfo.xml")))
            {
                File.Copy(Path.Combine(UpdaterPath, "updateInfo.xml"), Path.Combine(Path.GetTempPath(), "updateInfo.xml"));
            }

            var updateInfoXml = new XmlDocument();

            updateInfoXml.Load(UpdateInfoXmlPath);
            
            // Pedimos ruta donde se encuentra la instalación/proyecto a actualizar
            var aboxPathForm = new AboxPathForm();            

            aboxPathForm.ShowDialog();

            if (DialogResult.OK != aboxPathForm.DialogResult)
            {
                aboxPathForm.Close();
                return false;
            }

            Logger.Write("*******************************************");
            Logger.Write("********* Iniciando actualización *********");

            UpdaterService.CheckDebugModeIsDisabled();

            // Ficheros a copiar / actualizar
            if (ConfigurationSettings.GetValue(UpdaterArguments.UpdateFiles.ToString()) != "false"
                && GetUpdateInfoXmlValue(updateInfoXml, "contents-copied") == "false")
            {
                if (!UpdaterService.UpdateFiles("aboxFilesUpdater.xml"))
                {
                    return false;
                }

                SetUpdateInfoXmlValue(updateInfoXml, "contents-copied", "true");
            }

            // Copiamos dlls
            if (ConfigurationSettings.GetValue(UpdaterArguments.UpdateDlls.ToString()) != "false"
                && GetUpdateInfoXmlValue(updateInfoXml, "dlls-copied") == "false")
            {
                if (!UpdaterService.UpdateDlls())
                {
                    return false;
                }

                SetUpdateInfoXmlValue(updateInfoXml, "dlls-copied", "true");
            }

            // Actualizamos Base de Datos
            if (ConfigurationSettings.GetValue(UpdaterArguments.UpdateDb.ToString()) != "false"
                && GetUpdateInfoXmlValue(updateInfoXml, "database-updated") == "false")
            {
                if (!UpdateDataBase())
                {
                    return false;
                }

                SetUpdateInfoXmlValue(updateInfoXml, "database-updated", "true");
            }

            aboxPathForm.Close();

            return true;
        }

        private static void SetUpdateInfoXmlValue(XmlDocument updateInfoXml, string nodeName, string nodeValue)
        {
            var updateInfoRootNode = updateInfoXml.DocumentElement;

            if (updateInfoRootNode != null)
            {
                foreach (XmlNode node in updateInfoRootNode.ChildNodes)
                {
                    if (node.Name == nodeName)
                    {
                        node.InnerText = nodeValue;
                        break;
                    }
                }
                updateInfoXml.Save(UpdateInfoXmlPath);
            }
        }

        private static string GetUpdateInfoXmlValue(XmlDocument updateInfoXml, string nodeName)
        {
            var updateInfoRootNode = updateInfoXml.DocumentElement;

            if (updateInfoRootNode != null)
            {
                foreach (XmlNode node in updateInfoRootNode.ChildNodes)
                {
                    if (node.Name == nodeName)
                    {
                        return node.InnerText;                        
                    }
                }                
            }

            return string.Empty;
        }

        private static bool UpdateDataBase()
        {
            var userDb = ConfigurationSettings.GetValue(UpdaterArguments.UserDb.ToString());
            var passwordDb = ConfigurationSettings.GetValue(UpdaterArguments.PasswordDb.ToString());

            if (!UpdaterService.ExecuteUserScript("beforeUpdateModifications.sql")) return false;

            if (!UpdaterService.ExecuteScriptUtils(userDb, passwordDb)) return false;

            if (!UpdaterService.ExecuteScriptUpdater(userDb, passwordDb)) return false;

            if (!UpdaterService.ExecuteUserScript("afterUpdateModifications.sql")) return false;

            Logger.Write("Base de datos actualizada sin errores.");

            return true;
        }       
    }

    /// <summary>
    /// Enumerable de los argumentos que se utilizarán entre los diferentes formularios de la actualización
    /// </summary>
    public enum UpdaterArguments
    {
        UpdaterPath, // Ruta donde el actualizador dejará los archivos necesarios para la actualización
        AboxPath, // Ruta donde está el sitio web físico de abox
        UpdaterType,
        UserDb, // Usuarios sys_admin de la base de datos
        PasswordDb, //  Contraseña del sys_admin de la base de datos
        UpdateFiles,
        UpdateDlls,
        UpdateDb,
        DataBaseName // Nombre de la base de datos del abox a actualizar
    }
}
