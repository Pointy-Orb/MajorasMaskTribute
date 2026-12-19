using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using MajorasMaskTribute.Common;

namespace MajorasMaskTribute.Content.Items;

public class SaveScumSphere : ModItem
{
    public override void SetDefaults()
    {
        Item.useTime = 15;
        Item.useAnimation = 15;
        Item.width = 16;
        Item.height = 16;
        Item.useStyle = ItemUseStyleID.EatFood;
        Item.UseSound = SoundID.NPCDeath10;
    }

    public override bool? UseItem(Player player)
    {
        ApocalypseSystem.backupWhenReady = 15;
        return true;
    }
}
