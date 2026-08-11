using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhotoWalker
{
    public partial class FormFriendlyName : Form
    {
        public string friendlyName = "";
        public FormFriendlyName( StorageDevice sd )
        {
            InitializeComponent();
            Helpers.ApplySkin(this);

            friendlyName = sd.friendlyName;
            textName.Text = sd.friendlyName;

            labelDescription1.Text = sd.interfaceType;
            labelDescription2.Text = sd.identifier;
            labelDescription3.Text = "";
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (textName.Text.Trim() == "")
                DialogResult = DialogResult.Cancel;
            else
            {
                friendlyName = textName.Text;
                DialogResult = DialogResult.OK;
            }
        }
    }
}
