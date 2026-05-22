using Awakened.Application;
using Awakened.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Awakened.Test
{
    public class CommandInterpreter()
    {
        public CommandHandler Handler {  get; set; } = new CommandHandler();
        public ConsoleUI UI { get; set; } = new ConsoleUI();

        public string Interpret(string command)
        {
            GameState state = Handler.Session.State;

            command = command.ToLower().Trim();
            string[] parts = command.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            string cmd = parts[0];
            string[] args = parts.Skip(1).ToArray();

            switch (cmd)
            {
                // admin commands
                case "ping":
                    Console.WriteLine("Pong!");
                    return "Ping command ran.";
                case "newgame":
                    var inp = UI.NewGame();
                    Handler.NewGame(inp);
                    UI.Home(state);
                    return "New game command ran.";
                // game commands
                //UI commands
                case "home":
                    UI.Home(state);
                    return "Home command ran.";
                //help
                case "help":
                    UI.Home(state);
                    Console.WriteLine("Available commands:");
                    Console.WriteLine("  newgame - Start a new game.");
                    Console.WriteLine("  home - Display the home screen.");
                    Console.WriteLine("  help - Show this help message.");
                    return "Help command ran.";
                default:
                    UI.Home(state);
                    Console.WriteLine($"\nUnknown command: {cmd}. Use help for commands.");
                    return "Ran unknown command";
            }
        }
    }
}
