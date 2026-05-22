using System;
using System.Collections.Generic;
using System.Text;

namespace Awakened.Domain
{
    public class GameState
    {
        public int Money { get; set; } = 0;
        public Inn Inn { get; set; } = new Inn();
        public Unlocks Unlocks { get; set; } = new Unlocks();
        public int Day { get; set; } = 1;
    }
}
