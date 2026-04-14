using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerTime.Models.Sub_Models
{
    public enum ETableState : int
    {
        Waiting,
        PreFlop,
        PreTurn,
        PreRiver,
        River,
        Ended
    }
}
