namespace AboxFormsSetup
{
    using System;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading;
    using System.Windows.Forms;
    using System.Data.SqlClient;
    using System.IO;
    using CommonSetup;
    using CommonSetup.Helpers;
    using Microsoft.Win32;

    public partial class ConfigureSQLServerForm : Form
    {
        //private static log4net.ILog log = log4net.LogManager.GetLogger(typeof(ConfigureSQLServerForm));

        /// <summary>
        /// Sql para obtener la ruta de datos de la BD master
        /// </summary>
        private const string SqlMasterDataPath = "SELECT SUBSTRING(physical_name, 1, CHARINDEX(N'master.mdf', LOWER(physical_name)) - 1) FROM master.sys.master_files WHERE database_id = 1 AND file_id = 1";

        /// <summary>
        /// Obtiene el path de instalación
        /// </summary>
        private string InstallationPath
        {
            get { return ConfigurationSettings.GetValue("path"); }
        }

        private string SqlServerDataPath { get; set; }

        public ConfigureSQLServerForm()
        {            
            //log.Info("Iniciando instalación de Abox");
            Logger.Write("Iniciando configuración del SQL Server", this.GetType().Name);

            InitializeComponent();

            this.tbInstanceName.Focus();            

            var instanceName = GetSqlServerInstanceName();

            if (!string.IsNullOrEmpty(instanceName))
            {
                instanceName = string.Format(@".\{0}", instanceName);
            }

            this.tbInstanceName.Text = instanceName;

            //this.tbSQLDataPath.Text = GetSqlServerDataPath();
        }

        private void ResetConfigureSQLServerButton()
        {
            this.btnConfigureSQLServer.Text = "Crear Base de Datos";
            this.btnConfigureSQLServer.Enabled = true;
        }

