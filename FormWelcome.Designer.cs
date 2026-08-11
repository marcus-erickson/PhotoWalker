namespace PhotoWalker
{
    partial class FormWelcome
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
            this.buttonStart = new System.Windows.Forms.Button();
            this.labelQuestion = new System.Windows.Forms.Label();
            this.checkImageFiles = new System.Windows.Forms.CheckBox();
            this.checkVideoFiles = new System.Windows.Forms.CheckBox();
            this.checkOfficeFiles = new System.Windows.Forms.CheckBox();
            this.checkAllFiles = new System.Windows.Forms.CheckBox();
            this.checkAudioFiles = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.buttonBrowse = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.LinkClose = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // buttonStart
            // 
            this.buttonStart.BackColor = System.Drawing.Color.LightGray;
            this.buttonStart.ForeColor = System.Drawing.Color.Black;
            this.buttonStart.Location = new System.Drawing.Point(169, 414);
            this.buttonStart.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(219, 54);
            this.buttonStart.TabIndex = 0;
            this.buttonStart.Text = "Let\'s Get Started!";
            this.buttonStart.UseVisualStyleBackColor = false;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // labelQuestion
            // 
            this.labelQuestion.AutoSize = true;
            this.labelQuestion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.labelQuestion.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelQuestion.ForeColor = System.Drawing.Color.White;
            this.labelQuestion.Location = new System.Drawing.Point(58, 118);
            this.labelQuestion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelQuestion.Name = "labelQuestion";
            this.labelQuestion.Size = new System.Drawing.Size(330, 19);
            this.labelQuestion.TabIndex = 2;
            this.labelQuestion.Text = "1. What kind of files are you interested in saving?";
            // 
            // checkImageFiles
            // 
            this.checkImageFiles.AutoSize = true;
            this.checkImageFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.checkImageFiles.Checked = true;
            this.checkImageFiles.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkImageFiles.ForeColor = System.Drawing.Color.White;
            this.checkImageFiles.Location = new System.Drawing.Point(92, 146);
            this.checkImageFiles.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.checkImageFiles.Name = "checkImageFiles";
            this.checkImageFiles.Size = new System.Drawing.Size(165, 19);
            this.checkImageFiles.TabIndex = 3;
            this.checkImageFiles.Text = "Pictures (Photos, Images)";
            this.checkImageFiles.UseVisualStyleBackColor = false;
            // 
            // checkVideoFiles
            // 
            this.checkVideoFiles.AutoSize = true;
            this.checkVideoFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.checkVideoFiles.Checked = true;
            this.checkVideoFiles.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkVideoFiles.ForeColor = System.Drawing.Color.White;
            this.checkVideoFiles.Location = new System.Drawing.Point(92, 174);
            this.checkVideoFiles.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.checkVideoFiles.Name = "checkVideoFiles";
            this.checkVideoFiles.Size = new System.Drawing.Size(63, 19);
            this.checkVideoFiles.TabIndex = 4;
            this.checkVideoFiles.Text = "Videos";
            this.checkVideoFiles.UseVisualStyleBackColor = false;
            // 
            // checkOfficeFiles
            // 
            this.checkOfficeFiles.AutoSize = true;
            this.checkOfficeFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.checkOfficeFiles.ForeColor = System.Drawing.Color.White;
            this.checkOfficeFiles.Location = new System.Drawing.Point(92, 200);
            this.checkOfficeFiles.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.checkOfficeFiles.Name = "checkOfficeFiles";
            this.checkOfficeFiles.Size = new System.Drawing.Size(309, 19);
            this.checkOfficeFiles.TabIndex = 5;
            this.checkOfficeFiles.Text = "Office Documents (Word, Spreadsheets, Slides, etc. )";
            this.checkOfficeFiles.UseVisualStyleBackColor = false;
            // 
            // checkAllFiles
            // 
            this.checkAllFiles.AutoSize = true;
            this.checkAllFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.checkAllFiles.Enabled = false;
            this.checkAllFiles.ForeColor = System.Drawing.Color.White;
            this.checkAllFiles.Location = new System.Drawing.Point(92, 252);
            this.checkAllFiles.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.checkAllFiles.Name = "checkAllFiles";
            this.checkAllFiles.Size = new System.Drawing.Size(87, 19);
            this.checkAllFiles.TabIndex = 6;
            this.checkAllFiles.Text = "Everything!";
            this.checkAllFiles.UseVisualStyleBackColor = false;
            this.checkAllFiles.Visible = false;
            // 
            // checkAudioFiles
            // 
            this.checkAudioFiles.AutoSize = true;
            this.checkAudioFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.checkAudioFiles.ForeColor = System.Drawing.Color.White;
            this.checkAudioFiles.Location = new System.Drawing.Point(92, 226);
            this.checkAudioFiles.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.checkAudioFiles.Name = "checkAudioFiles";
            this.checkAudioFiles.Size = new System.Drawing.Size(196, 19);
            this.checkAudioFiles.TabIndex = 7;
            this.checkAudioFiles.Text = "Audio files (Music, Recordings)";
            this.checkAudioFiles.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.label1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(58, 284);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(262, 19);
            this.label1.TabIndex = 8;
            this.label1.Text = "2. Where would you like to save these?";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.Black;
            this.textBox1.ForeColor = System.Drawing.Color.White;
            this.textBox1.Location = new System.Drawing.Point(92, 310);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(369, 23);
            this.textBox1.TabIndex = 9;
            this.textBox1.Text = "c:\\SaveFiles";
            // 
            // buttonBrowse
            // 
            this.buttonBrowse.BackColor = System.Drawing.Color.LightGray;
            this.buttonBrowse.ForeColor = System.Drawing.Color.Black;
            this.buttonBrowse.Location = new System.Drawing.Point(469, 310);
            this.buttonBrowse.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.buttonBrowse.Name = "buttonBrowse";
            this.buttonBrowse.Size = new System.Drawing.Size(26, 23);
            this.buttonBrowse.TabIndex = 10;
            this.buttonBrowse.Text = "...";
            this.buttonBrowse.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.label2.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(92, 24);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(372, 39);
            this.label2.TabIndex = 12;
            this.label2.Text = "Welcome to Photo Walker!";
            // 
            // LinkClose
            // 
            this.LinkClose.AutoSize = true;
            this.LinkClose.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LinkClose.LinkColor = System.Drawing.Color.LightBlue;
            this.LinkClose.Location = new System.Drawing.Point(195, 497);
            this.LinkClose.Name = "LinkClose";
            this.LinkClose.Size = new System.Drawing.Size(168, 17);
            this.LinkClose.TabIndex = 13;
            this.LinkClose.TabStop = true;
            this.LinkClose.Text = "No thanks, I will do this later";
            this.LinkClose.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinkClose_LinkClicked_1);
            // 
            // FormWelcome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.ClientSize = new System.Drawing.Size(556, 547);
            this.Controls.Add(this.LinkClose);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonBrowse);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.checkAudioFiles);
            this.Controls.Add(this.checkAllFiles);
            this.Controls.Add(this.checkOfficeFiles);
            this.Controls.Add(this.checkVideoFiles);
            this.Controls.Add(this.checkImageFiles);
            this.Controls.Add(this.labelQuestion);
            this.Controls.Add(this.buttonStart);
            this.Font = new System.Drawing.Font("Calibri", 9.75F);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormWelcome";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Photo Walker";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonStart;
        private System.Windows.Forms.Label labelQuestion;
        private System.Windows.Forms.CheckBox checkImageFiles;
        private System.Windows.Forms.CheckBox checkVideoFiles;
        private System.Windows.Forms.CheckBox checkOfficeFiles;
        private System.Windows.Forms.CheckBox checkAllFiles;
        private System.Windows.Forms.CheckBox checkAudioFiles;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button buttonBrowse;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.LinkLabel LinkClose;
    }
}