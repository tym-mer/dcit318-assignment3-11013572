using System;
using InventorySystem.App;

namespace InventorySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var app = new InventoryApp();

            // Seed and save
            app.SeedSampleData();
            app.SaveData();

            // Clear and reload (simulate new session)
            Console.WriteLine("\nReloading data from file...");
            app.LoadData();
            app.PrintAllItems();
        }
    }
}
