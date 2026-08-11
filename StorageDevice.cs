using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoWalker
{
    public class StorageDevice : DriveInformation
    {
        // database fields
        public long id = -1;
        public string friendlyName = "";
        public string path = "";

        public DateTime dateScanned = DateTime.MinValue;
        public bool fullScan = false;

        public int totalFolders = 0;
        public int totalFiles = 0;
        public long totalFileSize = 0;

        public int imageFolders = 0;
        public int imageFiles = 0;
        public long imageFileSize = 0;
        public int imageFilesWithErrors = 0;
        public int imageFoldersWithErrors = 0;

        public DateTime dateCopied = DateTime.MinValue;
        public int filesCopied = 0;
        public int foldersCopied= 0;
        public int filesCopiedWithErrors = 0;
        public int foldersCopiedWithErrors = 0;
        public long fileSizeCopied = 0;
        public int duplicatesOverwritten = 0;

        public bool hideDevice = false;

        // non-database fields
        public Dictionary<String, FileExtension> imageExtensionDictionary = new Dictionary<string, FileExtension>();
        public static Dictionary<int, int> imageByYearDictionary = new Dictionary<int, int>();

        // scanned count
        public bool scanCompleted
        {
            get { return dateScanned != DateTime.MinValue; }
        }

        public bool copyCompleted
        {
            get { return (dateCopied != DateTime.MinValue); }
        }

        public void ResetScanValues()
        {
            // reset before re-doing scan
            dateScanned = DateTime.MinValue;
            fullScan = false;
            totalFiles = 0;
            totalFolders = 0;
            totalFileSize = 0;
            imageFiles = 0;
            imageFolders = 0;
            imageFileSize = 0;
            imageFilesWithErrors = 0;
            imageFoldersWithErrors = 0;
            imageExtensionDictionary = new Dictionary<string, FileExtension>();
            imageByYearDictionary = new Dictionary<int, int>();
        }

        public void ResetCopyValues()
        {
            dateCopied = DateTime.MinValue;
            filesCopied = 0;
            foldersCopied = 0;
            filesCopiedWithErrors = 0;
            foldersCopiedWithErrors = 0;
            fileSizeCopied = 0;
            duplicatesOverwritten = 0;
        }

        public static int LoadStorageDevicesFromDatabase()
        {
            Globals.storageDevices.Clear();
            try
            {
                SQLHelper.OpenConnection();

                SQLiteDataReader sqlite_datareader;
                SQLiteCommand sqlite_cmd;

                sqlite_cmd = SQLHelper.sqliteConnection.CreateCommand();
                sqlite_cmd.CommandText = "SELECT * FROM StorageDevices";

                sqlite_datareader = sqlite_cmd.ExecuteReader();
                while (sqlite_datareader.Read())
                {
                    StorageDevice sd = new StorageDevice();

                    int colndx = 0;
                    sd.id = SQLHelper.ReaderGetLong(sqlite_datareader, colndx++ );

                    sd.identifier = SQLHelper.ReaderGetString(sqlite_datareader, colndx++);
                    sd.friendlyName = SQLHelper.ReaderGetString(sqlite_datareader, colndx++);
                    sd.path = SQLHelper.ReaderGetString(sqlite_datareader, colndx++);
                    sd.interfaceType = SQLHelper.ReaderGetString(sqlite_datareader, colndx++);
                    sd.manufacturer = SQLHelper.ReaderGetString(sqlite_datareader, colndx++);
                    sd.model = SQLHelper.ReaderGetString(sqlite_datareader, colndx++);
                    sd.serialNumber = SQLHelper.ReaderGetString(sqlite_datareader, colndx++);
                    sd.caption = SQLHelper.ReaderGetString(sqlite_datareader, colndx++);

                    sd.dateScanned = SQLHelper.ReaderGetDateTime(sqlite_datareader, colndx++, DateTime.MinValue);
                    sd.fullScan = (SQLHelper.ReaderGetInt(sqlite_datareader, colndx++, 0) == 1);
                    sd.totalFolders = SQLHelper.ReaderGetInt(sqlite_datareader, colndx++);
                    sd.totalFiles = SQLHelper.ReaderGetInt(sqlite_datareader, colndx++);
                    sd.totalFileSize = SQLHelper.ReaderGetInt(sqlite_datareader, colndx++);
                    sd.imageFolders = SQLHelper.ReaderGetInt(sqlite_datareader, colndx++);
                    sd.imageFiles = SQLHelper.ReaderGetInt(sqlite_datareader, colndx++);
                    sd.imageFileSize = SQLHelper.ReaderGetInt(sqlite_datareader, colndx++);
                    sd.imageFilesWithErrors = SQLHelper.ReaderGetInt(sqlite_datareader, colndx++);
                    sd.imageFoldersWithErrors = SQLHelper.ReaderGetInt(sqlite_datareader, colndx++);

                    sd.dateCopied = SQLHelper.ReaderGetDateTime(sqlite_datareader, colndx++, DateTime.MinValue);
                    sd.filesCopied = SQLHelper.ReaderGetInt(sqlite_datareader, colndx++);
                    sd.foldersCopied = SQLHelper.ReaderGetInt(sqlite_datareader, colndx++);
                    sd.filesCopiedWithErrors = SQLHelper.ReaderGetInt(sqlite_datareader, colndx++);
                    sd.foldersCopiedWithErrors = SQLHelper.ReaderGetInt(sqlite_datareader, colndx++);
                    sd.fileSizeCopied = SQLHelper.ReaderGetInt(sqlite_datareader, colndx++);
                    sd.duplicatesOverwritten = SQLHelper.ReaderGetInt(sqlite_datareader, colndx++);

                    sd.hideDevice = (SQLHelper.ReaderGetInt(sqlite_datareader, colndx++) == 1);

                    Globals.storageDevices.Add(sd);
                }
            }
            catch (Exception ex )
            {
                // todo: add some logging
                Debug.WriteLine(ex);
            }
            return Globals.storageDevices.Count();
        }

        public void UpsertIntoDatabase()
        {
            // insert into global devices if not there
            // update if there
            // write to sqlite
            SQLiteCommand sqlite_cmd;

            sqlite_cmd = SQLHelper.sqliteConnection.CreateCommand();

            sqlite_cmd.CommandText =
                    "INSERT OR REPLACE INTO StorageDevices(";
            if (this.id != -1) sqlite_cmd.CommandText += "ID,";
            sqlite_cmd.CommandText +=
                        "Identifier, FriendlyName, Path," +
                        "ScanDate, FullScan, CopyDate," +
                        "TotalFolders, TotalFiles, TotalFileSize, " + 
                        "ImageFolders, ImageFiles, ImageFileSize, ImageFilesWithErrors, FoldersWithErrors," +
                        "SerialNumber, Manufacturer, Model, InterfaceType, Caption," +
                        "FilesCopied, FilesCopiedWithError, FoldersCopied, FoldersCopiedWithErrors,FileSizeCopied,DuplicatesOverwritten," +
                        "HideDevice" +
                    ") VALUES (";

            if (this.id != -1) sqlite_cmd.CommandText += "@p0,";
            sqlite_cmd.CommandText +=
                    "@p1,@p2,@p3," +
                    "@p4,@p5,@p6," +
                    "@p7,@p8,@p9," + 
                    "@p10,@p11,@p12,@p13,@p14," +
                    "@p15,@p16,@p17,@p18,@p19," +
                    "@p20,@p21,@p22,@p23,@p24,@p25," +
                    "@p26)";

            if (this.id != -1)
                sqlite_cmd.Parameters.Add(new SQLiteParameter("@p0", this.id));

            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p1", this.identifier ));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p2", this.friendlyName));

            // only store path if this a specified folder
            if (this.interfaceType == "Folder")
                sqlite_cmd.Parameters.Add(new SQLiteParameter("@p3", this.path));
            else
                sqlite_cmd.Parameters.Add(new SQLiteParameter("@p3", ""));


            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p4", this.dateScanned));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p5", this.fullScan ? 1 : 0));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p6", this.dateCopied));

            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p7", this.totalFolders));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p8", this.totalFiles));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p9", this.totalFileSize));

            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p10", this.imageFolders));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p11", this.imageFiles));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p12", this.imageFileSize));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p13", this.imageFilesWithErrors));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p14", this.imageFoldersWithErrors));

            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p15", this.serialNumber));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p16", this.manufacturer));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p17", this.model));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p18", this.interfaceType));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p19", this.caption));

            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p20", this.filesCopied));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p21", this.filesCopiedWithErrors));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p22", this.foldersCopied));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p23", this.foldersCopiedWithErrors));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p24", this.fileSizeCopied));
            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p25", this.duplicatesOverwritten));

            sqlite_cmd.Parameters.Add(new SQLiteParameter("@p26", this.hideDevice ? 1 : 0)); 

            sqlite_cmd.ExecuteNonQuery();

            this.id = (int)SQLHelper.sqliteConnection.LastInsertRowId;
        }

        public static StorageDevice FindStorageDevice( string uniqueIdentifier )
        {
            StorageDevice storageDevice = null;

            foreach (StorageDevice sd in Globals.storageDevices)
            {
                if ( sd.identifier == uniqueIdentifier)
                {
                    storageDevice = sd;
                }
            }

            return storageDevice;
        }

        public static List<StorageDevice> LoadLiveStorageDevices()
        {
            List<StorageDevice> listStorageDevices = new List<StorageDevice>();

            System.IO.DriveInfo[] drives = System.IO.DriveInfo.GetDrives();
            foreach (DriveInfo drive in drives)
            {
                // does this device already exist?
                string d = drive.Name;
                if (d.EndsWith("\\")) d = d.Substring(0, d.Length - 1);

                DriveInformation di = FileHelpers.GetDriveInformation(d);

                if (!String.IsNullOrEmpty(di.identifier))
                {
                    StorageDevice sd = new StorageDevice();

                    sd.path = d;
                    sd.identifier = di.identifier;

                    sd.serialNumber = di.serialNumber;
                    sd.manufacturer = di.manufacturer;
                    sd.model = di.model;
                    sd.caption = di.caption;
                    sd.interfaceType = di.interfaceType;

                    listStorageDevices.Add(sd);
                }
                else
                {
                    // TODO: no drive info found for path
                }
            }
            return listStorageDevices;
        }
    }
}
