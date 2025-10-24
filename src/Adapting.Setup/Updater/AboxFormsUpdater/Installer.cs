namespace AboxFormsUpdater
{
    using System;
    using System.ComponentModel;
    using System.Configuration.Install;
    using System.IO;
    using CommonSetup;
    using Forms;

    [RunInstaller(true)]
    public partial class Installer : System.Configuration.Install.Installer
    {
        public Installer()
        {
            InitializeComponent();

            this.BeforeInstall += new InstallEventHandler(BeforeInstallEvent);

            this.AfterInstall += new InstallEventHandler(AfterInstallEvent);    
        }

        private void BeforeInstallEvent(object sender, InstallEventArgs e)
        {
            // Borramos ficheros temporales que deja el instalador de windows cuando una instalación se aborta
            foreach (var file in Directory.GetFiles(this.Context.Parameters[UpdaterArguments.UpdaterPath.ToString()]))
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
            if (this.Context.Parameters.ContainsKey(UpdaterArguments.UpdaterPath.ToString()))
            {
                var path = this.Context.Parameters[UpdaterArguments.UpdaterPath.ToString()];

                ConfigurationSettings.SetValue(UpdaterArguments.UpdaterPath.ToString(), path);               
            }

            bool isSuccess = AboxUpdater.Main();

            Logger.Write(isSuccess
                             ? "****************** Fin de la actualización ******************"
                             : "********* Se ha forzado el fin de la actualización **********");

            Logger.Write("*************************************************************");

            if (isSuccess)
            {
                var updateInfoXml = Path.Combine(Path.GetTempPath(), "updateInfo.xml");
                
                if (File.Exists(updateInfoXml))
                {
                    try
                    {
                        File.Delete(updateInfoXml);   
                    }
                    catch (Exception) { }
                }
            }

            var formResult = new ResultForm(isSuccess);

            formResult.ShowDialog();

            this.Uninstall(e.SavedState);
        }
    }
}
