using System;
using System.Collections.Generic;
using System.Text;

namespace Awakened.Test
{
    public class UIHelper
    {
        public bool GetYesOrNo()
        {
            string choice = Console.ReadLine().ToLower().Trim();
            if (choice == "yes" || choice == "y")
            {
                return true;
            }
            else return false;
        }
    }
}
