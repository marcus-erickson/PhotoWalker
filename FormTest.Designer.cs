
namespace PhotoWalker
{
    partial class FormTest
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
            this.labelStartFolder = new System.Windows.Forms.Label();
            this.textStartFolders = new System.Windows.Forms.TextBox();
            this.listFolders = new System.Windows.Forms.ListBox();
            this.buttonStartCrawl = new System.Windows.Forms.Button();
            this.btnStopCrawl = new System.Windows.Forms.Button();
            this.labelFoldersProcessed = new System.Windows.Forms.Label();
            this.labelTimeElapsed = new System.Windows.Forms.Label();
            this.pictureImageFile = new System.Windows.Forms.PictureBox();
            this.textImageFile = new System.Windows.Forms.TextBox();
            this.labelImageFile = new System.Windows.Forms.Label();
            this.btnImageFileBrowse = new System.Windows.Forms.Button();
            this.listImageFileData = new System.Windows.Forms.ListBox();
            this.btnLoadImageFile = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonLoadDrive = new System.Windows.Forms.Button();
            this.comboDrives = new System.Windows.Forms.ComboBox();
            this.listDriveInfo = new System.Windows.Forms.ListBox();
            this.buttonCopyFile = new System.Windows.Forms.Button();
            this.checkQuickScan = new System.Windows.Forms.CheckBox();
            this.buttonBrowse2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.textPath = new System.Windows.Forms.TextBox();
            this.listPathPieces = new System.Windows.Forms.ListBox();
            this.buttonProcessPath = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureImageFile)).BeginInit();
            this.SuspendLayout();
            // 
            // labelStartFolder
            // 
            this.labelStartFolder.AutoSize = true;
            this.labelStartFolder.Location = new System.Drawing.Point(12, 10);
            this.labelStartFolder.Name = "labelStartFolder";
            this.labelStartFolder.Size = new System.Drawing.Size(74, 15);
            this.labelStartFolder.TabIndex = 0;
            this.labelStartFolder.Text = "Start Folder:";
            // 
            // textStartFolders
            // 
            this.textStartFolders.Location = new System.Drawing.Point(12, 32);
            this.textStartFolders.Name = "textStartFolders";
            this.textStartFolders.Size = new System.Drawing.Size(382, 23);
            this.textStartFolders.TabIndex = 1;
            this.textStartFolders.Text = "c:\\bin";
            // 
            // listFolders
            // 
            this.listFolders.FormattingEnabled = true;
            this.listFolders.ItemHeight = 15;
            this.listFolders.Location = new System.Drawing.Point(12, 89);
            this.listFolders.Name = "listFolders";
            this.listFolders.Size = new System.Drawing.Size(382, 364);
            this.listFolders.TabIndex = 2;
            // 
            // buttonStartCrawl
            // 
            this.buttonStartCrawl.Location = new System.Drawing.Point(15, 474);
            this.buttonStartCrawl.Name = "buttonStartCrawl";
            this.buttonStartCrawl.Size = new System.Drawing.Size(102, 23);
            this.buttonStartCrawl.TabIndex = 3;
            this.buttonStartCrawl.Text = "Start Crawl";
            this.buttonStartCrawl.UseVisualStyleBackColor = true;
            this.buttonStartCrawl.Click += new System.EventHandler(this.buttonStartCrawl_Click);
            // 
            // btnStopCrawl
            // 
            this.btnStopCrawl.Location = new System.Drawing.Point(123, 474);
            this.btnStopCrawl.Name = "btnStopCrawl";
            this.btnStopCrawl.Size = new System.Drawing.Size(102, 23);
            this.btnStopCrawl.TabIndex = 4;
            this.btnStopCrawl.Text = "Stop Crawl";
            this.btnStopCrawl.UseVisualStyleBackColor = true;
            // 
            // labelFoldersProcessed
            // 
            this.labelFoldersProcessed.Location = new System.Drawing.Point(12, 456);
            this.labelFoldersProcessed.Name = "labelFoldersProcessed";
            this.labelFoldersProcessed.Size = new System.Drawing.Size(248, 15);
            this.labelFoldersProcessed.TabIndex = 5;
            this.labelFoldersProcessed.Text = "labelFoldersProcessed";
            this.labelFoldersProcessed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelTimeElapsed
            // 
            this.labelTimeElapsed.Location = new System.Drawing.Point(180, 456);
            this.labelTimeElapsed.Name = "labelTimeElapsed";
            this.labelTimeElapsed.Size = new System.Drawing.Size(214, 15);
            this.labelTimeElapsed.TabIndex = 6;
            this.labelTimeElapsed.Text = "labelTimeElapsed";
            this.labelTimeElapsed.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pictureImageFile
            // 
            this.pictureImageFile.Location = new System.Drawing.Point(467, 98);
            this.pictureImageFile.Name = "pictureImageFile";
            this.pictureImageFile.Size = new System.Drawing.Size(311, 204);
            this.pictureImageFile.TabIndex = 7;
            this.pictureImageFile.TabStop = false;
            // 
            // textImageFile
            // 
            this.textImageFile.Location = new System.Drawing.Point(467, 31);
            this.textImageFile.Name = "textImageFile";
            this.textImageFile.Size = new System.Drawing.Size(311, 23);
            this.textImageFile.TabIndex = 8;
            // 
            // labelImageFile
            // 
            this.labelImageFile.AutoSize = true;
            this.labelImageFile.Location = new System.Drawing.Point(464, 10);
            this.labelImageFile.Name = "labelImageFile";
            this.labelImageFile.Size = new System.Drawing.Size(63, 15);
            this.labelImageFile.TabIndex = 9;
            this.labelImageFile.Text = "Image File";
            this.labelImageFile.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnImageFileBrowse
            // 
            this.btnImageFileBrowse.Location = new System.Drawing.Point(784, 31);
            this.btnImageFileBrowse.Name = "btnImageFileBrowse";
            this.btnImageFileBrowse.Size = new System.Drawing.Size(37, 23);
            this.btnImageFileBrowse.TabIndex = 10;
            this.btnImageFileBrowse.Text = "...";
            this.btnImageFileBrowse.UseVisualStyleBackColor = true;
            this.btnImageFileBrowse.Click += new System.EventHandler(this.btnImageFileBrowse_Click);
            // 
            // listImageFileData
            // 
            this.listImageFileData.FormattingEnabled = true;
            this.listImageFileData.ItemHeight = 15;
            this.listImageFileData.Location = new System.Drawing.Point(467, 320);
            this.listImageFileData.Name = "listImageFileData";
            this.listImageFileData.Size = new System.Drawing.Size(311, 169);
            this.listImageFileData.TabIndex = 11;
            // 
            // btnLoadImageFile
            // 
            this.btnLoadImageFile.Location = new System.Drawing.Point(480, 60);
            this.btnLoadImageFile.Name = "btnLoadImageFile";
            this.btnLoadImageFile.Size = new System.Drawing.Size(102, 23);
            this.btnLoadImageFile.TabIndex = 12;
            this.btnLoadImageFile.Text = "Load File";
            this.btnLoadImageFile.UseVisualStyleBackColor = true;
            this.btnLoadImageFile.Click += new System.EventHandler(this.btnLoadImageFile_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(861, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 15);
            this.label1.TabIndex = 13;
            this.label1.Text = "labelDrive";
            // 
            // buttonLoadDrive
            // 
            this.buttonLoadDrive.Location = new System.Drawing.Point(971, 60);
            this.buttonLoadDrive.Name = "buttonLoadDrive";
            this.buttonLoadDrive.Size = new System.Drawing.Size(102, 23);
            this.buttonLoadDrive.TabIndex = 15;
            this.buttonLoadDrive.Text = "Load Drive Info";
            this.buttonLoadDrive.UseVisualStyleBackColor = true;
            this.buttonLoadDrive.Click += new System.EventHandler(this.buttonLoadDrive_Click);
            // 
            // comboDrives
            // 
            this.comboDrives.FormattingEnabled = true;
            this.comboDrives.Items.AddRange(new object[] {
            "C:",
            "D:",
            "E:",
            "F:",
            "G:",
            "H:"});
            this.comboDrives.Location = new System.Drawing.Point(864, 29);
            this.comboDrives.Name = "comboDrives";
            this.comboDrives.Size = new System.Drawing.Size(287, 23);
            this.comboDrives.TabIndex = 16;
            // 
            // listDriveInfo
            // 
            this.listDriveInfo.FormattingEnabled = true;
            this.listDriveInfo.ItemHeight = 15;
            this.listDriveInfo.Location = new System.Drawing.Point(864, 98);
            this.listDriveInfo.Name = "listDriveInfo";
            this.listDriveInfo.Size = new System.Drawing.Size(287, 124);
            this.listDriveInfo.TabIndex = 17;
            // 
            // buttonCopyFile
            // 
            this.buttonCopyFile.Location = new System.Drawing.Point(645, 60);
            this.buttonCopyFile.Name = "buttonCopyFile";
            this.buttonCopyFile.Size = new System.Drawing.Size(102, 23);
            this.buttonCopyFile.TabIndex = 18;
            this.buttonCopyFile.Text = "Copy File";
            this.buttonCopyFile.UseVisualStyleBackColor = true;
            this.buttonCopyFile.Click += new System.EventHandler(this.buttonCopyFile_Click);
            // 
            // checkQuickScan
            // 
            this.checkQuickScan.AutoSize = true;
            this.checkQuickScan.Location = new System.Drawing.Point(35, 60);
            this.checkQuickScan.Name = "checkQuickScan";
            this.checkQuickScan.Size = new System.Drawing.Size(87, 19);
            this.checkQuickScan.TabIndex = 19;
            this.checkQuickScan.Text = "Quick Scan";
            this.checkQuickScan.UseVisualStyleBackColor = true;
            // 
            // buttonBrowse2
            // 
            this.buttonBrowse2.Location = new System.Drawing.Point(1135, 257);
            this.buttonBrowse2.Name = "buttonBrowse2";
            this.buttonBrowse2.Size = new System.Drawing.Size(37, 23);
            this.buttonBrowse2.TabIndex = 22;
            this.buttonBrowse2.Text = "...";
            this.buttonBrowse2.UseVisualStyleBackColor = true;
            this.buttonBrowse2.Click += new System.EventHandler(this.buttonBrowse2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(815, 236);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 15);
            this.label2.TabIndex = 21;
            this.label2.Text = "Image File";
            // 
            // textPath
            // 
            this.textPath.Location = new System.Drawing.Point(818, 257);
            this.textPath.Name = "textPath";
            this.textPath.Size = new System.Drawing.Size(311, 23);
            this.textPath.TabIndex = 20;
            // 
            // listPathPieces
            // 
            this.listPathPieces.FormattingEnabled = true;
            this.listPathPieces.ItemHeight = 15;
            this.listPathPieces.Location = new System.Drawing.Point(829, 328);
            this.listPathPieces.Name = "listPathPieces";
            this.listPathPieces.Size = new System.Drawing.Size(311, 169);
            this.listPathPieces.TabIndex = 23;
            // 
            // buttonProcessPath
            // 
            this.buttonProcessPath.Location = new System.Drawing.Point(912, 286);
            this.buttonProcessPath.Name = "buttonProcessPath";
            this.buttonProcessPath.Size = new System.Drawing.Size(102, 23);
            this.buttonProcessPath.TabIndex = 24;
            this.buttonProcessPath.Text = "Process Path";
            this.buttonProcessPath.UseVisualStyleBackColor = true;
            this.buttonProcessPath.Click += new System.EventHandler(this.buttonProcessPath_Click);
            // 
            // FormTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1179, 519);
            this.Controls.Add(this.buttonProcessPath);
            this.Controls.Add(this.listPathPieces);
            this.Controls.Add(this.buttonBrowse2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textPath);
            this.Controls.Add(this.checkQuickScan);
            this.Controls.Add(this.buttonCopyFile);
            this.Controls.Add(this.listDriveInfo);
            this.Controls.Add(this.comboDrives);
            this.Controls.Add(this.buttonLoadDrive);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnLoadImageFile);
            this.Controls.Add(this.listImageFileData);
            this.Controls.Add(this.btnImageFileBrowse);
            this.Controls.Add(this.labelImageFile);
            this.Controls.Add(this.textImageFile);
            this.Controls.Add(this.pictureImageFile);
            this.Controls.Add(this.labelTimeElapsed);
            this.Controls.Add(this.labelFoldersProcessed);
            this.Controls.Add(this.btnStopCrawl);
            this.Controls.Add(this.buttonStartCrawl);
            this.Controls.Add(this.listFolders);
            this.Controls.Add(this.textStartFolders);
            this.Controls.Add(this.labelStartFolder);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormTest";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Tests";
            ((System.ComponentModel.ISupportInitialize)(this.pictureImageFile)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelStartFolder;
        private System.Windows.Forms.TextBox textStartFolders;
        private System.Windows.Forms.ListBox listFolders;
        private System.Windows.Forms.Button buttonStartCrawl;
        private System.Windows.Forms.Button btnStopCrawl;
        private System.Windows.Forms.Label labelFoldersProcessed;
        private System.Windows.Forms.Label labelTimeElapsed;
        private System.Windows.Forms.PictureBox pictureImageFile;
        private System.Windows.Forms.TextBox textImageFile;
        private System.Windows.Forms.Label labelImageFile;
        private System.Windows.Forms.Button btnImageFileBrowse;
        private System.Windows.Forms.ListBox listImageFileData;
        private System.Windows.Forms.Button btnLoadImageFile;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonLoadDrive;
        private System.Windows.Forms.ComboBox comboDrives;
        private System.Windows.Forms.ListBox listDriveInfo;
        private System.Windows.Forms.Button buttonCopyFile;
        private System.Windows.Forms.CheckBox checkQuickScan;
        private System.Windows.Forms.Button buttonBrowse2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textPath;
        private System.Windows.Forms.ListBox listPathPieces;
        private System.Windows.Forms.Button buttonProcessPath;
    }
}

