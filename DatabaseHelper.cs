using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace OneLife_West_Inventory_Manager
{
    public static class DatabaseHelper
    {
        private static readonly string databasePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
            "Database", "AudioInventory.db");

        private static string connectionString =
            $"Data Source={databasePath};";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }


        public static DataTable GetInventory()
        {
            DataTable inventoryTable = new DataTable();

            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                ItemID,
                ItemName,
                ItemDescription,
                Quantity,
                Condition
            FROM Inventory
            ORDER BY ItemName ASC;";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    inventoryTable.Load(reader);
                }
            }

            return inventoryTable;
        }




        public static bool TestConnection()
        {
            try
            {
                using (SqliteConnection connection = GetConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static void InsertInventoryItem(
        string itemName,
        string itemDescription,
        int quantity,
        string condition)
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            INSERT INTO Inventory
            (ItemName, ItemDescription, Quantity, Condition)
            VALUES
            (@ItemName, @ItemDescription, @Quantity, @Condition);";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ItemName", itemName);
                    command.Parameters.AddWithValue("@ItemDescription", itemDescription);
                    command.Parameters.AddWithValue("@Quantity", quantity);
                    command.Parameters.AddWithValue("@Condition", condition);

                    command.ExecuteNonQuery();
                }
            }
        }

        public static string GetDatabasePath()
        {
            return databasePath;
        }

        public static void UpdateInventoryItem(
        int itemID,
        string itemName,
        string itemDescription,
        int quantity,
        string condition)
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
                UPDATE Inventory
                SET
                    ItemName = @ItemName,
                    ItemDescription = @ItemDescription,
                    Quantity = @Quantity,
                    Condition = @Condition
                WHERE ItemID = @ItemID;";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ItemID", itemID);
                    command.Parameters.AddWithValue("@ItemName", itemName);
                    command.Parameters.AddWithValue("@ItemDescription", itemDescription);
                    command.Parameters.AddWithValue("@Quantity", quantity);
                    command.Parameters.AddWithValue("@Condition", condition);

                    command.ExecuteNonQuery();
                }
            }
        }


        public static void DeleteInventoryItem(int itemID)
        {
            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            DELETE FROM Inventory
            WHERE ItemID = @ItemID;";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ItemID", itemID);

                    command.ExecuteNonQuery();
                }
            }
        }


        public static DataTable SearchInventory(string searchTerm)
        {
            DataTable inventoryTable = new DataTable();

            using (SqliteConnection connection = GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                ItemID,
                ItemName,
                ItemDescription,
                Quantity,
                Condition
            FROM Inventory
            WHERE ItemName LIKE @SearchTerm
               OR ItemDescription LIKE @SearchTerm
               OR Condition LIKE @SearchTerm
            ORDER BY ItemName ASC;";

                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@SearchTerm", "%" + searchTerm + "%");

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        inventoryTable.Load(reader);
                    }
                }
            }

            return inventoryTable;
        }



    }

}
