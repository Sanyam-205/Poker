using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.Dynamic;
using System.Security;

namespace Poker.Core
{
    //Stages of a game - Pre-flop -> flop -> turn -> river -> showdown.
    //pre-flop, we have to shuffle the deck, deal hole cards.
    // ROUnd 1 of betting
    //deal 3 community cards for flop
    // Roung 2 of betting
    //deal 1 card for turn
    // Round 3 of betting
    //deal 1 final card for river
    // Round 4 of betting
    // After round 4 of betting, call ResultShowdown() to determine the winner.

    public enum Street
    {
        PreFlop,
        Flop,
        Turn,
        River,
        Showdown,
        HandOver
    }

    public enum ActionType
    {
        Fold,
        Check,
        Call,
        Bet,
        Raise,
        AllIn
    }

    public struct PlayerAction
    {
        ActionType ActionType {get; set;}

        int BetAmount { get; set; }
        
        
    }
    public class GameState
    {
        // The player took following action, with the following bet.

        public Player[] Players {get; set;}
        public Deck Deck;
        public Card[] CommunityCards {get; set;}
        public int CommunityCount {get; set;} 
        public Street CurrentStreet;
        public int[] Winners {get; set;}
        public int WinnersCount {get; set;} = 0;
        public int SmallBlind {get; set;}
        public int  BigBlind {get; set;}
        public int DealerIndex  {get; set;} = -1;
        public int  ActivePlayerIndex {get; set;} 
        public int Pot {get; set;}
        
        public int CurrentBetToCall {get; set;}
        public int MinRaise {get; set;}

        public GameState (Player[] players, int[] winners, Deck deck)
        {
            CommunityCards = new Card[5];
            Players = players;
            Deck = deck;
            Winners = winners;

        }

        private int NextActivePlayer(int startIndex)
        {
            int index = startIndex;
            for (int i = 0; i < Players.Length; i++)
            {
                index = (index + 1) % Players.Length;
                if (Players[index].Stack > 0 && !Players[index].IsFolded && !Players[index].IsAllIn)
                    return index;
            }
            return -1; // No active players left
        }

        public void StartNewHand()
        {
            Pot = 0; 
            CurrentBetToCall = 0;
            MinRaise = BigBlind;
            CommunityCount = 0;
            WinnersCount = 0;
            CurrentStreet = Street.PreFlop;

            for(int i = 0; i < Players.Length; i++)
            {
                Players[i].CurrentBet = 0;
                Players[i].IsAllIn = false;
                Players[i].TotalCommitted = 0;
                Players[i].IsFolded = (Players[i].Stack == 0) ? true : false;
            }

                // int j = i;
                // while(Players[j++].Stack == 0) 
                // {
                //     j++;
                // }
                // DealerIndex++;
                
            DealerIndex = NextActivePlayer(DealerIndex);

            
            Deck.ShuffleDeck();
            Deck.DealHoleCards(Players);

            if(Players.Length <= 2)
            {
                //heads up or invalid
            }
            else
            {
                ActivePlayerIndex = NextActivePlayer(DealerIndex); //player for small blind
                Players[ActivePlayerIndex].Stack -= SmallBlind;
                Players[ActivePlayerIndex].CurrentBet = SmallBlind;
                Players[ActivePlayerIndex].TotalCommitted = SmallBlind;

                Players[NextActivePlayer(ActivePlayerIndex)].Stack -= BigBlind; //player for big blind
                Players[NextActivePlayer(ActivePlayerIndex)].CurrentBet = BigBlind; //player for big blind
                Players[NextActivePlayer(ActivePlayerIndex)].TotalCommitted = BigBlind; //player for big blind

                ActivePlayerIndex = NextActivePlayer(NextActivePlayer(ActivePlayerIndex));
            }

                

        }
    

        public void AdvanceStreet()
        {
            CurrentBetToCall = 0;
            MinRaise = BigBlind;

            for(int i = 0; i < Players.Length; i++)
            {
                Players[i].CurrentBet = 0;
            }

            if(CurrentStreet == Street.PreFlop)
            {
                //deal flop, 3 cards.
                CommunityCount = 3;
                Deck.DealCommunityCards(CommunityCards, 0, 3);
                CurrentStreet = Street.Flop; //change street after dealing flop/
            }
            else if(CurrentStreet  == Street.Flop)
            {
                //deal turn, 1 card.
                CommunityCount = 4;
                Deck.DealCommunityCards(CommunityCards, 3, 1);
                ActivePlayerIndex = NextActivePlayer(DealerIndex);
                CurrentStreet = Street.Turn;
            }
            else if(CurrentStreet == Street.Turn)
            {
                //deal 1 card, river.
                CommunityCount = 5;
                Deck.DealCommunityCards(CommunityCards, 4,1);
                ActivePlayerIndex = NextActivePlayer(DealerIndex);
                CurrentStreet = Street.River;
            }
            else if(CurrentStreet == Street.River)
            {
                ActivePlayerIndex = NextActivePlayer(DealerIndex);
                CurrentStreet = Street.Showdown;
            }
            else if(CurrentStreet == Street.Showdown)
            {
                WinnersCount = ShowdownResolver.ResolveWinners(Players, CommunityCards, Winners);

                //=======================//
                // AWARD POT TO WINNERS  //
                //=======================//


                CurrentStreet = Street.HandOver;
            }
            else
            {
                //current street is handover.
            }

        }



    }

    

}
