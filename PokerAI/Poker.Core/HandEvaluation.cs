using System;
using System.Collections.Generic;
using System.Text;

namespace Poker.Core
{
    public struct HandEvaluation //struct to store the result of the 7 card hand evaluation. It needs to store, the hand result, the score and the best 5 card combination as well as the kicker.
    {
        public HandEvaluator.HandResult handResult { get; set; }
        public int handScore { get; set; }
        public Card[] bestCards { get; set; }
        public int[] kickerCards { get; set; }
        //kicker cards are interesting because kickers work differently for each hand type. For example, in a high card, kicker is obviously the highest card in the hand. 
        //In a pair, kicker is the highest card in the hand that is not part of the pair.
        //IN a two pair, kicker is the highest card in the hand that is not part of the two pair, so the 5th card.
        //In a three of a kind, kicker is the highest card in the hand that is not part of the three of a kind, so the 4th and 5th cards.
        //In straight, kicker is the highest card in the straight, so Ace-high straight, Ace is kicker, King-high straight, King is kicker, etc.
        //In flush, kicker is the highest card in the flush.

        public HandEvaluation(HandEvaluator.HandResult handResult, int handScore, Card[] bestCards, int[] kickerCards)
        {
            this.handResult = handResult;
            this.handScore = handScore;
            this.bestCards = bestCards;
            this.kickerCards = kickerCards;
        }

    }
}
