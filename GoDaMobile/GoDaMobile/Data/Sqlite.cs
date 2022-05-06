using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace GoDaMobile.Data
{
    public class Sqlite
    {
        private static Sqlite instance;
        private readonly Dictionary<string, ISqliteTable> tables;


        protected Sqlite(string path)
        {
            AsyncConnection = new SQLiteAsyncConnection(path);
            tables = new Dictionary<string, ISqliteTable>();
        }


        public static Sqlite Instance
        {
            get
            {
                if (instance == null)
                {
                    var filename = DateTime.Now.ToString("works.db3");
                    instance = new Sqlite(
                        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), filename)
                    );
                }
                return instance;
            }
        }

        public SQLiteAsyncConnection AsyncConnection { get; }


        public T Get<T>() where T : ISqliteTable, new()
        {
            var table = new T();
            var name = table.Name;

            if (!tables.ContainsKey(name))
            {
                tables.Add(name, new T());
            }
            return (T)tables[name];
        }
    }
}
