using System.Collections.Generic;
using System.IO;
using System.Threading;
using MajorasMaskTribute.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using System;
using MonoMod.Cil;
using static Mono.Cecil.Cil.OpCodes;

namespace MajorasMaskTribute.Content.Items;

public enum SongPlaying
{
    None,
    SongOfTime,
    SongOfHealing,
    InvertedSongOfTime,
}

public class OcarinaOfTime : ModItem
{
    public override void SetStaticDefaults()
    {
        ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
    }

    public override void SetDefaults()
    {
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.width = 26;
        Item.height = 22;
        Item.useTime = 1;
        Item.useAnimation = 20;
        Item.autoReuse = true;
        Item.rare = ItemRarityID.Expert;
        Item.useTurn = true;
        Item.holdStyle = ItemHoldStyleID.HoldFront;
    }

    //Prevent those with bad connections from having the song of time trigger again due to lag
    public override bool CanUseItem(Player player)
    {
        if (Main.netMode != NetmodeID.SinglePlayer && Utils.GetDayTimeAs24FloatStartingFromMidnight() < 5 && ApocalypseSystem.apocalypseDay == 0)
        {
            player.GetModPlayer<OcarinaOfTimePlayer>().animationTimer = 0;
            return false;
        }
        return true;
    }

    public override bool? UseItem(Player player)
    {
        var desiredSongPlaying = player.GetModPlayer<OcarinaOfTimePlayer>().songPlaying;
        if (desiredSongPlaying == SongPlaying.SongOfTime && player.GetModPlayer<OcarinaOfTimePlayer>().animationTimer >= 659)
        {
            player.GetModPlayer<OcarinaOfTimePlayer>().animationTimer += 2;
            return true;
        }
        if (player.altFunctionUse == 2)
        {
            if (player.gravDir < 0)
            {
                desiredSongPlaying = SongPlaying.InvertedSongOfTime;
            }
            else
            {
                desiredSongPlaying = SongPlaying.SongOfHealing;
            }
        }
        else
        {
            desiredSongPlaying = SongPlaying.SongOfTime;
        }

        if (player.GetModPlayer<OcarinaOfTimePlayer>().songPlaying != desiredSongPlaying && player.GetModPlayer<OcarinaOfTimePlayer>().songPlaying != SongPlaying.None)
        {
            player.GetModPlayer<OcarinaOfTimePlayer>().animationTimer = 0;
        }
        player.GetModPlayer<OcarinaOfTimePlayer>().songPlaying = desiredSongPlaying;
        player.GetModPlayer<OcarinaOfTimePlayer>().animationTimer += 2;
        return true;
    }

    public override bool AltFunctionUse(Player player)
    {
        return true;
    }

    public override void UpdateInventory(Player player)
    {
        if (player.itemTime <= 0 || player.HeldItem.type != Type)
        {
            player.GetModPlayer<OcarinaOfTimePlayer>().songPlaying = SongPlaying.None;
        }
    }

    public override void UseStyle(Player player, Rectangle heldItemFrame)
    {
        player.itemLocation += new Vector2(-5 * player.direction, 13 * player.gravDir);
    }

    public override void HoldStyle(Player player, Rectangle heldItemFrame)
    {
        player.itemLocation += new Vector2(-10 * player.direction, 7 * player.gravDir);
    }

    public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
    {
        var ocarinaTimer = Main.LocalPlayer.GetModPlayer<OcarinaOfTimePlayer>().animationTimer;
        foreach (Player player in Main.ActivePlayers)
        {
            if (player.GetModPlayer<OcarinaOfTimePlayer>().animationTimer > ocarinaTimer)
            {
                ocarinaTimer = player.GetModPlayer<OcarinaOfTimePlayer>().animationTimer;
            }
        }
        whiteScreen.ocarinaTimer = ocarinaTimer;
    }

    public static WhiteScreen whiteScreen;

    public override void AddRecipes()
    {
        CreateRecipe().AddIngredient(ItemID.ClayBlock, 5).AddIngredient(ItemID.FallenStar, 10).AddTile(TileID.Furnaces).Register();
    }
}

public class ShutUpImPlayingTheHealingSong : ModSceneEffect
{
    public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;

    public override int Music => MusicLoader.GetMusicSlot(Mod, "Assets/Music/songofhealing");

    public override float GetWeight(Player player)
    {
        return 1f;
    }

