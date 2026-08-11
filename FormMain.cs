using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PhotoWalker
{
    public partial class FormMain : Form
    {
        bool firstTime = true;
        //List<StorageDevice> sdList = new List<StorageDevice>();
        BackgroundWorker deviceWatcherWorker;

        public FormMain()
        {
            InitializeComponent();

            Globals.ReadSettings();
            textTargetFolder.Text = Globals.settingsTargetFolder;
            checkRetainDuplicates.Checked = Globals.retainDuplicateFiles;
            checkCopyAllFiles.Checked = Globals.copyAllFiles;
            if (Globals.copyToOriginalFolders)
            {
                radioUseOriginalFolder.Checked = true;
            }
            else
            {
                radioUseDateFormatForFolders.Checked = true;
            }

            Helpers.ApplySkin(this);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            SQLHelper.SetDatabase(Globals.GarzaDeviceDatabase);
            menuFileOpenGarzaDatabase.Checked = true;
            this.Text = "Photo Walker (" + Globals.GarzaDeviceDatabase + ")";

            // turn on watcher for USB device insertion  / removal
            deviceWatcherWorker = new BackgroundWorker();
            deviceWatcherWorker.DoWork += DeviceWatcherWorker_DoWork;
            deviceWatcherWorker.RunWorkerAsync();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);

            if (firstTime)
            {
                firstTime = false;
                RefreshStorageDeviceList();
            }
        }

        public delegate void RefreshStorageDeviceListDelegate();

        private void RefreshStorageDeviceList()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new RefreshStorageDeviceListDelegate(RefreshStorageDeviceList));
                return;
            }
            else
            {
                List<int> newDevices = new List<int>();

                Cursor = Cursors.WaitCursor;
                Application.DoEvents();

                Globals.storageDevices.Clear();
                StorageDevice.LoadStorageDevicesFromDatabase();
                LoadLiveDevices();

                // check for new 
                for (int s = 0; s < Globals.storageDevices.Count; s++)
                {
                    if (Globals.storageDevices[s].id == -1)
                    {
                        newDevices.Add(s);
                    }
                }

                SaveStorageDevices();
                DisplayStorageDevices();
                UpdateStorageDeviceSummary();

                if (deviceInserted)
                {
                    deviceInserted = false;

                    // bring APP back to focus after auto play of file explorer from USB insertion 
                    // wait a couple seconds for USB to be detected and auto run to start
                    System.Threading.Thread.Sleep(2000);
                    this.WindowState = FormWindowState.Minimized;
                    this.Show();
                    this.WindowState = FormWindowState.Normal;
                }

                if (newDevices.Count == 1)
                {
                    DialogResult result = MessageBox.Show(
                        String.Format("A new device has been discovered. Would you like to do a quick scan now of it?\n\nDevice: {0}",
                                      Globals.storageDevices[newDevices[0]].identifier),
                        "Scan Now?",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // select storage device
                        PerformScan(Globals.storageDevices[newDevices[0]], FormScan.ScanType.QuickScan);
                    }
                }
                else if (newDevices.Count > 1)
                {
                    MessageBox.Show("Multiple new devices are available. We suggest you scan them soon toime soon.");
                }
                Cursor = Cursors.Default;
            }
        }

        #region Device Insertion and Remove Watcher Logic

        bool deviceInserted = false;

        private void DeviceInsertedEvent(object sender, EventArrivedEventArgs e)
        {
            ManagementBaseObject instance = (ManagementBaseObject)e.NewEvent["TargetInstance"];
            foreach (var property in instance.Properties)
            {
                Debug.WriteLine("Inserted " + property.Name + " = " + property.Value);
            }
            deviceInserted = true;
            RefreshStorageDeviceList();
        }

        private void DeviceRemovedEvent(object sender, EventArrivedEventArgs e)
        {
            ManagementBaseObject instance = (ManagementBaseObject)e.NewEvent["TargetInstance"];
            foreach (var property in instance.Properties)
            {
                Debug.WriteLine("Removed " + property.Name + " = " + property.Value);
            }
            RefreshStorageDeviceList();
        }

        private void DeviceWatcherWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            WqlEventQuery insertQuery = new WqlEventQuery("SELECT * FROM __InstanceCreationEvent WITHIN 2 WHERE TargetInstance ISA 'Win32_USBHub'");

            ManagementEventWatcher insertWatcher = new ManagementEventWatcher(insertQuery);
            insertWatcher.EventArrived += new EventArrivedEventHandler(DeviceInsertedEvent);
            insertWatcher.Start();

            WqlEventQuery removeQuery = new WqlEventQuery("SELECT * FROM __InstanceDeletionEvent WITHIN 2 WHERE TargetInstance ISA 'Win32_USBHub'");
            ManagementEventWatcher removeWatcher = new ManagementEventWatcher(removeQuery);
            removeWatcher.EventArrived += new EventArrivedEventHandler(DeviceRemovedEvent);
            removeWatcher.Start();
        }

        #endregion

        private void LoadLiveDevices()
        {
            List<StorageDevice> liveDevices = StorageDevice.LoadLiveStorageDevices();

            foreach (StorageDevice device in liveDevices)
            {
                StorageDevice sd = StorageDevice.FindStorageDevice(device.identifier);
                if (sd == null)
                {
                    sd = new StorageDevice();

                    sd.path = device.path;
                    sd.identifier = device.identifier;

                    sd.serialNumber = device.serialNumber;
                    sd.manufacturer = device.manufacturer;
                    sd.model = device.model;
                    sd.caption = device.caption;
                    sd.interfaceType = device.interfaceType;

                    Globals.storageDevices.Add(sd);
                }
                else
                {
                    sd.path = device.path;
                }
            }
        }

        private void SaveStorageDevices()
        {
            foreach (StorageDevice sd in Globals.storageDevices)
            {
                sd.UpsertIntoDatabase();
            }
        }

        private void DisplayStorageDevices()
        {
            listStorageDevices.Items.Clear();

            foreach (StorageDevice sd in Globals.storageDevices)
            {
                if (sd.hideDevice && !Globals.showHiddenDevices)
                {
                    continue;
                }

                ListViewItem lvi = new ListViewItem(sd.path);
                lvi.SubItems.Add(sd.interfaceType);
                lvi.SubItems.Add(sd.identifier);
                lvi.SubItems.Add(sd.friendlyName);

                if (sd.scanCompleted)
                {
                    lvi.SubItems.Add(sd.fullScan ? "Full" : "Quick");
                }
                else
                {
                    lvi.SubItems.Add("N/A");
                }

                lvi.SubItems.Add(sd.copyCompleted ? "Yes" : "No");

                if (sd.scanCompleted)
                {
                    lvi.SubItems.Add(String.Format("{0:n0}", sd.imageFolders));
                    lvi.SubItems.Add(String.Format("{0:n0}", sd.imageFiles));
                    lvi.SubItems.Add(FileHelpers.GetFormattedFileSize(sd.imageFileSize));
                    lvi.SubItems.Add(String.Format("{0:n0}", sd.imageFilesWithErrors));
                    lvi.SubItems.Add(String.Format("{0:n0}", sd.imageFoldersWithErrors));
                }

                lvi.Tag = sd;
                lvi.Selected = false;

                listStorageDevices.Items.Add(lvi);
            }
        }

        private void UpdateStorageDeviceSummary()
        {
            int imageFiles = 0;
            int imageFolders = 0;
            long imageFileSize = 0;

            int totalFiles = 0;
            int totalFolders = 0;
            long totalFileSize = 0;

            int devices = 0;

            foreach (StorageDevice sd in Globals.storageDevices)
            {
                if (sd.hideDevice && !Globals.showHiddenDevices)
                {
                    continue;
                }

                if (sd.dateCopied != DateTime.MinValue)
                {
                    devices++;
                }
                else if (sd.dateScanned != DateTime.MinValue)
                {
                    devices++;

                    imageFiles += sd.imageFiles;
                    imageFolders += sd.imageFolders;
                    imageFileSize += sd.imageFileSize;

                    totalFiles += sd.totalFiles;
                    totalFolders += sd.totalFolders;
                    totalFileSize += sd.totalFileSize;

                }

                if (devices == 0)
                {
                    labelImageFilesValue.Text = "N/A";
                    labelImageFolderValue.Text = "N/A";
                    labelImageFileSizeValue.Text = "N/A";
                    labelTotalFilesValue.Text = "N/A";
                    labelTotalFoldersValue.Text = "N/A";
                    labelTotalFileSizeValue.Text = "N/A";
                }
                else
                {
                    labelImageFilesValue.Text = String.Format("{0:n0}", imageFiles);
                    labelImageFolderValue.Text = String.Format("{0:n0}", imageFolders);
                    labelImageFileSizeValue.Text = FileHelpers.GetFormattedFileSize(imageFileSize);
                    labelTotalFilesValue.Text = String.Format("{0:n0}", totalFiles);
                    labelTotalFoldersValue.Text = String.Format("{0:n0}", totalFolders);
                    labelTotalFileSizeValue.Text = FileHelpers.GetFormattedFileSize(totalFileSize);
                }
            }
        }

        private void menuTest_Click(object sender, EventArgs e)
        {
            FormTest frm = new FormTest();
            frm.ShowDialog();
        }

        private void menuFileExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void menuContextReloadDevices_Click(object sender, EventArgs e)
        {
            RefreshStorageDeviceList();
        }

        private void listStorageDevices_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnFullScan.Enabled = btnQuickScan.Enabled = false;
            if (listStorageDevices.SelectedItems.Count == 1)
            {
                StorageDevice sd = (StorageDevice)listStorageDevices.SelectedItems[0].Tag;
                btnFullScan.Enabled = btnQuickScan.Enabled = !String.IsNullOrEmpty(sd.path);
            }
        }

        private void btnFullScan_Click(object sender, EventArgs e)
        {
            if (listStorageDevices.SelectedItems.Count != 1) return;
            StorageDevice sd = (StorageDevice)listStorageDevices.SelectedItems[0].Tag;

            PerformScan(sd, FormScan.ScanType.FullScan);
        }

        private void btnQuickScan_Click(object sender, EventArgs e)
        {
            if (listStorageDevices.SelectedItems.Count != 1) return;
            StorageDevice sd = (StorageDevice)listStorageDevices.SelectedItems[0].Tag;

            PerformScan(sd, FormScan.ScanType.QuickScan);
        }

        private void PerformScan(StorageDevice sd, FormScan.ScanType scanType)
        {
            if (String.IsNullOrEmpty(sd.path))
            {
                MessageBox.Show("Select a mounted drive and re-try scan.");
                return;
            }

            // validations
            string errMsg = "";
            string confirmMsg = "";
            //if (sd.copyCompleted)
            //{
            //    errMsg = "This device has already been copied. It's too late to scan it.";
            // }
            // else if
            if (sd.scanCompleted)
            {
                if (sd.fullScan)
                {
                    if (scanType == FormScan.ScanType.FullScan)
                    {
                        // full scan after full scan
                        confirmMsg = "This device has been scanned. Would you like to redo the scan?";
                    }
                    else
                    {
                        // full scan after quick scan
                        confirmMsg = "This device has already had a full scan. Are you sure you want to overwrite this with a quick scan?";
                    }
                }
                else
                {
                    if (scanType == FormScan.ScanType.QuickScan)
                    {
                        // quick scan over quick scan
                        confirmMsg = "This device has been scanned. Would you like to redo the scan?";
                    }
                    else
                    {
                        // full scan over quick scan
                        //confirmMsg = "This device has been scanned. Would you like to redo the scan?";
                    }
                }
            }

            if (errMsg != "")
            {
                MessageBox.Show(errMsg);
                return;
            }

            if (confirmMsg != "")
            {
                DialogResult pick = MessageBox.Show(confirmMsg, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (pick == DialogResult.No)
                {
                    return;
                }
            }

            // get friendly name if blank
            if (Globals.promptForFriendlyName)
            {
                FormFriendlyName frm2 = new FormFriendlyName(sd);
                DialogResult result = frm2.ShowDialog();
                if (result == DialogResult.OK)
                {
                    sd.friendlyName = frm2.friendlyName;
                }
            }

            // do the scan!
            FormScan frm = new FormScan(sd, scanType);
            DialogResult choice = frm.ShowDialog();
            if (choice == DialogResult.OK)
            {
                sd.UpsertIntoDatabase();
                DisplayStorageDevices();
                UpdateStorageDeviceSummary();
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog dlg = new FolderBrowserDialog();
            dlg.SelectedPath = textTargetFolder.Text;
            dlg.ShowNewFolderButton = true;
            dlg.Description = "Choose Target Folder";
            DialogResult choice = dlg.ShowDialog();
            if (choice == DialogResult.OK)
            {
                textTargetFolder.Text = dlg.SelectedPath;
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (listStorageDevices.SelectedItems.Count != 1) return;
            StorageDevice sd = (StorageDevice)listStorageDevices.SelectedItems[0].Tag;

            string errmsg = "";
            if (textTargetFolder.Text.Trim() == "")
                errmsg = "Target folder required";
            else if (!Directory.Exists(textTargetFolder.Text))
                errmsg = "Target folder does not exist.";
            else
            {
                if (radioUseOriginalFolder.Checked)
                {
                    string fullpath = Path.Combine(textTargetFolder.Text, sd.identifier);
                    if (Directory.Exists(fullpath))
                    {
                        DialogResult choice = MessageBox.Show("A folder for this storage device already exists under the target folder. Do you want to overwrite its contents?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                        if (choice == DialogResult.No) return;
                    }
                }
            }

            if (errmsg != "")
            {
                MessageBox.Show(this, errmsg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FormCopy.DuplicateType duplicateType =
                (Globals.retainDuplicateFiles) ? FormCopy.DuplicateType.Retain : PhotoWalker.FormCopy.DuplicateType.Overwrite;

            FormCopy.DuplicateCheckType duplicateCheckType =
                (Globals.quickDuplicateCheck)  ? FormCopy.DuplicateCheckType.Quick : PhotoWalker.FormCopy.DuplicateCheckType.Full;

            // copy storage device
            FormCopy frm = new FormCopy(sd,
                                        textTargetFolder.Text,
                                        radioUseOriginalFolder.Checked ? FormCopy.TargetFolderType.OriginalFolderNames
                                                                       : FormCopy.TargetFolderType.YearMonthFormat,
                                        duplicateType,
                                        duplicateCheckType);

            DialogResult result = frm.ShowDialog();
            if (result == DialogResult.OK)
            {
                sd.UpsertIntoDatabase();
                DisplayStorageDevices();
                UpdateStorageDeviceSummary();

                //set default target foilder
                Globals.settingsTargetFolder = textTargetFolder.Text;
                Globals.WriteSettings();
            }
        }

        private void textTargetFolder_TextChanged(object sender, EventArgs e)
        {
            btnCopy.Enabled = textTargetFolder.Text != "";
        }

        private void menuExport_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Choose Export File";
            ofd.Multiselect = false;
            ofd.Filter = "Comma Separated Values (CSV)|*.csv|Text File|*.txt";
            ofd.FileName = "PhotoWalker.csv";
            ofd.CheckFileExists = false;
            ofd.CheckPathExists = false;

            DialogResult choice = ofd.ShowDialog();
            if (choice == DialogResult.OK)
            {
                // open file for writing
                try
                {
                    string csv = CreateCsvContents();
                    File.WriteAllText(ofd.FileName, csv);

                    MessageBox.Show("File Saved", "Success");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to save to file: " + ofd.FileName + "\n\nError: " + ex.Message, "Error Saving File", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string CreateCsvContents()
        {
            StringBuilder clipboard = new StringBuilder(8192);

            clipboard.AppendLine("Type,FriendlyName,Path,Identifier,Type,Manufacturer,Model,Folders,Files,FileSize,BadFiles,BadFolders");

            foreach (ListViewItem lvi in listStorageDevices.Items)
            {
                StorageDevice sd = (StorageDevice)lvi.Tag;

                string path = (sd.interfaceType == "Folder") ? sd.path : "";
                string ln = String.Format($"{sd.interfaceType},{sd.friendlyName},{path},{sd.identifier},{sd.manufacturer},{sd.model},");
                if (sd.dateCopied != DateTime.MinValue)
                {
                    ln += String.Format($"{sd.foldersCopied},{sd.filesCopied},{sd.imageFileSize},{sd.filesCopiedWithErrors},{sd.foldersCopiedWithErrors}");
                }
                if (sd.dateScanned != DateTime.MinValue)
                {
                    ln += String.Format($"{sd.imageFolders},{sd.imageFiles},{sd.imageFileSize},{sd.imageFilesWithErrors},{sd.imageFoldersWithErrors}");
                }
                else
                {
                    ln += String.Format(",,,,");
                }
                clipboard.AppendLine(ln);
            }
            return clipboard.ToString();
        }

        private void menuContextClearScanResults_Click(object sender, EventArgs e)
        {
            ClearScanResults();
        }

        private void ClearScanResults()
        {
            if (listStorageDevices.SelectedItems.Count != 1) return;
            StorageDevice sd = (StorageDevice)listStorageDevices.SelectedItems[0].Tag;

            DialogResult choice = MessageBox.Show("Are you sure you want to clear the previous scan results?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (choice == DialogResult.Yes)
            {
                sd.ResetScanValues();
                sd.UpsertIntoDatabase();
                DisplayStorageDevices();
                UpdateStorageDeviceSummary();
            }
        }
        private void menuAddSourceFolder_Click(object sender, EventArgs e)
        {
            AddSourceFolder();
        }

        private void menuContextAddSourceFolder_Click(object sender, EventArgs e)
        {
            AddSourceFolder();
        }


        private void AddSourceFolder()
        {
            FolderBrowserDialog dlg = new FolderBrowserDialog();
            dlg.SelectedPath = "C:\\";
            dlg.Description = "Choose Source Folder";
            dlg.ShowNewFolderButton = true;
            DialogResult choice = dlg.ShowDialog();
            if (choice == DialogResult.OK)
            {
                // TODO - validate folder deosnt already exist
                // TODO - validate folder is not a child folder of an existing folder (exception is the C: drive)
                // TODO - create unique identifier for folder

                StorageDevice sd = new StorageDevice();
                sd.path = dlg.SelectedPath;
                sd.interfaceType = "Folder";
                sd.UpsertIntoDatabase();
                Globals.storageDevices.Add(sd);
                DisplayStorageDevices();
            }
        }

        private void menuDeviceTest_Click(object sender, EventArgs e)
        {
            FormDeviceTest frm = new FormDeviceTest();
            frm.ShowDialog();
        }

        private void menuContextShowHiddenDevices_Click(object sender, EventArgs e)
        {
            Globals.showHiddenDevices = !Globals.showHiddenDevices;
            Globals.WriteSettings();

            DisplayStorageDevices();
            UpdateStorageDeviceSummary();
        }

        private void menuContextMenu_Opening(object sender, CancelEventArgs e)
        {
            if (listStorageDevices.SelectedItems.Count == 0)
            {
                e.Cancel = true;
                return;
            }

            StorageDevice sd = (StorageDevice)listStorageDevices.SelectedItems[0].Tag;

            menuContextFullScan.Enabled = false;
            menuContextQuickScan.Enabled = false;

            if (sd.hideDevice)
            {
                menuContextHideDevice.Text = sd.hideDevice ? "Unhide Device" : "Hide Device";
            }

            if (Globals.showHiddenDevices)
            {
                menuContextShowHiddenDevices.Text = Globals.showHiddenDevices ? "Hide Hidden Devices" : "Show Hidden Devices";
            }


        }

        private void menuContextEditFriendlyName_Click(object sender, EventArgs e)
        {
            if (listStorageDevices.SelectedItems.Count == 0) return;
            StorageDevice sd = (StorageDevice)listStorageDevices.SelectedItems[0].Tag;

            FormFriendlyName frm = new FormFriendlyName(sd);
            DialogResult choice = frm.ShowDialog();
            if (choice == DialogResult.OK)
            {
                sd.friendlyName = frm.friendlyName;
                sd.UpsertIntoDatabase();
                DisplayStorageDevices();
            }
        }

        private void menuContextHideDevice_Click(object sender, EventArgs e)
        {
            if (listStorageDevices.SelectedItems.Count == 0) return;

            DialogResult choice = MessageBox.Show("Are you sure you want to toggle the flag hiding the selected storage devices?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (choice == DialogResult.No)
            {
                return;
            }

            foreach (ListViewItem lvi in listStorageDevices.SelectedItems)
            {
                StorageDevice sd = (StorageDevice)lvi.Tag;
                sd.hideDevice = !sd.hideDevice;
                sd.UpsertIntoDatabase();
                DisplayStorageDevices();
                UpdateStorageDeviceSummary();
            }
        }

        private void menuFileOptions_Click(object sender, EventArgs e)
        {

        }

        private void menuFileRefresh_Click(object sender, EventArgs e)
        {
            RefreshStorageDeviceList();
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormShowFileData f = new FormShowFileData();
            f.ShowDialog();
        }

        private void menuDelete_Click(object sender, EventArgs e)
        {
            FormDelete f = new FormDelete();
            f.ShowDialog();
        }

        private void menuFileOpenGarzaDatabase_Click(object sender, EventArgs e)
        {
            SQLHelper.SetDatabase(Globals.GarzaDeviceDatabase);
            RefreshStorageDeviceList();
            menuFileOpenGarzaDatabase.Checked = true;
            menuFileOpenEricksonDatabase.Checked = false;
            this.Text = "Photo Walker (" + Globals.GarzaDeviceDatabase + ")";
        }

        private void menuFileOpenEricksonDatabase_Click(object sender, EventArgs e)
        {
            SQLHelper.SetDatabase(Globals.EricksonDeviceDatabase);
            RefreshStorageDeviceList();
            menuFileOpenGarzaDatabase.Checked = false;
            menuFileOpenEricksonDatabase.Checked = true;
            this.Text = "Photo Walker (" + Globals.EricksonDeviceDatabase + ")";

        }

        private void listStorageDevices_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            //Fills one solid background for each cell.
            using (SolidBrush backBrush = new SolidBrush(Globals.BackColor_ListViewHeader))
            {
                e.Graphics.FillRectangle(backBrush, e.Bounds);
            }
            //Draw the borders for the header around each cell.
            using (Pen backBrush = new Pen(Globals.BackColor_ListViewHeader))
            {
                e.Graphics.DrawRectangle(backBrush, e.Bounds);
            }
            using (SolidBrush foreBrush = new SolidBrush(Globals.BackColor_ListViewHeaderText))
            {
                //Since e.Header.TextAlign returns 'HorizontalAlignment' with values of (Right, Center, Left).  
                //DrawString uses 'StringAlignment' with values of (Near, Center, Far). 
                //We must translate these and setup a vertical alignment that doesn't exist in DrawListViewColumnHeaderEventArgs.
                StringFormat stringFormat = GetStringFormat(e.Header.TextAlign);

                //Do some padding, since these draws right up next to the border for Left/Near.  Will need to change this if you use Right/Far
                Rectangle rect = e.Bounds; rect.X += 2;
                e.Graphics.DrawString(e.Header.Text, e.Font, foreBrush, rect, stringFormat);
            }
        }


        private StringFormat GetStringFormat(HorizontalAlignment ha)
        {
            StringAlignment align;

            switch (ha)
            {
                case HorizontalAlignment.Right:
                    align = StringAlignment.Far;
                    break;
                case HorizontalAlignment.Center:
                    align = StringAlignment.Center;
                    break;
                default:
                    align = StringAlignment.Near;
                    break;
            }

            return new StringFormat()
            {
                Alignment = align,
                LineAlignment = StringAlignment.Center
            };
        }

        private void listStorageDevices_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            Brush brush = new SolidBrush(Globals.BackColor_ListView);
            // Draw the background of the ListViewBackground
            if ((e.Item.Selected))
            {
                brush = new SolidBrush(Globals.BackColor_ListView_Selected);
            }
            e.Graphics.FillRectangle(brush, e.Bounds); // Regular background
        }

        private void listStorageDevices_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            Brush foreground = new SolidBrush(Globals.ForeColor_ListView);
            e.Graphics.DrawString(e.SubItem.Text, e.SubItem.Font, foreground, e.Bounds);
        }

        private void menuOptionsSettings_Click(object sender, EventArgs e)
        {
            FormSettings frm = new FormSettings();
            frm.ShowDialog();
        }

        private void menuContextDeleteItem_Click(object sender, EventArgs e)
        {
            if (listStorageDevices.SelectedItems.Count == 0) return;

            DialogResult choice = MessageBox.Show("Are you sure you want to delete the selected storage devices?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (choice == DialogResult.No)
            {
                return;
            }

            foreach (ListViewItem lvi in listStorageDevices.SelectedItems)
            {
                StorageDevice sd = (StorageDevice)lvi.Tag;

                SQLHelper.DeleteRow("StorageDevices", sd.id);
                Globals.storageDevices.Remove(sd);
                listStorageDevices.Items.Remove(listStorageDevices.SelectedItems[0]);
            }
            UpdateStorageDeviceSummary();
        }
    }
}
