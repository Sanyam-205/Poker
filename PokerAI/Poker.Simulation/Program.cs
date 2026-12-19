using System;
using System.Numerics;
using System.IO;
using Poker.Core;
using System.Diagnostics;
class Program
{
    static void Main()
    {
        Deck.PopulateDeck();
        Deck.ShuffleDeck();
        HandEvaluator handEvaluator = new HandEvaluator();

        Deck.DealCustomCards(7);
        // Deck.DealCards(7);
        foreach(Card card in Deck.dealtCards)
        {
            Console.Write(card.Rank + " of " + card.Suit + ", ");  
        }
        Console.WriteLine("\n" + handEvaluator.Evaluate7cardHand(Deck.dealtCards).handResult);
        foreach(int kicker in handEvaluator.Evaluate7cardHand(Deck.dealtCards).kickerCards)
        {
            Console.Write(kicker + ", ");
        }


        //Deck.DealCards(7);
        //handEvaluator.Evaluate7cardHand(Deck.dealtCards);

        #region
        //Deck.DealCards(25);
        //foreach(Card card in Deck.dealtCards)
        //{
        //    Console.WriteLine(card.Rank + " of " + card.Suit);
        //}
        //Console.WriteLine("\n\n\n Remaining deck -");
        //foreach (Card card in Deck.CardDeck)
        //{
        //    Console.WriteLine(card.Rank + " of " + card.Suit + " Card Value = " + card.Value);
        //}
        //Console.WriteLine("MSB for A High: " + BitOperations.LeadingZeroCount(0b00011111000000000000000000000000 >> 16));
        //Console.WriteLine("MSB for K High: " + BitOperations.LeadingZeroCount(0b00001111100000000000000000000000 >> 16));
        //Console.WriteLine("MSB for Q High: " + BitOperations.LeadingZeroCount(0b00000111110000000000000000000000 >> 16));
        //Console.WriteLine("MSB for J High: " + BitOperations.LeadingZeroCount(0b00000011111000000000000000000000 >> 16));
        //Console.WriteLine("MSB for T High: " + BitOperations.LeadingZeroCount(0b00000001111100000000000000000000 >> 16));
        //Console.WriteLine("MSB for 9 High: " + BitOperations.LeadingZeroCount(0b00000000111110000000000000000000 >> 16));
        //Console.WriteLine("MSB for 8 High: " + BitOperations.LeadingZeroCount(0b00000000011111000000000000000000 >> 16));
        //Console.WriteLine("MSB for 7 High: " + BitOperations.LeadingZeroCount(0b00000000001111100000000000000000 >> 16));
        //Console.WriteLine("MSB for 6 High: " + BitOperations.LeadingZeroCount(0b00000000000111110000000000000000 >> 16));
        //Console.WriteLine("MSB for 5 High: " + BitOperations.LeadingZeroCount(0b00010000000011110000000000000000 >> 16));

        /*
         "MSB for A High: " + 
         "MSB for K High: " + 
         "MSB for Q High: " + 
         "MSB for J High: " + 
         "MSB for T High: " + 
         "MSB for 9 High: " + 
         "MSB for 8 High: " + 
         "MSB for 7 High: " + 
         "MSB for 6 High: " + 
         "MSB for 5 High: " + 
         */


        //Console.WriteLine(BitOperations.TrailingZeroCount((0b00000000000111110000000000000000) ));
        //Console.WriteLine("\n \n \n");
        //Deck.ShuffleDeck();
        //foreach (Card card in Deck.CardDeck)
        //{
        //    Console.WriteLine(card.Rank + " of " + card.Suit);
        //}

        /*
            Two of Heart
            10100001000000010
            Four of Heart
            1000100010000000101
            Three of Club
            100001001100000011
            Three of Spade
            101000001100000011
            Three of Heart
            100100001100000011
         */




        //Deck.DealCustomCards(7);
        //Card[,] customCombos = new Card[21, 5]
        //{
        //    {Deck.customDealtCards[0], Deck.customDealtCards[1], Deck.customDealtCards[2], Deck.customDealtCards[3], Deck.customDealtCards[4]},
        //    {Deck.customDealtCards[0], Deck.customDealtCards[1], Deck.customDealtCards[2], Deck.customDealtCards[3], Deck.customDealtCards[5]},
        //    {Deck.customDealtCards[0], Deck.customDealtCards[1], Deck.customDealtCards[2], Deck.customDealtCards[3], Deck.customDealtCards[6]},
        //    {Deck.customDealtCards[0], Deck.customDealtCards[1], Deck.customDealtCards[2], Deck.customDealtCards[4], Deck.customDealtCards[5]},
        //    {Deck.customDealtCards[0], Deck.customDealtCards[1], Deck.customDealtCards[2], Deck.customDealtCards[4], Deck.customDealtCards[6]},
        //    {Deck.customDealtCards[0], Deck.customDealtCards[1], Deck.customDealtCards[2], Deck.customDealtCards[5], Deck.customDealtCards[6]},
        //    {Deck.customDealtCards[0], Deck.customDealtCards[1], Deck.customDealtCards[3], Deck.customDealtCards[4], Deck.customDealtCards[5]},
        //    {Deck.customDealtCards[0], Deck.customDealtCards[1], Deck.customDealtCards[3], Deck.customDealtCards[4], Deck.customDealtCards[6]},
        //    {Deck.customDealtCards[0], Deck.customDealtCards[1], Deck.customDealtCards[3], Deck.customDealtCards[5], Deck.customDealtCards[6]},
        //    {Deck.customDealtCards[0], Deck.customDealtCards[1], Deck.customDealtCards[4], Deck.customDealtCards[5], Deck.customDealtCards[6]},
        //    {Deck.customDealtCards[0], Deck.customDealtCards[2], Deck.customDealtCards[3], Deck.customDealtCards[4], Deck.customDealtCards[5]},
        //    {Deck.customDealtCards[0], Deck.customDealtCards[2], Deck.customDealtCards[3], Deck.customDealtCards[4], Deck.customDealtCards[6]},
        //    {Deck.customDealtCards[0], Deck.customDealtCards[2], Deck.customDealtCards[3], Deck.customDealtCards[5], Deck.customDealtCards[6]},
        //    {Deck.customDealtCards[0], Deck.customDealtCards[2], Deck.customDealtCards[4], Deck.customDealtCards[5], Deck.customDealtCards[6]},
        //    {Deck.customDealtCards[0], Deck.customDealtCards[3], Deck.customDealtCards[4], Deck.customDealtCards[5], Deck.customDealtCards[6]},
        //    {Deck.customDealtCards[1], Deck.customDealtCards[2], Deck.customDealtCards[3], Deck.customDealtCards[4], Deck.customDealtCards[5]},
        //    {Deck.customDealtCards[1], Deck.customDealtCards[2], Deck.customDealtCards[3], Deck.customDealtCards[4], Deck.customDealtCards[6]},
        //    {Deck.customDealtCards[1], Deck.customDealtCards[2], Deck.customDealtCards[3], Deck.customDealtCards[5], Deck.customDealtCards[6]},
        //    {Deck.customDealtCards[1], Deck.customDealtCards[2], Deck.customDealtCards[4], Deck.customDealtCards[5], Deck.customDealtCards[6]},
        //    {Deck.customDealtCards[1], Deck.customDealtCards[3], Deck.customDealtCards[4], Deck.customDealtCards[5], Deck.customDealtCards[6]},
        //    {Deck.customDealtCards[2], Deck.customDealtCards[3], Deck.customDealtCards[4], Deck.customDealtCards[5], Deck.customDealtCards[6]}
        //};


        //Deck.DealCards(7);
        //Card[,] combos = new Card[21, 5] {
        //    {Deck.dealtCards[0], Deck.dealtCards[1], Deck.dealtCards[2], Deck.dealtCards[3], Deck.dealtCards[4]},
        //    {Deck.dealtCards[0], Deck.dealtCards[1], Deck.dealtCards[2], Deck.dealtCards[3], Deck.dealtCards[5]},
        //    {Deck.dealtCards[0], Deck.dealtCards[1], Deck.dealtCards[2], Deck.dealtCards[3], Deck.dealtCards[6]},
        //    {Deck.dealtCards[0], Deck.dealtCards[1], Deck.dealtCards[2], Deck.dealtCards[4], Deck.dealtCards[5]},
        //    {Deck.dealtCards[0], Deck.dealtCards[1], Deck.dealtCards[2], Deck.dealtCards[4], Deck.dealtCards[6]},
        //    {Deck.dealtCards[0], Deck.dealtCards[1], Deck.dealtCards[2], Deck.dealtCards[5], Deck.dealtCards[6]},
        //    {Deck.dealtCards[0], Deck.dealtCards[1], Deck.dealtCards[3], Deck.dealtCards[4], Deck.dealtCards[5]},
        //    {Deck.dealtCards[0], Deck.dealtCards[1], Deck.dealtCards[3], Deck.dealtCards[4], Deck.dealtCards[6]},
        //    {Deck.dealtCards[0], Deck.dealtCards[1], Deck.dealtCards[3], Deck.dealtCards[5], Deck.dealtCards[6]},
        //    {Deck.dealtCards[0], Deck.dealtCards[1], Deck.dealtCards[4], Deck.dealtCards[5], Deck.dealtCards[6]},
        //    {Deck.dealtCards[0], Deck.dealtCards[2], Deck.dealtCards[3], Deck.dealtCards[4], Deck.dealtCards[5]},
        //    {Deck.dealtCards[0], Deck.dealtCards[2], Deck.dealtCards[3], Deck.dealtCards[4], Deck.dealtCards[6]},
        //    {Deck.dealtCards[0], Deck.dealtCards[2], Deck.dealtCards[3], Deck.dealtCards[5], Deck.dealtCards[6]},
        //    {Deck.dealtCards[0], Deck.dealtCards[2], Deck.dealtCards[4], Deck.dealtCards[5], Deck.dealtCards[6]},
        //    {Deck.dealtCards[0], Deck.dealtCards[3], Deck.dealtCards[4], Deck.dealtCards[5], Deck.dealtCards[6]},
        //    {Deck.dealtCards[1], Deck.dealtCards[2], Deck.dealtCards[3], Deck.dealtCards[4], Deck.dealtCards[5]},
        //    {Deck.dealtCards[1], Deck.dealtCards[2], Deck.dealtCards[3], Deck.dealtCards[4], Deck.dealtCards[6]},
        //    {Deck.dealtCards[1], Deck.dealtCards[2], Deck.dealtCards[3], Deck.dealtCards[5], Deck.dealtCards[6]},
        //    {Deck.dealtCards[1], Deck.dealtCards[2], Deck.dealtCards[4], Deck.dealtCards[5], Deck.dealtCards[6]},
        //    {Deck.dealtCards[1], Deck.dealtCards[3], Deck.dealtCards[4], Deck.dealtCards[5], Deck.dealtCards[6]},
        //    {Deck.dealtCards[2], Deck.dealtCards[3], Deck.dealtCards[4], Deck.dealtCards[5], Deck.dealtCards[6]},
        //    };




        //7 cards are dealt. We want to store all possible 5 card combinations that can be made from these 7 cards, which is 21 total hands. 
        //We can store those 21 hands in jagged array or 2d array or a straight array???? 
        //Then, call EvaluateHand() on each of those hands and store the result in another array. Then, we can find the best hand by comparing the results of each hand.
        //foreach (Card card in Deck.dealtCards)
        //{
        //    Console.WriteLine(card.Rank + " of " + card.Suit);
        //}

        //foreach (Card card in Deck.customDealtCards)
        //{
        //    Console.WriteLine(card.Rank + " of " + card.Suit);
        //}

        ////Card card1 = Deck.dealtCards[0];
        ////Console.WriteLine(card1.Suit);

        //Card[] currentHand = new Card[5];

        //for (int i = 0; i < 21; i++)
        //{
        //    for (int j = 0; j < 5; j++)
        //    {
        //        currentHand[j] = customCombos[i, j];
        //    }

        //    int currentHandScore = handEvaluator.EvaluateCurrentHand(currentHand);
        //    if(currentHandScore > handEvaluator.currentBestHandScore)
        //    {
        //        handEvaluator.currentBestHandScore = currentHandScore;
        //        handEvaluator.currentBestHand = (Card[])currentHand.Clone();
        //    }
        //    else
        //    {
        //        handEvaluator.currentBestHandScore = handEvaluator.currentBestHandScore;
        //    }

        //HandEvaluator.ResultArray[i] = handEvaluator.EvaluateHand(currentHand);

        //Console.WriteLine(currentHand[0].Rank + " of " + currentHand[0].Suit + ", " +
        //        currentHand[1].Rank + " of " + currentHand[1].Suit + ", " +
        //        currentHand[2].Rank + " of " + currentHand[2].Suit + ", " +
        //        currentHand[3].Rank + " of " + currentHand[3].Suit + ", " +
        //        currentHand[4].Rank + " of " + currentHand[4].Suit + " - Result: " +
        //        handEvaluator.EvaluateHand(currentHand) );
        //}

        //Console.WriteLine(handEvaluator.currentBestHandScore);
        //foreach(Card card in handEvaluator.currentBestHand)
        //{
        //    Console.WriteLine(card.Rank + " of " + card.Suit);
        //}


        //Console.WriteLine(handEvaluator.EvaluateHand(Deck.dealtCards));


        //Card twoOfClubs = new Card(Rank.Two, Suit.Club);
        //Console.WriteLine($"Two of Clubs value = {Convert.ToString(twoOfClubs.Value , 2)}");

        //Console.WriteLine((1 << (int)2 - 2) << 16);
        //Console.WriteLine(Convert.ToString((1 << (int)2 - 2) << 16), 2);

        //for (int a = 1; a <= 3; a++)
        //{
        //    for (int b = a + 1; b <= 4; b++)
        //    {
        //        for (int c = b + 1; c <= 5; c++)
        //        {
        //            for (int d = c + 1; d <= 6; d++)
        //            {
        //                for (int e = d + 1; e <= 7; e++)
        //                {
        //                    Console.WriteLine("{" + $"dealtCards[{a - 1}], dealtCards[{b - 1}], dealtCards[{c - 1}], dealtCards[{d - 1}], dealtCards[{e - 1}]" + "},");
        //                }
        //            }
        //        }
        //    }
        //}

        #endregion


        #region logging
        //Deck.PopulateDeck();
        //for (int i = 6677; i < 10001; i++)
        //{
        //    Deck.ShuffleDeck();
        //    Deck.DealCards(7);
        //    string path = @"D:\Poker\PokerAI\Poker.Core\7CardTestResult.txt";
        //    using (StreamWriter writer = new StreamWriter(path, true))
        //    {
        //        foreach (Card card in Deck.dealtCards)
        //        {
        //            writer.WriteLine(card.Rank + " of " + card.Suit);
        //        }
        //        writer.WriteLine($"Result of hand {i}: {handEvaluator.Evaluate7cardHand(Deck.dealtCards)} \n");
        //    }
        //}
        //Console.WriteLine("Test finished!");s
        //Console.ReadKey();
        #endregion


    }

}