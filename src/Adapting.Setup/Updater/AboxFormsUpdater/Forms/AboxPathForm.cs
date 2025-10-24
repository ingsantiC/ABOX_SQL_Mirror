namespace AboxFormsUpdater.Forms
{
    using System;
    using System.Data.SqlClient;
    using System.IO;
    using System.Threading;
    using System.Windows.Forms;
    using CommonSetup;
    using CommonSetup.Services;

    using UpdaterArguments = AboxFormsUpdater.UpdaterArguments;

    /// <summary>
    /// Solicita al usuario la ruta donde se encuentra la instalación o el proyecto de abox a actualizar
    /// </summary>
    public partial class AboxPathForm : Form
    {
        /// <summary>
        /// Path del sitio web
        /// </summary>
        public static string WebSitePhysicalPath { get; set; }

        public UpdaterType UpdaterType { get; set; }

        public AboxPathForm()
        {
            InitializeComponent();           
        }

        private void btnAboxPath_Click(object sender, System.EventArgs e)
        {                 
            var thread = new Thread(new ThreadStart(ShowFolderBrowser));

            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            this.tbAboxPath.Text = WebSitePhysicalPath;
        }

        [STAThread]
        private void ShowFolderBrowser()
        {
            var folderBrowserDialog = new FolderBrowserDialog() { ShowNewFolderButton = false };

            var dialogResult = folderBrowserDialog.ShowDialog();

            if (dialogResult == DialogResult.OK)
            {
                WebSitePhysicalPath = folderBrowserDialog.SelectedPath;
            }
        }

        private void ResetContinueButton()
        {
            this.btnContinue.Text = "Continuar";
            this.btnContinue.Enabled = true;
        }

        private void btnContinue_Click(object sender, System.EventArgs e)
        {
            this.btnContinue.Text = "Actualizando...";
            this.btnContinue.Enabled = false;
            this.btnContinue.Refresh();

            if (string.IsNullOrEmpty(this.tbAboxPath.Text))
            {
                MessageBox.Show("No ha indicado ninguna ruta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetContinueButton();
                return;
            }

            if (string.IsNullOrEmpty(this.tbUser.Text))
            {
                MessageBox.Show("Debes indicar un nombre de usuario administrador de SQL Server", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.tbUser.Focus();
                ResetContinueButton();
                return;
            }

            if (string.IsNullOrEmpty(this.tbPassword.Text))
            {
                MessageBox.Show("Debes indicar una contraseña", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.tbPassword.Focus();
                ResetContinueButton();
                return;
            }                        

            // Validamos si se trata de una instalación o un proyecto de extensión de abox (este último contendrá la carpeta bin)
            var binPath = Path.Combine(this.tbAboxPath.Text, @"htdocs\bin");

            if (Directory.Exists(binPath))
            {
                UpdaterType = UpdaterType.Installation;
            }
            else
            {
                var libPath = Path.Combine(this.tbAboxPath.Text, "lib");
                
                if (Directory.Exists(libPath))
                {
                    UpdaterType = UpdaterType.Project;
                }
                else
                {
                    MessageBox.Show("No se encuentra ninguna instalación o proyecto de abox en la ruta indicada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.btnContinue.Text = "Continuar";
                    this.btnContinue.Enabled = true;
                    return;
                }
            }

            ConfigurationSettings.SetValue(UpdaterArguments.AboxPath.ToString(), this.tbAboxPath.Text);
            ConfigurationSettings.SetValue(UpdaterArguments.UpdaterType.ToString(), UpdaterType.ToString());

            var connectionString = UpdaterService.GetConnectionString(this.tbUser.Text, this.tbPassword.Text, "master");

            if (string.IsNullOrEmpty(connectionString))
            {
                MessageBox.Show("No se encuentra la cadena de conexión a la base de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetContinueButton();
                return;
            }
            
            using (var sqlConnection = new SqlConnection(connectionString))
            {
                try
                {
                    sqlConnection.Open();

                    ConfigurationSettings.SetValue(UpdaterArguments.UserDb.ToString(), this.tbUser.Text);
                    ConfigurationSettings.SetValue(UpdaterArguments.PasswordDb.ToString(), this.tbPassword.Text);                    
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ResetContinueButton();
                    return;
                }
            }

            DialogResult = DialogResult.OK;            
        }
    }
}
