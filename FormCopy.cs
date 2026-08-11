using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhotoWalker
{
    public partial class FormCopy : Form
    {
        public enum TargetFolderType
        {
            OriginalFolderNames,
            YearMonthFormat
        };

        public enum DuplicateType
        {
            Retain,
            Overwrite
        };

        public enum DuplicateCheckType
        {
            Quick,
            Full
        };


        private bool firstTime = true;

        private bool cancelCopy = false;
        private string targetPath = "";
        private TargetFolderType targetFolderType = TargetFolderType.OriginalFolderNames;
        private DuplicateType duplicateType = DuplicateType.Overwrite;
        private DuplicateCheckType duplicateCheckType = DuplicateCheckType.Quick;

        public long startTicks;

        StorageDevice sd;

        public DateTime copyTime = DateTime.MinValue;
        public int filesCopied = 0;
        public int foldersCopied = 0;
        public int filesCopiedWithErrors = 0;
        public int foldersCopiedWithErrors = 0;
        public long fileSizeCopied = 0;
        public int duplicatesOverwritten = 0;

        public FormCopy( StorageDevice sd, string targetPathRoot, TargetFolderType targetFolderType, DuplicateType duplicateType, DuplicateCheckType duplicateCheckType)
        {
            InitializeComponent();

            Helpers.ApplySkin(this);


            this.sd = sd;
            this.targetPath = targetPathRoot;
            if (this.targetPath.EndsWith(":"))
            {
                this.targetPath += "\\";
            }

            this.targetFolderType = targetFolderType;
            this.duplicateType = duplicateType;
            this.duplicateCheckType = duplicateCheckType;

            // create thread - kick off copy
            textPath.Text = targetPath;

            textIdentifier.Text = sd.identifier;
        }

        protected override void OnActivated(EventArgs e)
        {
            if (!firstTime)
            {
                return;
            }
            firstTime = false;

            base.OnActivated(e);

            try
            {
                Cursor = Cursors.WaitCursor;

                copyTime = DateTime.Now;

                StartCopy();

                btnCancelCopy.Enabled = false;
                btnClose.Enabled = true;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }


        public void StartCopy()
        {
            try
            {
                cancelCopy = false;
                startTicks = System.Environment.TickCount;

                filesCopied = 0;
                foldersCopied = 0;
                filesCopiedWithErrors = 0;
                foldersCopiedWithErrors = 0;
                fileSizeCopied = 0;
                duplicatesOverwritten = 0;

                string rootPath = sd.path;
                if (rootPath.EndsWith(":"))
                {
                    rootPath += "\\";
                }

                CrawlFolder(rootPath);
            }
            finally
            {
                long stopTicks = System.Environment.TickCount;

                MessageBox.Show(this, cancelCopy ? "Copy Cancelled" : "Copy Completed", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.None;

                listFolders.Items.Add(String.Format("Folders copied: {0:n0}", foldersCopied));
                listFolders.Items.Add(String.Format("Files copied:   {0:n0}", filesCopied));
                listFolders.Items.Add(String.Format("File Size:  {0}", FileHelpers.GetFormattedFileSize(fileSizeCopied)));
                listFolders.Items.Add(String.Format("Bad files: {0:n0}", filesCopiedWithErrors));
                listFolders.Items.Add(String.Format("Bad Folders: {0:n0}", foldersCopiedWithErrors));
                listFolders.Items.Add(String.Format("Duplicates Overwritten: {0}", duplicatesOverwritten));
                // summary info
                double elapsedTime = (stopTicks - startTicks) / 1000;
                int ndx = listFolders.Items.Add("Copy Time: " + elapsedTime + " sec");
                listFolders.SelectedIndex = ndx;

                // final update of status labels
                labelFilesProcessed.Text = foldersCopied + " folders processed";
                labelTimeElapsed.Text = elapsedTime + " seconds";
            }
        }

        private void UpdateScreen()
        {
            labelFilesProcessed.Text = filesCopied + " files copied";

            long stopTicks = System.Environment.TickCount;
            double elapsedTime = (stopTicks - startTicks) / 1000;

            labelTimeElapsed.Text = elapsedTime + " seconds";
            Application.DoEvents();
        }

        void CrawlFolder(string parentFolder)
        {
            bool badFolderCounted = false;

            try
            {
                if (filesCopied % 10 == 0) UpdateScreen();

                try
                {
                    int childFilesOfThisFolder = 0;
                    foreach (string f in Directory.GetFiles(parentFolder))
                    {
                        try
                        {
                            if (cancelCopy) break;

                            FileInfo fileInfo = new FileInfo(f);

                            if (!Globals.ignoreSystemAndHiddenFiles ||
                                 (!fileInfo.Attributes.HasFlag(FileAttributes.Hidden) && !fileInfo.Attributes.HasFlag(FileAttributes.System)))
                            {
                                if (FileHelpers.IsMatchingFile(f))
                                {
                                    string srcFile = f;
                                    string destFile;
                                    string destDir;

                                    //----------------------------
                                    // Calculate TargetFolder
                                    //----------------------------
                                    if (targetFolderType == TargetFolderType.OriginalFolderNames)
                                    {
                                        string rootFolder = Path.Combine(this.targetPath, sd.identifier);
                                        string relativePath = f.Substring(Path.GetPathRoot(f).Length);

                                        destFile = Path.Combine(rootFolder, relativePath);
                                        destDir = Path.GetDirectoryName(destFile);
                                    }
                                    else
                                    {
                                        // if in a non-system folder we create a subdriectory for the file under the timestamp
                                        string lastFolder = FileHelpers.GetParentFolder(srcFile);
                                        DateTime minimumDate = FileHelpers.GetMinimumImageTimeStamp(srcFile);

                                        int year = minimumDate.Year;
                                        string month = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(minimumDate.Month);

                                        destDir = String.Format("{0}\\{1}\\{2:00}-{3}", targetPath, year, minimumDate.Month,month);
                                        if (!String.IsNullOrEmpty(lastFolder))
                                        {
                                            destDir += "\\" + lastFolder;
                                        }

                                        destFile = Path.Combine(destDir, Path.GetFileName(f));
                                    }

                                    Debug.WriteLine("Copy " + f + " to " + destFile);


                                    //----------------------------
                                    // Create Target Child Folder
                                    //----------------------------
                                    Directory.CreateDirectory(destDir);

                                    //----------------------------
                                    // duplicate file handling
                                    //----------------------------
                                    bool copyFile = true;

                                    bool duplicateFile = duplicateCheckType == DuplicateCheckType.Quick
                                        ? FileHelpers.IsDuplicateImageQuick(srcFile, destFile)
                                        : FileHelpers.IsDuplicateImageFull(srcFile, destFile);

                                    if (duplicateFile)
                                    {
                                        if (duplicateType == DuplicateType.Overwrite)
                                        {
                                            duplicatesOverwritten++;
                                            copyFile = false;
                                        }
                                        else
                                        {
                                            // rename target file and retain
                                            destFile = LocalDriveHelpers.GetDuplicateFileName(destFile);
                                        }
                                    }

                                    //----------------------------
                                    // Copy File
                                    //----------------------------
                                    long fileSize = 0;
                                    if (copyFile)
                                    {
                                        fileSize = LocalDriveHelpers.FileFastCopy(srcFile, destFile);
                                    }

                                    //----------------------------
                                    // UpdateStats
                                    //----------------------------
                                    filesCopied++;
                                    fileSizeCopied += fileSize;

                                    childFilesOfThisFolder++;
                                    if (childFilesOfThisFolder == 1) foldersCopied ++;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            filesCopiedWithErrors++;
                            Debug.WriteLine(String.Format("{0} - Error: {1}", f, ex.Message));
                        }
                        if (filesCopied % 10 == 0) UpdateScreen();
                    }
                }
                catch (Exception ex)
                {
                    foldersCopiedWithErrors++;
                    badFolderCounted = true;

                    Debug.WriteLine(String.Format("{0} - Error processing files in folder: {1}", parentFolder, ex.Message));
                }

                try
                { 
                    foreach (string childFolder in Directory.GetDirectories(parentFolder))
                    {
                        if (cancelCopy) break;

                        try
                        {
                            DirectoryInfo di = new DirectoryInfo(childFolder);
                            if (!Globals.ignoreSystemAndHiddenFiles ||
                                 (!di.Attributes.HasFlag(FileAttributes.Hidden) && !di.Attributes.HasFlag(FileAttributes.System)))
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
                        }
                        catch
                        { }
                    }
                }
                catch (Exception ex)
                {
                    if ( ! badFolderCounted ) foldersCopiedWithErrors++;

                    Debug.WriteLine(String.Format("{0} - Error processing child folders in folder: {1}", parentFolder, ex.Message));
                }

            }
            catch (Exception ex)
            {
                int ndx = listFolders.Items.Add("Error: " + ex.Message);
                listFolders.SelectedIndex = ndx;
            }
        }

        private void BtnCancelCopy_Click(object sender, EventArgs e)
        {
            listFolders.Items.Add("Copy Cancelled");

            cancelCopy = true;
            btnCancelCopy.Enabled = false;
            btnClose.Enabled = true;

        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            if (!cancelCopy)
            {
                sd.dateCopied = copyTime;

                sd.filesCopied = filesCopied;
                sd.foldersCopied = foldersCopied;
                sd.fileSizeCopied = fileSizeCopied;
                sd.filesCopiedWithErrors = filesCopiedWithErrors;
                sd.foldersCopiedWithErrors = foldersCopiedWithErrors;
                sd.duplicatesOverwritten = duplicatesOverwritten;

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
