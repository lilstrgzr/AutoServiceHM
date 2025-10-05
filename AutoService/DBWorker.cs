using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoService
{
    internal class DBWorker
    {
        public static void InitDBSQLite(string filename, string initQuery)
        {
            var connString = $"Data Source={filename};";
            using (SQLiteConnection conn = new SQLiteConnection(connString))
            {
                conn.Open();
                SQLiteCommand cmd = conn.CreateCommand();
                cmd.CommandText = initQuery;
                cmd.ExecuteNonQuery();
            }
        }

        public static void AddPictureSQLite(string filename, string pictPath, string userNumber, string _query)
        {
            byte[] contentData;
            using (FileStream fs = new FileStream(pictPath, FileMode.Open))
            {
                contentData = new byte[fs.Length];
                fs.Read(contentData, 0, contentData.Length);
            }

            var connString = $"Data Source={filename};";
            using (SQLiteConnection conn = new SQLiteConnection(connString))
            {
                conn.Open();
                SQLiteCommand cmd = conn.CreateCommand();
                cmd.Parameters.Add(new SQLiteParameter("@Number", userNumber));
                cmd.Parameters.Add(new SQLiteParameter("@Content", contentData));
                cmd.CommandText = _query;
                cmd.ExecuteNonQuery();
            }
        }

        public static bool ExtractPictureByNumber(string filename, string userNumber, string outputPath)
        {
            byte[] contentData = null;
            var connString = $"Data Source={filename};";

            using (SQLiteConnection conn = new SQLiteConnection(connString))
            {
                conn.Open();
                SQLiteCommand cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT carPhoto FROM Jobs WHERE number = @Number;";
                cmd.Parameters.Add(new SQLiteParameter("@Number", userNumber));

                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        contentData = (byte[])reader["carPhoto"];
                    }
                }
            }

            if (contentData != null)
            {
                using (FileStream fs = new FileStream(outputPath, FileMode.Create))
                {
                    fs.Write(contentData, 0, contentData.Length);
                }
                return true;
            }

            return false;
        }
    }
}
