using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HikeManagmentApp
{
    class MySQLiteDatabase
    {
        private SQLiteConnection dbConnection;
        public const string DB_FILENAME = "MyDB.db3";
        public const SQLiteOpenFlags FLAGS = SQLiteOpenFlags.ReadWrite |
                                            SQLiteOpenFlags.Create |
                                            SQLiteOpenFlags.SharedCache;
        public string dbPath = "";

        public const string HIKE_TABLE = "Hike";
        public const string ID_COL = "ID";
        public const string NAME_COL = "Name";
        public const string LOCATION_COL = "Location";
        public const string DOH_COL = "DOH";
        public const string PARKING_COL = "Parking";
        public const string LENGTH_COL = "Length";
        public const string DIFFICULTY_COL = "Difficulty";
        public const string DESCRIPTION_COL = "Description";

        public MySQLiteDatabase()
        {
            init();
        }
        public void init()
        {
            dbPath = System.IO.Path.Combine(FileSystem.AppDataDirectory, DB_FILENAME);
            dbConnection = new SQLiteConnection(dbPath);
            dbConnection.CreateTable<Hike>();
        }

        public int insertHike(Hike p)
        {
            return dbConnection.Insert(p);
        }

        public ObservableCollection<Hike> loadHike()
        {
            return (new ObservableCollection<Hike>(dbConnection.Table<Hike>().ToList()));
        }

    }
}
