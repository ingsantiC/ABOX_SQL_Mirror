namespace AboxFormsSetup
{
    using System;    
    using System.Windows.Forms;
    using CommonSetup;

    public partial class SummaryForm : Form
    {
        public SummaryForm()
        {
            InitializeComponent();

            linkAbox.Text = ConfigurationSettings.GetValue("LinkAbox");
            linkAbox.Links.Add(0, linkAbox.Text.Length, ConfigurationSettings.GetValue("LinkAbox"));
            

            linkSite1.Text = ConfigurationSettings.GetValue("LinkSite1");
            linkSite1.Links.Add(0, linkSite1.Text.Length, string.Format("http://{0}", linkSite1.Text));


            var link2 = ConfigurationSettings.GetValue("LinkSite2");

            if (!string.IsNullOrEmpty(link2))
            {
                this.linkSite2.Text = link2;
                linkSite2.Links.Add(0, linkSite2.Text.Length, string.Format("http://{0}", linkSite2.Text));
            }
            else
            {
                linkSite2.Visible = false;
            }

            var link3 = ConfigurationSettings.GetValue("LinkSite3");

            if (!string.IsNullOrEmpty(link3))
            {
                this.linkSite3.Text = link3;
                linkSite3.Links.Add(0, linkSite3.Text.Length, string.Format("http://{0}",linkSite3.Text));
            }
            else
            {
                linkSite3.Visible = false;
            }
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void linkSite1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(e.Link.LinkData.ToString());
        }

        private void linkSite2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(e.Link.LinkData.ToString());
        }

        private void linkSite3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(e.Link.LinkData.ToString());
        }

        private void linkAbox_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(e.Link.LinkData.ToString());
        }
    }
}
