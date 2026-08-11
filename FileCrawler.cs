using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PhotoWalker.FormCopy;

namespace PhotoWalker
{
    public class FileCrawler
    {
        public delegate bool FileProcessorDelegate(string filePath);
        public delegate bool FolderProcessorDelegate(string filePath);

        public FileProcessorDelegate fileProcessor { get; set; }
        public FolderProcessorDelegate folderProcessor { get; set; }

        public bool CrawlFolder(string parentFolder)
        {
            bool cancelProcessing = false;

            // Process Files
            foreach (string f in Directory.GetFiles(parentFolder))
            {
                try
                {
                    if (fileProcessor != null)
                    {
                        cancelProcessing = fileProcessor(f);
                        if (cancelProcessing) return true;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error procesing file: " + f + " Error: " + ex.ToString());
                    return (true);
                }
            }

            // Process sub folders
            foreach (string childFolder in Directory.GetDirectories(parentFolder))
            {
                try
                {
                    if (folderProcessor != null)
                    {
                        cancelProcessing = folderProcessor(childFolder);
                        if (cancelProcessing) return true;
                    }
                    CrawlFolder(childFolder);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error procesing folder: " + childFolder + " Error: " + ex.ToString());
                    return true;
                }
            }
            return false;
        }
    }
}
