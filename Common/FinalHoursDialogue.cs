using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.Localization;

namespace MajorasMaskTribute.Common;

public class FinalHoursDialogue : GlobalNPC
{
    public override void GetChat(NPC npc, ref string chat)
    {
        if (!ApocalypseSystem.cycleActive)
        {
            return;
        }
        string npcName = NPCID.Search.GetName(npc.type);
        if (!Main.rand.NextBool(4))
        {
            return;
        }
        if (ApocalypseSystem.FinalHours)
        {
            if (npc.type == NPCID.Demolitionist)
            {
                DemolitionistChat(npc, ref chat);
                return;
            }
            FinalHoursChat(npcName, ref chat);
            return;
        }
        if (ApocalypseSystem.apocalypseDay >= 2)
        {
            FinalDayChat(npcName, ref chat);
            return;
        }
        if (!Main.rand.NextBool(2))
        {
            return;
        }
        PreFinalHoursChat(npcName, ref chat);
    }

    private void FinalHoursChat(string npcName, ref string chat)
    {
        if (!TryGetChat(npcName, "FinalHours", out var message))
        {
            return;
        }
        if (npcName == "Dryad")
        {
            message = message.WithFormatArgs(Main.worldName);
        }
        if (npcName == "ArmsDealer")
        {
            if (NPC.AnyNPCs(NPCID.Demolitionist))
            {
                message = message.WithFormatArgs(NPC.GetFirstNPCNameOrNull(NPCID.Demolitionist));
            }
            else
            {
                return;
            }
        }
        if (npcName == "Mechanic")
        {
            if (NPC.AnyNPCs(NPCID.GoblinTinkerer))
            {
                message = message.WithFormatArgs(NPC.GetFirstNPCNameOrNull(NPCID.GoblinTinkerer));
            }
            else
            {
                return;
            }
        }
        chat = message.Value;
    }

    private void FinalDayChat(string npcName, ref string chat)
    {
        if (!TryGetChat(npcName, "FinalDay", out var message))
        {
            PreFinalHoursChat(npcName, ref chat);
            return;
        }
        chat = message.Value;
    }

    private void PreFinalHoursChat(string npcName, ref string chat)
    {
        if (TryGetChat(npcName, "PreFinalHours", out var message))
        {
            chat = message.Value;
        }
    }

    private void DemolitionistChat(NPC npc, ref string chat)
    {
        if (npc.position.ToTileCoordinates().Y > Main.worldSurface)
        {
            chat = Language.GetTextValue("Mods.MajorasMaskTribute.NPCChats.Demolitionist.FinalHoursHappy");
        }
        else
        {
            chat = Language.GetTextValue("Mods.MajorasMaskTribute.NPCChats.Demolitionist.FinalHoursUnhappy");
        }
    }

    private bool TryGetChat(string npcName, string key, out LocalizedText chat)
    {
        string fullKey = $"Mods.MajorasMaskTribute.NPCChats.{npcName}.{key}";
        chat = Language.GetText(fullKey);
        return Language.Exists(fullKey);
    }
}
