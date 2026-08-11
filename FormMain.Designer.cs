
namespace PhotoWalker
{
    partial class FormMain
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
            this.components = new System.ComponentModel.Container();
            this.menuMain = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileOpenGarzaDatabase = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileOpenEricksonDatabase = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripSeparator();
            this.menuFileAddSourceFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripSeparator();
            this.menuFileRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripSeparator();
            this.menuFileExport = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileOptions = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.menuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDeviceTest = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTest = new System.Windows.Forms.ToolStripMenuItem();
            this.showToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOptions = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOptionsSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.labelStorageDevices = new System.Windows.Forms.Label();
            this.listStorageDevices = new System.Windows.Forms.ListView();
            this.colPath = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDriveType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFriendlyName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colScanType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCopied = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFolderCount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFileCount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFileSize = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBadFolders = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBadFiles = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.menuContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuContextAddSourceFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.menuContextEditFriendlyName = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
            this.menuContextFullScan = new System.Windows.Forms.ToolStripMenuItem();
            this.menuContextQuickScan = new System.Windows.Forms.ToolStripMenuItem();
            this.menuContextClearScanResults = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuContextDeleteItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem8 = new System.Windows.Forms.ToolStripSeparator();
            this.menuContextHideDevice = new System.Windows.Forms.ToolStripMenuItem();
            this.menuContextShowHiddenDevices = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.menuContextReloadDevices = new System.Windows.Forms.ToolStripMenuItem();
            this.btnFullScan = new System.Windows.Forms.Button();
            this.btnQuickScan = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.labelTargetFolder = new System.Windows.Forms.Label();
            this.textTargetFolder = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.radioUseOriginalFolder = new System.Windows.Forms.RadioButton();
            this.radioUseDateFormatForFolders = new System.Windows.Forms.RadioButton();
            this.checkRetainDuplicates = new System.Windows.Forms.CheckBox();
            this.labelImageFiles = new System.Windows.Forms.Label();
            this.labelImageFilesValue = new System.Windows.Forms.Label();
            this.labelImageFolders = new System.Windows.Forms.Label();
            this.labelImageFolderValue = new System.Windows.Forms.Label();
            this.labelImageFileSize = new System.Windows.Forms.Label();
            this.labelImageFileSizeValue = new System.Windows.Forms.Label();
            this.groupCopy = new System.Windows.Forms.GroupBox();
            this.checkCopyAllFiles = new System.Windows.Forms.CheckBox();
            this.labelTotalFileSizeValue = new System.Windows.Forms.Label();
            this.labelTotalFileSize = new System.Windows.Forms.Label();
            this.labelTotalFoldersValue = new System.Windows.Forms.Label();
            this.labelTotalFolders = new System.Windows.Forms.Label();
            this.labelTotalFilesValue = new System.Windows.Forms.Label();
            this.labelTotalFiles = new System.Windows.Forms.Label();
            this.menuMain.SuspendLayout();
            this.menuContextMenu.SuspendLayout();
            this.groupCopy.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuMain
            // 
            this.menuMain.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuDeviceTest,
            this.menuTest,
            this.showToolStripMenuItem,
            this.menuDelete,
            this.menuOptions});
            this.menuMain.Location = new System.Drawing.Point(0, 0);
            this.menuMain.Name = "menuMain";
            this.menuMain.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
            this.menuMain.Size = new System.Drawing.Size(1238, 33);
            this.menuMain.TabIndex = 0;
            this.menuMain.Text = "menuStrip1";
            // 
            // menuFile
            // 
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFileOpenGarzaDatabase,
            this.menuFileOpenEricksonDatabase,
            this.toolStripMenuItem7,
            this.menuFileAddSourceFolder,
            this.toolStripMenuItem5,
            this.menuFileRefresh,
            this.toolStripMenuItem6,
            this.menuFileExport,
            this.menuFileOptions,
            this.toolStripMenuItem2,
            this.menuFileExit});
            this.menuFile.Name = "menuFile";
            this.menuFile.Size = new System.Drawing.Size(54, 29);
            this.menuFile.Text = "&File";
            // 
            // menuFileOpenGarzaDatabase
            // 
            this.menuFileOpenGarzaDatabase.Name = "menuFileOpenGarzaDatabase";
            this.menuFileOpenGarzaDatabase.Size = new System.Drawing.Size(262, 34);
            this.menuFileOpenGarzaDatabase.Text = "Garza Devices";
            this.menuFileOpenGarzaDatabase.Click += new System.EventHandler(this.menuFileOpenGarzaDatabase_Click);
            // 
            // menuFileOpenEricksonDatabase
            // 
            this.menuFileOpenEricksonDatabase.Name = "menuFileOpenEricksonDatabase";
            this.menuFileOpenEricksonDatabase.Size = new System.Drawing.Size(262, 34);
            this.menuFileOpenEricksonDatabase.Text = "Erickson Devices";
            this.menuFileOpenEricksonDatabase.Click += new System.EventHandler(this.menuFileOpenEricksonDatabase_Click);
            // 
            // toolStripMenuItem7
            // 
            this.toolStripMenuItem7.Name = "toolStripMenuItem7";
            this.toolStripMenuItem7.Size = new System.Drawing.Size(259, 6);
            // 
            // menuFileAddSourceFolder
            // 
            this.menuFileAddSourceFolder.Name = "menuFileAddSourceFolder";
            this.menuFileAddSourceFolder.Size = new System.Drawing.Size(262, 34);
            this.menuFileAddSourceFolder.Text = "&Add Source Folder";
            this.menuFileAddSourceFolder.Click += new System.EventHandler(this.menuAddSourceFolder_Click);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(259, 6);
            // 
            // menuFileRefresh
            // 
            this.menuFileRefresh.Name = "menuFileRefresh";
            this.menuFileRefresh.Size = new System.Drawing.Size(262, 34);
            this.menuFileRefresh.Text = "Refresh Devices";
            this.menuFileRefresh.Click += new System.EventHandler(this.menuFileRefresh_Click);
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(259, 6);
            // 
            // menuFileExport
            // 
            this.menuFileExport.Name = "menuFileExport";
            this.menuFileExport.Size = new System.Drawing.Size(262, 34);
            this.menuFileExport.Text = "Export...";
            this.menuFileExport.Click += new System.EventHandler(this.menuExport_Click);
            // 
            // menuFileOptions
            // 
            this.menuFileOptions.Name = "menuFileOptions";
            this.menuFileOptions.Size = new System.Drawing.Size(262, 34);
            this.menuFileOptions.Text = "&Options";
            this.menuFileOptions.Click += new System.EventHandler(this.menuFileOptions_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(259, 6);
            // 
            // menuFileExit
            // 
            this.menuFileExit.Name = "menuFileExit";
            this.menuFileExit.Size = new System.Drawing.Size(262, 34);
            this.menuFileExit.Text = "E&xit";
            this.menuFileExit.Click += new System.EventHandler(this.menuFileExit_Click);
            // 
            // menuDeviceTest
            // 
            this.menuDeviceTest.Name = "menuDeviceTest";
            this.menuDeviceTest.Size = new System.Drawing.Size(110, 29);
            this.menuDeviceTest.Text = "DeviceTest";
            this.menuDeviceTest.Click += new System.EventHandler(this.menuDeviceTest_Click);
            // 
            // menuTest
            // 
            this.menuTest.Name = "menuTest";
            this.menuTest.Size = new System.Drawing.Size(58, 29);
            this.menuTest.Text = "&Test";
            this.menuTest.Click += new System.EventHandler(this.menuTest_Click);
            // 
            // showToolStripMenuItem
            // 
            this.showToolStripMenuItem.Name = "showToolStripMenuItem";
            this.showToolStripMenuItem.Size = new System.Drawing.Size(72, 29);
            this.showToolStripMenuItem.Text = "Show";
            this.showToolStripMenuItem.Click += new System.EventHandler(this.showToolStripMenuItem_Click);
            // 
            // menuDelete
            // 
            this.menuDelete.Name = "menuDelete";
            this.menuDelete.Size = new System.Drawing.Size(78, 29);
            this.menuDelete.Text = "Delete";
            this.menuDelete.Click += new System.EventHandler(this.menuDelete_Click);
            // 
            // menuOptions
            // 
            this.menuOptions.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuOptionsSettings});
            this.menuOptions.ForeColor = System.Drawing.Color.Black;
            this.menuOptions.Name = "menuOptions";
            this.menuOptions.Size = new System.Drawing.Size(92, 29);
            this.menuOptions.Text = "Options";
            // 
            // menuOptionsSettings
            // 
            this.menuOptionsSettings.Name = "menuOptionsSettings";
            this.menuOptionsSettings.Size = new System.Drawing.Size(190, 34);
            this.menuOptionsSettings.Text = "&Settings...";
            this.menuOptionsSettings.Click += new System.EventHandler(this.menuOptionsSettings_Click);
            // 
            // labelStorageDevices
            // 
            this.labelStorageDevices.AutoSize = true;
            this.labelStorageDevices.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.labelStorageDevices.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.labelStorageDevices.Location = new System.Drawing.Point(12, 34);
            this.labelStorageDevices.Name = "labelStorageDevices";
            this.labelStorageDevices.Size = new System.Drawing.Size(140, 24);
            this.labelStorageDevices.TabIndex = 1;
            this.labelStorageDevices.Text = "Storage Devices";
            // 
            // listStorageDevices
            // 
            this.listStorageDevices.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listStorageDevices.BackColor = System.Drawing.Color.Black;
            this.listStorageDevices.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPath,
            this.colDriveType,
            this.colFriendlyName,
            this.colType,
            this.colScanType,
            this.colCopied,
            this.colFolderCount,
            this.colFileCount,
            this.colFileSize,
            this.colBadFolders,
            this.colBadFiles});
            this.listStorageDevices.ContextMenuStrip = this.menuContextMenu;
            this.listStorageDevices.ForeColor = System.Drawing.Color.White;
            this.listStorageDevices.FullRowSelect = true;
            this.listStorageDevices.HideSelection = false;
            this.listStorageDevices.Location = new System.Drawing.Point(12, 52);
            this.listStorageDevices.Name = "listStorageDevices";
            this.listStorageDevices.OwnerDraw = true;
            this.listStorageDevices.Size = new System.Drawing.Size(1213, 464);
            this.listStorageDevices.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.listStorageDevices.TabIndex = 2;
            this.listStorageDevices.UseCompatibleStateImageBehavior = false;
            this.listStorageDevices.View = System.Windows.Forms.View.Details;
            this.listStorageDevices.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.listStorageDevices_DrawColumnHeader);
            this.listStorageDevices.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.listStorageDevices_DrawItem);
            this.listStorageDevices.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.listStorageDevices_DrawSubItem);
            this.listStorageDevices.SelectedIndexChanged += new System.EventHandler(this.listStorageDevices_SelectedIndexChanged);
            // 
            // colPath
            // 
            this.colPath.Text = "Path";
            // 
            // colDriveType
            // 
            this.colDriveType.Text = "Drive Type";
            this.colDriveType.Width = 90;
            // 
            // colFriendlyName
            // 
            this.colFriendlyName.Text = "Friendly Name";
            this.colFriendlyName.Width = 216;
            // 
            // colType
            // 
            this.colType.Text = "Type";
            this.colType.Width = 271;
            // 
            // colScanType
            // 
            this.colScanType.Text = "Scanned";
            this.colScanType.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colScanType.Width = 75;
            // 
            // colCopied
            // 
            this.colCopied.Text = "Copied";
            this.colCopied.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // colFolderCount
            // 
            this.colFolderCount.Text = "Folders";
            this.colFolderCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colFolderCount.Width = 75;
            // 
            // colFileCount
            // 
            this.colFileCount.Text = "Files";
            this.colFileCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colFileCount.Width = 75;
            // 
            // colFileSize
            // 
            this.colFileSize.Text = "File Size";
            this.colFileSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colFileSize.Width = 90;
            // 
            // colBadFolders
            // 
            this.colBadFolders.Text = "Bad Folders";
            this.colBadFolders.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colBadFolders.Width = 90;
            // 
            // colBadFiles
            // 
            this.colBadFiles.Text = "Bad Files";
            this.colBadFiles.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colBadFiles.Width = 70;
            // 
            // menuContextMenu
            // 
            this.menuContextMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuContextAddSourceFolder,
            this.menuContextEditFriendlyName,
            this.toolStripMenuItem4,
            this.menuContextFullScan,
            this.menuContextQuickScan,
            this.menuContextClearScanResults,
            this.toolStripMenuItem1,
            this.menuContextDeleteItem,
            this.toolStripMenuItem8,
            this.menuContextHideDevice,
            this.menuContextShowHiddenDevices,
            this.toolStripMenuItem3,
            this.menuContextReloadDevices});
            this.menuContextMenu.Name = "menuContextMenu";
            this.menuContextMenu.Size = new System.Drawing.Size(257, 316);
            this.menuContextMenu.Opening += new System.ComponentModel.CancelEventHandler(this.menuContextMenu_Opening);
            // 
            // menuContextAddSourceFolder
            // 
            this.menuContextAddSourceFolder.Name = "menuContextAddSourceFolder";
            this.menuContextAddSourceFolder.Size = new System.Drawing.Size(256, 32);
            this.menuContextAddSourceFolder.Text = "Add Source Folder...";
            this.menuContextAddSourceFolder.Click += new System.EventHandler(this.menuContextAddSourceFolder_Click);
            // 
            // menuContextEditFriendlyName
            // 
            this.menuContextEditFriendlyName.Name = "menuContextEditFriendlyName";
            this.menuContextEditFriendlyName.Size = new System.Drawing.Size(256, 32);
            this.menuContextEditFriendlyName.Text = "Edit Friendly Name";
            this.menuContextEditFriendlyName.Click += new System.EventHandler(this.menuContextEditFriendlyName_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(253, 6);
            // 
            // menuContextFullScan
            // 
            this.menuContextFullScan.Name = "menuContextFullScan";
            this.menuContextFullScan.Size = new System.Drawing.Size(256, 32);
            this.menuContextFullScan.Text = "Full Scan";
            // 
            // menuContextQuickScan
            // 
            this.menuContextQuickScan.Name = "menuContextQuickScan";
            this.menuContextQuickScan.Size = new System.Drawing.Size(256, 32);
            this.menuContextQuickScan.Text = "Quick Scan";
            // 
            // menuContextClearScanResults
            // 
            this.menuContextClearScanResults.Name = "menuContextClearScanResults";
            this.menuContextClearScanResults.Size = new System.Drawing.Size(256, 32);
            this.menuContextClearScanResults.Text = "Clear Scan Results";
            this.menuContextClearScanResults.Click += new System.EventHandler(this.menuContextClearScanResults_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(253, 6);
            // 
            // menuContextDeleteItem
            // 
            this.menuContextDeleteItem.Name = "menuContextDeleteItem";
            this.menuContextDeleteItem.Size = new System.Drawing.Size(256, 32);
            this.menuContextDeleteItem.Text = "Delete";
            this.menuContextDeleteItem.Click += new System.EventHandler(this.menuContextDeleteItem_Click);
            // 
            // toolStripMenuItem8
            // 
            this.toolStripMenuItem8.Name = "toolStripMenuItem8";
            this.toolStripMenuItem8.Size = new System.Drawing.Size(253, 6);
            // 
            // menuContextHideDevice
            // 
            this.menuContextHideDevice.Name = "menuContextHideDevice";
            this.menuContextHideDevice.Size = new System.Drawing.Size(256, 32);
            this.menuContextHideDevice.Text = "Hide Device";
            this.menuContextHideDevice.Click += new System.EventHandler(this.menuContextHideDevice_Click);
            // 
            // menuContextShowHiddenDevices
            // 
            this.menuContextShowHiddenDevices.Name = "menuContextShowHiddenDevices";
            this.menuContextShowHiddenDevices.Size = new System.Drawing.Size(256, 32);
            this.menuContextShowHiddenDevices.Text = "Show Hidden Devices";
            this.menuContextShowHiddenDevices.Click += new System.EventHandler(this.menuContextShowHiddenDevices_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(253, 6);
            // 
            // menuContextReloadDevices
            // 
            this.menuContextReloadDevices.Name = "menuContextReloadDevices";
            this.menuContextReloadDevices.Size = new System.Drawing.Size(256, 32);
            this.menuContextReloadDevices.Text = "Reload Devices";
            this.menuContextReloadDevices.Click += new System.EventHandler(this.menuContextReloadDevices_Click);
            // 
            // btnFullScan
            // 
            this.btnFullScan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnFullScan.BackColor = System.Drawing.Color.DimGray;
            this.btnFullScan.Enabled = false;
            this.btnFullScan.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnFullScan.ForeColor = System.Drawing.Color.LightGray;
            this.btnFullScan.Location = new System.Drawing.Point(123, 530);
            this.btnFullScan.Name = "btnFullScan";
            this.btnFullScan.Size = new System.Drawing.Size(89, 56);
            this.btnFullScan.TabIndex = 5;
            this.btnFullScan.Text = "Full Scan";
            this.btnFullScan.UseVisualStyleBackColor = false;
            this.btnFullScan.Click += new System.EventHandler(this.btnFullScan_Click);
            // 
            // btnQuickScan
            // 
            this.btnQuickScan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnQuickScan.BackColor = System.Drawing.Color.DimGray;
            this.btnQuickScan.Enabled = false;
            this.btnQuickScan.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnQuickScan.ForeColor = System.Drawing.Color.LightGray;
            this.btnQuickScan.Location = new System.Drawing.Point(22, 530);
            this.btnQuickScan.Name = "btnQuickScan";
            this.btnQuickScan.Size = new System.Drawing.Size(95, 56);
            this.btnQuickScan.TabIndex = 4;
            this.btnQuickScan.Text = "Quick Scan";
            this.btnQuickScan.UseVisualStyleBackColor = false;
            this.btnQuickScan.Click += new System.EventHandler(this.btnQuickScan_Click);
            // 
            // btnCopy
            // 
            this.btnCopy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCopy.BackColor = System.Drawing.Color.DimGray;
            this.btnCopy.Enabled = false;
            this.btnCopy.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCopy.ForeColor = System.Drawing.Color.LightGray;
            this.btnCopy.Location = new System.Drawing.Point(649, 24);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(95, 56);
            this.btnCopy.TabIndex = 12;
            this.btnCopy.Text = "Copy";
            this.btnCopy.UseVisualStyleBackColor = false;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // labelTargetFolder
            // 
            this.labelTargetFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelTargetFolder.AutoSize = true;
            this.labelTargetFolder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.labelTargetFolder.ForeColor = System.Drawing.Color.White;
            this.labelTargetFolder.Location = new System.Drawing.Point(24, 24);
            this.labelTargetFolder.Name = "labelTargetFolder";
            this.labelTargetFolder.Size = new System.Drawing.Size(121, 24);
            this.labelTargetFolder.TabIndex = 6;
            this.labelTargetFolder.Text = "Target folder:";
            // 
            // textTargetFolder
            // 
            this.textTargetFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textTargetFolder.BackColor = System.Drawing.Color.Black;
            this.textTargetFolder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textTargetFolder.ForeColor = System.Drawing.Color.White;
            this.textTargetFolder.Location = new System.Drawing.Point(109, 21);
            this.textTargetFolder.Name = "textTargetFolder";
            this.textTargetFolder.Size = new System.Drawing.Size(483, 31);
            this.textTargetFolder.TabIndex = 7;
            this.textTargetFolder.TextChanged += new System.EventHandler(this.textTargetFolder_TextChanged);
            // 
            // btnBrowse
            // 
            this.btnBrowse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBrowse.BackColor = System.Drawing.Color.DimGray;
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnBrowse.ForeColor = System.Drawing.Color.LightGray;
            this.btnBrowse.Location = new System.Drawing.Point(598, 22);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(27, 23);
            this.btnBrowse.TabIndex = 11;
            this.btnBrowse.Text = "...";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // radioUseOriginalFolder
            // 
            this.radioUseOriginalFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.radioUseOriginalFolder.AutoSize = true;
            this.radioUseOriginalFolder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.radioUseOriginalFolder.Checked = true;
            this.radioUseOriginalFolder.ForeColor = System.Drawing.Color.White;
            this.radioUseOriginalFolder.Location = new System.Drawing.Point(109, 41);
            this.radioUseOriginalFolder.Name = "radioUseOriginalFolder";
            this.radioUseOriginalFolder.Size = new System.Drawing.Size(194, 28);
            this.radioUseOriginalFolder.TabIndex = 8;
            this.radioUseOriginalFolder.TabStop = true;
            this.radioUseOriginalFolder.Text = "Use Original Folder";
            this.radioUseOriginalFolder.UseVisualStyleBackColor = false;
            // 
            // radioUseDateFormatForFolders
            // 
            this.radioUseDateFormatForFolders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.radioUseDateFormatForFolders.AutoSize = true;
            this.radioUseDateFormatForFolders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.radioUseDateFormatForFolders.ForeColor = System.Drawing.Color.White;
            this.radioUseDateFormatForFolders.Location = new System.Drawing.Point(109, 61);
            this.radioUseDateFormatForFolders.Name = "radioUseDateFormatForFolders";
            this.radioUseDateFormatForFolders.Size = new System.Drawing.Size(326, 28);
            this.radioUseDateFormatForFolders.TabIndex = 9;
            this.radioUseDateFormatForFolders.Text = "Use Date Format for Target Folders";
            this.radioUseDateFormatForFolders.UseVisualStyleBackColor = false;
            // 
            // checkRetainDuplicates
            // 
            this.checkRetainDuplicates.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.checkRetainDuplicates.AutoSize = true;
            this.checkRetainDuplicates.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.checkRetainDuplicates.Enabled = false;
            this.checkRetainDuplicates.ForeColor = System.Drawing.Color.White;
            this.checkRetainDuplicates.Location = new System.Drawing.Point(410, 42);
            this.checkRetainDuplicates.Name = "checkRetainDuplicates";
            this.checkRetainDuplicates.Size = new System.Drawing.Size(182, 28);
            this.checkRetainDuplicates.TabIndex = 10;
            this.checkRetainDuplicates.Text = "Retain Duplicates";
            this.checkRetainDuplicates.UseVisualStyleBackColor = false;
            // 
            // labelImageFiles
            // 
            this.labelImageFiles.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelImageFiles.AutoSize = true;
            this.labelImageFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.labelImageFiles.ForeColor = System.Drawing.Color.White;
            this.labelImageFiles.Location = new System.Drawing.Point(1023, 537);
            this.labelImageFiles.Name = "labelImageFiles";
            this.labelImageFiles.Size = new System.Drawing.Size(102, 24);
            this.labelImageFiles.TabIndex = 13;
            this.labelImageFiles.Text = "Image Files";
            // 
            // labelImageFilesValue
            // 
            this.labelImageFilesValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelImageFilesValue.BackColor = System.Drawing.Color.Black;
            this.labelImageFilesValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelImageFilesValue.ForeColor = System.Drawing.Color.White;
            this.labelImageFilesValue.Location = new System.Drawing.Point(1115, 537);
            this.labelImageFilesValue.Name = "labelImageFilesValue";
            this.labelImageFilesValue.Size = new System.Drawing.Size(110, 16);
            this.labelImageFilesValue.TabIndex = 14;
            this.labelImageFilesValue.Text = "N/A";
            this.labelImageFilesValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelImageFolders
            // 
            this.labelImageFolders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelImageFolders.AutoSize = true;
            this.labelImageFolders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.labelImageFolders.ForeColor = System.Drawing.Color.White;
            this.labelImageFolders.Location = new System.Drawing.Point(1023, 558);
            this.labelImageFolders.Name = "labelImageFolders";
            this.labelImageFolders.Size = new System.Drawing.Size(126, 24);
            this.labelImageFolders.TabIndex = 15;
            this.labelImageFolders.Text = "Image Folders";
            // 
            // labelImageFolderValue
            // 
            this.labelImageFolderValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelImageFolderValue.BackColor = System.Drawing.Color.Black;
            this.labelImageFolderValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelImageFolderValue.ForeColor = System.Drawing.Color.White;
            this.labelImageFolderValue.Location = new System.Drawing.Point(1115, 558);
            this.labelImageFolderValue.Name = "labelImageFolderValue";
            this.labelImageFolderValue.Size = new System.Drawing.Size(110, 16);
            this.labelImageFolderValue.TabIndex = 16;
            this.labelImageFolderValue.Text = "N/A";
            this.labelImageFolderValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelImageFileSize
            // 
            this.labelImageFileSize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelImageFileSize.AutoSize = true;
            this.labelImageFileSize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.labelImageFileSize.ForeColor = System.Drawing.Color.White;
            this.labelImageFileSize.Location = new System.Drawing.Point(1023, 578);
            this.labelImageFileSize.Name = "labelImageFileSize";
            this.labelImageFileSize.Size = new System.Drawing.Size(131, 24);
            this.labelImageFileSize.TabIndex = 17;
            this.labelImageFileSize.Text = "Image File Size";
            // 
            // labelImageFileSizeValue
            // 
            this.labelImageFileSizeValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelImageFileSizeValue.BackColor = System.Drawing.Color.Black;
            this.labelImageFileSizeValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelImageFileSizeValue.ForeColor = System.Drawing.Color.White;
            this.labelImageFileSizeValue.Location = new System.Drawing.Point(1115, 578);
            this.labelImageFileSizeValue.Name = "labelImageFileSizeValue";
            this.labelImageFileSizeValue.Size = new System.Drawing.Size(110, 16);
            this.labelImageFileSizeValue.TabIndex = 18;
            this.labelImageFileSizeValue.Text = "N/A";
            this.labelImageFileSizeValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // groupCopy
            // 
            this.groupCopy.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupCopy.Controls.Add(this.checkCopyAllFiles);
            this.groupCopy.Controls.Add(this.labelTargetFolder);
            this.groupCopy.Controls.Add(this.btnCopy);
            this.groupCopy.Controls.Add(this.textTargetFolder);
            this.groupCopy.Controls.Add(this.btnBrowse);
            this.groupCopy.Controls.Add(this.radioUseOriginalFolder);
            this.groupCopy.Controls.Add(this.radioUseDateFormatForFolders);
            this.groupCopy.Controls.Add(this.checkRetainDuplicates);
            this.groupCopy.ForeColor = System.Drawing.Color.White;
            this.groupCopy.Location = new System.Drawing.Point(236, 522);
            this.groupCopy.Name = "groupCopy";
            this.groupCopy.Size = new System.Drawing.Size(761, 95);
            this.groupCopy.TabIndex = 19;
            this.groupCopy.TabStop = false;
            this.groupCopy.Text = "Copy";
            // 
            // checkCopyAllFiles
            // 
            this.checkCopyAllFiles.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.checkCopyAllFiles.AutoSize = true;
            this.checkCopyAllFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.checkCopyAllFiles.ForeColor = System.Drawing.Color.White;
            this.checkCopyAllFiles.Location = new System.Drawing.Point(422, 61);
            this.checkCopyAllFiles.Name = "checkCopyAllFiles";
            this.checkCopyAllFiles.Size = new System.Drawing.Size(147, 28);
            this.checkCopyAllFiles.TabIndex = 13;
            this.checkCopyAllFiles.Text = "Copy All Files";
            this.checkCopyAllFiles.UseVisualStyleBackColor = false;
            // 
            // labelTotalFileSizeValue
            // 
            this.labelTotalFileSizeValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTotalFileSizeValue.BackColor = System.Drawing.Color.Black;
            this.labelTotalFileSizeValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelTotalFileSizeValue.ForeColor = System.Drawing.Color.White;
            this.labelTotalFileSizeValue.Location = new System.Drawing.Point(1115, 656);
            this.labelTotalFileSizeValue.Name = "labelTotalFileSizeValue";
            this.labelTotalFileSizeValue.Size = new System.Drawing.Size(110, 16);
            this.labelTotalFileSizeValue.TabIndex = 25;
            this.labelTotalFileSizeValue.Text = "N/A";
            this.labelTotalFileSizeValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTotalFileSize
            // 
            this.labelTotalFileSize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTotalFileSize.AutoSize = true;
            this.labelTotalFileSize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.labelTotalFileSize.ForeColor = System.Drawing.Color.White;
            this.labelTotalFileSize.Location = new System.Drawing.Point(1023, 656);
            this.labelTotalFileSize.Name = "labelTotalFileSize";
            this.labelTotalFileSize.Size = new System.Drawing.Size(122, 24);
            this.labelTotalFileSize.TabIndex = 24;
            this.labelTotalFileSize.Text = "Total File Size";
            // 
            // labelTotalFoldersValue
            // 
            this.labelTotalFoldersValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTotalFoldersValue.BackColor = System.Drawing.Color.Black;
            this.labelTotalFoldersValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelTotalFoldersValue.ForeColor = System.Drawing.Color.White;
            this.labelTotalFoldersValue.Location = new System.Drawing.Point(1115, 636);
            this.labelTotalFoldersValue.Name = "labelTotalFoldersValue";
            this.labelTotalFoldersValue.Size = new System.Drawing.Size(110, 16);
            this.labelTotalFoldersValue.TabIndex = 23;
            this.labelTotalFoldersValue.Text = "N/A";
            this.labelTotalFoldersValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTotalFolders
            // 
            this.labelTotalFolders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTotalFolders.AutoSize = true;
            this.labelTotalFolders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.labelTotalFolders.ForeColor = System.Drawing.Color.White;
            this.labelTotalFolders.Location = new System.Drawing.Point(1023, 636);
            this.labelTotalFolders.Name = "labelTotalFolders";
            this.labelTotalFolders.Size = new System.Drawing.Size(117, 24);
            this.labelTotalFolders.TabIndex = 22;
            this.labelTotalFolders.Text = "Total Folders";
            // 
            // labelTotalFilesValue
            // 
            this.labelTotalFilesValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTotalFilesValue.BackColor = System.Drawing.Color.Black;
            this.labelTotalFilesValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelTotalFilesValue.ForeColor = System.Drawing.Color.White;
            this.labelTotalFilesValue.Location = new System.Drawing.Point(1115, 615);
            this.labelTotalFilesValue.Name = "labelTotalFilesValue";
            this.labelTotalFilesValue.Size = new System.Drawing.Size(110, 16);
            this.labelTotalFilesValue.TabIndex = 21;
            this.labelTotalFilesValue.Text = "N/A";
            this.labelTotalFilesValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTotalFiles
            // 
            this.labelTotalFiles.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTotalFiles.AutoSize = true;
            this.labelTotalFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.labelTotalFiles.ForeColor = System.Drawing.Color.White;
            this.labelTotalFiles.Location = new System.Drawing.Point(1023, 615);
            this.labelTotalFiles.Name = "labelTotalFiles";
            this.labelTotalFiles.Size = new System.Drawing.Size(93, 24);
            this.labelTotalFiles.TabIndex = 20;
            this.labelTotalFiles.Text = "Total Files";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.ClientSize = new System.Drawing.Size(1238, 681);
            this.Controls.Add(this.labelTotalFileSizeValue);
            this.Controls.Add(this.labelTotalFileSize);
            this.Controls.Add(this.labelTotalFoldersValue);
            this.Controls.Add(this.labelTotalFolders);
            this.Controls.Add(this.labelTotalFilesValue);
            this.Controls.Add(this.labelTotalFiles);
            this.Controls.Add(this.groupCopy);
            this.Controls.Add(this.labelImageFileSizeValue);
            this.Controls.Add(this.labelImageFileSize);
            this.Controls.Add(this.labelImageFolderValue);
            this.Controls.Add(this.labelImageFolders);
            this.Controls.Add(this.labelImageFilesValue);
            this.Controls.Add(this.labelImageFiles);
            this.Controls.Add(this.btnQuickScan);
            this.Controls.Add(this.btnFullScan);
            this.Controls.Add(this.listStorageDevices);
            this.Controls.Add(this.labelStorageDevices);
            this.Controls.Add(this.menuMain);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.MainMenuStrip = this.menuMain;
            this.MinimumSize = new System.Drawing.Size(1000, 400);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Photo Walker";
            this.menuMain.ResumeLayout(false);
            this.menuMain.PerformLayout();
            this.menuContextMenu.ResumeLayout(false);
            this.groupCopy.ResumeLayout(false);
            this.groupCopy.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuFileExit;
        private System.Windows.Forms.ToolStripMenuItem menuTest;
        private System.Windows.Forms.Label labelStorageDevices;
        private System.Windows.Forms.ListView listStorageDevices;
        private System.Windows.Forms.ColumnHeader colPath;
        private System.Windows.Forms.ColumnHeader colType;
        private System.Windows.Forms.ColumnHeader colDriveType;
        private System.Windows.Forms.ColumnHeader colScanType;
        private System.Windows.Forms.Button btnFullScan;
        private System.Windows.Forms.Button btnQuickScan;
        private System.Windows.Forms.ColumnHeader colFileCount;
        private System.Windows.Forms.ColumnHeader colFileSize;
        private System.Windows.Forms.ColumnHeader colCopied;
        private System.Windows.Forms.ColumnHeader colBadFolders;
        private System.Windows.Forms.ColumnHeader colBadFiles;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Label labelTargetFolder;
        private System.Windows.Forms.TextBox textTargetFolder;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.RadioButton radioUseOriginalFolder;
        private System.Windows.Forms.RadioButton radioUseDateFormatForFolders;
        private System.Windows.Forms.CheckBox checkRetainDuplicates;
        private System.Windows.Forms.Label labelImageFiles;
        private System.Windows.Forms.Label labelImageFilesValue;
        private System.Windows.Forms.Label labelImageFolders;
        private System.Windows.Forms.Label labelImageFolderValue;
        private System.Windows.Forms.Label labelImageFileSize;
        private System.Windows.Forms.Label labelImageFileSizeValue;
        private System.Windows.Forms.ColumnHeader colFolderCount;
        private System.Windows.Forms.ColumnHeader colFriendlyName;
        private System.Windows.Forms.ToolStripMenuItem menuDeviceTest;
        private System.Windows.Forms.ContextMenuStrip menuContextMenu;
        private System.Windows.Forms.ToolStripMenuItem menuContextFullScan;
        private System.Windows.Forms.ToolStripMenuItem menuContextQuickScan;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem menuContextEditFriendlyName;
        private System.Windows.Forms.ToolStripMenuItem menuContextHideDevice;
        private System.Windows.Forms.ToolStripMenuItem menuFileOptions;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem menuContextClearScanResults;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem menuContextShowHiddenDevices;
        private System.Windows.Forms.ToolStripMenuItem menuFileExport;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem menuContextReloadDevices;
        private System.Windows.Forms.ToolStripMenuItem menuFileAddSourceFolder;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem5;
        private System.Windows.Forms.GroupBox groupCopy;
        private System.Windows.Forms.ToolStripMenuItem menuContextAddSourceFolder;
        private System.Windows.Forms.Label labelTotalFileSizeValue;
        private System.Windows.Forms.Label labelTotalFileSize;
        private System.Windows.Forms.Label labelTotalFoldersValue;
        private System.Windows.Forms.Label labelTotalFolders;
        private System.Windows.Forms.Label labelTotalFilesValue;
        private System.Windows.Forms.Label labelTotalFiles;
        private System.Windows.Forms.ToolStripMenuItem menuFileRefresh;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem6;
        private System.Windows.Forms.CheckBox checkCopyAllFiles;
        private System.Windows.Forms.ToolStripMenuItem showToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuDelete;
        private System.Windows.Forms.ToolStripMenuItem menuFileOpenGarzaDatabase;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem7;
        private System.Windows.Forms.ToolStripMenuItem menuFileOpenEricksonDatabase;
        private System.Windows.Forms.ToolStripMenuItem menuOptions;
        private System.Windows.Forms.ToolStripMenuItem menuOptionsSettings;
        private System.Windows.Forms.ToolStripMenuItem menuContextDeleteItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem8;
    }
}