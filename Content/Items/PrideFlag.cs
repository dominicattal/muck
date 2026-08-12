using Muck.Content.Tiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Muck.Content.Items
{
    public class PrideFlag : ModItem
    {
        public override void SetDefaults()
        {   
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.PrideFlagTile>(), 0);
            Item.width = 1;
            Item.height = 1;
            Item.value = Item.buyPrice(gold: 15);
        }

        public override void AddRecipes()
        {
        }
    }
}
