using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryPractice
{
    public class InventoryItemModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public double Price { get; set; }
        public string? Location { get; set; }

        public Dictionary<int, InventoryItemModel> InventoryItems = new();

        public void CreateTestItems()
        {
            InventoryItems.Add(0, new InventoryItemModel { Id = 1001, Name = "Apple", Location = "Produce", Price = 1.00 });
            InventoryItems.Add(1, new InventoryItemModel { Id = 2001, Name = "IPhone 17", Location = "Electronics", Price = 950.00 });
            InventoryItems.Add(2, new InventoryItemModel { Id = 2002, Name = "Lenovo Laptop", Location = "Electronics", Price = 850.00 });
            InventoryItems.Add(3, new InventoryItemModel { Id = 4000, Name = "Men's Large T-Shirt", Location = "Men's Clothing", Price = 35.00 });
            InventoryItems.Add(4, new InventoryItemModel { Id = 5001, Name = "10w30 Oil", Location = "AutoMotive", Price = 29.00 });
        }
        public void CreateInventoryItem(int id, string name, string location, double price)
        {
            InventoryItemModel itemModel = new InventoryItemModel();
            itemModel.Id = id;
            itemModel.Name = name;
            itemModel.Price = price;
            itemModel.Location = location;
            InventoryItems.TryAdd(itemModel.Id, itemModel);
        }
        public void ReadInventoryItem()
        {
            int id;
            InventoryItemModel itemModel;
            Console.Write("What is the Id of the item your looking for: ");
            string idText = Console.ReadLine();
            int.TryParse(idText, out id);

            if (InventoryItems.TryGetValue(id, out itemModel))
            {
                Console.WriteLine($"Item Id is: {itemModel.Id}");
                Console.WriteLine($"Item name is: {itemModel.Name}");
                Console.WriteLine($"Item location is: {itemModel.Location}");
                Console.WriteLine($"Item price is: ${itemModel.Price}");
            }
            else
            {
                Console.WriteLine("This item doesn't exist.");
            }
        }
        public void UpdateInventoryItem()
        {

        }
        public void DeleteInventoryItem()
        {

        }
    }
}
