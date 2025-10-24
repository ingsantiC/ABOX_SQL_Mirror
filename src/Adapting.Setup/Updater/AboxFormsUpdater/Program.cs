namespace AboxFormsUpdater
{    
    using System;
    using System.IO;
    using System.Windows.Forms;    
    using CommonSetup;
    using Forms;

    public static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);                        

            foreach (var arg in args)
            {
                ConfigurationSettings.SetValue(arg.Split('=')[0], arg.Split('=')[1]);                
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
        }
    }
}
