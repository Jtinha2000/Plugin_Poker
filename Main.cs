using HarmonyLib;
using Newtonsoft.Json;
using PokerTime.Models;
using PokerTime.Models.Sub_Models;
using Rocket.API;
using Rocket.API.Collections;
using Rocket.Core.Plugins;
using Rocket.Unturned;
using Rocket.Unturned.Events;
using SDG.Unturned;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PokerTime
{
    public class Main : RocketPlugin<Configuration>
    {
        public static Main Instance { get; set; }
        public Harmony Patcher { get; set; }
        public List<PlayerPreference> Preferences { get; set; }
        public List<RecentPunch> Recents { get; set; }
        public List<PokerSession> Tables { get; set; }
        protected override void Load()
        {
            Instance = this;
            Patcher = new Harmony("CachorrComunista.Poker");
            Recents = new List<RecentPunch>();
            Tables = new List<PokerSession>();

            if (!File.Exists(Directory + @"\Preferences.json"))
                File.Create(Directory + @"\Preferences.json");
            else
                Preferences = JsonConvert.DeserializeObject<List<PlayerPreference>>(File.ReadAllText(Directory + @"\Preferences.json"));
            if (Preferences is null)
                Preferences = new List<PlayerPreference>();

            Patcher.PatchAll();
            PlayerEquipment.OnPunch_Global += PlayerEquipment_OnPlayerPunched;
            UnturnedPlayerEvents.OnPlayerDeath += UnturnedPlayerEvents_OnPlayerDeath;
            U.Events.OnPlayerDisconnected += Events_OnPlayerDisconnected;
            U.Events.OnPlayerConnected += Events_OnPlayerConnected;
            EffectManager.onEffectButtonClicked += EffectManager_OnButtonClicked;
            EffectManager.onEffectTextCommitted += EffectManager_OnInputted;

            if (Level.isLoaded)
                Provider.clients.FindAll(X => !Preferences.Any(Y => Y.SteamID == X.playerID.steamID.m_SteamID)).ForEach(X => Preferences.Add(new PlayerPreference(X.playerID.steamID.m_SteamID, Models.Sub_Models.Enums.EBackColor.Blue, Models.Sub_Models.Enums.ECardColor.Black)));
        }
        protected override void Unload()
        {
            while (Tables.Count > 0)
                Tables[0].EndTable("Shutdown");

            using (StreamWriter Writer = new StreamWriter(Directory + @"\Preferences.json", false))
            {
                Writer.Write(JsonConvert.SerializeObject(Preferences));
            }

            Patcher.UnpatchAll();
            PlayerEquipment.OnPunch_Global -= PlayerEquipment_OnPlayerPunched;
            UnturnedPlayerEvents.OnPlayerDeath -= UnturnedPlayerEvents_OnPlayerDeath;
            U.Events.OnPlayerDisconnected -= Events_OnPlayerDisconnected;
            U.Events.OnPlayerConnected -= Events_OnPlayerConnected;
            EffectManager.onEffectButtonClicked -= EffectManager_OnButtonClicked;
            EffectManager.onEffectTextCommitted -= EffectManager_OnInputted;
        }

        public void EffectManager_OnInputted(Player Player, string InputName, string Input)
        {
            PokerSession Session = Tables.FirstOrDefault(X => X.Players.Any(Y => Y.Player == Player));
            if (Session == null)
                return;

            PokerPlayer PPlayer = Session.Players.First(X => X.Player == Player);
            PPlayer.EffectManager_OnInputted(InputName, Input, Session);
        }
        public void EffectManager_OnButtonClicked(Player Player, string ButtonName)
        {
            PokerSession Session = Tables.FirstOrDefault(X => X.Players.Any(Y => Y.Player == Player));
            if (Session == null)
                return;

            PokerPlayer PPlayer = Session.Players.First(X => X.Player == Player);
            PPlayer.EffectManager_OnButtonClicked(ButtonName, Session);
        }
        public void PlayerEquipment_OnPlayerPunched(PlayerEquipment Player, EPlayerPunch PunchType)
        {
            RaycastInfo Hit = DamageTool.raycast(new Ray(Player.player.look.aim.position, Player.player.look.aim.forward), 4f, RayMasks.BARRICADE, Player.player);
            if (Hit.transform == null)
                return;

            BarricadeDrop Drop = BarricadeManager.FindBarricadeByRootTransform(Hit.transform);
            if (Drop == null || Main.Instance.Configuration.Instance.PokerTableID != Drop.asset.id)
                return;
            PokerSession CurrentSession = Tables.FirstOrDefault(X => X.PokerBarricade != null && X.PokerBarricade == Drop);

            if (CurrentSession == null)
            {
                //(FAZER) UI DE CRIAÇÃO INFORMANDO O BUY IN MINIMO
                Main.Instance.Tables.Add(new PokerSession(Drop, Player.player));
            }
            else if (CurrentSession.HasSpace())
            {
                if (Recents.Any(X => X.Puncher == Player.player && X.TableTarget == CurrentSession))
                {
                    float PotentialStack = 0;
                    //(FAZER) PEGAR STACK DO PLAYER
                    //Inv ou XP / Inv + XP?

                    if(PotentialStack < CurrentSession.MinBuyIn)
                    {
                        ChatManager.serverSendMessage(Main.Instance.Translate("InsufficientMoney", CurrentSession.ConvertStack(CurrentSession.MinBuyIn, false), CurrentSession.ConvertStack(PotentialStack, false), CurrentSession.ConvertStack((CurrentSession.MinBuyIn - PotentialStack), false)), Color.white, null, Player.player.channel.owner, EChatMode.SAY, null, true);
                        return;
                    }
                    CurrentSession.AddPlayer(Player.player, PotentialStack);
                    Recents.First(X => X.Puncher == Player.player).Dispose();
                }
                else
                {
                    Recents.Add(new RecentPunch(Player.player, CurrentSession));
                    ChatManager.serverSendMessage(Main.Instance.Translate("TableInfo", CurrentSession.Players.Count(), (CurrentSession.Players.Count() == 1 ? "" : "s"),CurrentSession.ConvertStack(CurrentSession.MinBuyIn, false), Main.Instance.Configuration.Instance.SecondPunchTime), Color.white, null, Player.player.channel.owner, EChatMode.SAY, null, true);
                }
            }
            else
                ChatManager.serverSendMessage(Main.Instance.Translate("FullTable"), Color.white, null, Player.player.channel.owner, EChatMode.SAY, null, true);
        }
        public void Events_OnPlayerConnected(Rocket.Unturned.Player.UnturnedPlayer player)
        {
            if (Preferences.Any(X => X.SteamID == player.CSteamID.m_SteamID))
                return;

            Preferences.Add(new PlayerPreference(player.CSteamID.m_SteamID, Models.Sub_Models.Enums.EBackColor.Blue, Models.Sub_Models.Enums.ECardColor.Black));
        }
        public void Events_OnPlayerDisconnected(Rocket.Unturned.Player.UnturnedPlayer player)
        {
            RecentPunch Punch = Recents.FirstOrDefault(X => X.Puncher == player.Player);
            if (Punch != null)
                Punch.Dispose();

            PokerSession Poker = Tables.FirstOrDefault(X => X.Players.Any(Y => Y.Player == player.Player));
            if (Poker == null)
                return;

            Poker.RemovePlayer(player.Player, "Disconnected");
        }
        public void UnturnedPlayerEvents_OnPlayerDeath(Rocket.Unturned.Player.UnturnedPlayer player, EDeathCause cause, ELimb limb, Steamworks.CSteamID murderer)
        {
            RecentPunch Punch = Recents.FirstOrDefault(X => X.Puncher == player.Player);
            if (Punch != null)
                Punch.Dispose();

            PokerSession Poker = Tables.FirstOrDefault(X => X.Players.Any(Y => Y.Player == player.Player));
            if (Poker == null)
                return;

            Poker.RemovePlayer(player.Player, "Death");
        }

        public override TranslationList DefaultTranslations => new TranslationList
        {
            { "InsufficientMoney", "<color=#8D5AE6>[Poker]</color> O BUY-IN mínimo da mesa ({0}) ultrapassa seus fundos atuais ({1})! <color=red>-{2}</color>" },
            { "TableInfo", "<color=#8D5AE6>[Poker]</color> A mesa consta com {0} jogadore{1}, ainda com espaço, o BUY-IN mínimo é de {2}. Para entrar" +
                " use /poker ou bata novamente na mesa dentro dos próximos {3} segundos!" },
            { "FullTable", "<color=#8D5AE6>[Poker]</color> A mesa está lotada, aguarde a saída de um dos jogadores." },
            { "Death", "<color=#8D5AE6>[Poker]</color> Você morreu e foi removido da mesa, saindo com <color=#8D5AE6>{0</color>}! ({1})" },
            { "Shutdown", "<color=#8D5AE6>[Poker]</color> O plugin foi parado e você foi removido da mesa, saindo com <color=#8D5AE6>{0}</color>! ({1})" },
            { "BrokenTable", "<color=#8D5AE6>[Poker]</color> A mesa foi quebrada, você saiu com <color=#8D5AE6>{0}</color>! ({1})" },
            { "Exited", "<color=#8D5AE6>[Poker]</color> Você saiu da mesa com <color=#8D5AE6>{0}</color>! ({1})" },
        };
    }
}
