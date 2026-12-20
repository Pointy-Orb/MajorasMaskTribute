using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.Localization;

namespace MajorasMaskTribute.Common;

public class FinalHoursDialogue : GlobalNPC
{
    public override void GetChat(NPC npc, ref string chat)
    {
        if (!Main.rand.NextBool(8))
        {
            return;
        }
    }
}
