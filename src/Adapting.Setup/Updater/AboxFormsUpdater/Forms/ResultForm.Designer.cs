namespace AboxFormsUpdater.Forms
{
    partial class ResultForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ResultForm));
            this.linkLabelReleaseNotes = new System.Windows.Forms.LinkLabel();
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblVersionInfo = new System.Windows.Forms.Label();
            this.linkLabelReadme = new System.Windows.Forms.LinkLabel();
            this.lblReadmeNote = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // linkLabelReleaseNotes
            // 
            this.linkLabelReleaseNotes.AutoSize = true;
            this.linkLabelReleaseNotes.Location = new System.Drawing.Point(18, 147);
            this.linkLabelReleaseNotes.Name = "linkLabelReleaseNotes";
            this.linkLabelReleaseNotes.Size = new System.Drawing.Size(77, 13);
            this.linkLabelReleaseNotes.TabIndex = 0;
            this.linkLabelReleaseNotes.TabStop = true;
            this.linkLabelReleaseNotes.Text = "Release Notes";
            this.linkLabelReleaseNotes.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // linkLabel2
            // 
            this.linkLabel2.AutoSize = true;
            this.linkLabel2.Location = new System.Drawing.Point(18, 175);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new System.Drawing.Size(116, 13);
            this.linkLabel2.TabIndex = 1;
            this.linkLabel2.TabStop = true;
            this.linkLabel2.Text = "Log de la actualización";
            this.linkLabel2.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel2_LinkClicked);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(283, 175);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(86, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Aceptar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::AboxFormsUpdater.Properties.Resources.logo;
            this.pictureBox1.Location = new System.Drawing.Point(289, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(80, 31);
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(18, 53);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(198, 13);
            this.lblMessage.TabIndex = 4;
            this.lblMessage.Text = "La actualización ha finalizado con éxito. ";
            // 
            // lblVersionInfo
            // 
            this.lblVersionInfo.AutoSize = true;
            this.lblVersionInfo.Location = new System.Drawing.Point(18, 80);
            this.lblVersionInfo.Name = "lblVersionInfo";
            this.lblVersionInfo.Size = new System.Drawing.Size(185, 13);
            this.lblVersionInfo.TabIndex = 5;
            this.lblVersionInfo.Text = "Abox ha sido actualizado a la versión ";
            // 
            // linkLabelReadme
            // 
            this.linkLabelReadme.AutoSize = true;
            this.linkLabelReadme.Location = new System.Drawing.Point(18, 119);
            this.linkLabelReadme.Name = "linkLabelReadme";
            this.linkLabelReadme.Size = new System.Drawing.Size(47, 13);
            this.linkLabelReadme.TabIndex = 6;
            this.linkLabelReadme.TabStop = true;
            this.linkLabelReadme.Text = "Readme";
            this.linkLabelReadme.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelReadme_LinkClicked);
            // 
            // lblReadmeNote
            // 
            this.lblReadmeNote.AutoSize = true;
            this.lblReadmeNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReadmeNote.Location = new System.Drawing.Point(71, 119);
            this.lblReadmeNote.Name = "lblReadmeNote";
            this.lblReadmeNote.Size = new System.Drawing.Size(83, 13);
            this.lblReadmeNote.TabIndex = 7;
            this.lblReadmeNote.Text = "¡¡Importante!!";
            // 
            // ResultForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(381, 206);
            this.Controls.Add(this.lblReadmeNote);
            this.Controls.Add(this.linkLabelReadme);
            this.Controls.Add(this.lblVersionInfo);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.linkLabel2);
            this.Controls.Add(this.linkLabelReleaseNotes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ResultForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fin de la actualización";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.LinkLabel linkLabelReleaseNotes;
        private System.Windows.Forms.LinkLabel linkLabel2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblVersionInfo;
        private System.Windows.Forms.LinkLabel linkLabelReadme;
        private System.Windows.Forms.Label lblReadmeNote;
    }
}