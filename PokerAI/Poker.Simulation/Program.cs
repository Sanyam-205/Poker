using System;
using System.Numerics;
using System.IO;
using Poker.Core;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.IO.Pipes;
class Program
{
    static void Main()
    {

        Deck deck = new Deck();
        var CommunityCards = new Card[5];

        Player player1 = new Player(playerId: 001, stack: 1000);
        Player player2 = new Player(playerId: 002, stack: 1000);
        Player player3 = new Player(playerId: 003, stack: 1000);
        Player[] players = [player1, player2, player3];
        int[] winners = new int[3];
        

        GameState gameState = new GameState(players, winners,deck);

        
        gameState.StartNewHand();
        Console.WriteLine($"ActivePlayerIndex = {gameState.ActivePlayerIndex}");
        Console.WriteLine($"Pot = {gameState.Pot}");
        Console.WriteLine($"DealerIndex = {gameState.DealerIndex}");
        // foreach(Card card in CommunityCards)
        // {
        //     FormatCard(card);
        // }
        // Console.WriteLine($"{gameState.Players[0].HoleCard1}, {gameState.Players[0].HoleCard2}");
        // Console.WriteLine($"{gameState.Players[1].HoleCard1}, {gameState.Players[1].HoleCard2}");
        // Console.WriteLine($"{gameState.Players[2].HoleCard1}, {gameState.Players[2].HoleCard2}");

        for(int i = 0; i < gameState.Players.Length; i++)
        {
            Console.WriteLine($"\nHole Cards for player {i} =");
            Console.Write($"{FormatCard(gameState.Players[i].HoleCard1)},");
            Console.Write($" {FormatCard(gameState.Players[i].HoleCard2)}");
        }




        // var deck = new Deck();
        // var rng = new Random(88); //Seeded for now to reproduce results
        // var players = new Player[6];
        // var communityCards = new Card[5];
        //Card card1 = new Card(Rank.Ace, Suit.Spade);
        //Card card2 = new Card(Rank.King, Suit.Spade);
        //Card card3 = new Card(Rank.Queen, Suit.Spade);
        //Card card4 = new Card(Rank.Jack, Suit.Spade);
        //Card card5 = new Card(Rank.Ten, Suit.Spade);
        //Card[] communityCards = [card1, card2, card3, card4, card5];

        // for (int i = 0; i < players.Length; i++)
        // {
        //     players[i] = new Player(playerId: i + 1, stack: 1000);
        // }

        // // 1. Shuffle & deal
        // deck.ShuffleDeck(rng);
        // deck.DealHoleCards(players);
        // deck.DealFullBoard(communityCards);

        // // 2. Print the board
        // Console.Write("Board: ");
        // for (int i = 0; i < communityCards.Length; i++)
        // {  
        //     Console.Write($"{FormatCard(communityCards[i])}, ");
        // }
        // Console.WriteLine("\n");

        // // 3. Print each player's hole cards and best 5-card hand
        // Span<Card> sevenCards = stackalloc Card[7];
        // for (int i = 0; i < 5; i++)
        // {
        //     sevenCards[i] = communityCards[i];

        // }

        // //foreach(Card card in sevenCards)
        // //{
        // //    Console.WriteLine(FormatCard(card));
        // //}

        // for (int i = 0; i < players.Length; i++)
        // {
        //     sevenCards[5] = players[i].HoleCard1;
        //     sevenCards[6] = players[i].HoleCard2;

        //     int rank = HandEvaluator.Evaluate7CardHand(sevenCards);
        //     HandResult.HandResults result = HandEvaluator.GetHandResult(rank);

        //     Console.WriteLine(
        //         $"Player {players[i].PlayerId}: {FormatCard(players[i].HoleCard1)}, {FormatCard(players[i].HoleCard2)} " +
        //         $"-> {result} (rank {rank})");
        // }


        // Span<int> winners = stackalloc int[players.Length];
        // int winnersCount = ShowdownResolver.ResolveWinners(players, communityCards, winners);

        // Console.WriteLine();
        // if (winnersCount == 1)
        // {
        //     Console.WriteLine($"Winner: Player {players[winners[0]].PlayerId}");
        // }
        // else
        // {
        //     Console.WriteLine("Split pot between: ");
        //     for (int i = 0; i < winnersCount; i++)
        //     {
        //         Console.Write($"Player {players[winners[i]].PlayerId}{(i < winners[i] - 1 ? ", " : "")}");
        //         Console.WriteLine();
        //     }
                
        // }

    }

    static string FormatCard(Card card)
    {
        return ($"{card.Rank} of {card.Suit}");

    }

    /*Interesting seeds
     46
     */

    //private static string FormatCard(Card card)
    //{
    //    int rank = (card.Value >> 8) & 0xF;
    //    string rankStr = rank switch
    //    {
    //        14 => "A",
    //        13 => "K",
    //        12 => "Q",
    //        11 => "J",
    //        10 => "T",
    //        _ => rank.ToString()
    //    };

    //    return $"{rankStr}{card.Suit.ToString()[0]}";
    //}



