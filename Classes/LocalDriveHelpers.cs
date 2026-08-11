using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace PhotoWalker
{
    public class LocalDriveHelpers
    {
        public static long ImageFileCopy(string sourceFile,
                                         string destinationFile,
                                         bool setCreatedDate = true,
                                         bool setLastModifiedAsCreatedDate = true)
        {
            long bytesCopied = 0;

            if (!File.Exists(sourceFile))
            {
                throw new Exception("Source file does not exist");
            }

            // Read original file creation time  
            DateTime targetCreateDate = FileHelpers.GetMinimumImageTimeStamp(sourceFile);

            using (System.Drawing.Bitmap image = new Bitmap(sourceFile))
            {
                // update image date
                FileHelpers.SetImageDateProperty(image, targetCreateDate);

                image.Save(destinationFile);
                bytesCopied = sourceFile.Length;
            }
            if (setCreatedDate)
            {
                if (setCreatedDate) File.SetCreationTime(destinationFile, targetCreateDate);
                if (setLastModifiedAsCreatedDate) File.SetLastWriteTime(destinationFile, targetCreateDate);

            }
            return bytesCopied;
        }

        public static long FileFastCopy(string sourceFile,
                                    string destinationFile,
                                    bool setCreatedDate = true,
                                    bool setLastModifiedAsCreatedDate = true)
        {
            long bytesCopied = 0;

            if (!File.Exists(sourceFile))
            {
                throw new Exception("Source file does not exist");
            }

            // Read original file creation time  
            DateTime targetCreateDate = FileHelpers.GetMinimumImageTimeStamp(sourceFile);

            int array_length = (int)Math.Pow(2, 19);
            byte[] dataArray = new byte[array_length];

            using (FileStream fsread = new FileStream(sourceFile, FileMode.Open, FileAccess.Read, FileShare.None, array_length))
            {
                using (BinaryReader bwread = new BinaryReader(fsread))
                {
                    using (FileStream fswrite = new FileStream(destinationFile, FileMode.Create, FileAccess.Write, FileShare.None, array_length))
                    {
                        using (BinaryWriter bwwrite = new BinaryWriter(fswrite))
                        {
                            for (; ; )
                            {
                                int read = bwread.Read(dataArray, 0, array_length);
                                if (0 == read)
                                    break;

                                bytesCopied += read;

                                bwwrite.Write(dataArray, 0, read);
                            }
                        }
                    }
                }
            }

            // set creation and modified time on target file
            if (setCreatedDate) File.SetCreationTime(destinationFile, targetCreateDate);
            if (setLastModifiedAsCreatedDate) File.SetLastWriteTime(destinationFile, targetCreateDate);

            return bytesCopied;
        }


        static public void FileCopyTimestamps(string sourceFile,
                                        string destinationFile,
                                        bool setCreatedDate = true,
                                        bool setLastModifiedAsCreatedDate = true)
        {
            if (!FileHelpers.LocalFileExists(sourceFile))
            {
                throw new Exception("Source file does not exist");
            }
            if (!File.Exists(destinationFile))
            {
                throw new Exception("Destination file does not exist");
            }

            DateTime minimumTime = FileHelpers.GetMinimumImageTimeStamp(sourceFile);

            // set creation time on target file
            if (setCreatedDate) File.SetCreationTime(destinationFile, minimumTime);
            if (setLastModifiedAsCreatedDate) File.SetLastWriteTime(destinationFile, minimumTime);
        }


        public static string GetDuplicateFileName(string destFile)
        {
            string newname;
            int i = 1;
            do
            {
                string fileext = Path.GetExtension(destFile);
                string folderName = Path.GetDirectoryName(destFile);
                string filename = Path.GetFileNameWithoutExtension(destFile);

                filename = String.Format("{0} - Copy {1}{2}", filename, i, fileext);
                newname = Path.Combine(folderName, filename);
            } while (File.Exists(newname));

            return newname;
        }
    }
}
