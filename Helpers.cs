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

namespace PhotoWalker
{
    public class Helpers
    {
        #region Extension Logic

        public static string GetParentFolder( string filepath )
        {
            // if file is in generic folder then we return ablank path so it can be put in chronologial order

            string folder = Path.GetDirectoryName(filepath);
            string parentFolder = Path.GetFileName(folder);

            if (parentFolder == "" || parentFolder.EndsWith(":\\"))
            {
                return "";
            }

            if (Globals.blacklistFolders.Contains(parentFolder.ToUpper())) return "";

            if (Globals.baseImageFolders.Contains(parentFolder.ToUpper())) return "";

            // match DCF folder format  ###xxxxxx
            // https://en.wikipedia.org/wiki/Design_rule_for_Camera_File_system

            if ( IsRegExMatch("^[0-9]{3}[a-zA-Z0-9._-]{5}$", parentFolder )) return "";


            if (Globals.baseVideoFolders.Contains(parentFolder.ToUpper())) return "";
            if (Globals.baseDocumentFolders.Contains(parentFolder.ToUpper())) return "";

            // match formats that look like years (we will use date from pictures)
            if (IsRegExMatch("^[0-9]{4}-[0-9]{2}-[0-9]{2}$", parentFolder)) return ""; // yyyy-MM-dd
            if (IsRegExMatch("^[0-9]{2}-[0-9]{2}-[0-9]{4}$", parentFolder)) return ""; // MM-dd-yyyy

            return parentFolder;
        }

        private static bool IsRegExMatch(string pattern, string match)
        {
            Regex regex = new Regex(pattern);
            return regex.IsMatch(match);
        }



        public static bool IsMatchingFile(string filepath)
        {
            if (Globals.copyAllFiles) return true;
            if (Globals.copyImageFiles ) if (IsImageFile(filepath) && Helpers.IsValidImage(filepath)) return true;
            if (Globals.copyVideoFiles)  if (IsVideoFile(filepath)) return true;
            if (Globals.copyOfficeFiles) if (IsOfficeFile(filepath)) return true;

            return false;
        }

        public static bool IsImageFile(string filepath)
        {
            string ext = Path.GetExtension(filepath).ToUpper();
            return (Globals.imageExtensions.Contains(ext));
        }

        public static bool IsVideoFile(string filepath)
        {
            string ext = Path.GetExtension(filepath).ToUpper();
            return (Globals.videoExtensions.Contains(ext));
        }

        public static bool IsOfficeFile(string filepath)
        {
            string ext = Path.GetExtension(filepath).ToUpper();
            return (Globals.officeExtensions.Contains(ext));
        }

        public static bool IsAudioFile(string filepath)
        {
            string ext = Path.GetExtension(filepath).ToUpper();
            return (Globals.audioExtensions.Contains(ext));
        }
        public static bool IsWebFile(string filepath)
        {
            string ext = Path.GetExtension(filepath).ToUpper();
            return (Globals.webExtensions.Contains(ext));
        }
        public static bool IsZipFile(string filepath)
        {
            string ext = Path.GetExtension(filepath).ToUpper();
            return (Globals.zipExtensions.Contains(ext));
        }

        public static bool IsPdfFile(string filepath)
        {
            string ext = Path.GetExtension(filepath).ToUpper();
            return (Globals.pdfExtensions.Contains(ext));
        }

        public static bool IsTxtFile(string filepath)
        {
            string ext = Path.GetExtension(filepath).ToUpper();
            return (Globals.txtExtensions.Contains(ext));
        }

        public static bool IsXmlFile(string filepath)
        {
            string ext = Path.GetExtension(filepath).ToUpper();
            return (Globals.xmlExtensions.Contains(ext));
        }

        #endregion


        public static string GetFormattedFileSize(double fileSize)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            int order = 0;
            while (fileSize >= 1024 && order < sizes.Length - 1)
            {
                order++;
                fileSize = fileSize / 1024;
            }

            // Adjust the format string to your preferences. For example "{0:0.#}{1}" would
            // show a single decimal place, and no space.
            return String.Format("{0:0.##} {1}", fileSize, sizes[order]);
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
            DateTime targetCreateDate = GetMinimumImageTimeStamp(sourceFile);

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

        public static DateTime GetMinimumImageTimeStamp(string filepath)
        {
            // Read original file creation time  
            DateTime sourceCreationTime = File.GetCreationTime(filepath);
            DateTime sourceModifiedTime = File.GetLastWriteTime(filepath);

            DateTime? imageTakenTime = null;
            try
            {
                imageTakenTime = (DateTime)Helpers.GetPictureTakenTime(filepath);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("GetMinimumImageTimeStamp - " + filepath + "Error: " + ex.Message);
            }

            // choose the least of the three dates
            DateTime minimumTime = sourceCreationTime;
            if (sourceModifiedTime < minimumTime) minimumTime = sourceModifiedTime;
            if (imageTakenTime != null && imageTakenTime < minimumTime) minimumTime = (DateTime)imageTakenTime;

            return minimumTime;
        }

        static public void FileCopyTimestamps(string sourceFile,
                                        string destinationFile,
                                        bool setCreatedDate = true,
                                        bool setLastModifiedAsCreatedDate = true)
        {
            if (!File.Exists(sourceFile))
            {
                throw new Exception("Source file does not exist");
            }
            if (!File.Exists(destinationFile))
            {
                throw new Exception("Destination file does not exist");
            }

            DateTime minimumTime = GetMinimumImageTimeStamp(sourceFile);

            // set creation time on target file
            if (setCreatedDate) File.SetCreationTime(destinationFile, minimumTime);
            if (setLastModifiedAsCreatedDate) File.SetLastWriteTime(destinationFile, minimumTime);
        }

