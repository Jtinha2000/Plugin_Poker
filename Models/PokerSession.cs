using PokerTime.Models.Sub_Models;
using SDG.Unturned;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PokerTime.Models
{
    public class PokerSession//10f = 1bb / 1000f = 1$ / 0.01$ = 1bb
    {
        public Dictionary<PokerCard, bool> Deck { get; set; }

        public BarricadeDrop PokerBarricade { get; set; }
        public List<PokerPlayer> Players { get; set; }
        public List<PokerPlays> LastPokerPlays { get; set; }
        public ETableState CurrentState { get; set; }
        public float MinBuyIn { get; set; }
        public PokerSession()
        {
            Deck = new Dictionary<PokerCard, bool>();
            for (byte CardNumber = 2; CardNumber <= 14; CardNumber++)
                for (int NypeID = 1; NypeID <= 4; NypeID++)
                    Deck.Add(new PokerCard(CardNumber, (ENype)NypeID), true);
        }
        public PokerSession(BarricadeDrop pokerBarricade, Player Starter = null) : this()
        {
            PokerBarricade = pokerBarricade;
            Players = new List<PokerPlayer>();
            LastPokerPlays = new List<PokerPlays>();
            CurrentState = ETableState.Waiting;

            if (Starter != null)
                AddPlayer(Starter);
        }

        //PlayerList Managment:
        public void AddPlayer(Player Player, float Stack)
        {
            Players.Add(new PokerPlayer(Player, Stack));
        }
        public void RemovePlayer(Player Player, string Reason)
        {
            PokerPlayer PPlayer = Players.First(X => X.Player == Player);
            ChatManager.serverSendMessage(Main.Instance.Translate(Reason, ConvertStack(PPlayer.Stack, false), (PPlayer.InitialStack > PPlayer.Stack ? $"<color=red>-{ConvertStack((PPlayer.InitialStack - PPlayer.Stack), false)}</color>" : $"<color=green>+{ConvertStack((PPlayer.Stack - PPlayer.InitialStack), false)}</color>")), Color.white, null, Player.channel.owner, EChatMode.SAY, null, true);
        }

        public void MakePlay(Player Caller, EPlay Play, float BetValue)
        {
            PokerPlayer PPlayer = Players.FirstOrDefault(X => X.Player == Caller);
            if (PPlayer == null)
                return;

            LastPokerPlays.Add(new PokerPlays(Caller, CurrentState, Play, BetValue));
            PPlayer.Stack -= BetValue;
            PPlayer.RemovePlaySetup();
        }
        public void NextStage()
        {
            if (CurrentState == ETableState.Waiting)
            {

            }
            else if (CurrentState == ETableState.PreFlop)
            {

            }
            else if (CurrentState == ETableState.PreTurn)
            {

            }
            else if (CurrentState == ETableState.PreRiver)
            {

            }
            else if (CurrentState == ETableState.Ended)
            {
                CurrentState = ETableState.PreFlop;
                return;
            }

            CurrentState = (ETableState)((int)CurrentState + 1);
        }
        public void ResetTable()
        {
            LastPokerPlays = new List<PokerPlays>();
            CurrentState = ETableState.PreFlop;
            foreach (PokerCard Card in Deck.Keys)
                Deck[Card] = true;
            List<EPosition> Position = PokerPosition.GetPositions(Players.Count());
            Players.ForEach(X =>
            {
                X.GivedHands++;
                //(FAZER) RODAR BOTÃO
            });
        }
        public void EndTable(string Reason)
        {
            while (Players.Count > 0)
                RemovePlayer(Players[0].Player, Reason);
            Main.Instance.Tables.Remove(this);

            List<RecentPunch> Recents = Main.Instance.Recents.FindAll(X => X.TableTarget == this);
            while (Recents.Count > 0)
                Recents.First().Dispose();
        }

        //Card Managment
        public void SendCard()
        {

        }
        public void ClearCard()
        {

        }
        public void ShowCards(Player Player, bool ToAll)
        {

        }

        //Utils:s
        public float LastBet()
        {
            List<PokerPlays> Plays = LastPokerPlays.FindAll(X => X.TableMoment == CurrentState && X.BetAmount > 0);
            if (Plays.Count == 0)
                return 0;

            return Plays.OrderByDescending(X => X.BetAmount).First().BetAmount;
        }
        public bool HasSpace() => Players.Count < 6;
        public float GetTablePot() => LastPokerPlays.Sum(X => X.BetAmount);
        public string ConvertStack(float Stack, bool ToBB)
        {
            if (ToBB)
                return $"{Stack / Main.Instance.Configuration.Instance.BBValue}BB";
            else
                return $"{Stack / 1000}$";
        }
    }
}
