using PokerTime.Models.Sub_Models;
using SDG.Unturned;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerTime.Models
{
    public static class HandHelper
    {
        public static HandInfo GetHandType(PokerCard[] Hand, List<PokerCard> Table)
        {
            HandInfo Info = new HandInfo(Table, Hand);

            ENype FlushNype = ENype.None;
            PokerCard HighestStraightCard = null;
            int CardsInSequence = 0;
            List<PokerCard> AllCards = Table.Concat(Hand).ToList();

            //Flush
            if (AllCards.Count(X => X.CardNype == ENype.Diamonds) >= 5)
                FlushNype = ENype.Diamonds;
            else if (AllCards.Count(X => X.CardNype == ENype.Spades) >= 5)
                FlushNype = ENype.Spades;
            else if (AllCards.Count(X => X.CardNype == ENype.Clubs) >= 5)
                FlushNype = ENype.Clubs;
            else if (AllCards.Count(X => X.CardNype == ENype.Hearts) >= 5)
                FlushNype = ENype.Hearts;
            Info.FlushNype = FlushNype;

            //Straight
            if (AllCards.Any(X => X.CardNumber == 14))
                AllCards.Add(new PokerCard(1, AllCards.First(X => X.CardNumber == 14).CardNype));
            AllCards = AllCards.OrderBy(X => X.CardNumber).ToList();
            for (int Index = 0; Index < AllCards.Count(); Index++)
            {
                if (CardsInSequence == 0)
                {
                    CardsInSequence++;
                    continue;
                }

                PokerCard Card = AllCards[Index];
                if (Card.CardNumber - 1 == AllCards[Index - 1].CardNumber)
                {
                    CardsInSequence++;
                    HighestStraightCard = AllCards[Index];
                    continue;
                }
                else if (CardsInSequence >= 5)
                    break;
                else
                    CardsInSequence = 0;
            }
            AllCards.RemoveAll(X => X.CardNumber == 1);
            if (CardsInSequence >= 5)
                Info.HighestStraightCard = HighestStraightCard;

            //Quadras, Trincas e Pares:
            for(int number = 14; number > 1; number--) 
            {
                List<PokerCard> CardsAmount = AllCards.FindAll(X => X.CardNumber == number);
                if (CardsAmount.Count == 4)
                    Info.FourOfAKind = CardsAmount.RandomOrDefault();
                if (CardsAmount.Count == 3)
                    Info.ThreeOfKind.Add(CardsAmount.RandomOrDefault());
                if (CardsAmount.Count == 2)
                    Info.Pairs.Add(CardsAmount.RandomOrDefault());
            }
            Info.ThreeOfKind = Info.ThreeOfKind.OrderBy(X => X).ToList();
            Info.Pairs = Info.Pairs.OrderBy(X => X).ToList();

            if (Info.HighestStraightCard != null && Info.HighestStraightCard.CardNumber == 14 && Info.FlushNype != ENype.None)
                Info.HandType = EHandType.RoyalFlush;
            else if (Info.HighestStraightCard != null && Info.FlushNype != ENype.None)
                Info.HandType = EHandType.StraightFlush;
            else if (Info.FourOfAKind != null)
                Info.HandType = EHandType.FourOfKind;
            else if (Info.ThreeOfKind.Count >= 1 && Info.Pairs.Count >= 1)
                Info.HandType = EHandType.FullHouse;
            else if (Info.FlushNype != ENype.None)
                Info.HandType = EHandType.Flush;
            else if (Info.HighestStraightCard != null)
                Info.HandType = EHandType.Straight;
            else if (Info.ThreeOfKind.Count >= 1)
                Info.HandType = EHandType.ThreeOfKind;
            else if (Info.Pairs.Count > 1)
                Info.HandType = EHandType.TwoPair;
            else if (Info.Pairs.Count == 1)
                Info.HandType = EHandType.Pair;
            else
                Info.HandType = EHandType.HighCard;

            return Info;
        }
    }
}
