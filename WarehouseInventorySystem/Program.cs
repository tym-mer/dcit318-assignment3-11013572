using System;
using WarehouseInventorySystem.App;

namespace WarehouseInventorySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var manager = new WareHouseManager();
            manager.SeedData();

            Console.WriteLine("Grocery Items:");
            manager.PrintAllItems(manager._groceries);

            Console.WriteLine("\nElectronic Items:");
            manager.PrintAllItems(manager._electronics);

            // Test exceptions
            Console.WriteLine("\nTesting exceptions:");
            try
            {
                manager._electronics.AddItem(new Models.ElectronicItem(1, "Tablet", 5, "Apple", 12));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            manager.RemoveItemById(manager._groceries, 99);
            manager.IncreaseStock(manager._electronics, 1, -5);
        }
    }
}
