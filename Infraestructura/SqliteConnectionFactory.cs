using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace SupermercadoCRUD.Infraestructura
{
    public class SqliteConnectionFactory
    {
        private static readonly string _dbPath;
        private static readonly string _connStr;

        static SqliteConnectionFactory()
        {
            // Ruta cuando ejecutas desde bin/Debug/net8.0
            var fromBin = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "DataBase", "supermercado.db3"));

            // Alternativas
            var inBaseDir = Path.Combine(AppContext.BaseDirectory, "DataBase", "supermercado.db3");
            var inCwd     = Path.Combine(Directory.GetCurrentDirectory(), "DataBase", "supermercado.db3");

            _dbPath = File.Exists(fromBin) ? fromBin
                  :  File.Exists(inBaseDir) ? inBaseDir
                  :  File.Exists(inCwd) ? inCwd
                  :  fromBin;

            _connStr = $"Data Source={_dbPath};Cache=Shared;Foreign Keys=True";
        }

        //  Accesores utiles 
        public static string DatabasePath => _dbPath; // estatico
        public string DatabasePathInstance => _dbPath; // por instancia

        // METODO ESTATICO lo que esperan los repositorios
        public static SqliteConnection CreateOpenConnection()
        {
            var cn = new SqliteConnection(_connStr);
            cn.Open();
            using (var cmd = cn.CreateCommand())
            {
                cmd.CommandText = "PRAGMA foreign_keys = ON;";
                cmd.ExecuteNonQuery();
            }
            return cn;
        }

        // METODO DE INSTANCIA 
        public SqliteConnection CreateConnection() => CreateOpenConnection();
    }
}
