using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace YuriCheat.Lib
{
    public static class SQLiteHelp
    {
        public static DBInstance Open(string dbName)
        {
            CreateSQLFile(dbName);
            var db = new DBInstance();
            db.Connect(dbName);
            return db;
        }

        private static void CreateSQLFile(string dbName)
        {
            if (!File.Exists($"{dbName}.db"))
            {
                SQLiteConnection.CreateFile($"{dbName}.db");
            }
        }
    }

    public class DBInstance
    {
        private SQLiteConnection _sqlConnection;

        public DBInstance()
        {
        }

        public DBInstance Connect(string dbName)
        {
            if (_sqlConnection == default)
            {
                _sqlConnection = new SQLiteConnection($"Data Source={dbName}.db;Version=3;");
                _sqlConnection.Open();
            }
            return this;
        }

        public void Close()
        {
            _sqlConnection.Close();
        }

        public int Exec(string sql)
        {
            SQLiteCommand sqLiteCommand = new SQLiteCommand(sql, _sqlConnection);
            return sqLiteCommand.ExecuteNonQuery();
        }

        public SQLiteDataReader Query(string sql)
        {
            SQLiteCommand sqLiteCommand = new SQLiteCommand(sql, _sqlConnection);
            return sqLiteCommand.ExecuteReader();
        }
    }
}