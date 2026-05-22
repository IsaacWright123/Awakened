namespace Awakened.Application
{
    public class CommandHandler
    {
        public GameSession Session { get; set; } = new GameSession();
        public void NewGame(string innName)
        {
            Session.State = new Domain.GameState();
            Session.State.Inn.Name = innName;
        }
    }
}
