using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerTime.Models.Sub_Models
{
    public class HandInfo : IComparable<HandInfo>
    {
        public List<PokerCard> TableCards { get; set; }
        public PokerCard[] HandCards { get; set; }
        public EHandType HandType { get; set; }

        public PokerCard FourOfAKind { get; set; }
        public List<PokerCard> ThreeOfKind { get; set; }
        public List<PokerCard> Pairs { get; set; }
        public ENype FlushNype { get; set; }
        public PokerCard HighestStraightCard { get; set; }
        public HandInfo()
        {

        }
        public HandInfo(List<PokerCard> tableCards, PokerCard[] handCards)
        {
            TableCards = tableCards;
            HandCards = handCards;
            FourOfAKind = null;
            ThreeOfKind = new List<PokerCard>();
            Pairs = new List<PokerCard>();
            FlushNype = ENype.None;
            HighestStraightCard = null;
        }

        public int CompareTo(HandInfo other)
        {
            if ((int)other.HandType > (int)HandType)
                return -1;
            else if ((int)other.HandType < (int)HandType)
                return 1;
            else
            {
                switch (other.HandType)
                {
                    case EHandType.RoyalFlush:
                        return 0;
                    case EHandType.Straight:
                    case EHandType.StraightFlush:
                        if (other.HighestStraightCard.CardNumber > HighestStraightCard.CardNumber)
                            return -1;
                        else if (other.HighestStraightCard.CardNumber < HighestStraightCard.CardNumber)
                            return 1;
                        else
                            return 0;
                    case EHandType.FourOfKind:
                        if (other.FourOfAKind.CardNumber > FourOfAKind.CardNumber)
                            return -1;
                        else if (other.FourOfAKind.CardNumber < FourOfAKind.CardNumber)
                            return 1;
                        else
                            return CompareHighCard(other, new List<PokerCard> { other.FourOfAKind }, new List<PokerCard> { FourOfAKind });
                    case EHandType.FullHouse:
                        if (other.ThreeOfKind.Last().CardNumber > ThreeOfKind.Last().CardNumber)
                            return -1;
                        else if (other.ThreeOfKind.Last().CardNumber < ThreeOfKind.Last().CardNumber)
                            return 1;
                        else if (other.Pairs.Last().CardNumber > Pairs.Last().CardNumber)
                            return -1;
                        else if (other.Pairs.Last().CardNumber < Pairs.Last().CardNumber)
                            return 1;
                        else
                            return 0;
                    case EHandType.Flush:
                        int OtherSum = other.TableCards.Concat(other.HandCards).ToList().FindAll(X => X.CardNype == other.FlushNype).Sum(X => X.CardNumber);
                        int MySum = TableCards.Concat(HandCards).ToList().FindAll(X => X.CardNype == FlushNype).Sum(X => X.CardNumber);
                        if (OtherSum > MySum)
                            return -1;
                        else if (OtherSum < MySum)
                            return 1;
                        else
                            return 0;
                    case EHandType.ThreeOfKind:
                        if (other.ThreeOfKind.Last().CardNumber > ThreeOfKind.Last().CardNumber)
                            return -1;
                        else if (other.ThreeOfKind.Last().CardNumber < ThreeOfKind.Last().CardNumber)
                            return 1;
                        else
                            return CompareHighCard(other, new List<PokerCard> { other.ThreeOfKind.Last() }, new List<PokerCard> { ThreeOfKind.Last() });
                    case EHandType.TwoPair:
                        if (other.Pairs.Last().CardNumber > Pairs.Last().CardNumber)
                            return -1;
                        else if (other.Pairs.Last().CardNumber < Pairs.Last().CardNumber)
                            return 1;
                        else if (other.Pairs[other.Pairs.Count - 2].CardNumber > Pairs[other.Pairs.Count - 2].CardNumber)
                            return -1;
                        else if (other.Pairs[other.Pairs.Count - 2].CardNumber < Pairs[other.Pairs.Count - 2].CardNumber)
                            return 1;
                        else
                            return CompareHighCard(other, new List<PokerCard> { other.Pairs.Last(), other.Pairs[other.Pairs.Count - 2] }, new List<PokerCard> { Pairs.Last(), Pairs[other.Pairs.Count - 2] });
                    case EHandType.Pair:
                        if (other.Pairs.First().CardNumber > Pairs.First().CardNumber)
                            return -1;
                        else if (other.Pairs.First().CardNumber < Pairs.First().CardNumber)
                            return 1;
                        else
                            return CompareHighCard(other, new List<PokerCard> { other.Pairs.First() }, new List<PokerCard> { Pairs.First() });
                    case EHandType.HighCard:
                        return CompareHighCard(other, new List<PokerCard>(), new List<PokerCard>());
                }
            }
            return 0;
        }
        public int CompareHighCard(HandInfo Other, List<PokerCard> OtherExcludeCards, List<PokerCard> MyExcludeCards)
        {
            List<PokerCard> MyTable = TableCards.FindAll(X => !MyExcludeCards.Any(Y => Y.CardNumber == X.CardNumber)).OrderBy(X => X.CardNumber).ToList();
            List<PokerCard> MyHand = HandCards.ToList().FindAll(X => !MyExcludeCards.Any(Y => Y.CardNumber == X.CardNumber));
            if (MyHand.Count > 0)
            {
                int TableSize = MyTable.Count;
                MyTable.AddRange(MyHand);
                MyTable = MyTable.OrderBy(X => X.CardNumber).ToList().GetRange(MyTable.Count() - TableSize, TableSize);
            }

            List<PokerCard> OtherTable = Other.TableCards.FindAll(X => !OtherExcludeCards.Any(Y => Y.CardNumber == X.CardNumber)).OrderBy(X => X.CardNumber).ToList();
            List<PokerCard> OtherHand = Other.HandCards.ToList().FindAll(X => !OtherExcludeCards.Any(Y => Y.CardNumber == X.CardNumber));
            if (OtherHand.Count > 0)
            {
                int TableSize = OtherTable.Count;
                OtherTable.AddRange(OtherHand);
                OtherTable = OtherTable.OrderBy(X => X.CardNumber).ToList().GetRange(OtherTable.Count() - TableSize, TableSize);
            }

            for(int i = OtherTable.Count -1; i >= 0; i--)
            {
                if (OtherTable[i].CardNumber > MyTable[i].CardNumber)
                    return -1;
                else if (OtherTable[i].CardNumber < MyTable[i].CardNumber)
                    return 1;
            }
            return 0;
        }
    }
}
