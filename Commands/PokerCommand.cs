using PokerTime.Models;
using Rocket.API;
using SDG.Unturned;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PokerTime.Commands
{
    public class PokerCommand : IRocketCommand
    {
        public AllowedCaller AllowedCaller => AllowedCaller.Player;

        public string Name => "Poker";

        public string Help => "";

        public string Syntax => "/Poker";

        public List<string> Aliases => new List<string> { "PokerTime" };

        public List<string> Permissions => new List<string> { "PokerCommand" };

        public void Execute(IRocketPlayer caller, string[] command)
        {
            Player Caller = PlayerTool.getPlayer(new Steamworks.CSteamID(ulong.Parse(caller.Id)));
            if (caller == null)
                return;

            Main.Instance.PlayerEquipment_OnPlayerPunched(Caller.equipment, EPlayerPunch.LEFT);
        }
    }
}
