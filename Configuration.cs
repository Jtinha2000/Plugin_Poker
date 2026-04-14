using Rocket.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerTime
{
    public class Configuration : IRocketPluginConfiguration
    {
        public ushort PokerTableID { get; set; }
        public float BBValue { get; set; }
        public int SecondPunchTime { get; set; }
        public void LoadDefaults()
        {
            
        }
    }
}
