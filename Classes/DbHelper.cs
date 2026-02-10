using System;
using System.Data;
using System.Data.SQLite;
using System.Configuration;

namespace ProductManagementSystem.Classes
{
    public static class DbHelper
    {
        static string ConnStr =
            ConfigurationManager.ConnectionStrings["ProductDbConn"].ConnectionString;

        public static DataTable GetAllProducts()
        {
            SQLiteConnection con = new SQLiteConnection(ConnStr);
            con.Open();

            string sql = "SELECT * FROM Products ORDER BY ProductId DESC";
            SQLiteCommand cmd = new SQLiteCommand(sql, con);

            SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();
            return dt;
        }

        // ✅ الإضافة بدون ProductId (لأنها AUTOINCREMENT)
        public static void AddProduct(string name, string category, decimal price, int qty, string addedDate, int isAvailable)
        {
            SQLiteConnection con = new SQLiteConnection(ConnStr);
            con.Open();

            string sql = @"INSERT INTO Products
                          (ProductName, Category, Price, Quantity, AddedDate, IsAvailable)
                          VALUES (@name,@cat,@price,@qty,@date,@avail)";

            SQLiteCommand cmd = new SQLiteCommand(sql, con);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@cat", category);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@qty", qty);
            cmd.Parameters.AddWithValue("@date", addedDate);
            cmd.Parameters.AddWithValue("@avail", isAvailable);

            cmd.ExecuteNonQuery();
            con.Close();
        }

        // ✅ التعديل: لا نغيّر ProductId، فقط نستخدمه بالـ WHERE
        public static void UpdateProduct(int productId, string name, string category, decimal price, int qty, string addedDate, int isAvailable)
        {
            SQLiteConnection con = new SQLiteConnection(ConnStr);
            con.Open();

            string sql = @"UPDATE Products SET
                          ProductName=@name,
                          Category=@cat,
                          Price=@price,
                          Quantity=@qty,
                          AddedDate=@date,
                          IsAvailable=@avail
                          WHERE ProductId=@id";

            SQLiteCommand cmd = new SQLiteCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", productId);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@cat", category);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@qty", qty);
            cmd.Parameters.AddWithValue("@date", addedDate);
            cmd.Parameters.AddWithValue("@avail", isAvailable);

            cmd.ExecuteNonQuery();
            con.Close();
        }

        public static void DeleteProduct(int productId)
        {
            SQLiteConnection con = new SQLiteConnection(ConnStr);
            con.Open();

            string sql = "DELETE FROM Products WHERE ProductId=@id";
            SQLiteCommand cmd = new SQLiteCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", productId);

            cmd.ExecuteNonQuery();
            con.Close();
        }

        public static DataTable GetProductById(int productId)
        {
            SQLiteConnection con = new SQLiteConnection(ConnStr);
            con.Open();

            string sql = "SELECT * FROM Products WHERE ProductId=@id";
            SQLiteCommand cmd = new SQLiteCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", productId);

            SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();
            return dt;
        }

        // (اختياري) للبحث إذا عندك SearchProductForm
        public static DataTable SearchProducts(string keyword)
        {
            SQLiteConnection con = new SQLiteConnection(ConnStr);
            con.Open();

            string sql = @"SELECT * FROM Products
                           WHERE ProductName LIKE @k OR Category LIKE @k
                           ORDER BY ProductId DESC";

            SQLiteCommand cmd = new SQLiteCommand(sql, con);
            cmd.Parameters.AddWithValue("@k", "%" + keyword + "%");

            SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            con.Close();
            return dt;
        }
    }
}
