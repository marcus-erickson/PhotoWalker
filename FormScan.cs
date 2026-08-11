using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhotoWalker
{
    public partial class FormScan : Form
    {
        public bool firstTime = true;
        public bool cancelScan = false;
        public ScanType scanType;
        public long startTicks;

        StorageDevice sd;

        public DateTime scanTime = DateTime.MinValue;
        public int totalFileCount = 0;
        public int totalFolderCount = 0;
        public long totalFileSize = 0;
        public int imageFolderCount = 0;
        public int imageFileCount = 0;
        public long imageFileSize = 0;
        public int imageFilesWithErrors = 0;
        public int imageFoldersWithErrors = 0;
        public Dictionary<String, FileExtension> imageExtensionDictionary = new Dictionary<string, FileExtension>();
        public Dictionary<int, int> imageByYearDictionary = new Dictionary<int, int>();

        public enum ScanType
        {
            QuickScan = 0,
            FullScan = 1
        };

        public FormScan( StorageDevice sd, ScanType scanType)
        {
            InitializeComponent();
            Helpers.ApplySkin(this);

            this.sd = sd;

            // create thread - kick off scan
            textPath.Text = sd.path;

            if ( textPath.Text.EndsWith(":"))
            {
                textPath.Text += "\\";
            }

            textIdentifier.Text = sd.identifier;

            this.scanType = scanType;
            checkQuickScan.Checked = (scanType == ScanType.QuickScan);
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);

            if (firstTime)
            {
                firstTime = false; // prevent re-entry

                try
                {
                    Cursor = Cursors.WaitCursor;

                    scanTime = DateTime.Now;

                    StartScan();

                    btnCancelScan.Enabled = false;
                    btnClose.Enabled = true;
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }


        public void StartScan()
        {
            try
            {
                cancelScan = false;
                startTicks = System.Environment.TickCount;

                imageExtensionDictionary.Clear();
                imageByYearDictionary.Clear();
                totalFileCount = 0;
                totalFolderCount = 0;
                totalFileSize = 0;
                imageFolderCount = 0;
                imageFileCount = 0;
                imageFileSize = 0;
                imageFoldersWithErrors = 0;
                imageFilesWithErrors = 0;

                listFolders.Items.Clear();

                CrawlFolder(textPath.Text);
            }
            finally
            {
                long stopTicks = System.Environment.TickCount;

                listFolders.Items.Add(String.Format("Total folders: {0:n0}", totalFolderCount));
                listFolders.Items.Add(String.Format("Total files:   {0:n0}", totalFileCount));
                listFolders.Items.Add(String.Format("Total file Size:   {0:n0}", totalFileSize));
                listFolders.Items.Add(String.Format("Image folders: {0:n0}", imageFolderCount));
                listFolders.Items.Add(String.Format("Image files: {0:n0}", imageFileCount));
                listFolders.Items.Add(String.Format("Image size:  {0}", FileHelpers.GetFormattedFileSize(imageFileSize)));
                listFolders.Items.Add(String.Format("Bad Image files: {0:n0}", imageFilesWithErrors));
                listFolders.Items.Add(String.Format("Bad Folders: {0:n0}", imageFoldersWithErrors));
                listFolders.Items.Add("Image Extensions: " + imageExtensionDictionary.Count);
                listFolders.Items.Add("----");

                // show image info by extension
                foreach (var fileExt in imageExtensionDictionary)
                {
                    FileExtension fe = (FileExtension)fileExt.Value;
                    listFolders.Items.Add(String.Format("{0} - {1:n0} files, {2} size", fe.extension, fe.count, FileHelpers.GetFormattedFileSize(fe.totalSize)));
                }
                listFolders.Items.Add("Extension count: " + imageExtensionDictionary.Count);
                listFolders.Items.Add("----");

                // show image info by year
                if (scanType == ScanType.FullScan)
                {
                    foreach (KeyValuePair<int, int> kvp in imageByYearDictionary)
                    {
                        listFolders.Items.Add(String.Format("Year: {0} - image files: {1}", kvp.Key, kvp.Value));
                    }
                    listFolders.Items.Add("----");
                }

                // summary info
                double elapsedTime = (stopTicks - startTicks) / 1000;
                int ndx = listFolders.Items.Add("Scan Time: " + elapsedTime + " sec");
                listFolders.SelectedIndex = ndx;

                // final update of status labels
                labelFoldersProcessed.Text = totalFolderCount + " folders processed";
                labelTimeElapsed.Text = elapsedTime + " seconds";

                Application.DoEvents();

                MessageBox.Show(cancelScan ? "Scan Cancelled" : "Scan Completed", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.None;
            }
        }

        void CrawlFolder(string parentFolder)
        {
            bool badFolderCounted = false;

            try
            {
                totalFolderCount++;
                if (totalFolderCount % 50 == 0)
                {
                    labelFoldersProcessed.Text = totalFolderCount + " folders processed";

                    long stopTicks = System.Environment.TickCount;
                    double elapsedTime = (stopTicks - startTicks) / 1000;

                    labelTimeElapsed.Text = elapsedTime + " seconds";
                    Application.DoEvents();
                }

                try
                {
                    int imageCount = 0;

                    foreach (string f in Directory.GetFiles(parentFolder))
                    {
                        try
                        {
                            if (cancelScan) break;

                            FileInfo fileInfo = new FileInfo(f);

                            if ( ! Globals.ignoreSystemAndHiddenFiles ||
                                 (!fileInfo.Attributes.HasFlag(FileAttributes.Hidden) && !fileInfo.Attributes.HasFlag(FileAttributes.System)))
                            {
                                totalFileCount++;
                                totalFileSize += fileInfo.Length;

                                if (FileHelpers.IsImageFile(f) && FileHelpers.IsValidImage(f))
                                {
                                    // Quick Scan we by pass counting images by date
                                    // if there is an error loading the image then we skip the file an dodnt count it
                                    if (!checkQuickScan.Checked)
                                    {
                                        try
                                        {
                                            DateTime imageCreatedTime = FileHelpers.GetMinimumImageTimeStamp(f);
                                            int year = imageCreatedTime.Year;

                                            int yearCount = 1;
                                            imageByYearDictionary.TryGetValue(year, out yearCount); // get count if this year already exists
                                            imageByYearDictionary[year] = ++yearCount; // upsert
                                        }
                                        catch (Exception ex)
                                        {
                                            imageFilesWithErrors++;
                                            listFolders.Items.Add(String.Format("Error Loading Image File {0} - Error: {1}", f, ex.Message));
                                            continue; // dont process file
                                        }
                                    }

                                    imageCount++;
                                    if (imageCount == 1) imageFolderCount++;

                                    imageFileCount++;
                                    imageFileSize += fileInfo.Length;
                                }

                                // count file extensions
                                string ext = Path.GetExtension(f).ToUpper();
                                FileExtension fileExtension = null;
                                if (imageExtensionDictionary.TryGetValue(ext, out fileExtension))
                                {
                                    fileExtension.count++;
                                    fileExtension.totalSize += fileInfo.Length;
                                }
                                else
                                {
                                    fileExtension = new FileExtension();
                                    fileExtension.count = 1;
                                    fileExtension.totalSize = fileInfo.Length;
                                    fileExtension.extension = ext;

                                    imageExtensionDictionary.Add(ext, fileExtension);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            imageFilesWithErrors++;
                            Debug.WriteLine(String.Format("{0} - Error: {1}", f, ex.Message));
                        }
                    }
                }
                catch (Exception ex)
                {
                    imageFoldersWithErrors++;
                    badFolderCounted = true;

                    Debug.WriteLine(String.Format("{0} - Error processing files in folder: {1}", parentFolder, ex.Message));
                }

                try
                { 
                    foreach (string childFolder in Directory.GetDirectories(parentFolder))
                    {
                        if (cancelScan) break;

                        DirectoryInfo di = new DirectoryInfo(childFolder);
                        if (!Globals.ignoreSystemAndHiddenFiles ||
                             (!di.Attributes.HasFlag(FileAttributes.Hidden) && !di.Attributes.HasFlag(FileAttributes.System)))
                        {
                            try
                            {
                                // check blacklist
                                if (!Globals.blacklistFolders.Contains(childFolder.ToUpper()))
                                {
                                    if (!di.Attributes.HasFlag(FileAttributes.Hidden) && !di.Attributes.HasFlag(FileAttributes.System))
                                    {
                                        CrawlFolder(childFolder); ;
                                    }
                                }
                            }
                            catch
                            { }
                        }
                    }
                }
                catch (Exception ex)
                {
                    if ( ! badFolderCounted ) imageFoldersWithErrors++;

                    Debug.WriteLine(String.Format("{0} - Error processing child folders in folder: {1}", parentFolder, ex.Message));
                }

            }
            catch (Exception ex)
            {
                int ndx = listFolders.Items.Add("Error: " + ex.Message);
                listFolders.SelectedIndex = ndx;
            }
        }

        private void btnCancelScan_Click(object sender, EventArgs e)
        {
            listFolders.Items.Add("Scan Cancelled");

            cancelScan = true;
            btnCancelScan.Enabled = false;
            btnClose.Enabled = true;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (!cancelScan)
            {
                sd.dateScanned = scanTime;
                sd.fullScan = (scanType == ScanType.FullScan);

                sd.totalFiles = this.totalFileCount;
                sd.totalFolders = this.totalFolderCount;
                sd.totalFileSize = this.totalFileSize;
                sd.imageFiles = this.imageFileCount;
                sd.imageFolders = this.imageFolderCount;
                sd.imageFileSize = this.imageFileSize;
                sd.imageFilesWithErrors = this.imageFilesWithErrors;
                sd.imageFoldersWithErrors = this.imageFoldersWithErrors;

                // TODO: copy file extensions
                // TODO: copy years

                this.DialogResult = DialogResult.OK;
            }
            else
            {
                this.DialogResult = DialogResult.Cancel;
            }

            this.Close();
        }
    }
}