    public override bool IsSceneEffectActive(Player player)
    {
        foreach (Player activePlayer in Main.ActivePlayers)
        {
            if (activePlayer.position.Distance(player.position) > 1600)
            {
                continue;
            }
            if (activePlayer.HeldItem.type == ModContent.ItemType<OcarinaOfTime>() && activePlayer.GetModPlayer<OcarinaOfTimePlayer>().songPlaying == SongPlaying.SongOfHealing)
            {
                return true;
            }
        }
        return false;
    }
}

public class ShutUpImPlayingTheOcarina : ModSceneEffect
{
    public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;

    public override int Music => MusicLoader.GetMusicSlot(Mod, "Assets/Music/zelda-song-of-time");

    public override float GetWeight(Player player)
    {
        return 1f;
    }

    public override bool IsSceneEffectActive(Player player)
    {
        foreach (Player activePlayer in Main.ActivePlayers)
        {
            if (activePlayer.HeldItem.type == ModContent.ItemType<OcarinaOfTime>() && activePlayer.GetModPlayer<OcarinaOfTimePlayer>().songPlaying == SongPlaying.SongOfTime)
            {
                return true;
            }
        }
        return false;
    }
}

public class ShutUpImPlayingTheOcarinaBackwards : ModSceneEffect
{
    public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;

    public override int Music => MusicLoader.GetMusicSlot(Mod, "Assets/Music/invertedsongoftime");

    public override float GetWeight(Player player)
    {
        return 1f;
    }

    public override bool IsSceneEffectActive(Player player)
    {
        foreach (Player activePlayer in Main.ActivePlayers)
        {
            if (activePlayer.position.Distance(player.position) > 1600)
            {
                continue;
            }
            if (activePlayer.HeldItem.type == ModContent.ItemType<OcarinaOfTime>() && activePlayer.GetModPlayer<OcarinaOfTimePlayer>().songPlaying == SongPlaying.InvertedSongOfTime)
            {
                return true;
            }
        }
        return false;
    }
}

public class OcarinaOfTimePlayer : ModPlayer
{
    public SongPlaying songPlaying = SongPlaying.None;
    public int animationTimer = 0;
    public bool DontSaveMap = false;

    public override void Load()
    {
        IL_Player.SavePlayer += ILDontSaveMap;
    }

    public override void Unload()
    {
        IL_Player.SavePlayer -= ILDontSaveMap;
    }

    private static void ILDontSaveMap(ILContext il)
    {
        try
        {
            var c = new ILCursor(il);
            var skip = il.DefineLabel();
            c.GotoNext(i => i.MatchCall(typeof(Player).GetMethod(nameof(Player.InternalSaveMap))));
            c.GotoPrev(i => i.MatchLdloc0());
            c.EmitDelegate<Func<bool>>(() =>
            {
                bool dontSave = Main.LocalPlayer.GetModPlayer<OcarinaOfTimePlayer>().DontSaveMap;
                Main.LocalPlayer.GetModPlayer<OcarinaOfTimePlayer>().DontSaveMap = false;
                return dontSave;
            });
            c.Emit(Brtrue_S, skip);

            c.GotoNext(MoveType.After, i => i.MatchCall(typeof(Player).GetMethod(nameof(Player.InternalSaveMap))));
            c.MarkLabel(skip);
        }
        catch
        {
            MonoModHooks.DumpIL(ModContent.GetInstance<MajorasMaskTribute>(), il);
        }
    }

    public override bool CanUseItem(Item item)
    {
        foreach (Player player in Main.ActivePlayers)
        {
            if (player == Player)
                continue;
            if (player.GetModPlayer<OcarinaOfTimePlayer>().animationTimer > 0)
            {
                return false;
            }
        }
        return true;
    }

    public static void SinglePlayerSave(object threadContext)
    {
        Main.LocalPlayer.GetModPlayer<OcarinaOfTimePlayer>().DontSaveMap = true;
        Player.SavePlayer(Main.ActivePlayerFileData);
        FileUtilities.Copy(Main.ActivePlayerFileData.Path, Main.ActivePlayerFileData.Path + ".dayone", Main.ActivePlayerFileData.IsCloudSave);
        if (FileUtilities.Exists(Path.ChangeExtension(Main.ActivePlayerFileData.Path, ".tplr"), Main.ActivePlayerFileData.IsCloudSave))
            FileUtilities.Copy(Path.ChangeExtension(Main.ActivePlayerFileData.Path, ".tplr"), Path.ChangeExtension(Main.ActivePlayerFileData.Path, ".tplr") + ".dayone", Main.ActivePlayerFileData.IsCloudSave);
    }

