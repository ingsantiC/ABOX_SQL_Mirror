namespace AboxFormsSetup
{
    partial class LoadExampleDataForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoadExampleDataForm));
            this.label1 = new System.Windows.Forms.Label();
            this.btnLoadExampleData = new System.Windows.Forms.Button();
            this.btnSkip = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.label1.Location = new System.Drawing.Point(26, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(420, 53);
            this.label1.TabIndex = 0;
            this.label1.Text = resources.GetString("label1.Text");
            // 
            // btnLoadExampleData
            // 
            this.btnLoadExampleData.Location = new System.Drawing.Point(222, 100);
            this.btnLoadExampleData.Name = "btnLoadExampleData";
            this.btnLoadExampleData.Size = new System.Drawing.Size(138, 28);
            this.btnLoadExampleData.TabIndex = 1;
            this.btnLoadExampleData.Text = "Cargar datos de ejemplo";
            this.btnLoadExampleData.UseVisualStyleBackColor = true;
            this.btnLoadExampleData.Click += new System.EventHandler(this.btnLoadExampleData_Click);
            // 
            // btnSkip
            // 
            this.btnSkip.Location = new System.Drawing.Point(103, 101);
            this.btnSkip.Name = "btnSkip";
            this.btnSkip.Size = new System.Drawing.Size(81, 27);
            this.btnSkip.TabIndex = 2;
            this.btnSkip.Text = "Omitir";
            this.btnSkip.UseVisualStyleBackColor = true;
            this.btnSkip.Click += new System.EventHandler(this.btnSkip_Click);
            // 
            // LoadExampleDataForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(458, 151);
            this.Controls.Add(this.btnSkip);
            this.Controls.Add(this.btnLoadExampleData);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoadExampleDataForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Datos de ejemplo";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLoadExampleData;
        private System.Windows.Forms.Button btnSkip;
    }
}