        private void btConfigureSQLServer_Click(object sender, EventArgs e)
        {
            this.btnConfigureSQLServer.Text = "Procesando...";
            this.btnConfigureSQLServer.Enabled = false;

            if (string.IsNullOrEmpty(this.tbInstanceName.Text))
            {
                MessageBox.Show("Debes indicar un nombre de instancia del servidor de SQL Server", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.tbInstanceName.Focus();

                ResetConfigureSQLServerButton();
                return;
            }            
           
            if (string.IsNullOrEmpty(this.tbSQLUser.Text))
            {
                MessageBox.Show("Debes indicar un nombre de usuario administrador de SQL Server", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.tbSQLUser.Focus();
                ResetConfigureSQLServerButton();
                return;
            }

            if (string.IsNullOrEmpty(this.tbSQLPassword.Text))
            {
                MessageBox.Show("Debes indicar una contraseña", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.tbSQLPassword.Focus();
                ResetConfigureSQLServerButton();
                return;
            }

            if (string.IsNullOrEmpty(this.tbDataBaseName.Text))
            {
                MessageBox.Show("Debes indicar el nombre de la base de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.tbDataBaseName.Focus();
                ResetConfigureSQLServerButton();
                return;
            }

            var isValidDataBaseName = Regex.Match(this.tbDataBaseName.Text, "[A-Za-z][A-Za-z0-9_]*");
            if (isValidDataBaseName.Length != this.tbDataBaseName.Text.Length)
            {
                MessageBox.Show("El nombre para la base de datos no es válido. Introduzca sólo valores alfanuméricos o guiones bajos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.tbDataBaseName.Focus();
                ResetConfigureSQLServerButton();
                return;
            }

            if (string.IsNullOrEmpty(this.tbSQLDataPath.Text))
            {
                var marterDataPath = GetSQLServerMasterDataPath(this.tbInstanceName.Text, this.tbSQLUser.Text, this.tbSQLPassword.Text);

                if (!string.IsNullOrEmpty(marterDataPath))
                {
                    this.tbSQLDataPath.Text = marterDataPath;
                }
                else
                {
                    MessageBox.Show("Debes indicar la ruta de datos del SQL Server", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.btnSQLDataPath.Focus();
                    ResetConfigureSQLServerButton();
                    return;    
                }
            }

            Logger.Write(string.Format("Inicio del proceso de creación y configuración de la base de datos {0}", this.tbDataBaseName.Text), this.GetType().Name);

            if (CreateDB() && ExecuteScripts())
            {
                // Guardamos datos para cambiar en el siguiente paso la cadena de conexión en el hibernate.config
                ConfigurationSettings.SetValue("bdName", tbDataBaseName.Text);
                ConfigurationSettings.SetValue("sqlInstanceName", tbInstanceName.Text);

                this.DialogResult = DialogResult.OK;
                
                MessageBox.Show("Base de datos creada con éxito", "Creación de la Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Logger.Write(string.Format("Fin del proceso de creación y configuración de la base de datos {0}", this.tbDataBaseName.Text));

                this.Close();
            }

            ResetConfigureSQLServerButton();
        }

        private bool ExecuteScripts()
        {
            var sqlConnectionString = string.Format("Server={0};uid={1};pwd={2};database={3}", this.tbInstanceName.Text, this.tbSQLUser.Text, this.tbSQLPassword.Text, this.tbDataBaseName.Text);

            using (var sqlConnection = new SqlConnection(sqlConnectionString))
            {
                Logger.Write("Iniciando ejecución del script de creación de tablas e inserción de datos");
                
                try
                {
                    sqlConnection.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    Logger.Write(ex.ToString());

                    return false;
                }

                var createTablesScriptPath = Path.Combine(InstallationPath, @"Scripts\Create Tables");

                if (!Directory.Exists(createTablesScriptPath))
                {
                    Logger.Write("No se encuentra el fichero de creación de la base de datos en la ruta " + createTablesScriptPath);

                    return false;
                }

                var scripts = Directory.GetFiles(Path.Combine(InstallationPath, @"Scripts\Create Tables")).Select(fileInfo => new StreamReader(fileInfo).ReadToEnd()).ToList();

                scripts.AddRange(Directory.GetFiles(Path.Combine(InstallationPath, @"Scripts\Basic Data")).Select(fileInfo => new StreamReader(fileInfo).ReadToEnd()));

                foreach(var script in scripts)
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

                            return false;
                        }
                    }
                }

                ConfigurationSettings.SetValue("sqlConnection", sqlConnectionString);                

                Logger.Write("Fin de la ejecución del script de creación de tablas e inserción de datos básicos");
            }

            return true;
        }

        /// <summary>
        /// Crea la base de datos
        /// </summary>
        /// <returns></returns> 
        private bool CreateDB()
        {

            var scriptPath = Path.Combine(InstallationPath, @"Scripts\createDb.sql");
            
            if (!File.Exists(scriptPath))
            {
                Logger.Write("Escript de instalación no encontrado: " + scriptPath);

                MessageBox.Show(string.Format("No se ha encontrado el script de creación de la base de datos"), "Fichero no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }
            
            var scriptUserDbPath = Path.Combine(InstallationPath, @"Scripts\createUserDb.sql");
            
            if (!File.Exists(scriptUserDbPath))
            {
                MessageBox.Show(string.Format("No se ha encontrado el script de creación del usuario de la base de datos"), "Fichero no encontrado", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }

            var sqlCreateDb = new StreamReader(scriptPath).ReadToEnd();

            var sqlCreateUserDb = new StreamReader(scriptUserDbPath).ReadToEnd();

            sqlCreateDb = sqlCreateDb.Replace("{dataBaseName}", this.tbDataBaseName.Text);            

            

            //sqlCreateDb = sqlCreateDb.Replace("\n", " ").Replace("\r", " ");

            using (var sqlConnection = new SqlConnection(string.Format(@"Server={0};uid={1};pwd={2};database=master", this.tbInstanceName.Text, this.tbSQLUser.Text, this.tbSQLPassword.Text)))
            {
                try
                {
                    sqlConnection.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return false;
                }

                var mdfFile = Path.Combine(this.tbSQLDataPath.Text, string.Format("{0}.mdf", this.tbDataBaseName.Text));

                var ldfFile = Path.Combine(this.tbSQLDataPath.Text, string.Format("{0}_log.ldf", this.tbDataBaseName.Text));

                // Comprobamos si ya existe la BD
                var existBdCommand = string.Format("select database_id from sys.databases where name = '{0}'", this.tbDataBaseName.Text);

                object bdId;

                using (var sqlCommnad = new SqlCommand(existBdCommand, sqlConnection))
                {
                    try
                    {
                        bdId = sqlCommnad.ExecuteScalar();

                    }
                    catch (Exception ex)
                    {
                        Logger.Write(ex.Message, this.GetType().Name);

                        return false;
                    }
                }

                if (bdId != null)
                {
                    MessageBox.Show(string.Format("Ya existe una base de datos llamada {0}. Cambie el nombre de la base de datos o contacte un administrador de SQL Server para que la elimine.", this.tbDataBaseName.Text), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                    return false;                    
                }                

                sqlCreateDb = sqlCreateDb.Replace("{sqlServerDataPath}", this.tbSQLDataPath.Text);

                sqlCreateDb = sqlCreateDb.Replace("{mdfFile}", mdfFile);

                sqlCreateDb = sqlCreateDb.Replace("{ldfFile}", ldfFile);

                Logger.Write("Iniciando ejecución del script de creación de la bd", this.GetType().Name);

                var result = DataBaseHelper.ExecuteScript(sqlCreateDb, sqlConnection);

                if (!string.IsNullOrEmpty(result))
                {
                    MessageBox.Show(result, "Se ha producido un error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                
                Logger.Write("Fin de la ejecución del script de creación de la bd", this.GetType().Name);                
            }

            // Una vez creada la BD, creamos el usuario y asociamos permisos
            sqlCreateUserDb = sqlCreateUserDb.Replace("{dataBaseName}", this.tbDataBaseName.Text);

            // Evitamos problemas si el superusuario y el usuario de la bd de abox no se llaman igual...
            var dataBaseUserName = this.tbSQLUser.Text.ToLower() == "abox" ? "aboxadp" : "abox";

            ConfigurationSettings.SetValue("dbUsername", dataBaseUserName);            

            sqlCreateUserDb = sqlCreateUserDb.Replace("{dataBaseUserName}", dataBaseUserName);

            using (var sqlConnection = new SqlConnection(string.Format(@"Server={0};uid={1};pwd={2};database={3}", this.tbInstanceName.Text, this.tbSQLUser.Text, this.tbSQLPassword.Text, this.tbDataBaseName.Text)))
            {
                try
                {
                    sqlConnection.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return false;
                }

                Logger.Write("Iniciando ejecución del script de creación del usuario de la bd y asignación de permisos", this.GetType().Name);

                var result = DataBaseHelper.ExecuteScript(sqlCreateUserDb, sqlConnection);

                if (!string.IsNullOrEmpty(result))
                {
                    MessageBox.Show(result, "Se ha producido un error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                Logger.Write("Fin de la ejecución del script de creación del usuario de la bd y asignación de permisos", this.GetType().Name);
            }           

            return true;
        }

        /// <summary>
        /// Obtiene la ruta de datos de la base de datos master
        /// </summary>
        private string GetSQLServerMasterDataPath(string insatanceName, string user, string password)
        {            
            using (var sqlConnection = new SqlConnection(string.Format(@"Server={0};uid={1};pwd={2};database=master", insatanceName, user, password)))
            {
                try
                {
                    sqlConnection.Open();
                }
                catch (Exception)
                {
                   return string.Empty;
                }

                using (var sqlCommnad = new SqlCommand(SqlMasterDataPath, sqlConnection))
                {
                    try
                    {
                        return sqlCommnad.ExecuteScalar().ToString();

                    }
                    catch (Exception)
                    {
                        return string.Empty;
                    }
                }
            }
        }

        

        /// <summary>
        /// Obtiene la ruta de la carpeta Data de la instalación del Sql Server a partir del registro de windows
        /// </summary>
        /// <returns></returns>
        [Obsolete("No es muy fiable lo del registro de windows. Se puede obtener haciendo una consulta sql para obtener la ruta de la bd master: GetSQLServerMasterDataPath")]
        private string GetSqlServerDataPath()
        {
            using (RegistryKey sqlServerKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server"))
            {                
                if (sqlServerKey == null)
                {
                    //log.Info("No se ha encontrado la clave de registro del SQL Server");
                    //MessageBox.Show("No se ha encontrado la clave de registro del SQL Server");
                    return string.Empty;
                }

                foreach (string subKeyName in sqlServerKey.GetSubKeyNames())
                {

                    if (subKeyName.StartsWith("MSSQL."))
                    {
                        using (RegistryKey instanceKey = sqlServerKey.OpenSubKey(subKeyName))
                        {
                            if (instanceKey == null)
                            {
                                //log.InfoFormat("No se ha encontrado ninguna instacia de sql sever con la instancia {0}", subKeyName);
                                //MessageBox.Show(string.Format("No se ha encontrado ninguna instancia de sql sever con la clave {0}", subKeyName));
                                return string.Empty;
                            }

                            instanceKey.GetValue("").ToString();

                            var setupKey = instanceKey.OpenSubKey(@"Setup");
                            
                            if (setupKey != null)
                            {
                                return Path.Combine(setupKey.GetValue("SQLDataRoot").ToString(), "Data");
                            }
                        }
                    }
                }
            }

            //log.Info("No se ha podido obtener la ruta del SQL Server.");
            //MessageBox.Show("No se ha podido obtener la ruta del SQL Server.");
            return string.Empty;
        }

        /// <summary>
        /// Obtiene el nombre de la instacia del SQL Server instalado
        /// </summary>
        /// <returns></returns>
        private string GetSqlServerInstanceName()
        {
            //Logger.Write("Buscando instancia del SQL Server...");

            using (RegistryKey sqlServerKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server"))
            {
                if (sqlServerKey == null)
                {
                    //Logger.Write("No se ha encontrado la clave de registro del SQL Server");
                    
                    return string.Empty;
                }

                foreach (string subKeyName in sqlServerKey.GetSubKeyNames())
                {                    
                    if (subKeyName.StartsWith("MSSQL."))
                    {
                        using (RegistryKey instanceKey = sqlServerKey.OpenSubKey(subKeyName))
                        {
                            if (instanceKey == null)
                            {
                                //Logger.Write("No se ha encontrado ninguna instacia de sql sever con la instancia {0}", subKeyName);
                    
                                return string.Empty;
                            }

                            return instanceKey.GetValue("").ToString();                            
                        }
                    }
                }
            }

            //Logger.Write("No se ha podido obtener el nombre de ninguna instancia del SQL Server. Se solicita al usuario.");

            return string.Empty;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnSQLDataPath_Click(object sender, EventArgs e)
        {
            var thread = new Thread(new ThreadStart(ShowFolderBrowser));

            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();


            this.tbSQLDataPath.Text = this.SqlServerDataPath;
        }


        [STAThread]
        private void ShowFolderBrowser()
        {
            var folderBrowserDialog = new FolderBrowserDialog() { ShowNewFolderButton = true };

            var dialogResult = folderBrowserDialog.ShowDialog();

            if (dialogResult == DialogResult.OK)
            {
                SqlServerDataPath = folderBrowserDialog.SelectedPath;
            }
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.tbInstanceName.Text))
            {
                MessageBox.Show("Debes indicar un nombre de instancia del servidor de SQL Server", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.tbInstanceName.Focus();

                return;
            }

            if (string.IsNullOrEmpty(this.tbSQLUser.Text))
            {
                MessageBox.Show("Debes indicar un nombre de usuario administrador de SQL Server", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.tbSQLUser.Focus();

                return;
            }

            if (string.IsNullOrEmpty(this.tbSQLPassword.Text))
            {
                MessageBox.Show("Debes indicar una contraseña", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.tbSQLPassword.Focus();

                return;
            }

            using (var sqlConnection = new SqlConnection(string.Format(@"Server={0};uid={1};pwd={2};database=master", this.tbInstanceName.Text, this.tbSQLUser.Text, this.tbSQLPassword.Text)))
            {
                try
                {
                    sqlConnection.Open();

                    // Si todavía no se ha indicado una ruta de datos, ponemos por defecto la de la master
                    if (string.IsNullOrEmpty(this.tbSQLDataPath.Text))
                    {
                        using (var sqlCommnad = new SqlCommand(SqlMasterDataPath, sqlConnection))
                        {
                            try
                            {
                                this.tbSQLDataPath.Text = sqlCommnad.ExecuteScalar().ToString();
                            }
                            catch (Exception)
                            {
                                // La dejamos vacía por defecto
                            }
                        }
                    }

                    MessageBox.Show("La conexión con el Servidor SQL se ha establecido con éxito", "Conexión correcta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "No se ha podido conectar", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
                }
            }
        }
    }
}
