using Awakened.Domain;

namespace Awakened.Test
{
    public class ConsoleUI
    {
        public UIHelper Helper { get; set; } = new UIHelper();
        public void Home(GameState state)
        {
            Console.Clear();
            Console.WriteLine($"Welcome to {state.Inn.Name}!" +
                $" ");
        }
        public string NewGame()
        {
            Console.Clear();
            Console.WriteLine("Welcome to Awakened. This game is about owning an inn for adventurers in a fantasy world. " +
                "As you progress, you will have to manage production, economy, staff, gardening, trade, quality, and a whole lot more. " +
                "I hope you enjoy!");
            while (true)
            {
                Console.WriteLine("\n\nWhat would you like your inn to be called?");
                string name = Console.ReadLine();
                Console.WriteLine($"You have written \"{name}\". Is this correct? Y/N");
                if (Helper.GetYesOrNo())
                {
                    return name;
                }
            }
        }
    }
}
