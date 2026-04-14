using PokerTime.Models.Sub_Models;
using PokerTime.Models.Sub_Models.Enums;
using SDG.Unturned;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokerTime.Models
{
    public class PokerPlayer
    {
        //Core Data
        public Player Player { get; set; }
        public EPosition TablePosition { get; set; }
        public PokerCard[] Hand { get; set; }
        public int TimeBanks { get; set; }
        public float Stack { get; set; }

        //Statistics
        public float InitialStack { get; set; }
        public int PlayedHands { get; set; }
        public int GivedHands { get; set; }

        //UI Sync
        public float SelectedBet { get; set; }
        public bool StandingUp { get; set; }

        public PokerPlayer()
        {

        }
        public PokerPlayer(Player player, float stack)
        {
            Player = player;
            StandingUp = true;
            SelectedBet = 0;
            GivedHands = 0;
            PlayedHands = 0;
            Stack = stack;
            InitialStack = stack;
            TimeBanks = 3;
            Hand = null;
            TablePosition = EPosition.None;

            EffectManager.sendUIEffect(6654, 6654, Player.channel.owner.transportConnection, true);
            //StartupUI (FAZER)

            SendCardBack();
            SendTableBack();
        }
        public string GetPlayerPrefix(PokerSession TableReference) => "[PLAYER" + (TableReference.Players.IndexOf(this) + 1) + "]";
        public void RemovePlaySetup()
        {
            SelectedBet = 0;
            EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, "PlaySetup", false);
        }
        public void SendPlaySetup(PokerSession TableReference)
        {
            float LastBet = TableReference.LastBet();
            EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, "PlaySetup", true);
            EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, "DISABLECheck", LastBet != 0);
            EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, "DISABLEFold", LastBet == 0);
            UpdateSelectedBet(TableReference, LastBet);
        }
        public void UpdateSittingUP()
        {
            
        }
        public void UpdateSelectedBet(PokerSession TableReference, float NewBet)
        {
            if (NewBet >= Stack)
                SelectedBet = Stack;
            else
                SelectedBet = NewBet;

            EffectManager.sendUIEffectText(6654, Player.channel.owner.transportConnection, true, "ApplyBetText", SelectedBet == Stack ? "ALL IN" : "BET");
            float prcntg = (SelectedBet / Stack) * 100;
            for (int i = 1; i <= 100; i++)
                EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, $"BETPOTENTIAL ({i})", i <= prcntg);
            EffectManager.sendUIEffectText(6654, Player.channel.owner.transportConnection, true, "InputBet", SelectedBet.ToString());
            EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, "DISABLEApplyBet", SelectedBet == 0 || SelectedBet > Stack || SelectedBet < TableReference.LastBet());
        }
        public void SendTableBack(PlayerPreference Preferences = null)
        {
            if (Preferences == null)
                Preferences = Main.Instance.Preferences.FirstOrDefault(X => X.SteamID == Player.channel.owner.playerID.steamID.m_SteamID);

            EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, "BackgroundBlue", Preferences.BackColor == EBackColor.Blue);
            EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, "BackgroundBlack", Preferences.BackColor == EBackColor.Black);
            EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, "BackgroundRed", Preferences.BackColor == EBackColor.Red);
            EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, "BackgroundGreen", Preferences.BackColor == EBackColor.Green);
        }
        public void SendCardBack(PlayerPreference Preferences = null)
        {
            if (Preferences == null)
                Preferences = Main.Instance.Preferences.FirstOrDefault(X => X.SteamID == Player.channel.owner.playerID.steamID.m_SteamID);

            PokerCard.CardPrefixes.ForEach(X =>
            {
                EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, $"[{X}] Purple", Preferences.CardColor == ECardColor.Purple);
                EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, $"[{X}] Blue", Preferences.CardColor == ECardColor.Blue);
                EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, $"[{X}] Red", Preferences.CardColor == ECardColor.Red);
                EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, $"[{X}] Black", Preferences.CardColor == ECardColor.Black);
                EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, $"[{X}] Yellow", Preferences.CardColor == ECardColor.Yellow);
                EffectManager.sendUIEffectVisibility(6654, Player.channel.owner.transportConnection, true, $"[{X}] Green", Preferences.CardColor == ECardColor.Green);
            });
        }
        public void EffectManager_OnButtonClicked(string ButtonName, PokerSession TableReference)
        {
            if (ButtonName == "Exit")
                TableReference.RemovePlayer(Player, "Exited");
            else if (ButtonName == "ChangeTableBackground")
            {
                PlayerPreference Preferences = Main.Instance.Preferences.First(X => X.SteamID == Player.channel.owner.playerID.steamID.m_SteamID);
                Preferences.BackColor = (EBackColor)((int)Preferences.BackColor == 3 ? 0 : (int)Preferences.BackColor + 1);
                SendTableBack(Preferences);
            }
            else if (ButtonName == "ChangeCardBackground")
            {
                PlayerPreference Preferences = Main.Instance.Preferences.First(X => X.SteamID == Player.channel.owner.playerID.steamID.m_SteamID);
                Preferences.CardColor = (ECardColor)((int)Preferences.CardColor == 5 ? 0 : (int)Preferences.CardColor + 1);
                SendCardBack(Preferences);
            }
            else if (ButtonName.StartsWith("Bet"))
            {
                if (ButtonName.Contains("25%"))
                    UpdateSelectedBet(TableReference, TableReference.GetTablePot() / 4);
                else if (ButtonName.Contains("33%"))
                    UpdateSelectedBet(TableReference, TableReference.GetTablePot() / 3);
                else if (ButtonName.Contains("75%"))
                    UpdateSelectedBet(TableReference, TableReference.GetTablePot() * 0.75f);
                else if (ButtonName.Contains("100%"))
                    UpdateSelectedBet(TableReference, TableReference.GetTablePot());
            }
            else if (ButtonName == "Fold")
                TableReference.MakePlay(Player, EPlay.Fold, 0);
            else if (ButtonName == "Check")
                TableReference.MakePlay(Player, EPlay.Check, 0);
            else if (ButtonName == "ApplyBet")
            {
                EPlay PlayType;
                if (SelectedBet == Stack)
                    PlayType = EPlay.AllWin;
                else if (TableReference.LastBet() == SelectedBet)
                    PlayType = EPlay.Call;
                else
                    PlayType = EPlay.Raise;
                TableReference.MakePlay(Player, PlayType, SelectedBet);
            }
            else if (ButtonName == "ShowCards")
                TableReference.ShowCards(Player, true);
            else if (ButtonName == "StandUP")
            {
                StandingUp = true;
                UpdateSittingUP();
            }
            else if (ButtonName == "SitDOWN")
            {
                StandingUp = false;
                UpdateSittingUP();
            }
        }
        public void EffectManager_OnInputted(string InputName, string Input, PokerSession TableReference)
        {
            if (InputName == "InputBet")
            {
                float LastBet = TableReference.LastBet();
                if (!float.TryParse(Input.Replace(".", ","), out float ProposedBet) || ProposedBet < LastBet)
                    UpdateSelectedBet(TableReference, (SelectedBet >= LastBet ? SelectedBet : LastBet));
                else
                    UpdateSelectedBet(TableReference, ProposedBet);
            }
        }
    }
}
