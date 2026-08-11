using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhotoWalker
{
    public partial class FormDelete : Form
    {
        public FormDelete()
        {
            InitializeComponent();

            Helpers.ApplySkin(this);

        }

        private void buttonBrowse_Click(object sender, EventArgs e)
        {

        }

        private void buttonProcess_Click(object sender, EventArgs e)
        {
            listStatus.Items.Clear();
            Application.DoEvents();
            Cursor = Cursors.WaitCursor;

            FileCrawler fileCrawler = new FileCrawler();

            fileCrawler.fileProcessor = FileProcessor;
            fileCrawler.folderProcessor = FolderProcessor;

            listStatus.Items.Add("Starting...");
            fileCrawler.CrawlFolder(textFolder.Text);
            listStatus.Items.Add("Complete");

            Cursor = Cursors.Default;   
        }

        int count = 0;
        public bool FileProcessor(string filepath)
        {
            count++;
            if (count % 20 == 0)
            {
                Application.DoEvents();
            }

            if (FileHelpers.IsImageFile(filepath))
            {
                if (FileHelpers.IsValidImage(filepath))
                {
                    //listStatus.Items.Add("    IMAGE: " + filepath);
                }
                else
                {
                    File.Delete(filepath);
                    int x = listStatus.Items.Add("    INVALID IMAGE: " + filepath);
                    listStatus.SelectedIndex = x;
                }
            }
            else
            {
                if (!FileHelpers.IsVideoFile(filepath))
                {
                    File.Delete(filepath);
                    int x = listStatus.Items.Add("    NOT IMAGE: " + filepath);
                    listStatus.SelectedIndex = x;
                }
            }
            return false;
        }
        public bool FolderProcessor(string folderPath)
        {
            //listStatus.Items.Add(folderPath );
            return false;
        }
    }
}
