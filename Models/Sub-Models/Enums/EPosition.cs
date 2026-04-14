using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerTime.Models.Sub_Models
{
    public static class PokerPosition
    {
        public static List<EPosition> TwoManTable = new List<EPosition> { EPosition.SmallBlind, EPosition.BigBlind};
        public static List<EPosition> ThreeManTable = new List<EPosition> { EPosition.SmallBlind, EPosition.BigBlind, EPosition.Button};
        public static List<EPosition> FourManTable = new List<EPosition> { EPosition.SmallBlind, EPosition.BigBlind, EPosition.UnderTheGun, EPosition.Button };
        public static List<EPosition> FiveManTable = new List<EPosition> { EPosition.SmallBlind, EPosition.BigBlind, EPosition.UnderTheGun, EPosition.CutOff, EPosition.Button };
        public static List<EPosition> SixManTable = new List<EPosition> { EPosition.SmallBlind, EPosition.BigBlind, EPosition.UnderTheGun, EPosition.MiddleTable,EPosition.CutOff, EPosition.Button };
        public static List<EPosition> GetPositions(int PlayersAmount)
        {
            if (PlayersAmount == 2)
                return TwoManTable;
            if (PlayersAmount == 3)
                return ThreeManTable;
            if (PlayersAmount == 4)
                return FourManTable;
            if (PlayersAmount == 5)
                return FiveManTable;
            if (PlayersAmount == 6)
                return SixManTable;
            return null;
        }
    }
    public enum EPosition : int
    {
        None, 
        SmallBlind,
        BigBlind,
        UnderTheGun,
        MiddleTable,
        CutOff,
        Button,
    }
}
