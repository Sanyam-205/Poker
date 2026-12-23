using System;
using System.Collections.Generic;
using System.Text;
using static Poker.Core.HandResult;

namespace Poker.Core
{
    public struct HandEvaluation //will be used for UI.
    {
        public int HandRank { get; set; }
        public Card[] BestCards { get; set; }
        public HandResult.HandResults HandResult { get; set; }
    }
}
