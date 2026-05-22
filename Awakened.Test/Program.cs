using Awakened.Test;

public class Program
{
    public static void Main(string[] args)
    {

        CommandInterpreter interpreter = new CommandInterpreter();

        Initialise(interpreter);

        // commands for game loop
        bool stopToken = false;
        while (!stopToken)
        {
            string input = Console.ReadLine();
            string loggingOutput = interpreter.Interpret(input);
            // add some form of logging
            if (loggingOutput == "exit") stopToken = true;
        }
    }

    private static void Initialise(CommandInterpreter interpreter)
    {
        var inp = interpreter.UI.NewGame();
        interpreter.Handler.NewGame(inp);
        interpreter.UI.Home(interpreter.Handler.Session.State);
    }
}