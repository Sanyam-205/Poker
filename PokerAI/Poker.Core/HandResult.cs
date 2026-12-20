using System;
using System.Collections.Generic;
using System.Text;

namespace Poker.Core
{
    public static class HandResult
    {
        public enum HandResults
        {
            High_Card = 0,
            Pair = 1,
            Two_Pair = 2,
            Three_Kind = 3,
            Straight = 4,
            Flush = 5,
            Full_House = 6,
            Four_Kind = 7,
            Straight_Flush = 8,
            Royal_Flush = 9

        }
    }
}
