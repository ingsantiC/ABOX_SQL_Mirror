namespace AboxFormsSetup
{
    partial class ThemesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ThemesForm));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbThemesPath = new System.Windows.Forms.TextBox();
            this.btnSelectThemes = new System.Windows.Forms.Button();
            this.btnLoadThemes = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Elija una interfaz para abox.";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(367, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Seleccione la carpeta donde se encuentran los temas que quiere para abox:";
            // 
            // tbThemesPath
            // 
            this.tbThemesPath.Location = new System.Drawing.Point(22, 92);
            this.tbThemesPath.Name = "tbThemesPath";
            this.tbThemesPath.ReadOnly = true;
            this.tbThemesPath.Size = new System.Drawing.Size(232, 20);
            this.tbThemesPath.TabIndex = 2;
            // 
            // btnSelectThemes
            // 
            this.btnSelectThemes.Location = new System.Drawing.Point(260, 89);
            this.btnSelectThemes.Name = "btnSelectThemes";
            this.btnSelectThemes.Size = new System.Drawing.Size(32, 23);
            this.btnSelectThemes.TabIndex = 3;
            this.btnSelectThemes.Text = "...";
            this.btnSelectThemes.UseVisualStyleBackColor = true;
            this.btnSelectThemes.Click += new System.EventHandler(this.btnSelectThemes_Click);
            // 
            // btnLoadThemes
            // 
            this.btnLoadThemes.Location = new System.Drawing.Point(310, 89);
            this.btnLoadThemes.Name = "btnLoadThemes";
            this.btnLoadThemes.Size = new System.Drawing.Size(75, 23);
            this.btnLoadThemes.TabIndex = 4;
            this.btnLoadThemes.Text = "Cargar";
            this.btnLoadThemes.UseVisualStyleBackColor = true;
            this.btnLoadThemes.Click += new System.EventHandler(this.btnLoadThemes_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::AboxFormsSetup.Properties.Resources.logo;
            this.pictureBox1.Location = new System.Drawing.Point(302, 13);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(82, 32);
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // ThemesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(406, 128);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnLoadThemes);
            this.Controls.Add(this.btnSelectThemes);
            this.Controls.Add(this.tbThemesPath);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ThemesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Personalización de abox";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbThemesPath;
        private System.Windows.Forms.Button btnSelectThemes;
        private System.Windows.Forms.Button btnLoadThemes;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}