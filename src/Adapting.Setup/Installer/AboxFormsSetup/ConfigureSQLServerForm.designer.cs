namespace AboxFormsSetup
{
    partial class ConfigureSQLServerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigureSQLServerForm));
            this.tbSQLPassword = new System.Windows.Forms.TextBox();
            this.tbSQLUser = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tbDataBaseName = new System.Windows.Forms.TextBox();
            this.btnConfigureSQLServer = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.tbInstanceName = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tbSQLDataPath = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSQLDataPath = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbSQLPassword
            // 
            this.tbSQLPassword.Location = new System.Drawing.Point(130, 71);
            this.tbSQLPassword.Name = "tbSQLPassword";
            this.tbSQLPassword.Size = new System.Drawing.Size(100, 20);
            this.tbSQLPassword.TabIndex = 2;
            this.tbSQLPassword.UseSystemPasswordChar = true;
            // 
            // tbSQLUser
            // 
            this.tbSQLUser.Location = new System.Drawing.Point(130, 45);
            this.tbSQLUser.Name = "tbSQLUser";
            this.tbSQLUser.Size = new System.Drawing.Size(100, 20);
            this.tbSQLUser.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(60, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Contraseña:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(78, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Usuario:";
            // 
            // tbDataBaseName
            // 
            this.tbDataBaseName.Location = new System.Drawing.Point(105, 20);
            this.tbDataBaseName.Name = "tbDataBaseName";
            this.tbDataBaseName.Size = new System.Drawing.Size(207, 20);
            this.tbDataBaseName.TabIndex = 0;
            // 
            // btnConfigureSQLServer
            // 
            this.btnConfigureSQLServer.Location = new System.Drawing.Point(219, 222);
            this.btnConfigureSQLServer.Name = "btnConfigureSQLServer";
            this.btnConfigureSQLServer.Size = new System.Drawing.Size(141, 23);
            this.btnConfigureSQLServer.TabIndex = 0;
            this.btnConfigureSQLServer.Text = "Crear Base de Datos";
            this.btnConfigureSQLServer.UseVisualStyleBackColor = true;
            this.btnConfigureSQLServer.Click += new System.EventHandler(this.btConfigureSQLServer_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(104, 222);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(98, 23);
            this.button1.TabIndex = 6;
            this.button1.Text = "Saltar este paso";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Nombre del servidor:";
            // 
            // tbInstanceName
            // 
            this.tbInstanceName.Location = new System.Drawing.Point(130, 19);
            this.tbInstanceName.Name = "tbInstanceName";
            this.tbInstanceName.Size = new System.Drawing.Size(216, 20);
            this.tbInstanceName.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnTestConnection);
            this.groupBox2.Controls.Add(this.tbSQLPassword);
            this.groupBox2.Controls.Add(this.tbInstanceName);
            this.groupBox2.Controls.Add(this.tbSQLUser);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(12, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(355, 100);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Conexión al servidor de SQL Server";
            // 
            // btnTestConnection
            // 
            this.btnTestConnection.Location = new System.Drawing.Point(249, 68);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(97, 23);
            this.btnTestConnection.TabIndex = 3;
            this.btnTestConnection.Text = "Probar conexión";
            this.btnTestConnection.UseVisualStyleBackColor = true;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::AboxFormsSetup.Properties.Resources.help;
            this.pictureBox1.Location = new System.Drawing.Point(93, 121);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(16, 20);
            this.pictureBox1.TabIndex = 17;
            this.pictureBox1.TabStop = false;
            this.toolTip1.SetToolTip(this.pictureBox1, "A no ser que se indique una ruta diferente, la ruta será la misma que la de la ba" +
        "se de datos master de la instáncia indicada");
            // 
            // tbSQLDataPath
            // 
            this.tbSQLDataPath.Location = new System.Drawing.Point(118, 121);
            this.tbSQLDataPath.Name = "tbSQLDataPath";
            this.tbSQLDataPath.Size = new System.Drawing.Size(200, 20);
            this.tbSQLDataPath.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 124);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Ruta de datos:";
            // 
            // btnSQLDataPath
            // 
            this.btnSQLDataPath.Location = new System.Drawing.Point(324, 119);
            this.btnSQLDataPath.Name = "btnSQLDataPath";
            this.btnSQLDataPath.Size = new System.Drawing.Size(26, 23);
            this.btnSQLDataPath.TabIndex = 15;
            this.btnSQLDataPath.Text = "...";
            this.btnSQLDataPath.UseVisualStyleBackColor = true;
            this.btnSQLDataPath.Click += new System.EventHandler(this.btnSQLDataPath_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.tbDataBaseName);
            this.groupBox1.Location = new System.Drawing.Point(12, 154);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(355, 51);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Escriba un nombre para la Base de Datos";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(40, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Nombre:";
            // 
            // ConfigureSQLServerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(376, 259);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnSQLDataPath);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tbSQLDataPath);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnConfigureSQLServer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ConfigureSQLServerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Configuración de la base de datos";
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConfigureSQLServer;
        private System.Windows.Forms.TextBox tbSQLPassword;
        private System.Windows.Forms.TextBox tbSQLUser;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbDataBaseName;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbInstanceName;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Button btnTestConnection;
        private System.Windows.Forms.TextBox tbSQLDataPath;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSQLDataPath;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}