using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        List<Player> players = new List<Player>();
        bool running = true;
        Console.WriteLine("Welcome to the TOurnament Scoreboard!");
        while(running)
        {
            Console.WriteLine("###Tournament Scoreboard###");
            Console.WriteLine("1. Add a player");
            Console.WriteLine("2. Show all players");
            Console.WriteLine("3. Add score to a player");
            Console.WriteLine("4. Show only active players");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");
            string choice = Console.ReadLine();
            switch(choice)
            {
                case "1":
                    Console.Write("Enter player name: ");
                    string name = Console.ReadLine();
                    if(!string.IsNullOrWhiteSpace(name))
                    {
                        players.Add(new Player(name));
                        Console.WriteLine($"Player {name} added.");
                    }
                    else
                    {
                        Console.WriteLine("Player name cannot be empty.");
                    }
                    break;
                case "2":
                    ShowAllPlayers(players);
                    break;
                case "3":
                    AddScoreToPlayer(players);
                    break;
                case "4":
                    ShowActivePlayers(players);
                    break;
                case "5":
                Console.WriteLine("Goodbye!");
                running = false;
                    break;
                    default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }
    public static void ShowAllPlayers(List<Player> players)
    {
        if(players.Count == 0)
        {
            Console.WriteLine("No players yet. Add the first one.");
            return;
        }
        Console.WriteLine("---Players---");
        for (int i = 0; i<players.Count; i++)
        {
            Console.WriteLine($"{i+1}. ");
            players[i].ShowInfo();
        }
    }
    public static void AddScoreToPlayer(List<Player> players)
    {
        if(players.Count == 0)
        {
            Console.WriteLine("No players yet. Add the first one.");
            return;
        }
        Console.WriteLine("Enter the player number: ");
        if(!int.TryParse(Console.ReadLine(), out int playerNumber))
        {
            Console.WriteLine("Invalid input. Please enter a number.");
            return;
        }
        int playerIndex = playerNumber - 1;
        if(playerIndex < 0 || playerIndex >= players.Count)
        {
            Console.WriteLine("Invalid player number.");
            return;
        }
        Console.Write("Enter points to add: ");
        if(!int.TryParse(Console.ReadLine(), out int pointsToAdd))
        {
            Console.WriteLine("Invalid input. Please enter a number.");
            return;
        }
        players[playerIndex].AddScore(pointsToAdd);
        Console.WriteLine($"Score added to {players[playerIndex].Name}.");
    }
    public static void ShowActivePlayers(List<Player> players)
    {
        if(players.Count == 0)
        {
            Console.WriteLine("No players yet. Add the first one.");
            return;
        }
        Console.WriteLine("---Active Players---");
        bool anyActive = false;
        for (int i = 0; i < players.Count; i++)
        {
            if(players[i].IsActive)
            {
                Console.WriteLine($"{i+1}. ");
                players[i].ShowInfo();
                anyActive = true;
            }
        
        }   
        if(!anyActive)
        {
            Console.WriteLine("No active players.");
        }
    }     
}