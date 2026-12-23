using System;
using System.Collections.Generic;
using System.Text;

namespace Poker.Core
{
    public struct Player
    {
        public int PlayerId;
        public int Stack;
        public Card HoleCard1;
        public Card HoleCard2;

        public int CurrentBet;
        public int TotalCommitted;
        public bool IsFolded;
        public bool IsAllIn;
        
        public Player (int playerId, int stack)
        {
            PlayerId = playerId;
            Stack = stack;
            HoleCard1 = Card.DefaultCard;
            HoleCard2 = Card.DefaultCard;
            CurrentBet = 0;
            TotalCommitted = 0;
            IsFolded = false;
            IsAllIn = false;
        }

    }
}
