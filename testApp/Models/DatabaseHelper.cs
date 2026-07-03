using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace testApp.Models
{
    public class DatabaseHelper
    {
        private readonly string conn = "server=localhost;user=root;database=test;port=3306;password=asdqw412f@rag12";

        public string GetUserRole(string login, string password)
        {
            using (MySqlConnection c = new MySqlConnection(conn))
            {
                MySqlCommand cmd = new MySqlCommand("SELECT role FROM users WHERE login=@l AND password=@p", c);
                cmd.Parameters.AddWithValue("@l", login);
                cmd.Parameters.AddWithValue("@p", password);
                c.Open();
                object res = cmd.ExecuteScalar();
                return res?.ToString();
            }
        }

        public bool RegisterUser(string login, string password, string role)
        {
            try
            {
                using (MySqlConnection c = new MySqlConnection(conn))
                {
                    MySqlCommand cmd = new MySqlCommand("INSERT INTO users (login,password,role) VALUES(@l,@p,@r)", c);
                    cmd.Parameters.AddWithValue("@l", login);
                    cmd.Parameters.AddWithValue("@p", password);
                    cmd.Parameters.AddWithValue("@r", role);
                    c.Open();
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch { return false; }
        }

        public DataTable LoadTable(string tableName)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection c = new MySqlConnection(conn))
            {
                string orderBy = "";
                if (tableName == "country") orderBy = " ORDER BY country_id";
                else if (tableName == "city") orderBy = " ORDER BY city_id";
                else if (tableName == "street") orderBy = " ORDER BY street_id";
                else if (tableName == "bank") orderBy = " ORDER BY bank_id";
                else if (tableName == "product_category") orderBy = " ORDER BY category_id";
                else if (tableName == "unit_of_measure") orderBy = " ORDER BY unit_id";
                else if (tableName == "sales") orderBy = " ORDER BY sale_id";
                else if (tableName == "users") orderBy = " ORDER BY user_id";

                string query = $"SELECT * FROM `{tableName}`{orderBy}";
                MySqlDataAdapter da = new MySqlDataAdapter(query, c);
                da.Fill(dt);
            }
            return dt;
        }

        public int UpdateTable(DataTable dt, string tableName)
        {
            using (MySqlConnection c = new MySqlConnection(conn))
            {
                MySqlDataAdapter da = new MySqlDataAdapter($"SELECT * FROM `{tableName}`", c);
                MySqlCommandBuilder cb = new MySqlCommandBuilder(da);
                return da.Update(dt);
            }
        }

        public DataTable ExecuteQuery(string query)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection c = new MySqlConnection(conn))
            {
                MySqlDataAdapter da = new MySqlDataAdapter(query, c);
                da.Fill(dt);
            }
            return dt;
        }

        // Новый метод для отчётов с параметрами дат
        public DataTable ExecuteQueryDateRange(string query, DateTime start, DateTime end)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection c = new MySqlConnection(conn))
            {
                MySqlCommand cmd = new MySqlCommand(query, c);
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", end);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
    }
}