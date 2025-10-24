namespace AboxFormsSetup
{
    partial class ConfigureIISForm
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigureIISForm));
            this.btnConfigureIIS = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbSiteName = new System.Windows.Forms.TextBox();
            this.tbPhysicalPath = new System.Windows.Forms.TextBox();
            this.btnPhysicalPath = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.rtbBindings = new System.Windows.Forms.RichTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbPort = new System.Windows.Forms.TextBox();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.btnSkipStep1 = new System.Windows.Forms.Button();
            this.lblSummary = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnConfigureIIS
            // 
            this.btnConfigureIIS.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfigureIIS.Location = new System.Drawing.Point(252, 178);
            this.btnConfigureIIS.Name = "btnConfigureIIS";
            this.btnConfigureIIS.Size = new System.Drawing.Size(102, 23);
            this.btnConfigureIIS.TabIndex = 0;
            this.btnConfigureIIS.Text = "Crear sito web";
            this.btnConfigureIIS.UseVisualStyleBackColor = true;
            this.btnConfigureIIS.Click += new System.EventHandler(this.btnConfigureIIS_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nombre del sitio web";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(119, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Dirección física del sitio";
            // 
            // tbSiteName
            // 
            this.tbSiteName.Location = new System.Drawing.Point(135, 21);
            this.tbSiteName.Name = "tbSiteName";
            this.tbSiteName.Size = new System.Drawing.Size(134, 20);
            this.tbSiteName.TabIndex = 3;
            this.tbSiteName.Leave += new System.EventHandler(this.SetDefaultSitePath);
            // 
            // tbPhysicalPath
            // 
            this.tbPhysicalPath.Location = new System.Drawing.Point(136, 54);
            this.tbPhysicalPath.Name = "tbPhysicalPath";
            this.tbPhysicalPath.ReadOnly = true;
            this.tbPhysicalPath.Size = new System.Drawing.Size(187, 20);
            this.tbPhysicalPath.TabIndex = 4;
            // 
            // btnPhysicalPath
            // 
            this.btnPhysicalPath.Location = new System.Drawing.Point(329, 54);
            this.btnPhysicalPath.Name = "btnPhysicalPath";
            this.btnPhysicalPath.Size = new System.Drawing.Size(25, 20);
            this.btnPhysicalPath.TabIndex = 5;
            this.btnPhysicalPath.Text = "...";
            this.btnPhysicalPath.UseVisualStyleBackColor = true;
            this.btnPhysicalPath.Click += new System.EventHandler(this.btnPhysicalPath_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 93);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Encabezados web";
            // 
            // toolTip1
            // 
            this.toolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::AboxFormsSetup.Properties.Resources.help;
            this.pictureBox1.Location = new System.Drawing.Point(110, 89);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(19, 19);
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            this.toolTip1.SetToolTip(this.pictureBox1, "Añade los encabezado de los sitios web que se definen en abox. Introducir un enca" +
        "bezado por línea.");
            // 
            // rtbBindings
            // 
            this.rtbBindings.Location = new System.Drawing.Point(136, 89);
            this.rtbBindings.Name = "rtbBindings";
            this.rtbBindings.Size = new System.Drawing.Size(220, 71);
            this.rtbBindings.TabIndex = 10;
            this.rtbBindings.Text = "";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(278, 24);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(38, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Puerto";
            // 
            // tbPort
            // 
            this.tbPort.Location = new System.Drawing.Point(319, 21);
            this.tbPort.Name = "tbPort";
            this.tbPort.Size = new System.Drawing.Size(35, 20);
            this.tbPort.TabIndex = 12;
            this.tbPort.Text = "80";
            this.tbPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // folderBrowserDialog1
            // 
            this.folderBrowserDialog1.ShowNewFolderButton = false;
            // 
            // btnSkipStep1
            // 
            this.btnSkipStep1.Location = new System.Drawing.Point(136, 178);
            this.btnSkipStep1.Name = "btnSkipStep1";
            this.btnSkipStep1.Size = new System.Drawing.Size(110, 23);
            this.btnSkipStep1.TabIndex = 13;
            this.btnSkipStep1.Text = "Saltar este paso";
            this.btnSkipStep1.UseVisualStyleBackColor = true;
            this.btnSkipStep1.Visible = false;
            this.btnSkipStep1.Click += new System.EventHandler(this.btnSkipStep1_Click);
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.Location = new System.Drawing.Point(14, 205);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(0, 13);
            this.lblSummary.TabIndex = 15;
            // 
            // ConfigureIISForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(367, 230);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.btnSkipStep1);
            this.Controls.Add(this.tbPort);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.rtbBindings);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnPhysicalPath);
            this.Controls.Add(this.tbPhysicalPath);
            this.Controls.Add(this.tbSiteName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnConfigureIIS);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ConfigureIISForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Configuración del sitio web";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConfigureIIS;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbSiteName;
        private System.Windows.Forms.TextBox tbPhysicalPath;
        private System.Windows.Forms.Button btnPhysicalPath;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.RichTextBox rtbBindings;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbPort;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.Button btnSkipStep1;
        private System.Windows.Forms.Label lblSummary;
    }
}

