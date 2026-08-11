namespace PhotoWalker
{
    partial class FormSettings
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
            this.labelQuestion = new System.Windows.Forms.Label();
            this.checkPictures = new System.Windows.Forms.CheckBox();
            this.checkVideos = new System.Windows.Forms.CheckBox();
            this.checkOfficeDocs = new System.Windows.Forms.CheckBox();
            this.checkEverything = new System.Windows.Forms.CheckBox();
            this.checkAudio = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.buttonBrowse = new System.Windows.Forms.Button();
            this.radioUseOriginalFolder = new System.Windows.Forms.RadioButton();
            this.radioUseDateFormatForFolders = new System.Windows.Forms.RadioButton();
            this.checkRetainDuplicates = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonClose = new System.Windows.Forms.Button();
            this.buttonOK = new System.Windows.Forms.Button();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // labelQuestion
            // 
            this.labelQuestion.AutoSize = true;
            this.labelQuestion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.labelQuestion.ForeColor = System.Drawing.Color.White;
            this.labelQuestion.Location = new System.Drawing.Point(12, 21);
            this.labelQuestion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelQuestion.Name = "labelQuestion";
            this.labelQuestion.Size = new System.Drawing.Size(404, 24);
            this.labelQuestion.TabIndex = 2;
            this.labelQuestion.Text = "What kind of files are you interested in saving?";
            // 
            // checkPictures
            // 
            this.checkPictures.AutoSize = true;
            this.checkPictures.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.checkPictures.Checked = true;
            this.checkPictures.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkPictures.ForeColor = System.Drawing.Color.White;
            this.checkPictures.Location = new System.Drawing.Point(15, 49);
            this.checkPictures.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.checkPictures.Name = "checkPictures";
            this.checkPictures.Size = new System.Drawing.Size(271, 28);
            this.checkPictures.TabIndex = 3;
            this.checkPictures.Text = "Pictures (photos, images, ...)";
            this.checkPictures.UseVisualStyleBackColor = false;
            // 
            // checkVideos
            // 
            this.checkVideos.AutoSize = true;
            this.checkVideos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.checkVideos.Checked = true;
            this.checkVideos.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkVideos.ForeColor = System.Drawing.Color.White;
            this.checkVideos.Location = new System.Drawing.Point(15, 77);
            this.checkVideos.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.checkVideos.Name = "checkVideos";
            this.checkVideos.Size = new System.Drawing.Size(92, 28);
            this.checkVideos.TabIndex = 4;
            this.checkVideos.Text = "Videos";
            this.checkVideos.UseVisualStyleBackColor = false;
            // 
            // checkOfficeDocs
            // 
            this.checkOfficeDocs.AutoSize = true;
            this.checkOfficeDocs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.checkOfficeDocs.ForeColor = System.Drawing.Color.White;
            this.checkOfficeDocs.Location = new System.Drawing.Point(15, 103);
            this.checkOfficeDocs.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.checkOfficeDocs.Name = "checkOfficeDocs";
            this.checkOfficeDocs.Size = new System.Drawing.Size(470, 28);
            this.checkOfficeDocs.TabIndex = 5;
            this.checkOfficeDocs.Text = "Office Documents (Word, Spreadsheets, Slides, etc. )";
            this.checkOfficeDocs.UseVisualStyleBackColor = false;
            // 
            // checkEverything
            // 
            this.checkEverything.AutoSize = true;
            this.checkEverything.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.checkEverything.Enabled = false;
            this.checkEverything.ForeColor = System.Drawing.Color.White;
            this.checkEverything.Location = new System.Drawing.Point(15, 155);
            this.checkEverything.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.checkEverything.Name = "checkEverything";
            this.checkEverything.Size = new System.Drawing.Size(131, 28);
            this.checkEverything.TabIndex = 6;
            this.checkEverything.Text = "Everything!";
            this.checkEverything.UseVisualStyleBackColor = false;
            this.checkEverything.Visible = false;
            // 
            // checkAudio
            // 
            this.checkAudio.AutoSize = true;
            this.checkAudio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.checkAudio.ForeColor = System.Drawing.Color.White;
            this.checkAudio.Location = new System.Drawing.Point(15, 129);
            this.checkAudio.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.checkAudio.Name = "checkAudio";
            this.checkAudio.Size = new System.Drawing.Size(313, 28);
            this.checkAudio.TabIndex = 7;
            this.checkAudio.Text = "Audio files (Music, recordings, ...)";
            this.checkAudio.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(13, 203);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(317, 24);
            this.label1.TabIndex = 8;
            this.label1.Text = "Where would you like to save these?";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.DimGray;
            this.textBox1.ForeColor = System.Drawing.Color.White;
            this.textBox1.Location = new System.Drawing.Point(15, 228);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(341, 31);
            this.textBox1.TabIndex = 9;
            this.textBox1.Text = "c:\\SaveFiles";
            // 
            // buttonBrowse
            // 
            this.buttonBrowse.BackColor = System.Drawing.Color.DimGray;
            this.buttonBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonBrowse.ForeColor = System.Drawing.Color.Black;
            this.buttonBrowse.Location = new System.Drawing.Point(364, 227);
            this.buttonBrowse.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.buttonBrowse.Name = "buttonBrowse";
            this.buttonBrowse.Size = new System.Drawing.Size(33, 27);
            this.buttonBrowse.TabIndex = 10;
            this.buttonBrowse.Text = "...";
            this.buttonBrowse.UseVisualStyleBackColor = false;
            // 
            // radioUseOriginalFolder
            // 
            this.radioUseOriginalFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.radioUseOriginalFolder.AutoSize = true;
            this.radioUseOriginalFolder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.radioUseOriginalFolder.ForeColor = System.Drawing.Color.White;
            this.radioUseOriginalFolder.Location = new System.Drawing.Point(16, 533);
            this.radioUseOriginalFolder.Name = "radioUseOriginalFolder";
            this.radioUseOriginalFolder.Size = new System.Drawing.Size(194, 28);
            this.radioUseOriginalFolder.TabIndex = 11;
            this.radioUseOriginalFolder.Text = "Use Original Folder";
            this.radioUseOriginalFolder.UseVisualStyleBackColor = false;
            // 
            // radioUseDateFormatForFolders
            // 
            this.radioUseDateFormatForFolders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.radioUseDateFormatForFolders.AutoSize = true;
            this.radioUseDateFormatForFolders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.radioUseDateFormatForFolders.ForeColor = System.Drawing.Color.White;
            this.radioUseDateFormatForFolders.Location = new System.Drawing.Point(16, 553);
            this.radioUseDateFormatForFolders.Name = "radioUseDateFormatForFolders";
            this.radioUseDateFormatForFolders.Size = new System.Drawing.Size(326, 28);
            this.radioUseDateFormatForFolders.TabIndex = 12;
            this.radioUseDateFormatForFolders.Text = "Use Date Format for Target Folders";
            this.radioUseDateFormatForFolders.UseVisualStyleBackColor = false;
            // 
            // checkRetainDuplicates
            // 
            this.checkRetainDuplicates.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.checkRetainDuplicates.AutoSize = true;
            this.checkRetainDuplicates.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.checkRetainDuplicates.ForeColor = System.Drawing.Color.White;
            this.checkRetainDuplicates.Location = new System.Drawing.Point(659, 77);
            this.checkRetainDuplicates.Name = "checkRetainDuplicates";
            this.checkRetainDuplicates.Size = new System.Drawing.Size(182, 28);
            this.checkRetainDuplicates.TabIndex = 13;
            this.checkRetainDuplicates.Text = "Retain Duplicates";
            this.checkRetainDuplicates.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(13, 289);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 24);
            this.label2.TabIndex = 14;
            this.label2.Text = "Advanced Settings";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.BackColor = System.Drawing.Color.DimGray;
            this.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonClose.Location = new System.Drawing.Point(448, 478);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(87, 27);
            this.buttonClose.TabIndex = 16;
            this.buttonClose.Text = "Close";
            this.buttonClose.UseVisualStyleBackColor = false;
            // 
            // buttonOK
            // 
            this.buttonOK.BackColor = System.Drawing.Color.DimGray;
            this.buttonOK.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonOK.Location = new System.Drawing.Point(355, 478);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(87, 27);
            this.buttonOK.TabIndex = 15;
            this.buttonOK.Text = "OK";
            this.buttonOK.UseVisualStyleBackColor = false;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(688, 114);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(265, 28);
            this.radioButton1.TabIndex = 17;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Quick (name, size, file date)";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(688, 153);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(451, 28);
            this.radioButton2.TabIndex = 18;
            this.radioButton2.Text = "Full (name, size, metadata date, image attributes)";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // FormSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.ClientSize = new System.Drawing.Size(1217, 731);
            this.Controls.Add(this.radioButton2);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.radioUseOriginalFolder);
            this.Controls.Add(this.radioUseDateFormatForFolders);
            this.Controls.Add(this.checkRetainDuplicates);
            this.Controls.Add(this.buttonBrowse);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.checkAudio);
            this.Controls.Add(this.checkEverything);
            this.Controls.Add(this.checkOfficeDocs);
            this.Controls.Add(this.checkVideos);
            this.Controls.Add(this.checkPictures);
            this.Controls.Add(this.labelQuestion);
            this.Font = new System.Drawing.Font("Calibri", 9.75F);
            this.ForeColor = System.Drawing.Color.White;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormSettings";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Settings";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labelQuestion;
        private System.Windows.Forms.CheckBox checkPictures;
        private System.Windows.Forms.CheckBox checkVideos;
        private System.Windows.Forms.CheckBox checkOfficeDocs;
        private System.Windows.Forms.CheckBox checkEverything;
        private System.Windows.Forms.CheckBox checkAudio;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button buttonBrowse;
        private System.Windows.Forms.RadioButton radioUseOriginalFolder;
        private System.Windows.Forms.RadioButton radioUseDateFormatForFolders;
        private System.Windows.Forms.CheckBox checkRetainDuplicates;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
    }
}