    public override void PostUpdate()
    {
        if (animationTimer >= 659 && songPlaying == SongPlaying.SongOfTime && Main.netMode == NetmodeID.SinglePlayer)
        {
            if (Main.LocalPlayer.GetModPlayer<EclipseDiscPlayer>().CheckForEclipseDisc())
            {
                if (!EclipseSystem.waitingOnEclipse)
                {
                    EclipseSystem.waitingOnEclipse = true;
                    var key = Main.remixWorld ? "LegacyMisc.106" : "LegacyMisc.20";
                    Main.NewText(Language.GetTextValue(key), 50, byte.MaxValue, 130);
                }
            }
            else
            {
                MiniatureClockTowerPlayer.PlayRooster();
            }
            ApocalypseSystem.dayOfText?.DisplayDayOf(true, 0, 72);
            OcarinaOfTime.whiteScreen.forceDisplayFrames = 2;
        }
        if (animationTimer >= 660 && songPlaying == SongPlaying.SongOfTime && !Main.dedServ)
        {
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                Player.InternalSaveMap(Main.ActivePlayerFileData.IsCloudSave);
                ThreadPool.QueueUserWorkItem(SinglePlayerSave);
                ResetEverything();
            }
            else if (Player.whoAmI == Main.myPlayer)
            {
                MajorasMaskTribute.NetData.OcarinaReset();
            }
            //ApocalypseSystem.ResetCounter();
            animationTimer = 0;
            songPlaying = SongPlaying.None;
            //Main.time = 0;
            //Main.dayTime = true;
            OcarinaOfTime.whiteScreen.forceDisplayFrames = 2;
        }
        if (animationTimer >= 300 && songPlaying == SongPlaying.InvertedSongOfTime)
        {
            Player.QuickSpawnItem(Player.GetSource_DropAsItem(), ModContent.ItemType<InvertedSongOfTime>());
            animationTimer = 0;
        }
        if (animationTimer >= 300 && songPlaying == SongPlaying.SongOfHealing)
        {
            List<int> npcsToMask = new();
            HomunculusNPC.droppingMaskViaHealing = true;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                var homunculusNPC = npc.GetGlobalNPC<HomunculusNPC>();
                if (!homunculusNPC.isHomunculus)
                {
                    if (HomunculusNPC.CanBecomeMask(Player, npc))
                    {
                        npcsToMask.Add(npc.whoAmI);
                    }
                    continue;
                }
                if (Player.position.Distance(npc.position) < SongOfHealingDistance)
                {
                    //Some healing you got there.
                    npc.StrikeInstantKill();
                }
            }
            HomunculusNPC.droppingMaskViaHealing = false;
            if (Main.netMode == NetmodeID.SinglePlayer)
            {
                foreach (int npcIndex in npcsToMask)
                {
                    var npc = Main.npc[npcIndex];
                    if (!NPCMaskDrops.maskNPCs.ContainsKey(npc.type))
                    {
                        continue;
                    }
                    HomunculusNPC.NPCToMaskInner(npc);
                    Gore.NewGorePerfect(npc.GetSource_FromThis(), npc.position, new Vector2(0.5f, 0.7f), Main.rand.Next(11, 14));
                    Gore.NewGorePerfect(npc.GetSource_FromThis(), npc.position, new Vector2(-0.5f, 0.7f), Main.rand.Next(11, 14));
                    Gore.NewGorePerfect(npc.GetSource_FromThis(), npc.position, new Vector2(0.5f, -0.7f), Main.rand.Next(11, 14));
                    Gore.NewGorePerfect(npc.GetSource_FromThis(), npc.position, new Vector2(-0.5f, -0.7f), Main.rand.Next(11, 14));
                    SoundEngine.PlaySound(SoundID.NPCDeath6, npc.Center);
                    /*
                    var itemIndex = Item.NewItem(npc.GetSource_FromThis(), new Vector2(npc.Right.X - 6, npc.Right.Y - 12), Vector2.Zero, NPCMaskDrops.maskNPCs[npc.type].Type);
                    Main.item[itemIndex].velocity = Vector2.Zero;
                    Main.item[itemIndex].shimmered = true;
                    Gore.NewGorePerfect(npc.GetSource_FromThis(), npc.position, new Vector2(0.5f, 0.7f), Main.rand.Next(11, 14));
                    Gore.NewGorePerfect(npc.GetSource_FromThis(), npc.position, new Vector2(-0.5f, 0.7f), Main.rand.Next(11, 14));
                    Gore.NewGorePerfect(npc.GetSource_FromThis(), npc.position, new Vector2(0.5f, -0.7f), Main.rand.Next(11, 14));
                    Gore.NewGorePerfect(npc.GetSource_FromThis(), npc.position, new Vector2(-0.5f, -0.7f), Main.rand.Next(11, 14));
                    SoundEngine.PlaySound(SoundID.NPCDeath6, npc.Center);
                    npc.active = false;
                    npc.type = NPCID.Bunny;
                    */
                }
            }
            else
            {
                var npcBytes = new List<byte>();
                foreach (int npc in npcsToMask)
                {
                    npcBytes.Add((byte)npc);
                }
                MajorasMaskTribute.NetData.DisintegrateNPC(npcBytes);
            }
            animationTimer = 0;
        }
        if (animationTimer > 0)
        {
            animationTimer--;
        }
    }

    public const int SongOfHealingDistance = 1600;

    public override IEnumerable<Item> AddStartingItems(bool mediumCoreDeath)
    {
        var ocarina = new Item();
        ocarina.SetDefaults(ModContent.ItemType<OcarinaOfTime>());
        yield return ocarina;
        var item = new Item();
        if (ModContent.GetInstance<ServerConfig>().WandOfSparkingMode != WandOfSparkingMode.Off)
        {
            item.SetDefaults(ItemID.GoldWatch);
            yield return item;
        }
    }

    public static void ResetEverything()
    {
        if (!FileUtilities.Exists(Main.ActiveWorldFileData.Path + ".dayone", Main.ActiveWorldFileData.IsCloudSave))
        {
            return;
        }
        Main.CheckForMoonEventsScoreDisplay();
        foreach (NPC npc in Main.ActiveNPCs)
        {
            npc.Transform(NPCID.Worm);
            npc.SpawnedFromStatue = true;
            npc.position = Vector2.Zero;
            npc.GetGlobalNPC<HomunculusNPC>().isHomunculus = false;
            npc.active = false;
            if (Main.dedServ)
            {
                NetMessage.SendData(MessageID.SyncNPC, number: npc.whoAmI);
            }
        }
        if (Main.netMode == NetmodeID.SinglePlayer)
        {
            ApocalypseSystem.dayOfText?.DisplayDayOf(true, 0, 72);
            ThreadPool.QueueUserWorkItem(ApocalypseSystem.ResetWorldInner);
        }
        else if (Main.dedServ)
        {
            ApocalypseSystem.ResetWorldInner(true);
        }
        foreach (Player player in Main.ActivePlayers)
        {
            var spawnPos = new Vector2(Main.spawnTileX * 16, Main.spawnTileY * 16 - player.height);
            player.Teleport(spawnPos, 6);
            if (Main.netMode == NetmodeID.Server)
            {
                RemoteClient.CheckSection(player.whoAmI, spawnPos);
                NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, player.whoAmI, spawnPos.X, spawnPos.Y, 6);
            }
            player.velocity = Vector2.Zero;
            if (ModContent.GetInstance<ServerConfig>().WandOfSparkingMode != WandOfSparkingMode.Off)
            {
                player.GetModPlayer<WandOfSparkingModePlayer>().ResetInventory();
                player.GetModPlayer<WandOfSparkingModePlayer>().RegisterBossDeathsByMask();
            }
        }
        //Main.time = 0;
        //Main.dayTime = true;
    }

    public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
    {
        animationTimer = 0;
        songPlaying = SongPlaying.None;
    }

    public override void CopyClientState(ModPlayer targetCopy)
    {
        OcarinaOfTimePlayer clone = (OcarinaOfTimePlayer)targetCopy;
        clone.animationTimer = animationTimer;
    }

    public override void SendClientChanges(ModPlayer clientPlayer)
    {
        OcarinaOfTimePlayer clone = (OcarinaOfTimePlayer)clientPlayer;

        if (animationTimer != clone.animationTimer || songPlaying != clone.songPlaying)
        {
            SyncPlayer(-1, Main.myPlayer, false);
        }
    }

    public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
    {
        ModPacket packet = Mod.GetPacket();
        packet.Write((byte)MajorasMaskTribute.MessageType.SyncAnimationTimer);
        packet.Write((byte)Player.whoAmI);
        packet.Write((short)animationTimer);
        packet.Write((byte)songPlaying);
        packet.Send(toWho, fromWho);
    }

    public void RecievePlayerSync(BinaryReader reader)
    {
        animationTimer = reader.ReadInt16();
        songPlaying = (SongPlaying)reader.ReadByte();
    }
}
