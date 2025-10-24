namespace AboxFormsSetup
{
    using System;
    using System.Windows.Forms;    
    using CommonSetup;

    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main(string [] args)
        {           
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            foreach (var arg in args)
            {
                ConfigurationSettings.SetValue(arg.Split('=')[0], arg.Split('=')[1]);
                Logger.Write("Párametro de entrada => " + arg.Split('=')[0] + " = " + arg.Split('=')[1]);
            }

            AboxSetup.Main();
        }        
    }
}
