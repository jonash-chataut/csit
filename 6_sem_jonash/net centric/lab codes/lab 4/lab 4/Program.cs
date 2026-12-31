using System;
using Microsoft.Data.Sqlite;

class Program
{
    // Jonash Footprint: SQLite connection string
    static string jonashConnStr = "Data Source=JonashRestaurantDB.db";

    static void Main()
    {
        // Ensure table exists
        JonashRun("CREATE TABLE IF NOT EXISTS Food (Id INTEGER PRIMARY KEY AUTOINCREMENT, Name TEXT, Price INT)");

        // Create
        JonashRun("INSERT INTO Food (Name, Price) VALUES ('Momo', 150)");
        JonashRun("INSERT INTO Food (Name, Price) VALUES ('Chowmein', 120)");

        // Read
        JonashShow();

        // Update
        JonashRun("UPDATE Food SET Price = 180 WHERE Name = 'Momo'");

        // Delete
        JonashRun("DELETE FROM Food WHERE Name = 'Chowmein'");

        // Read again
        JonashShow();
    }

    // Runs INSERT, UPDATE, DELETE, CREATE
    static void JonashRun(string jonashSql)
    {
        using var jonashCon = new SqliteConnection(jonashConnStr);
        jonashCon.Open();

        using var jonashCmd = new SqliteCommand(jonashSql, jonashCon);
        jonashCmd.ExecuteNonQuery();

        Console.WriteLine("Done: " + jonashSql);
    }

    // Runs SELECT and displays all food items
    static void JonashShow()
    {
        using var jonashCon = new SqliteConnection(jonashConnStr);
        jonashCon.Open();

        using var jonashCmd = new SqliteCommand("SELECT * FROM Food", jonashCon);
        using var jonashReader = jonashCmd.ExecuteReader();

        Console.WriteLine("\nFood List:");
        while (jonashReader.Read())
        {
            Console.WriteLine($"{jonashReader["Id"]} {jonashReader["Name"]} {jonashReader["Price"]}");
        }
        Console.WriteLine();
    }
}
