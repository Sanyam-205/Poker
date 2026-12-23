using System;
using System.Collections.Generic;

namespace Poker.Core
{
    public static class ShowdownResolver
    {
        public static int ResolveWinners(ReadOnlySpan<Player> players, ReadOnlySpan<Card> communityCards, Span<int> winnersOut)
        {
            Span<Card> hand = stackalloc Card[7];

            // Copy the 5 community cards once into slots 0..4
            for (int i = 0; i < 5; i++)
            {
                hand[i] = communityCards[i];
            }

            int bestRank = 7463;
            int winnersCount = 0;
            //var winnerIndices = new List<int>(players.Length);

            for (int i = 0; i < players.Length; i++)
            {
                if (players[i].IsFolded) continue;

                // Only overwrite slots 5 and 6 for each player
                hand[5] = players[i].HoleCard1;
                hand[6] = players[i].HoleCard2;

                int rank = HandEvaluator.Evaluate7CardHand(hand);

                if (rank < bestRank)
                {
                    bestRank = rank;
                    winnersOut[0] = i;
                    winnersCount = 1;

                    //winnerIndices.Clear();
                    //winnerIndices.Add(i);
                }
                else if (rank == bestRank)
                {
                    winnersOut[winnersCount++] = i;
                    //winnerIndices.Add(i); // Split pot / tie
                }
            }

            return winnersCount;
        }
    }
}
