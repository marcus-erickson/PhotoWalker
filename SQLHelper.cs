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
    public class SQLHelper
    {
        public static string databasePath = "C:\\devel\\PhotoWalker\\database";
        public static string databaseName = "Garza_Devices.db";
        public static SQLiteConnection sqliteConnection = null;

        public static void SetDatabase(string newDatabaseName)
        {
            if (newDatabaseName != databaseName)
            {
                CloseConnection();
                databaseName = newDatabaseName;
                OpenConnection();
            }
        }

        public static void OpenConnection()
        {
            if (sqliteConnection == null || sqliteConnection.State != System.Data.ConnectionState.Open)
            {
                string dbfilepath = Path.Combine(databasePath, databaseName);
                string connString = String.Format("Data Source = {0}; Version = 3; New = True; Compress = False;", dbfilepath);
                try
                {
                    sqliteConnection = new SQLiteConnection(connString);
                    sqliteConnection.Open();
                }
                catch
                {
                    // TODO: Add logging
                }
            }
        }

        public static void CloseConnection()
        {
            if (sqliteConnection != null && sqliteConnection.State != System.Data.ConnectionState.Closed)
            {
                try
                {
                    sqliteConnection.Close();
                    sqliteConnection = null;
                }
                catch
                {
                    // TODO: Add logging
                }
            }
        }

        public static long ReaderGetLong(SQLiteDataReader sqlite_datareader, int colIndex, long defaultValue = 0)
        {
            long val = defaultValue;
            if (!sqlite_datareader.IsDBNull(colIndex))
            {
                val = sqlite_datareader.GetInt64(colIndex);
            }
            return val;
        }
        public static int ReaderGetInt(SQLiteDataReader sqlite_datareader, int colIndex, int defaultValue = 0 )
        {
            int val = defaultValue;
            if (!sqlite_datareader.IsDBNull(colIndex))
            {
                val = sqlite_datareader.GetInt32(colIndex);
            }
            return val;
        }
        public static string ReaderGetString(SQLiteDataReader sqlite_datareader, int colIndex, string defaultValue = "" )
        {
            string val = defaultValue;
            if (!sqlite_datareader.IsDBNull(colIndex))
            {
                val = sqlite_datareader.GetString(colIndex);
            }
            return val;
        }

        public static DateTime ReaderGetDateTime(SQLiteDataReader sqlite_datareader, int colIndex, DateTime defaultValue)
        {
            DateTime val = defaultValue;
            if (!sqlite_datareader.IsDBNull(colIndex))
            {
                val = sqlite_datareader.GetDateTime(colIndex);
            }
            return val;
        }

        public static bool DeleteRow( string tableName, long rowIndex )
        {
            try
            {
                OpenConnection();

                string deleteQuery = String.Format("DELETE FROM {0} WHERE id = @id;", tableName, rowIndex );

                using (SQLiteCommand command = new SQLiteCommand(deleteQuery, sqliteConnection))
                {
                    // Add the parameter to avoid SQL injection
                    command.Parameters.AddWithValue("@id", rowIndex);

                    int rowsAffected = command.ExecuteNonQuery();

                    Console.WriteLine($"{rowsAffected} row(s) deleted.");
                }
            }
            catch ( Exception ex )
            {
                Debug.WriteLine("Error deleting row - " + ex.Message);
                return false;
            }
            return true;
        }



    }
}
