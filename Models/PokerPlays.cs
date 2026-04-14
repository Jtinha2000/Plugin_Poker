using PokerTime.Models.Sub_Models;
using SDG.Unturned;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerTime.Models
{
    public class PokerPlays
    {
        public Player Caller { get; set; }
        public ETableState TableMoment { get; set; }
        public EPlay PlayType { get; set; }
        public float BetAmount { get; set; }
        public PokerPlays()
        {
            
        }
        public PokerPlays(Player caller, ETableState tableMoment, EPlay playType, float betAmount)
        {
            Caller = caller;
            TableMoment = tableMoment;
            PlayType = playType;
            BetAmount = betAmount;
        }
    }
}
