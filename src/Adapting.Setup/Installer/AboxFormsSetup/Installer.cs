namespace AboxFormsSetup
{
    using System;
    using System.ComponentModel;
    using System.Configuration.Install;
    using System.IO;    
    using CommonSetup;

    [RunInstaller(true)]
    public partial class Installer : System.Configuration.Install.Installer
    {
        //private static log4net.ILog log = log4net.LogManager.GetLogger(typeof(ConfigureSQLServerForm));

        public Installer()
        {
            InitializeComponent();

            // FIXME :: no funciona log4net, falla al ejecutar la instalación...
            //var log4netConfig = typeof(Installer).Assembly.GetManifestResourceStream("AboxFormsSetup.log4net-config.xml");

            //log4net.Config.XmlConfigurator.Configure(log4netConfig);

            //log.Info("Iniciando instalación de Abox");

            //Logger.Write("*******************************************");
            //Logger.Write("Iniciando instalación", this.GetType().Name);

            //System.Diagnostics.Debugger.Break();));)
            
            this.BeforeInstall += new InstallEventHandler(BeforeInstallEvent);

            this.AfterInstall += new InstallEventHandler(AfterInstallEvent);             
        }

        private void BeforeInstallEvent(object sender, InstallEventArgs e)
        {
            // Borramos ficheros temporales que deja el instalador de windows cuando una instalación se aborta
            foreach (var file in Directory.GetFiles(this.Context.Parameters["path"]))
            {
                try
                {
                    if (file.EndsWith(".tmp"))
                    {
                        File.Delete(file);
                    }
                }
                catch (IOException)
                {

                }
                catch (UnauthorizedAccessException)
                {
                    
                }
            }
        }

        private void AfterInstallEvent(object sender, InstallEventArgs e)
        {
           
            if (this.Context.Parameters.ContainsKey("path"))
            {
                var path = this.Context.Parameters["path"];

                ConfigurationSettings.SetValue("path", path);

                Logger.Write("Path de instalación: " + path);
            }

            var isSuccess = AboxSetup.Main();
           
            if (!isSuccess)
            {
                Logger.Write("Abortando instalación...");                

                throw new InstallException("No se ha podido instalar abox");
            }               
        }        
    }
}
