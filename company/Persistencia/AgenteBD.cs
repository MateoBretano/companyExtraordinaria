using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace company.Persistencia
{
    internal class AgenteBD
    {
        public static string? connectionString;
        private static MySqlConnection? connection;
        private static AgenteBD? instance;

        private AgenteBD()
        {
            AgenteBD.connectionString = "Server=localhost;Port=3306;Database=company;Uid=root;Pwd=123456789;SslMode=Disabled;AllowPublicKeyRetrieval=True;CharSet=utf8;";
            EnsureDatabaseAndTables(AgenteBD.connectionString);
            AgenteBD.connection = new MySqlConnection(AgenteBD.connectionString);
        }

        private void EnsureDatabaseAndTables(string fullConnectionString)
        {
            try
            {
                var builder = new MySqlConnectionStringBuilder(fullConnectionString);
                string dbName = builder.Database;

                var tmpBuilder = new MySqlConnectionStringBuilder(fullConnectionString);
                tmpBuilder.Database = string.Empty;
                string tmpConnStr = tmpBuilder.ToString();

                using (var tmpConn = new MySqlConnection(tmpConnStr))
                {
                    tmpConn.Open();
                    using (var cmd = tmpConn.CreateCommand())
                    {
                        cmd.CommandText = $"CREATE DATABASE IF NOT EXISTS `{dbName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;";
                        cmd.ExecuteNonQuery();
                    }
                    tmpConn.Close();
                }

                using (var conn = new MySqlConnection(fullConnectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"CREATE TABLE IF NOT EXISTS `paises` (
                            `idPais` VARCHAR(50) NOT NULL PRIMARY KEY,
                            `nombre` VARCHAR(100),
                            `baseImponible` DECIMAL(10,2)
                        ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;";
                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("EnsureDatabaseAndTables error: " + ex.Message);
                throw;
            }
        }

        public static AgenteBD GetInstance()
        {
            if (instance == null)
            {
                instance = new AgenteBD();
            }
            return instance;
        }

        public List<string[]> Read(string sql)
        {
            List<string[]> result = new List<string[]>();
            using (var command = new MySqlCommand(sql, connection))
            {
                connect();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string[] row = new string[reader.FieldCount];
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            row[i] = reader.IsDBNull(i) ? string.Empty : reader.GetValue(i).ToString();
                        }
                        result.Add(row);
                    }
                }
                disconnect();
            }
            return result;
        }

        public int Change(string sql)
        {
            using (var command = new MySqlCommand(sql, connection))
            {
                connect();
                int result = command.ExecuteNonQuery();
                disconnect();
                return result;
            }
        }

        public int Change(MySqlCommand command)
        {
            command.Connection = connection;
            connect();
            int result = command.ExecuteNonQuery();
            disconnect();
            return result;
        }

        public void connect()
        {
            if (AgenteBD.connection != null)
            {
                if (AgenteBD.connection.State == ConnectionState.Closed)
                {
                    connection.Open();
                }
            }
        }

        public void disconnect()
        {
            if (AgenteBD.connection != null)
            {
                if (AgenteBD.connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }
}
