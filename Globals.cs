using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoWalker
{
    public class Globals
    {



        private static Color DefaultBackgroundColor = Color.FromArgb(41, 43, 46);

        public static Color BackColor_Form = DefaultBackgroundColor;
        public static Color ForeColor_Form = Color.White;
        public static Color BackColor_Button = Color.DimGray;
        public static Color ForeColor_Button = Color.LightGray;
        public static Color BackColor_Textbox = Color.Black;
        public static Color ForeColor_Textbox = Color.White;
        public static Color BackColor_Label = DefaultBackgroundColor;
        public static Color ForeColor_Label = Color.White;
        public static Color BackColor_ListViewHeader = Color.Black; // DefaultBackgroundColor;
        public static Color BackColor_ListViewHeaderText = Color.White;
        public static Color BackColor_ListView = DefaultBackgroundColor; // Color.Black;
        public static Color BackColor_ListView_Selected = Color.DimGray;
        public static Color ForeColor_ListView = Color.White;
        public static Color BackColor_RadioButton = DefaultBackgroundColor;
        public static Color ForeColor_RadioButton = Color.White;
        public static Color BackColor_Checkbox = DefaultBackgroundColor;
        public static Color ForeColor_Checkbox = Color.White;
        public static Color BackColor_ListBox = Color.Black;
        public static Color ForeColor_ListBox = Color.White;
        public static Color BackColor_LinkLabel = Color.Black;
        public static Color ForeColor_LinkLabel = Color.Blue;

        public static string GarzaDeviceDatabase = "Garza_Devices.db";
        public static string EricksonDeviceDatabase = "Erickson_Devices.db";

        public static string[] blacklistFolders = new string[]
        {
            "WINDOWS",
            "RECYCLE BIN"
        };

        public static List<string> zipExtensions = new List<string> { ".ZIP" };
        public static List<string> txtExtensions = new List<string> { ".TXT", ".RTF" };
        public static List<string> pdfExtensions = new List<string> { ".PDF" };
        public static List<string> xmlExtensions = new List<string> { ".XML" };

        public static List<string> baseDocumentFolders = new List<string>
        {
            "DOCUMENTS",
            "MY DOCUMENTS",
            "DOCS",
            "DOWNLOADS"
        };

        public static List<string> baseImageFolders = new List<string>
        {
            "PICTURES",
            "MY PICTURES",
            "PICS",
            "IMAGES"
        };

        public static List<string> baseVideoFolders = new List<string>
        {
            "MY VIDEOS",
            "VIDEOS",
            "MOVIES",
            "MY MOVIES"
        };

        public static string GetImageFolder(string filepath)
        {
            string folder = Path.GetDirectoryName(filepath);


            // use last folder unless it is a base folder for that type
            // check docs and images
            // get that last folder
            // see if its in the lists (CASE INSENSITIVE)
            return "";
        }

        public static string GetVideoFolder(string filepath)
        {
            // check docs images and movies
            return "";
        }


        public static List<string> imageExtensions = new List<string>
        {
            ".BMP",
            ".PNG",
            ".JPG",
            ".JPEG",
            ".GIF",
            ".TIF"
        };

        public static List<string> videoExtensions = new List<string>
        {
            ".AVI",
            ".MOV",
            ".QT",
            ".MP4",
            ".MPG",
            ".WMV"
        };

        public static List<string> audioExtensions = new List<string>
        {
            ".AIF", ".AIFF",
            ".AU",
            ".MID", ".MIDI",
            ".WAV",
            ".MP3",
            ".WMV"
        };

        public static List<string> officeExtensions = new List<string>
        {
            ".DOC", ".DOCX", ".ODT",  // word / open source word
            ".XLS", ".XSLSX", ".ODS",  // excel
            ".PPT", ".PPTX",  // powerpoint
            ".VSD",  ".VSS",  ".VSD", ".VSX", ".VST", // Visio
            ".VSDX", ".VSSX", ".VSDM",".VSTX",".VSTM", // Visio
            ".PUB", // Publisher
            ".TXT", // Text
            ".PDF"  // PDF
        };

        public static List<string> webExtensions = new List<string>
        {
            ".HTM", ".HTML",
            ".JS",
            ".CSS", ".LESS"
        };

        // Welcome Screen Options
        public static bool showWelcome = true;
        public static bool closeAfterWelcome = false;

        public static List<StorageDevice> storageDevices = new List<StorageDevice>();

        // settings
        public static string settingsTargetFolder = "";
        public static bool retainDuplicateFiles   = false;
        public static bool quickDuplicateCheck    = true;
        public static bool promptForFriendlyName  = false;
        public static bool copyToOriginalFolders  = false;
        public static bool showHiddenDevices      = false;
        public static bool ignoreSystemAndHiddenFiles = true;

        public static bool copyImageFiles = true;
        public static bool copyVideoFiles = true;
        public static bool copyOfficeFiles = false;
        public static bool copyAudioFiles = false;
        public static bool copyAllFiles = false;


        public static void ReadSettings()
        {
            settingsTargetFolder = Properties.Settings.Default.TargetFolder;

            retainDuplicateFiles = Properties.Settings.Default.RetainDuplicateFiles;
            quickDuplicateCheck = Properties.Settings.Default.QuickDuplicateCheck;
            promptForFriendlyName = Properties.Settings.Default.PromptForFriendlyName;
            copyToOriginalFolders = Properties.Settings.Default.CopyToOriginalFolders;
            showHiddenDevices = Properties.Settings.Default.ShowHiddenDevices;
            ignoreSystemAndHiddenFiles = Properties.Settings.Default.IgnoreSystemAndHiddenFiles;

            copyImageFiles = Properties.Settings.Default.CopyImageFiles;
            copyVideoFiles = Properties.Settings.Default.CopyVideoFiles;
            copyOfficeFiles = Properties.Settings.Default.CopyOfficeFiles; 
            copyAudioFiles = Properties.Settings.Default.CopyAudioFiles;
            copyAllFiles = Properties.Settings.Default.CopyAllFiles;
            if (copyAllFiles)
            {
                copyImageFiles = copyVideoFiles = copyOfficeFiles = copyAudioFiles = true;
            }
        }
         public static void WriteSettings()
        {
            Properties.Settings.Default.TargetFolder = settingsTargetFolder;

            Properties.Settings.Default.RetainDuplicateFiles = retainDuplicateFiles;
            Properties.Settings.Default.QuickDuplicateCheck = quickDuplicateCheck;
            Properties.Settings.Default.PromptForFriendlyName = promptForFriendlyName;
            Properties.Settings.Default.CopyToOriginalFolders = copyToOriginalFolders;
            Properties.Settings.Default.ShowHiddenDevices = showHiddenDevices;
            Properties.Settings.Default.IgnoreSystemAndHiddenFiles = ignoreSystemAndHiddenFiles;

            Properties.Settings.Default.CopyImageFiles = copyImageFiles;
            Properties.Settings.Default.CopyImageFiles = copyVideoFiles;
            Properties.Settings.Default.CopyImageFiles = copyOfficeFiles;
            Properties.Settings.Default.CopyImageFiles = copyAudioFiles;
            Properties.Settings.Default.CopyAllFiles = copyAllFiles;

            Properties.Settings.Default.Save();
        }
    }
}
