using PokerTime.Models.Sub_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerTime.Models
{
    public class PokerCard : IComparable<PokerCard>
    {
        public static Dictionary<byte, string> CardTranslate = new Dictionary<byte, string>
        {
            { 0, "UNDEFINED" },
            { 2, "Two" },
            { 3, "Three" },
            { 4, "Four" },
            { 5, "Five" },
            { 6, "Six" },
            { 7, "Seven" },
            { 8, "Eight" },
            { 9, "Nine" },
            { 10, "Ten" },
            { 11, "Jack" },
            { 12, "Queen" },
            { 13, "King" },
            { 14, "Ace" },
        };
        public static List<string> CardPrefixes = new List<string> 
        {
            "Flop1",
            "Flop2",
            "Flop3",
            "Flop4",
            "Flop5",
            "Flop1",
            "PLAYER1",
            "PLAYER2",
            "PLAYER3",
            "PLAYER4",
            "PLAYER5",
            "PLAYER6",
        };

        public string CardName => CardTranslate[CardNumber];
        public byte CardNumber { get; set; }
        public ENype CardNype { get; set; }
        public PokerCard()
        {

        }
        public PokerCard(byte cardNumber, ENype cardNype)
        {
            CardNumber = cardNumber;
            CardNype = cardNype;
        }

        public override string ToString() => $"{CardName} of {CardNype}";
        public int CompareTo(PokerCard other)
        {
            if (other.CardNumber > CardNumber)
                return -1;
            else if (other.CardNumber < CardNumber)
                return 1;
            else
                return 0;
        }
    }
}
