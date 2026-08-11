
namespace PhotoWalker
{
    partial class FormScan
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
            this.checkQuickScan = new System.Windows.Forms.CheckBox();
            this.labelTimeElapsed = new System.Windows.Forms.Label();
            this.labelFoldersProcessed = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnCancelScan = new System.Windows.Forms.Button();
            this.listFolders = new System.Windows.Forms.ListBox();
            this.textPath = new System.Windows.Forms.TextBox();
            this.labelStartFolder = new System.Windows.Forms.Label();
            this.textIdentifier = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // checkQuickScan
            // 
            this.checkQuickScan.AutoSize = true;
            this.checkQuickScan.Enabled = false;
            this.checkQuickScan.Location = new System.Drawing.Point(315, 34);
            this.checkQuickScan.Name = "checkQuickScan";
            this.checkQuickScan.Size = new System.Drawing.Size(125, 28);
            this.checkQuickScan.TabIndex = 27;
            this.checkQuickScan.Text = "Quick Scan";
            this.checkQuickScan.UseVisualStyleBackColor = true;
            // 
            // labelTimeElapsed
            // 
            this.labelTimeElapsed.Location = new System.Drawing.Point(197, 408);
            this.labelTimeElapsed.Name = "labelTimeElapsed";
            this.labelTimeElapsed.Size = new System.Drawing.Size(200, 15);
            this.labelTimeElapsed.TabIndex = 26;
            this.labelTimeElapsed.Text = "labelTimeElapsed";
            this.labelTimeElapsed.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelFoldersProcessed
            // 
            this.labelFoldersProcessed.Location = new System.Drawing.Point(12, 408);
            this.labelFoldersProcessed.Name = "labelFoldersProcessed";
            this.labelFoldersProcessed.Size = new System.Drawing.Size(179, 15);
            this.labelFoldersProcessed.TabIndex = 25;
            this.labelFoldersProcessed.Text = "labelFoldersProcessed";
            this.labelFoldersProcessed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnClose
            // 
            this.btnClose.Enabled = false;
            this.btnClose.Location = new System.Drawing.Point(295, 462);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(102, 23);
            this.btnClose.TabIndex = 24;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnCancelScan
            // 
            this.btnCancelScan.Location = new System.Drawing.Point(15, 462);
            this.btnCancelScan.Name = "btnCancelScan";
            this.btnCancelScan.Size = new System.Drawing.Size(102, 23);
            this.btnCancelScan.TabIndex = 23;
            this.btnCancelScan.Text = "Cancel Scan";
            this.btnCancelScan.UseVisualStyleBackColor = true;
            this.btnCancelScan.Click += new System.EventHandler(this.btnCancelScan_Click);
            // 
            // listFolders
            // 
            this.listFolders.FormattingEnabled = true;
            this.listFolders.ItemHeight = 24;
            this.listFolders.Location = new System.Drawing.Point(15, 96);
            this.listFolders.Name = "listFolders";
            this.listFolders.Size = new System.Drawing.Size(382, 292);
            this.listFolders.TabIndex = 22;
            // 
            // textPath
            // 
            this.textPath.Location = new System.Drawing.Point(15, 30);
            this.textPath.Name = "textPath";
            this.textPath.ReadOnly = true;
            this.textPath.Size = new System.Drawing.Size(294, 31);
            this.textPath.TabIndex = 21;
            this.textPath.Text = "c:\\bin";
            // 
            // labelStartFolder
            // 
            this.labelStartFolder.AutoSize = true;
            this.labelStartFolder.Location = new System.Drawing.Point(12, 12);
            this.labelStartFolder.Name = "labelStartFolder";
            this.labelStartFolder.Size = new System.Drawing.Size(113, 24);
            this.labelStartFolder.TabIndex = 20;
            this.labelStartFolder.Text = "Start Folder:";
            // 
            // textIdentifier
            // 
            this.textIdentifier.Location = new System.Drawing.Point(15, 59);
            this.textIdentifier.Name = "textIdentifier";
            this.textIdentifier.ReadOnly = true;
            this.textIdentifier.Size = new System.Drawing.Size(382, 31);
            this.textIdentifier.TabIndex = 28;
            this.textIdentifier.Text = "c:\\bin";
            // 
            // FormScan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(413, 484);
            this.ControlBox = false;
            this.Controls.Add(this.textIdentifier);
            this.Controls.Add(this.checkQuickScan);
            this.Controls.Add(this.labelTimeElapsed);
            this.Controls.Add(this.labelFoldersProcessed);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCancelScan);
            this.Controls.Add(this.listFolders);
            this.Controls.Add(this.textPath);
            this.Controls.Add(this.labelStartFolder);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormScan";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Device Scan";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox checkQuickScan;
        private System.Windows.Forms.Label labelTimeElapsed;
        private System.Windows.Forms.Label labelFoldersProcessed;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnCancelScan;
        private System.Windows.Forms.ListBox listFolders;
        private System.Windows.Forms.TextBox textPath;
        private System.Windows.Forms.Label labelStartFolder;
        private System.Windows.Forms.TextBox textIdentifier;
    }
}