using PokerTime.Models.Sub_Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PokerTime.Models.Sub_Models
{
    public class PlayerPreference
    {
        public ulong SteamID { get; set; }
        public EBackColor BackColor { get; set; }
        public ECardColor CardColor { get; set; }
        public PlayerPreference()
        {
            
        }
        public PlayerPreference(ulong steamID, EBackColor backColor, ECardColor cardColor)
        {
            SteamID = steamID;
            BackColor = backColor;
            CardColor = cardColor;
        }
    }
}
