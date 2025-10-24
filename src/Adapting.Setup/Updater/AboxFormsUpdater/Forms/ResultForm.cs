namespace AboxFormsUpdater.Forms
{
    using System.Diagnostics;
    using System.IO;
    using System;    
    using System.Windows.Forms;
    using CommonSetup;
    using CommonSetup.Services;

    using UpdaterArguments = AboxFormsUpdater.UpdaterArguments;

    public partial class ResultForm : Form
    {       
        public ResultForm(bool isSuccess)
        {            
            InitializeComponent();

            if (isSuccess)
            {
                if (UpdaterService.VersionBeforeUpdate != null)
                {
                    this.lblVersionInfo.Text = string.Format("Abox ha sido actualizado de la versión {0} a la {1}",
                                                             UpdaterService.VersionBeforeUpdate.FileVersion,
                                                             UpdaterService.GetCurrentAboxVersion().FileVersion);
                }
                else
                {
                    this.lblVersionInfo.Text = string.Format("Abox ha sido actualizado a la versión {0}", UpdaterService.GetCurrentAboxVersion().FileVersion);
                }
            }
            else
            {
                this.linkLabelReadme.Visible = false;
                this.linkLabelReleaseNotes.Visible = false;
                this.lblReadmeNote.Visible = false;
                this.lblMessage.Text = "Ha habido algún problema durante la actualización.";
                this.lblVersionInfo.Text = "Consulte el log para más detalles.";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowTxt("ReleaseNotes.txt", ConfigurationSettings.GetValue(UpdaterArguments.UpdaterPath.ToString()));
        }

        private static void ShowTxt(string fileName, string filePath)
        {
            var path = Path.Combine(filePath, fileName);

            try
            {
                if (File.Exists(path))
                {
                    Process.Start(path);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("{0} \n\n{1}", ex.Message, path), "Error al abrir el fichero", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowTxt(Logger.LogName, ConfigurationSettings.GetValue(UpdaterArguments.AboxPath.ToString()));
        }

        private void linkLabelReadme_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowTxt("Readme-Abox.txt", ConfigurationSettings.GetValue(UpdaterArguments.UpdaterPath.ToString()));
        }
    }
}
