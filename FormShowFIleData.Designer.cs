namespace PhotoWalker
{
    partial class FormShowFileData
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
            this.label1 = new System.Windows.Forms.Label();
            this.textFile1 = new System.Windows.Forms.TextBox();
            this.buttonBrowseFile1 = new System.Windows.Forms.Button();
            this.buttonBrowse2 = new System.Windows.Forms.Button();
            this.textFile2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonLoad = new System.Windows.Forms.Button();
            this.listFile1 = new System.Windows.Forms.ListBox();
            this.listFile2 = new System.Windows.Forms.ListBox();
            this.picFile1 = new System.Windows.Forms.PictureBox();
            this.picFile2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picFile1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFile2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "File1";
            // 
            // textFile1
            // 
            this.textFile1.Location = new System.Drawing.Point(47, 20);
            this.textFile1.Name = "textFile1";
            this.textFile1.Size = new System.Drawing.Size(348, 20);
            this.textFile1.TabIndex = 1;
            // 
            // buttonBrowseFile1
            // 
            this.buttonBrowseFile1.Location = new System.Drawing.Point(401, 18);
            this.buttonBrowseFile1.Name = "buttonBrowseFile1";
            this.buttonBrowseFile1.Size = new System.Drawing.Size(40, 23);
            this.buttonBrowseFile1.TabIndex = 2;
            this.buttonBrowseFile1.Text = "...";
            this.buttonBrowseFile1.UseVisualStyleBackColor = true;
            this.buttonBrowseFile1.Click += new System.EventHandler(this.buttonBrowseFile1_Click);
            // 
            // buttonBrowse2
            // 
            this.buttonBrowse2.Location = new System.Drawing.Point(883, 20);
            this.buttonBrowse2.Name = "buttonBrowse2";
            this.buttonBrowse2.Size = new System.Drawing.Size(40, 23);
            this.buttonBrowse2.TabIndex = 5;
            this.buttonBrowse2.Text = "...";
            this.buttonBrowse2.UseVisualStyleBackColor = true;
            this.buttonBrowse2.Click += new System.EventHandler(this.buttonBrowse2_Click);
            // 
            // textFile2
            // 
            this.textFile2.Location = new System.Drawing.Point(529, 21);
            this.textFile2.Name = "textFile2";
            this.textFile2.Size = new System.Drawing.Size(348, 20);
            this.textFile2.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(498, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "File2";
            // 
            // buttonLoad
            // 
            this.buttonLoad.Location = new System.Drawing.Point(337, 64);
            this.buttonLoad.Name = "buttonLoad";
            this.buttonLoad.Size = new System.Drawing.Size(206, 23);
            this.buttonLoad.TabIndex = 6;
            this.buttonLoad.Text = "Load File Data";
            this.buttonLoad.UseVisualStyleBackColor = true;
            this.buttonLoad.Click += new System.EventHandler(this.buttonLoad_Click);
            // 
            // listFile1
            // 
            this.listFile1.FormattingEnabled = true;
            this.listFile1.Location = new System.Drawing.Point(47, 109);
            this.listFile1.Name = "listFile1";
            this.listFile1.Size = new System.Drawing.Size(348, 160);
            this.listFile1.TabIndex = 7;
            // 
            // listFile2
            // 
            this.listFile2.FormattingEnabled = true;
            this.listFile2.Location = new System.Drawing.Point(529, 109);
            this.listFile2.Name = "listFile2";
            this.listFile2.Size = new System.Drawing.Size(348, 160);
            this.listFile2.TabIndex = 8;
            // 
            // picFile1
            // 
            this.picFile1.Location = new System.Drawing.Point(47, 297);
            this.picFile1.Name = "picFile1";
            this.picFile1.Size = new System.Drawing.Size(348, 261);
            this.picFile1.TabIndex = 9;
            this.picFile1.TabStop = false;
            // 
            // picFile2
            // 
            this.picFile2.Location = new System.Drawing.Point(529, 297);
            this.picFile2.Name = "picFile2";
            this.picFile2.Size = new System.Drawing.Size(348, 261);
            this.picFile2.TabIndex = 10;
            this.picFile2.TabStop = false;
            // 
            // FormShowFileData
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(935, 598);
            this.Controls.Add(this.picFile2);
            this.Controls.Add(this.picFile1);
            this.Controls.Add(this.listFile2);
            this.Controls.Add(this.listFile1);
            this.Controls.Add(this.buttonLoad);
            this.Controls.Add(this.buttonBrowse2);
            this.Controls.Add(this.textFile2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonBrowseFile1);
            this.Controls.Add(this.textFile1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormShowFileData";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Show Image File Data";
            ((System.ComponentModel.ISupportInitialize)(this.picFile1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFile2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textFile1;
        private System.Windows.Forms.Button buttonBrowseFile1;
        private System.Windows.Forms.Button buttonBrowse2;
        private System.Windows.Forms.TextBox textFile2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonLoad;
        private System.Windows.Forms.ListBox listFile1;
        private System.Windows.Forms.ListBox listFile2;
        private System.Windows.Forms.PictureBox picFile1;
        private System.Windows.Forms.PictureBox picFile2;
    }
}