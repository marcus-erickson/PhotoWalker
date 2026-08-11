using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Management;
using System.Globalization;

namespace PhotoWalker
{
    public partial class FormTest : Form
    {
        public Dictionary<String, FileExtension> imageExtensionDictionary = new Dictionary<string, FileExtension>();
        public int totalFileCount = 0;
        public int totalFolderCount;

        public int imageFileCount = 0;
        public int imageFolderCount = 0;
        public long imageFileSize = 0;

        public Dictionary<int, int> imageByYearDictionary = new Dictionary<int, int>();
        public long startTicks = 0;
        public long stopTicks = 0;


        public FormTest()
        {
            InitializeComponent();
            Helpers.ApplySkin(this);
        }

        private void buttonStartCrawl_Click(object sender, EventArgs e)
        {
            try
            {
                startTicks = System.Environment.TickCount;

                imageExtensionDictionary.Clear();
                totalFileCount = 0;
                totalFolderCount = 0;
                imageFolderCount = 0;
                imageFileCount = 0;
                imageFileSize = 0;

                listFolders.Items.Clear();
                Cursor = Cursors.WaitCursor;
                Application.DoEvents();

                CrawlFolder(textStartFolders.Text);

            }
            finally
            {
                stopTicks = System.Environment.TickCount;

                listFolders.Items.Add(String.Format( "Total folders: {0:n0}", totalFolderCount));
                listFolders.Items.Add(String.Format( "Total files:   {0:n0}", totalFileCount));
                listFolders.Items.Add(String.Format( "Image folders: {0:n0}", imageFolderCount));
                listFolders.Items.Add(String.Format( "Image files: {0:n0}", imageFileCount));
                listFolders.Items.Add(String.Format( "Image size:  {0}", FileHelpers.GetFormattedFileSize(imageFileSize)));
                listFolders.Items.Add("Image Extensions: " + imageExtensionDictionary.Count);
                listFolders.Items.Add("----");

                // show image info by extension
                foreach (var fileExt in imageExtensionDictionary)
                {
                    FileExtension fe = (FileExtension)fileExt.Value;
                    listFolders.Items.Add(String.Format( "{0} - {1:n0} files, {2} size", fe.extension, fe.count, FileHelpers.GetFormattedFileSize(fe.totalSize)));
                }
                listFolders.Items.Add("Extension count: " + imageExtensionDictionary.Count);
                listFolders.Items.Add("----");


                // show image info by year
                if (!checkQuickScan.Checked)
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

                // final update of status labels
                labelFoldersProcessed.Text = totalFolderCount + " folders processed";
                labelTimeElapsed.Text = elapsedTime + " seconds";


                foreach (var fileExt in imageExtensionDictionary)


                    listFolders.SelectedIndex = ndx;

                Cursor = Cursors.Default;
            }
        }

