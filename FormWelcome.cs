using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhotoWalker
{
    public partial class FormWelcome : Form
    {
        public FormWelcome()
        {
            InitializeComponent();
            Helpers.ApplySkin(this);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            checkImageFiles.Checked = Globals.copyImageFiles;
            checkVideoFiles.Checked = Globals.copyVideoFiles;
            checkOfficeFiles.Checked = Globals.copyOfficeFiles;
            checkAudioFiles.Checked = Globals.copyAudioFiles;
            checkAllFiles.Checked = Globals.copyAllFiles;
        }

        private void linkCLose_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Globals.copyImageFiles = checkImageFiles.Checked;
            Globals.copyVideoFiles = checkVideoFiles.Checked;
            Globals.copyOfficeFiles = checkOfficeFiles.Checked;
            Globals.copyAudioFiles = checkAudioFiles.Checked;
            Globals.copyAllFiles = checkAllFiles.Checked;

            Globals.WriteSettings();
            this.Close();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            FormMain frm = new FormMain();
            this.Hide();
            frm.ShowDialog();

            this.Close();
        }

        private void LinkClose_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult option = MessageBox.Show("Are you sure you want to exit Photo Walker?", "Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (option == DialogResult.OK)
            {
                Globals.closeAfterWelcome = true;
                this.Close();
            }
        }
    }
}
