using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhotoWalker
{
    public partial class FormShowFileData : Form
    {
        public FormShowFileData()
        {
            InitializeComponent();
            Helpers.ApplySkin(this);
        }

        private void buttonBrowseFile1_Click(object sender, EventArgs e)
        {
            OpenFileDialog fd = new OpenFileDialog();
            fd.CheckFileExists = true;
            fd.CheckPathExists = true;
            fd.FileName = textFile1.Text;
            fd.Title = "Choose Image 1";
            fd.Filter = "Image Files(*.BMP;*.JPG;*.JPEG;*.GIF;*.PNG;*.TIF)|*.BMP;*.JPG;*.JPEG;*.GIF;*.PNG;*.TIF|All files (*.*)|*.*";
            DialogResult choice = fd.ShowDialog();
            if (choice == DialogResult.OK)
            {
                textFile1.Text = fd.FileName;
            }
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            listFile1.Items.Clear();
            listFile2.Items.Clear();


            listFile1.Items.Add(textFile1.Text);
            bool validFile1 = FileHelpers.IsValidImage(textFile1.Text);
            listFile1.Items.Add("Valid FileHelpers file: " + validFile1.ToString());
            if (validFile1)
            {
                DateTime? pictureTakenTime = FileHelpers.GetPictureTakenTime(textFile1.Text);
                listFile1.Items.Add("Picture Taken: " + pictureTakenTime.ToString());
                string hashStr1 = FileHelpers.GetMd5Hash(textFile1.Text);
                listFile1.Items.Add("Hash: " + hashStr1);
            }

            listFile2.Items.Add(textFile2.Text);
            bool validFile2 = FileHelpers.IsValidImage(textFile2.Text);
            listFile2.Items.Add("Valid image file: " + validFile2.ToString());
            if (validFile2)
            {
                DateTime? pictureTakenTime2 = FileHelpers.GetPictureTakenTime(textFile2.Text);
                listFile2.Items.Add("Picture Taken: " + pictureTakenTime2.ToString());
                string hashStr2 = FileHelpers.GetMd5Hash(textFile2.Text);
                listFile2.Items.Add("Hash: " + hashStr2);
            }
        }

        private void buttonBrowse2_Click(object sender, EventArgs e)
        {
            OpenFileDialog fd = new OpenFileDialog();
            fd.CheckFileExists = true;
            fd.CheckPathExists = true;
            fd.FileName = textFile2.Text;
            fd.Title = "Choose Image 2";
            fd.Filter = "Image Files(*.BMP;*.JPG;*.JPEG;*.GIF;*.PNG;*.TIF)|*.BMP;*.JPG;*.JPEG;*.GIF;*.PNG;*.TIF|All files (*.*)|*.*";
            DialogResult choice = fd.ShowDialog();
            if (choice == DialogResult.OK)
            {
                textFile2.Text = fd.FileName;
            }

        }
    }
}
