namespace AboxFormsSetup
{
    using System.Collections.Generic;
    using System.Data.SqlClient;
    using System.IO;
    using System.Linq;
    using System.Windows.Forms;
    using CommonSetup;

    public partial class LoadExampleDataForm : Form
    {
        public List<InstallArg> InstallArguments;

        /// <summary>
        /// Obtiene la sql de conexión a la bd
        /// </summary>
        private string SqlConnection
        {
            get { return ConfigurationSettings.GetValue("sqlConnection"); }            
        }

        /// <summary>
        /// Obtiene el path de instalación
        /// </summary>
        private string InstallationPath
        {
           get { return ConfigurationSettings.GetValue("path"); }            
        }

        public LoadExampleDataForm()
        {
            InitializeComponent();
        }

        private void btnSkip_Click(object sender, System.EventArgs e)
        {
            this.DialogResult = DialogResult.OK;

            this.Close();
        }

        private void btnLoadExampleData_Click(object sender, System.EventArgs e)
        {
            this.btnLoadExampleData.Text = "Cargando...";
            this.btnLoadExampleData.Enabled = false;

            using (var sqlConnection = new SqlConnection(this.SqlConnection))
            {
                Logger.Write("Ejecutando scripts de carga de datos de ejemplo");

                try
                {
                    sqlConnection.Open();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    Logger.Write(ex.ToString());

                    return;
                }

                var scripts = Directory.GetFiles(Path.Combine(InstallationPath, @"Scripts\Example Data")).Select(fileInfo => new StreamReader(fileInfo).ReadToEnd()).ToList();

                foreach (var script in scripts)
                {
                    using (var sqlCommnad = new SqlCommand(script, sqlConnection))
                    {
                        try
                        {
                            sqlCommnad.ExecuteNonQuery();
                        }
                        catch (SqlException ex)
                        {
                            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            Logger.Write(string.Format("Error en la ejecución del script {0}: {1}", script, ex));

                            this.Close();

                            return;
                        }
                    }
                }

                Logger.Write("Fin de la ejecución de scripts de carga de datos de ejemplo");
            }

            this.DialogResult = DialogResult.OK;

            MessageBox.Show("Datos de ejemplo cargados con éxito", "Carga finalizada", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }
    }
}
