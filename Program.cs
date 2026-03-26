using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http.Headers;
using System.Text.Json;

public interface ISaveable
{
    string ToJson();
}

public interface IGameCharacter
{
    void TakeDamage(int amount);
    void LevelUp();
}

public class Item
{
    private string name;
    private int quantity;
    public string Name
    {
        get {return name; }
        set
        {
            if (value == "")
                throw new ArgumentException();
            name = value;
        }
    }

    public int Quantity
    {
        get { return quantity; }
        set
        {
            if (value < 0)
                throw new ArgumentException();
            quantity = value;
        }

    }

    public Item(string name, int quantity)
    {
        Name = name;
        Quantity = quantity;
    }

    public class Player : IGameCharacter, ISaveable
    {
        private string name;
        private int health;private int level;
        private List<Item> inventory;

        public string Name
        {
            get { return name; }
        }
        
        public int Health
        {
           get { return health; } 
        }

        public int Level
        {
            get { return level; }
        }

        public List<Item> GetInventory()
        {
            return inventory;
        }

        public Player(string name)
        {
            if (name == "")
                throw new ArgumentException();
            
            this.name = name;
            health = 100;
            level = 1;
            inventory = new List<Item>();
        }

        public void AddItem(Item item)
        {
            inventory.Add(item);
        }

        public void TakeDamage(int amount)
        {
            health = health - amount;

            if (health < 0)
                health = 0;
        }

        public void LevelUp()
        {
            level = level + 1;
        }

        public string ToJson()
        {
            return JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    public class SaveManager
    {
        public static void Save(ISaveable entity)
        {
            string folder = "Saves";

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string path = Path.Combine(folder, "player.json");

            File.WriteAllText(path, entity.ToJson());
        }

        public static T Load<T>(string path)
        {
            if (!File.Exists(path))
            {
                return default(T);
            }

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json);
        }
    }

    class Program
    {
        static void Main()
        {
            System.Console.WriteLine("1 - New Player");
            System.Console.WriteLine("2 - Load Player");

            string choice = Console.ReadLine();
            string path = Path.Combine("Saves", "player.Json");

            if (choice == "1")
            {
                Console.Write("Enter name: ");
                string name = Console.ReadLine();

                Player player = new Player(name);

                player.AddItem(new Item("Sword", 1));
                player.AddItem(new Item("Potion", 3));

                SaveManager.Save(player);

                Console.WriteLine("Player saved.");
            }
            else if (choice == "2")
            {
                Player player = SaveManager.Load<Player>(path);

                if (player == null)
                {
                    Console.WriteLine("No save file found.");
                }
                else
                {
                    System.Console.WriteLine(player.Name);
                    System.Console.WriteLine(player.Health);
                    System.Console.WriteLine(player.Level);

                    List<Item> items = player.GetInventory();

                    for (int i = 0; i < items.Count; i++)
                    {
                        Console.WriteLine(items[i].Name + " " + items[i].Quantity);
                    }

                    player.TakeDamage(20);
                    player.LevelUp();

                    SaveManager.Save(player);
                }
            }
        }
    }
}