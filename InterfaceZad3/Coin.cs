using System;
using System.Collections.Generic;
using System.Text;

namespace zad3
{
    internal class Coin : IReward
    {
        public int GetPoints()
        {
            return 5;
        }
    }
}
