using DynamicsImprovments.Common.WeaponArts;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Items
{
	/// <summary>The accessory that unlocks the Arts of War. Without it, the keybind does nothing.</summary>
	public class WarEmblem : ModItem
	{
		public override string Texture => $"Terraria/Images/Item_{ItemID.WarriorEmblem}";

		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 20);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<WeaponArtPlayer>().HasEmblem = true;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.Wood, 10)
				.AddIngredient(ItemID.StoneBlock, 10)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
