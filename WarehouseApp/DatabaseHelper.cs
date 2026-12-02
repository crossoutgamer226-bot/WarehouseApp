using System;
using System.Data;
using System.Windows;
using Npgsql;

namespace WarehouseApp
{
    public static class DatabaseHelper
    {
        // Укажите ваши актуальные данные для подключения к PostgreSQL
        private static string connString = "Host=localhost;Port=5432;Database=WarehouseDB;Username=postgres;Password=Qwerty123;";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connString);
        }

        // Универсальный метод для выполнения SELECT запросов
        public static DataTable ExecuteQuery(string query)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка выполнения запроса к БД: " + ex.Message, "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            return dt;
        }
    }
}