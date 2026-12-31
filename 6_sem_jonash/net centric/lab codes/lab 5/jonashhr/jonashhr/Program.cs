// HR Management System (CRUD using Entity Framework Core with SQLite)

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

// Employee table
class JonashEmployee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

// Leave table
class JonashLeave
{
    public int Id { get; set; }
    public string Employee { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public int Days { get; set; }
    public string Status { get; set; } = "Pending";
}

// Database context
class JonashHRContext : DbContext
{
    public DbSet<JonashEmployee> JonashEmployees { get; set; }
    public DbSet<JonashLeave> JonashLeaves { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder jonashOptions)
    {
        // Use SQLite instead of SQL Server
        jonashOptions.UseSqlite("Data Source=JonashHRDatabase.db");
    }
}

class Program
{
    static void Main()
    {
        using var jonashDb = new JonashHRContext();

        // Reset database
        jonashDb.Database.EnsureDeleted();
        jonashDb.Database.EnsureCreated();

        // CREATE - Adding Employees
        var jonashRam = new JonashEmployee { Name = "Ram" };
        var jonashSita = new JonashEmployee { Name = "Sita" };
        jonashDb.JonashEmployees.AddRange(jonashRam, jonashSita);
        jonashDb.SaveChanges();

        // CREATE - Employees asking for Leave
        jonashDb.JonashLeaves.Add(new JonashLeave { Employee = jonashRam.Name, Reason = "Fever", Days = 2 });
        jonashDb.JonashLeaves.Add(new JonashLeave { Employee = jonashSita.Name, Reason = "Wedding", Days = 3 });
        jonashDb.JonashLeaves.Add(new JonashLeave { Employee = jonashRam.Name, Reason = "Trip", Days = 5 });
        jonashDb.SaveChanges();

        // READ - Show Leave Report
        JonashShowReport(jonashDb);

        // UPDATE - HR approves Ram's Fever Leave
        Console.WriteLine("\nUpdating Fever Leave...");
        var jonashFever = jonashDb.JonashLeaves.FirstOrDefault(j => j.Reason == "Fever");
        if (jonashFever != null)
        {
            jonashFever.Status = "Approved";
            jonashDb.SaveChanges();
        }
        JonashShowReport(jonashDb);

        // DELETE - Ram cancels his Trip Leave
        Console.WriteLine("\nDeleting Trip Leave...");
        var jonashTrip = jonashDb.JonashLeaves.FirstOrDefault(j => j.Reason == "Trip");
        if (jonashTrip != null)
        {
            jonashDb.JonashLeaves.Remove(jonashTrip);
            jonashDb.SaveChanges();
        }
        JonashShowReport(jonashDb);

        Console.WriteLine("\nJonash HR Management System Completed!");
        Console.ReadLine();
    }

    static void JonashShowReport(JonashHRContext jonashDb)
    {
        Console.WriteLine("\n==============================");
        Console.WriteLine("Jonash HR Leave Report");
        Console.WriteLine("==============================");

        foreach (var jonashLeave in jonashDb.JonashLeaves.ToList())
        {
            Console.WriteLine(
                $"Employee: {jonashLeave.Employee} | Reason: {jonashLeave.Reason} | Days: {jonashLeave.Days} | Status: {jonashLeave.Status}"
            );
        }

        Console.WriteLine("==============================");
    }
}
