using System;
using System.Collections.Generic;
using System.Text;
using Awakened.Domain;

namespace Awakened.Application
{
    public class GameSession
    {
        public GameState State { get; set; }

        public GameSession()
        {
            GetGameState();
        }

        public void GetGameState()
        {
            // get gamestate from database
            State ??= new GameState();
        }
    }
}
