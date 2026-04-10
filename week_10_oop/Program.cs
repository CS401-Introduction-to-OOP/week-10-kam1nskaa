using System;
using System.Linq;

namespace week_10_oop;

class Program
{
    static void Main(string[] args)
    {
        Party party = new Party();
        EventLog log = new EventLog();
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n--- MAIN MENU ---");
            Console.WriteLine("1. Add New Character");
            Console.WriteLine("2. View All Characters");
            Console.WriteLine("3. Trigger Random Event (Trap)");
            Console.WriteLine("4. View Event Log");
            Console.WriteLine("5. Filter: Show Healthy Heroes");
            Console.WriteLine("0. Exit");
            Console.Write("\nSelect an option: ");

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    Console.Write("Enter Character Name: ");
                    string name = Console.ReadLine();
                    party.Add(new Character(name, Character.Role.Mage, Character.Status.Healthy));
                    Console.WriteLine($"[Success] {name} has joined the party!");
                    break;

                case "2":
                    Console.WriteLine("\nParty members");
                    if (!party.Any()) Console.WriteLine("The party is empty.");
                    foreach (var hero in party) 
                    {
                        Console.WriteLine($"ID: {hero.GetHashCode()} | Name: {hero.Name} | HP: {hero.Health}/100 | Gold: {hero.Gold}");
                    }
                    break;

                case "3":
                    if (!party.Any()) 
                    { 
                        Console.WriteLine("You need characters to trigger events!"); 
                        break; 
                    }
                    
                    var target = party.First();
                    Event trap = new Event 
                    { 
                        MoveNumber = log.Count() + 1, 
                        Description = "A hidden arrow trap was triggered!", 
                        HealthChange = -25,
                        Type = Event.EventType.Trap 
                    };
                    
                    trap.Apply(target); 
                    log.Add(trap);
                    Console.WriteLine($"Event: {trap.Description}");
                    Console.WriteLine($"{target.Name} took damage. Current HP: {target.Health}");
                    break;

                case "4":
                    Console.WriteLine("Logs:");
                    if (!log.Any()) Console.WriteLine("No events recorded yet.");
                    foreach (var entry in log)
                    {
                        Console.WriteLine($"Turn {entry.MoveNumber}: {entry.Description} (HP Change: {entry.HealthChange})");
                    }
                    break;

                case "5":
                    var healthyOnes = party.Where(h => h.Health > 60).ToList();
                    Console.WriteLine("\n Healthy characters");
                    healthyOnes.ForEach(h => Console.WriteLine($"> {h.Name} ({h.Health} HP)"));
                    break;

                case "0":
                    Console.WriteLine("Exiting program...");
                    isRunning = false;
                    break;

                default:
                    Console.WriteLine("Please enter a number from 0 to 6.");
                    break;
            }
        }
    }
}