    //Stopwatch stopwatch = new Stopwatch();
    //stopwatch.Start();
    //for(int i = 0; i < 10000000; i++)
    //{
    //    Deck.PopulateDeck();
    //    Deck.ShuffleDeck();
    //    Deck.DealCards(7);
    //    HandEvaluator.Evaluate7CardHand(Deck.dealtCards);
    //}
    //stopwatch.Stop();
    //Console.WriteLine($"Time taken for 10 million evaluations: {stopwatch.ElapsedMilliseconds} ms");

    #region

    //Deck.PopulateDeck();
    //Deck.ShuffleDeck();


    //for (int i = 1; i <= 10; i++)
    //{
    //    Deck.PopulateDeck();
    //    Deck.ShuffleDeck();
    //    Deck.DealCards(7);

    //    HandEvaluation handEvaluation = handEvaluator.Evaluate7cardHand(Deck.dealtCards);
    //    int score = handEvaluation.HandScore;

    //    int rank = HandEvaluator1.Evaluate7CardHand(Deck.dealtCards);
    //    int score1 = (int)HandEvaluator1.GetHandResult(rank);

    //    if (score == score1)
    //    {
    //        Console.WriteLine("Match found for hand " + i);
    //    }
    //    else
    //    {
    //        foreach (Card card in Deck.dealtCards)
    //        {
    //            Console.Write(card.Rank + " of " + card.Suit + ", ");
    //        }
    //        Console.WriteLine($"Mismatch found in hand evaluation for hand {i}:");
    //        Console.WriteLine($"HandEvaluator score: {score}");
    //        Console.WriteLine($"HandEvaluator1 score: {score1}");

    //        Console.WriteLine($"Evaluation from HandEvalluator = {handEvaluation.HandResult}");

    //        Console.WriteLine($"Evaluation from HandEvalluator1 = {HandEvaluator1.GetHandResult(rank)}");

    //        Console.WriteLine($"KickerCards {handEvaluation.KickerCards[0]}, {handEvaluation.KickerCards[1]}, {handEvaluation.KickerCards[2]}, {handEvaluation.KickerCards[3]}, {handEvaluation.KickerCards[4]}");
    //        break;
    //    }
    //}








    //HandComparer handComparer = new();

    //Deck.DealCustomCards(7);
    //Deck.DealCards(7);

    //foreach (Card card in Deck.dealtCards)
    //{
    //    Console.WriteLine(HandEvaluator1.Evaluate7(Deck.dealtCards));

    //}

    //Console.WriteLine(HandEvaluator1.Evaluate7CardHand(Deck.dealtCards));
    //foreach(Card card in Deck.dealtCards)
    //{
    //    Console.Write(card.Rank + " of " + card.Suit + ", ");
    //}
    //int rank = HandEvaluator1.Evaluate7CardHand(Deck.dealtCards);
    //Console.WriteLine("\n" + HandEvaluator1.GetHandResult(rank));
    //Console.WriteLine(rank);


    //foreach (Card card in Deck.dealtCards)
    //{
    //    Console.Write(card.Rank + " of " + card.Suit + ", ");  
    //}
    //Console.WriteLine("\n" + handEvaluator.Evaluate7cardHand(Deck.dealtCards).HandResult);
    //foreach(int kicker in handEvaluator.Evaluate7cardHand(Deck.dealtCards).KickerCards)
    //{
    //    Console.Write(kicker + ", ");
    //}



    //Deck.DealCards(7);
    //handEvaluator.Evaluate7cardHand(Deck.dealtCards);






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

    //HandEvaluator handEvaluator = new();


    //for (int i = 1; i < 10000; i++)
    //{
    //    Deck.PopulateDeck();
    //    Deck.ShuffleDeck();
    //    Deck.DealCards(7);
    //    string path = @"D:\Poker\PokerAI\Poker.Core\NewEvaluatorResults.txt";
    //    using (StreamWriter writer = new StreamWriter(path, true))
    //    {
    //        foreach (Card card in Deck.dealtCards)
    //        {
    //            writer.Write(card.Rank + " of " + card.Suit + ", ");
    //        }
    //        HandEvaluation handEvaluation = handEvaluator.Evaluate7cardHand(Deck.dealtCards);
    //        int handScore = handEvaluation.HandScore;

    //        int rank = HandEvaluator1.Evaluate7CardHand(Deck.dealtCards);
    //        int handScore1 = (int)HandEvaluator1.GetHandResult(rank);
    //        if (handScore == handScore1)
    //        {
    //            writer.WriteLine($"\nResult of hand {i+1}: HandEvaluator = {handScore}, HandEvaluator1 = {handScore1} \n");
    //        }
    //        else
    //        {
    //            writer.WriteLine($"Mismatch found in hand evaluation for hand {i+1}:");
    //            writer.WriteLine($"HandEvaluator score: {handScore}");
    //            writer.WriteLine($"HandEvaluator1 score: {handScore1}");
    //            writer.WriteLine($"Evaluation from HandEvalluator = {handEvaluation.HandResult}");
    //            writer.WriteLine($"Evaluation from HandEvalluator1 = {HandEvaluator1.GetHandResult(rank)}");
    //            writer.WriteLine($"KickerCards {handEvaluation.KickerCards[0]}, {handEvaluation.KickerCards[1]}, {handEvaluation.KickerCards[2]}, {handEvaluation.KickerCards[3]}, {handEvaluation.KickerCards[4]}");
    //        }

    //    }
    //}
    //Console.WriteLine("Test finished!");
    //Console.ReadKey();
    #endregion


}