        static public bool IsValidImage( string filepath )
        {
            bool valid = false;
            try
            {
                using (System.Drawing.Bitmap image = new Bitmap(filepath))
                {
                    valid = true;
                }
            }
            catch { }

            return valid;
        }

        static public string GetMd5Hash(string filepath)
        {
            string hashStr = String.Empty;
            try
            {
                using (var md5 = MD5.Create())
                {
                    using (var stream = File.OpenRead(filepath))
                    {
                        byte[] hash = md5.ComputeHash(stream);
                        hashStr = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                    }
                }
            }
            catch { }

            return hashStr;
        }
        static public DateTime? GetPictureTakenTime(string filepath)
        {
            // if taken exists, use it
            // else use file creation date

            if (!File.Exists(filepath))
            {
                throw new Exception("Image file does not exist");
            }

            DateTime? takenDate = null;

            using (System.Drawing.Bitmap image = new Bitmap(filepath))
            {
                // Check the two possible date fields in the image for the taken date

                // PropertyTagDateTime
                takenDate = GetImageDateProperty(image, 0x132);
                if (takenDate == null)
                {
                    // PropertyTagExifDTOrig
                    takenDate = GetImageDateProperty(image, 0x9003);
                }
            }
            return takenDate;
        }

        static public DateTime? GetImageDateProperty(System.Drawing.Bitmap image, int propertyId)
        {
            DateTime? value = null;
            PropertyItem propItem = null;

            if (image.PropertyIdList.Contains(propertyId))
            {
                propItem = image.GetPropertyItem(propertyId);

                if (propItem != null)
                {
                    try
                    {
                        System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
                        string text = encoding.GetString(propItem.Value, 0, propItem.Len - 1);
                        CultureInfo provider = CultureInfo.InvariantCulture;
                        value = DateTime.ParseExact(text, "yyyy:MM:d H:m:s", provider);
                    }
                    catch { }
                }
            }

            return value;
        }

        static public List<StorageDevice> GetDriveIdentifiers()
        {
            List<StorageDevice> storageDevices = new List<StorageDevice>();

            ManagementObjectSearcher theSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive"); //);

            foreach (ManagementObject currentObject in theSearcher.Get())
            {
                ManagementObject theSerialNumberObjectQuery = new ManagementObject("Win32_PhysicalMedia.Tag='" + currentObject["DeviceID"] + "'");

                StorageDevice sd = new StorageDevice();

                if (currentObject["Caption"] != null) sd.caption = currentObject["Caption"].ToString();
                if (currentObject["SerialNumber"] != null) sd.serialNumber = currentObject["SerialNumber"].ToString();
                if (currentObject["InterfaceType"] != null) sd.interfaceType = currentObject["InterfaceType"].ToString();
                if (currentObject["Manufacturer"] != null) sd.manufacturer = currentObject["Manufacturer"].ToString();
                if (currentObject["Model"] != null) sd.model = currentObject["Model"].ToString();

                //sd.path = GetDriveLetter(sd.interfaceType, sd.deviceId);

                storageDevices.Add(sd);
            }
            return storageDevices;
        }

        public static string GetDriveLetter(string deviceType, string deviceId)
        {
            string driveLetter = "";
            foreach (ManagementObject device in new ManagementObjectSearcher(@"SELECT * FROM Win32_DiskDrive").Get())
            {
                foreach (ManagementObject partition in new ManagementObjectSearcher(
                    "ASSOCIATORS OF {Win32_DiskDrive.DeviceID='" + device.Properties["DeviceID"].Value
                    + "'} WHERE AssocClass = Win32_DiskDriveToDiskPartition").Get())
                {
                    if (deviceId == device.Properties["DeviceID"].Value.ToString())
                    {
                        foreach (ManagementObject disk in new ManagementObjectSearcher(
                                "ASSOCIATORS OF {Win32_DiskPartition.DeviceID='"
                                    + partition["DeviceID"]
                                    + "'} WHERE AssocClass = Win32_LogicalDiskToPartition").Get())
                        {
                            driveLetter = disk["Name"].ToString();
                        }
                        break;
                    }
                }
            }
            return driveLetter;
        }
        public static DriveInformation GetDriveInformation(string driveLetter)
        {
            DriveInformation driveInformation = new DriveInformation();

            using (var partitions = new ManagementObjectSearcher("ASSOCIATORS OF {Win32_LogicalDisk.DeviceID='" + driveLetter +
                                              "'} WHERE ResultClass=Win32_DiskPartition"))
            {
                foreach (var partition in partitions.Get())
                {
                    using (var drives = new ManagementObjectSearcher("ASSOCIATORS OF {Win32_DiskPartition.DeviceID='" +
                                                         partition["DeviceID"] +
                                                         "'} WHERE ResultClass=Win32_DiskDrive"))
                    {
                        foreach (var drive in drives.Get())
                        {
                            if (drive["Caption"] != null) driveInformation.caption = drive["Caption"].ToString();
                            if (drive["SerialNumber"] != null) driveInformation.serialNumber = drive["SerialNumber"].ToString();
                            if (drive["Manufacturer"] != null) driveInformation.manufacturer = drive["Manufacturer"].ToString();
                            if (drive["Model"] != null) driveInformation.model = drive["Model"].ToString();
                            if (drive["InterfaceType"] != null) driveInformation.interfaceType = drive["InterfaceType"].ToString();

                            // create unique identifier
                            driveInformation.identifier = driveInformation.model;
                            if (driveInformation.identifier != "") driveInformation.identifier += " ";
                            driveInformation.identifier += driveInformation.serialNumber;
                        }
                    }

                }
            }
            return driveInformation;
        }

        public static string GetDuplicateFileName(string destFile)
        {
            string newname = destFile;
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
