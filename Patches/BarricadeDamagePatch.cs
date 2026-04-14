using HarmonyLib;
using PokerTime.Models;
using SDG.Unturned;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerTime.Patches
{
    public class BarricadeDamagePatch
    {
        [HarmonyPatch(typeof(BarricadeManager), nameof(BarricadeManager.destroyBarricade), new Type[] { typeof(BarricadeDrop), typeof(byte), typeof(byte), typeof(ushort) })]
        public class PBarricadeDamage
        {
            [HarmonyPrefix]
            public static void BarricadeDestroy(BarricadeDrop barricade, byte x, byte y, ushort plant)
            {
                if (Main.Instance.Configuration.Instance.PokerTableID != barricade.asset.id || !Main.Instance.Tables.Any(X => X.PokerBarricade == barricade))
                    return;

                PokerSession Session = Main.Instance.Tables.First(X => X.PokerBarricade == barricade);
                Session.EndTable("BrokenTable");
            }
        }
    }
}
