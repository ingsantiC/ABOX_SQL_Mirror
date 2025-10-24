namespace AboxFormsSetup
{
    partial class SummaryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SummaryForm));
            this.label1 = new System.Windows.Forms.Label();
            this.btnAccept = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.linkSite1 = new System.Windows.Forms.LinkLabel();
            this.linkSite2 = new System.Windows.Forms.LinkLabel();
            this.linkSite3 = new System.Windows.Forms.LinkLabel();
            this.linkAbox = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(103, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(282, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Enhorabuena! Ya puede empezar a navegar por ";
            // 
            // btnAccept
            // 
            this.btnAccept.Location = new System.Drawing.Point(375, 160);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(75, 23);
            this.btnAccept.TabIndex = 1;
            this.btnAccept.Text = "Aceptar";
            this.btnAccept.UseVisualStyleBackColor = true;
            this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::AboxFormsSetup.Properties.Resources.logo;
            this.pictureBox1.Location = new System.Drawing.Point(12, 28);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(83, 30);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 193);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(438, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Si no carga el sitio web revise los permisos de las carpetas según el manual del " +
    "instalación. ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(375, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Si ya ha configurado los DNS puede acceder a través de estos encabezados:";
            // 
            // linkSite1
            // 
            this.linkSite1.AutoSize = true;
            this.linkSite1.Location = new System.Drawing.Point(67, 118);
            this.linkSite1.Name = "linkSite1";
            this.linkSite1.Size = new System.Drawing.Size(59, 13);
            this.linkSite1.TabIndex = 5;
            this.linkSite1.TabStop = true;
            this.linkSite1.Text = "Sitio web 1";
            this.linkSite1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkSite1_LinkClicked);
            // 
            // linkSite2
            // 
            this.linkSite2.AutoSize = true;
            this.linkSite2.Location = new System.Drawing.Point(67, 139);
            this.linkSite2.Name = "linkSite2";
            this.linkSite2.Size = new System.Drawing.Size(59, 13);
            this.linkSite2.TabIndex = 6;
            this.linkSite2.TabStop = true;
            this.linkSite2.Text = "Sitio web 2";
            this.linkSite2.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkSite2_LinkClicked);
            // 
            // linkSite3
            // 
            this.linkSite3.AutoSize = true;
            this.linkSite3.Location = new System.Drawing.Point(67, 160);
            this.linkSite3.Name = "linkSite3";
            this.linkSite3.Size = new System.Drawing.Size(59, 13);
            this.linkSite3.TabIndex = 7;
            this.linkSite3.TabStop = true;
            this.linkSite3.Text = "Sitio web 3";
            this.linkSite3.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkSite3_LinkClicked);
            // 
            // linkAbox
            // 
            this.linkAbox.AutoSize = true;
            this.linkAbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkAbox.Location = new System.Drawing.Point(381, 43);
            this.linkAbox.Name = "linkAbox";
            this.linkAbox.Size = new System.Drawing.Size(34, 13);
            this.linkAbox.TabIndex = 8;
            this.linkAbox.TabStop = true;
            this.linkAbox.Text = "abox";
            this.linkAbox.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkAbox_LinkClicked);
            // 
            // SummaryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(469, 215);
            this.Controls.Add(this.linkAbox);
            this.Controls.Add(this.linkSite3);
            this.Controls.Add(this.linkSite2);
            this.Controls.Add(this.linkSite1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnAccept);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SummaryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Instalación finalizada";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.LinkLabel linkSite1;
        private System.Windows.Forms.LinkLabel linkSite2;
        private System.Windows.Forms.LinkLabel linkSite3;
        private System.Windows.Forms.LinkLabel linkAbox;
    }
}