        void CrawlFolder(string parentFolder)
        {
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

                int imageCount = 0;
                foreach (string f in Directory.GetFiles(parentFolder))
                {
                    try
                    {
                        totalFileCount++;

                        // just count image files for now
                        if (FileHelpers.IsImageFile(f) && FileHelpers.IsValidImage(f))
                        {
                            FileInfo fileInfo = new FileInfo(f);
                            if (!fileInfo.Attributes.HasFlag(FileAttributes.Hidden) && !fileInfo.Attributes.HasFlag(FileAttributes.System))
                            {
                                // Quick Scan we by pass counting images by date
                                // if there is an error loading the image then we skip the file an dodnt count it
                                if (!checkQuickScan.Checked)
                                {
                                    DateTime imageCreatedTime = FileHelpers.GetMinimumImageTimeStamp(f);
                                    int year = imageCreatedTime.Year;

                                    int yearCount = 1;
                                    imageByYearDictionary.TryGetValue(year, out yearCount); // get count if this year already exists
                                    imageByYearDictionary[year] = ++yearCount; // upsert
                                }

                                imageCount++;
                                if (imageCount == 1) imageFolderCount++;

                                imageFileCount++;
                                imageFileSize += fileInfo.Length;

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
                    }
                    catch (Exception ex )
                    {
                        Debug.WriteLine(String.Format("{0} - Error: {1}", f, ex.Message));
                    }
                }

                foreach (string childFolder in Directory.GetDirectories(parentFolder))
                {
                    try
                    {
                        // check blacklist
                        if (!Globals.blacklistFolders.Contains(parentFolder.ToUpper()))
                        {
                            DirectoryInfo di = new DirectoryInfo(childFolder);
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
            catch (Exception ex)
            {
                int ndx = listFolders.Items.Add("Error: " + ex.Message  );
                listFolders.SelectedIndex = ndx;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnImageFileBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.FileName = textImageFile.Text;
            ofd.Title = "Choose Image";
            ofd.Filter = "Image Files(*.BMP;*.JPG;*.JPEG;*.GIF;*.PNG;*.TIF)|*.BMP;*.JPG;*.JPEG;*.GIF;*.PNG;*.TIF|All files (*.*)|*.*";
            DialogResult choice = ofd.ShowDialog();
            if (choice == DialogResult.OK)
            {
                textImageFile.Text = ofd.FileName;
            }
        }

        private void btnLoadImageFile_Click(object sender, EventArgs e)
        {
            if (textImageFile.Text == "") return;
            try
            {
                Cursor = Cursors.Default;
                listImageFileData.Items.Clear();

                pictureImageFile.Image = new Bitmap(textImageFile.Text);

                // Get the PropertyItems property from image.
                PropertyItem[] propItems = pictureImageFile.Image.PropertyItems;

                // For each PropertyItem in the array, display the ID, type, and length.
                listImageFileData.Items.Add("Property count: " + propItems.Count().ToString());
                foreach (PropertyItem propItem in propItems)
                {
                    string p = String.Format("Id: {1:x} Type: {0}", propItem.Type, propItem.Id);
                    listImageFileData.Items.Add(p);

                    if (propItem.Id == 0x0132)
                    {
                        System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
                        string text = encoding.GetString(propItem.Value, 0, propItem.Len - 1);
                        CultureInfo provider = CultureInfo.InvariantCulture;
                        DateTime dateCreated = DateTime.ParseExact(text, "yyyy:MM:d H:m:s", provider);
                        listImageFileData.Items.Add(dateCreated.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void buttonLoadDrive_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                listDriveInfo.Items.Clear();

                DriveInformation di = FileHelpers.GetDriveInformation(comboDrives.Text);
                string s = di.identifier;
                if (s != null)
                {
                    listDriveInfo.Items.Add(FileHelpers.GetDriveInformation(comboDrives.Text));
                }
                else
                {
                    listDriveInfo.Items.Add(comboDrives.Text + " not found" ) ;
                }

                
                                ManagementObjectSearcher theSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive"); //);

                                foreach (ManagementObject currentObject in theSearcher.Get())
                                {
                                    ManagementObject theSerialNumberObjectQuery = new ManagementObject("Win32_PhysicalMedia.Tag='" + currentObject["DeviceID"] + "'");

                                    listDriveInfo.Items.Add("==========");
                                    listDriveInfo.Items.Add("Name: " + currentObject["Name"]);
                                    listDriveInfo.Items.Add("Caption: " + currentObject["Caption"]); 
                                    listDriveInfo.Items.Add("Description: " + currentObject["Description"]);
                                    listDriveInfo.Items.Add("DeviceID: " + currentObject["DeviceID"]);
                                    listDriveInfo.Items.Add("InterfaceType: " + currentObject["InterfaceType"]);

                                    // get the hardware serial no.
                                    string serialNo = "None";
                                    if (currentObject["SerialNumber"] != null)
                                        serialNo = currentObject["SerialNumber"].ToString();

                                    listDriveInfo.Items.Add("Serial Number: " + serialNo);

                                }
                


            }
            catch (Exception ex )
            {
                listDriveInfo.Items.Add("Error: " + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void buttonCopyFile_Click(object sender, EventArgs e)
        {
            if (textImageFile.Text == "") return;

            string targetfname = Path.GetFileName(textImageFile.Text);
            string targetFilePath = Path.Combine("C:\\logs", targetfname);


            // copy file
            LocalDriveHelpers.FileFastCopy(textImageFile.Text, targetFilePath);
            LocalDriveHelpers.FileCopyTimestamps(textImageFile.Text, targetFilePath);

            // reset datestamp
        }

        private void buttonBrowse2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.FileName = textPath.Text;
            ofd.Title = "Choose File";
            ofd.Filter = "All files (*.*)|*.*";
            DialogResult choice = ofd.ShowDialog();
            if (choice == DialogResult.OK)
            {
                textPath.Text = ofd.FileName;
            }
        }

        private void buttonProcessPath_Click(object sender, EventArgs e)
        {
            if (textPath.Text == "") return;

            string d = textPath.Text;

            do
            {
                listPathPieces.Items.Add(d);
                d = Path.GetDirectoryName(d);
            } while (!String.IsNullOrEmpty(d));
        }
    }
}
