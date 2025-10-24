namespace AboxFormsSetup
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Runtime.InteropServices;
    using System.Security.AccessControl;    
    using System.Security.Principal;
    using System.Threading;
    using System.Windows.Forms;
    using System.Xml;
    using CommonSetup;
    using CommonSetup.Services;    

    using Microsoft.Web.Administration;
    using Microsoft.Win32;
    using Binding = Microsoft.Web.Administration.Binding;

    public partial class ConfigureIISForm : Form
    {
        /// <summary>
        /// Path del sitio web
        /// </summary>
        public static string WebSitePhysicalPath { get; set; }

        /// <summary>
        /// Obtiene el path de instalación
        /// </summary>
        private string InstallationPath
        {
            get { return ConfigurationSettings.GetValue("path"); }
        }

        /// <summary>
        /// Obtiene el nombre de la base de datos
        /// </summary>
        private string DataBaseName
        {
            get { return ConfigurationSettings.GetValue("bdName"); }            
        }

        /// <summary>
        /// Obtiene el path de instalación
        /// </summary>
        private string DataBaseUsername
        {
            get { return ConfigurationSettings.GetValue("dbUsername").TrimEnd(' '); }
        }

        /// <summary>
        /// Obtiene el path de instalación
        /// </summary>
        private string SqlServerInstanceName
        {
            get { return ConfigurationSettings.GetValue("sqlInstanceName"); }        
        }

        private const string DefaultSitePath = @"C:\inetpub\wwwroot";



        public ConfigureIISForm()
        {
            InitializeComponent();

            this.tbSiteName.Focus();           

            var version = GetIISVersion();

            if (string.IsNullOrEmpty(version))
            {
                MessageBox.Show("No se ha podido determinar la versión del IIS, deberá continuar la configuración siguiendo el manual de usuario. Disculpe las molestias", "Configuración IIS", MessageBoxButtons.OK, MessageBoxIcon.Error);

                NextStep(DialogResult.No);

                return;
            }

            if (version != "7")
            {
                MessageBox.Show("Este instalador es compatible con IIS7, para versiones anteriores continúe con la instalación siguiendo el manual de usuario de abox. Disculpe las molestias", "Configuración IIS", MessageBoxButtons.OK, MessageBoxIcon.Error);

                NextStep(DialogResult.No);

                return;
            }            
        }

        private string GetIISVersion()
        {
            RegistryKey iis = Registry.LocalMachine.OpenSubKey(@"Software\Microsoft\InetStp", false);

            if (iis == null)
            {
                MessageBox.Show("Instale IIS para poder configurar abox. Después vuelva a ejecutar el instalador.", "Configuración IIS", MessageBoxButtons.OK, MessageBoxIcon.Error);                
                
                return string.Empty;
            }

            var majorVersion = (int)iis.GetValue("MajorVersion", -1);            

            if (majorVersion != -1)
            {
                return majorVersion.ToString();
            }

            return string.Empty;
        }

        private void btnConfigureIIS_Click(object sender, EventArgs e)
        {
            this.btnConfigureIIS.Enabled = false;
            this.btnConfigureIIS.Text = "Configurando...";              
       
            if (string.IsNullOrEmpty(this.tbSiteName.Text))
            {
                MessageBox.Show("Debes indicar un nombre para el sitio web", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);                
                this.tbSiteName.Focus();
                RestoreConfigureIISButton();
                return;
            }

            int port;
            if (string.IsNullOrEmpty(this.tbPort.Text) || !int.TryParse(this.tbPort.Text, out port))
            {
                MessageBox.Show("Debes indicar un puerto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);                
                this.tbPort.Focus();
                RestoreConfigureIISButton();
                return;
            }

            if (string.IsNullOrEmpty(this.tbPhysicalPath.Text))
            {
                MessageBox.Show("Debes indicar una ruta para el sitio web", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.tbPhysicalPath.Focus();
                RestoreConfigureIISButton();
                return;
            }

            if (!Directory.Exists(this.tbPhysicalPath.Text))
            {
                MessageBox.Show("Indique una ruta válida para alojar el sitio web", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.tbPhysicalPath.Focus();
                RestoreConfigureIISButton();
                return;
            }

            if (string.IsNullOrEmpty(this.rtbBindings.Text))
            {
                MessageBox.Show("Debes indicar al menos un encabezado web", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.rtbBindings.Focus();
                RestoreConfigureIISButton();                
                return;
            }

            Logger.Write("Iniciando configuración del IIS", this.GetType().Name);

            var serverManager = new ServerManager();

            foreach (var bindingName in rtbBindings.Text.Split('\n'))
            {
                if (!IsBindingNameAvailable(serverManager, bindingName))
                {
                    MessageBox.Show(string.Format("Ya existe un enlace {0} en el IIS, por favor cambie el nombre.", bindingName), "Enlace ocupado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.rtbBindings.Focus();
                    RestoreConfigureIISButton();
                    return;
                }
            }

            this.lblSummary.Text = "Creando sitio web en el servidor IIS..."; 

            // Creamos sitio web
            Site mySite;

            var htdocsPath = Path.Combine(this.tbPhysicalPath.Text, "htdocs");

            try
            {
                mySite = serverManager.Sites.Add(this.tbSiteName.Text, htdocsPath, port);
                mySite.ServerAutoStart = true;              
                
            }
            catch(COMException ex)
            {
                MessageBox.Show(ex.Message, "El IIS ya tiene un sitio web con ese nombre", MessageBoxButtons.OK, MessageBoxIcon.Error);
                RestoreConfigureIISButton();
                return;
            }

            // Lo añadimos al pool de aplicaciones utilizando el .net Framework 4.0  
            try
            {
                serverManager.ApplicationPools.Add(this.tbSiteName.Text);

                // Amplimos el tiempo de inactividad antes de que se recicle el pool (por defecto son 20 min)
                serverManager.ApplicationPools[this.tbSiteName.Text].ProcessModel.IdleTimeout = new TimeSpan(12, 0, 0);
            }
            catch(COMException ex)
            {
                MessageBox.Show(ex.Message, "El pool de aplicaciones del IIS ya existe un sitio web con ese nombre", MessageBoxButtons.OK, MessageBoxIcon.Error);
                RestoreConfigureIISButton();
                return;
            }

            serverManager.ApplicationPools[this.tbSiteName.Text].ManagedRuntimeVersion = "v4.0";
            
            // Asociamos al sitio web el pool creado
            mySite.Applications[0].ApplicationPoolName = this.tbSiteName.Text;

            // Añadimos los bindings            
            int count = 1;
            foreach (var bindingName in rtbBindings.Text.Split('\n'))
            {
                Binding b = mySite.Bindings.CreateElement();
                b.SetAttributeValue("protocol", "http");
                b.SetAttributeValue("bindingInformation", string.Format(":{0}:{1}", port, bindingName));
                mySite.Bindings.Add(b);

                var siteLink = bindingName;
                if (port != 80)
                {
                    siteLink = string.Format("{0}:{1}", bindingName, port);
                }
                
                ConfigurationSettings.SetValue("LinkSite" + count, siteLink);

                count++;
            }

            var defaultBinding = mySite.Bindings[0];

            var bindingPort = 8001;

            while (!IsBindingPortAvailable(serverManager, bindingPort))
            {
                bindingPort++;
            }
            
            defaultBinding.SetAttributeValue("bindingInformation", string.Format(":{0}:", bindingPort));            

            serverManager.CommitChanges();

            ConfigurationSettings.SetValue("SitePath", this.tbPhysicalPath.Text);
            ConfigurationSettings.SetValue("LinkAbox", string.Format("http://localhost:{0}", bindingPort));
            
            Logger.Write("Sitio web creado con éxito");

            if (!MoveRequiredFiles() || !AssignPermissions() || !UpdateHibernateConfig())
            {
                CommonService.CheckDebugModeIsDisabled(Path.Combine(this.tbPhysicalPath.Text, "Web.config"));

                RestoreConfigureIISButton();

                NextStep(DialogResult.Retry);
                
                return;
            }
                        
            MessageBox.Show("Sitio web configurado correctamente", "Configuración del IIS finalizada", MessageBoxButtons.OK, MessageBoxIcon.Information);

            NextStep(DialogResult.OK);
        }

        /// <summary>
        /// Actualiza la cadena de conexión del fichero de configuración de hibernate
        /// </summary>
        private bool UpdateHibernateConfig()
        {
            Logger.Write("Configurando cadena de conexión a la base de datos en hibernate.cfg.xml");

            var hibernateConfigXmlPath = Path.Combine(WebSitePhysicalPath, @"htdocs\hibernate.cfg.xml");

            if (!File.Exists(hibernateConfigXmlPath))
            {
                MessageBox.Show(string.Format("No se encuentra el fichero {0}", hibernateConfigXmlPath), "No se ha podido configurar la cadena de conexión a la base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            var xmlDoc = new XmlDocument();

            xmlDoc.Load(hibernateConfigXmlPath);
                
            var namespaces = new XmlNamespaceManager(xmlDoc.NameTable);
            namespaces.AddNamespace("ns", "urn:nhibernate-configuration-2.2");

            var connectionStringNode = xmlDoc.SelectSingleNode("/ns:hibernate-configuration/ns:session-factory/ns:property[@name='connection.connection_string']", namespaces);

            if (connectionStringNode == null)
            {
                MessageBox.Show("No se ha podido configurar correctamente el fichero hibernate.cfg.xml", "Error en la configuración", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            connectionStringNode.InnerText = string.Format("Data Source={0};Initial Catalog={1};User={2};Password={2};Min Pool Size=2", SqlServerInstanceName, this.DataBaseName, this.DataBaseUsername);

            var defaultSchemaNode = xmlDoc.SelectSingleNode("/ns:hibernate-configuration/ns:session-factory/ns:property[@name='default_schema']", namespaces);

            if (defaultSchemaNode == null)
            {
                MessageBox.Show("No se ha podido configurar correctamente el fichero hibernate.cfg.xml", "Error en la configuración", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            defaultSchemaNode.InnerText = string.Format("{0}.dbo", this.DataBaseName);

            xmlDoc.Save(hibernateConfigXmlPath);

            Logger.Write("hibernate.cfg.xml configurado correctamente");

            return true;
        }

        /// <summary>
        /// Asigna los permisos necesarios a las carpetas
        /// </summary>
        private bool AssignPermissions()
        {
            Logger.Write("Asignando permisos a las carpetas del sitio web");

            var dataPath = Path.Combine(WebSitePhysicalPath, "Data");                        
            var htdocsPath = Path.Combine(WebSitePhysicalPath, "htdocs");
            var indexesPath = Path.Combine(htdocsPath, "Indexes");
            var themesPath = Path.Combine(htdocsPath, "Themes");

            var iisIusrs = new NTAccount("IIS_IUSRS");
            var iusr = new NTAccount("IUSR");

            // htdocs debe ser accesible por IIS_IUSRS e IUSR
            if (Directory.Exists(htdocsPath))
            {
                var htdocsAcl = Directory.GetAccessControl(htdocsPath);

                htdocsAcl.AddAccessRule(new FileSystemAccessRule(iisIusrs, FileSystemRights.Read, AccessControlType.Allow));
                htdocsAcl.AddAccessRule(new FileSystemAccessRule(iusr, FileSystemRights.Read, AccessControlType.Allow));

                Directory.SetAccessControl(htdocsPath, htdocsAcl);
            }
            
            // data debe ser accesible y escribible por IIS_IUSRS
            if (Directory.Exists(dataPath))
            {
                var dataAcl = Directory.GetAccessControl(dataPath);
                
                dataAcl.AddAccessRule(new FileSystemAccessRule(iisIusrs, FileSystemRights.Write, InheritanceFlags.ContainerInherit, PropagationFlags.InheritOnly, AccessControlType.Allow));
                dataAcl.AddAccessRule(new FileSystemAccessRule(iisIusrs, FileSystemRights.Read, InheritanceFlags.ContainerInherit, PropagationFlags.InheritOnly, AccessControlType.Allow));

                Directory.SetAccessControl(dataPath, dataAcl);                
            }

            // indexes debe ser escribible por IIS_IUSRS
            if (!Directory.Exists(indexesPath))
            {
                Directory.CreateDirectory(indexesPath);
            }
            var indexesAcl = Directory.GetAccessControl(indexesPath);

            indexesAcl.AddAccessRule(new FileSystemAccessRule(iisIusrs, FileSystemRights.Write, AccessControlType.Allow));
            indexesAcl.AddAccessRule(new FileSystemAccessRule(iisIusrs, FileSystemRights.Modify, AccessControlType.Allow));

            Directory.SetAccessControl(indexesPath, indexesAcl);

            // Themes debe ser accesible por IIS_IUSRS e IUSR
            if (!Directory.Exists(themesPath))
            {
                Directory.CreateDirectory(themesPath);
            }

            var themesAcl = Directory.GetAccessControl(themesPath);
            
            themesAcl.AddAccessRule(new FileSystemAccessRule(iisIusrs, FileSystemRights.Read, AccessControlType.Allow));
            themesAcl.AddAccessRule(new FileSystemAccessRule(iusr, FileSystemRights.Read, AccessControlType.Allow));

            Directory.SetAccessControl(themesPath, themesAcl);

            Logger.Write("Fin de la asignación de permisos a carpetas.");

            return true;
        }

        /// <summary>
        /// Mueve los archivos necesarios al sitio web creado
        /// </summary>
        private bool MoveRequiredFiles()
        {
            Logger.Write("Iniciando copiado y configuración de ficheros necesarios al directorio del sitio web.");

            this.lblSummary.Text = "Copiando ficheros necesarios al sitio web...";
            this.lblSummary.Refresh();

            var webSitePhysicalPathInfo = new DirectoryInfo(WebSitePhysicalPath);

            if (webSitePhysicalPathInfo.GetFileSystemInfos().Any())
            {
                var result = MessageBox.Show("El directorio seleccionado para el sitio web no esta vacío, si continúa se borrarán los ficheros existentes. Esta acción es irreversible.","Aviso", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

                if (result != DialogResult.OK)
                {
                    return false;
                }
            }

            // Creamos carpetas htdocs y data (las borramos si ya existían)
            var htdocsPath = Path.Combine(WebSitePhysicalPath, "htdocs");

            if (Directory.Exists(htdocsPath))
            {
                if (!SetupFileExtensions.DeleteFolder(htdocsPath)) return false;
            }

            Directory.CreateDirectory(htdocsPath);
            
            var dataPath = Path.Combine(WebSitePhysicalPath, "Data");
           
            if (Directory.Exists(dataPath))
            {
                if (!SetupFileExtensions.DeleteFolder(dataPath)) return false;
            }

            Directory.CreateDirectory(dataPath);

            ChangeDataPath();

            if (!string.IsNullOrEmpty(InstallationPath))
            {
                var directoryInstallation = new DirectoryInfo(InstallationPath);

                foreach (var subDirectory in directoryInstallation.GetDirectories())
                {
                    // No copiamos la carpeta que contiene los script de generación de la bd
                    if (subDirectory.Name == "Scripts") continue;

                    if (subDirectory.Name.ToLower() == "data")
                    {
                        if (!SetupFileExtensions.CopyFolder(subDirectory.FullName, dataPath))
                        {
                            return false;
                        }

                        continue;
                    }

                    if(!SetupFileExtensions.CopyFolder(subDirectory.FullName, Path.Combine(htdocsPath, subDirectory.Name)))
                    {
                        return false;
                    }
                }
                
                // Copiamos todos los archivos
                foreach (var file in Directory.GetFiles(InstallationPath))
                {
                    var fileName = Path.GetFileName(file);

                    // Menos los que sean únicamente del instalador
                    if (fileName != null 
                        && !fileName.StartsWith("AboxFormsSetup")
                        && !fileName.StartsWith("Sharp") 
                        && !fileName.Equals("Microsoft.Web.Administration.dll")
                        && !fileName.EndsWith(".tmp"))
                    {
                        var destFile = Path.Combine(htdocsPath, fileName);

                        if (File.Exists(destFile))
                        {
                            try
                            {
                                File.Delete(destFile);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(string.Format("No se puede borrar el fichero {0}:\n\n {1}", destFile, ex.Message), "Error al copiar ficheros", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return false;                               
                            }
                        }

                        File.Move(file, destFile);
                    }
                }
            }

            Logger.Write("Ficheros copiados con éxito.");

            return true;
        }

        /// <summary>
        /// Cambia la ruta de Data para que apunte un nivel por arriba de htdocs
        /// </summary>
        private void ChangeDataPath()
        {
            Logger.Write("Cambiando ruta de Data en el fichero appSettings.config");

            // TODO :: utilizar XPath (ver UpdateHibernateConfig())
            var appSettingsPath = Path.Combine(InstallationPath, @"Config\appSettings.config");

            if (!File.Exists(appSettingsPath)) return;            

            string appSettings;

            using(var streamReader = new StreamReader(appSettingsPath))
            {
                appSettings = streamReader.ReadToEnd().Replace("~/Data/", "~/../Data/");                
            }
            
            File.Delete(appSettingsPath);
            
            using (var streamWriter = new StreamWriter(appSettingsPath))
            {
                streamWriter.Write(appSettings);
                streamWriter.Flush();
            }

            Logger.Write("Ruta de Data modificada en el fichero appSettings.config");
        }

        


        private void RestoreConfigureIISButton()
        {
            this.btnConfigureIIS.Enabled = true;
            this.btnConfigureIIS.Text = "Crear sitio web";
            this.btnConfigureIIS.Refresh();
            this.lblSummary.Text = string.Empty;
        }

        /// <summary>
        /// Valida si el nombre del binding no esta ya ocupado
        /// </summary>
        /// <param name="serverManager"></param>
        /// <param name="bindingName"></param>
        /// <returns>True si esta libre, False en caso contrario</returns>
        private bool IsBindingNameAvailable(ServerManager serverManager, string bindingName)
        {
            foreach (var site in serverManager.Sites)
            {
                foreach (var binding in site.Bindings)
                {
                    if (binding.BindingInformation.Contains(bindingName))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Valida si el puerto no esta ya ocupado por otro sitio web
        /// </summary>
        /// <param name="serverManager"></param>
        /// <param name="port"></param>
        /// <returns></returns>
        private bool IsBindingPortAvailable(ServerManager serverManager, int port)
        {            
            return IsBindingNameAvailable(serverManager, string.Format("{0}:", port));            
        }


        private void btnPhysicalPath_Click(object sender, EventArgs e)
        {
            var thread = new Thread(new ThreadStart(ShowFolderBrowser));

            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            
            tbPhysicalPath.Text = WebSitePhysicalPath;
        }

        [STAThread]
        private void ShowFolderBrowser()
        {
            var folderBrowserDialog = new FolderBrowserDialog() { ShowNewFolderButton = true };

            var dialogResult = folderBrowserDialog.ShowDialog();

            if (dialogResult == DialogResult.OK)
            {
                WebSitePhysicalPath = folderBrowserDialog.SelectedPath;
            }
        }

        private void btnSkipStep1_Click(object sender, EventArgs e)
        {
            NextStep(DialogResult.OK);
        }

        private void NextStep(DialogResult dialogResult)
        {
            this.DialogResult = dialogResult;

            if (DialogResult.Retry == dialogResult)
            {
                RestoreConfigureIISButton();
            }
            else
            {
                this.Close();
            }
        }

        private void SetDefaultSitePath(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.tbPhysicalPath.Text) && !string.IsNullOrEmpty(this.tbSiteName.Text))
            {
                var defaultPath = Path.Combine(DefaultSitePath, this.tbSiteName.Text);

                if (!Directory.Exists(defaultPath))
                {
                    try
                    {
                        Directory.CreateDirectory(defaultPath);

                        this.tbPhysicalPath.Text = defaultPath;

                        WebSitePhysicalPath = this.tbPhysicalPath.Text;
                    }
                    catch(IOException)
                    {
                        
                    }
                }                
            }
        }
    }
}
