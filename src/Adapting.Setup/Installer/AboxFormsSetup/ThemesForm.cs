namespace AboxFormsSetup
{
    using System.IO;
    using System;
    using System.Windows.Forms;
    using System.Threading;
    using CommonSetup;

    public partial class ThemesForm : Form
    {
        /// <summary>
        /// Path de los temas
        /// </summary>
        public static string ThemesPath { get; set; }

        /// <summary>
        /// Obtiene el path de instalación
        /// </summary>
        private string WebSitePath
        {
            get { return ConfigurationSettings.GetValue("SitePath"); }
        }

        public ThemesForm()
        {
            InitializeComponent();            
        }

        private void btnSelectThemes_Click(object sender, EventArgs e)
        {
            var thread = new Thread(new ThreadStart(ShowFolderBrowser));

            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();


            this.tbThemesPath.Text = ThemesPath;
        }

        [STAThread]
        private void ShowFolderBrowser()
        {
            var folderBrowserDialog = new FolderBrowserDialog() { ShowNewFolderButton = false };

            var dialogResult = folderBrowserDialog.ShowDialog();

            if (dialogResult == DialogResult.OK)
            {
                ThemesPath = folderBrowserDialog.SelectedPath;
            }
        }

        private void btnLoadThemes_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.tbThemesPath.Text))
            {
                MessageBox.Show("Debe seleccionar una carpeta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.btnLoadThemes.Focus();
                return;
            }

            if (!Directory.Exists(this.tbThemesPath.Text))
            {
                MessageBox.Show("El directorio especificado no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.btnLoadThemes.Focus();
                return;
            }

            var themesPath = Path.Combine(WebSitePath, @"htdocs\Themes");

            Logger.Write(string.Format("Copiando temas a {0}", themesPath), this.GetType().Name);            

            foreach (var directory in new DirectoryInfo(this.tbThemesPath.Text).GetDirectories())
            {
                var themePath = Path.Combine(themesPath, directory.Name);

                if (Directory.Exists(themePath))
                {
                    SetupFileExtensions.DeleteFolder(themePath);
                }

                SetupFileExtensions.CopyFolder(directory.FullName, themePath);    
            }      
      
            Logger.Write("Temas copiados", this.GetType().Name);

            MessageBox.Show("En la configuración de cada sitio web tendrá los temas cargados disponibles.", "Temas cargados correctamente", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;

            this.Close();
        }
    }
}
