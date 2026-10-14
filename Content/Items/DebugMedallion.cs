using DynamicsImprovments.Common.WeaponArts;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Items
{
	/// <summary>Debug accessory: while equipped, Arts of War have no cooldown.</summary>
	public class DebugMedallion : ModItem
	{
		public override string Texture => $"Terraria/Images/Item_{ItemID.DefenderMedal}";

		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Expert;
			Item.value = 0;
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<WeaponArtPlayer>().NoCooldown = true;
		}

		// Trivially craftable: it is a testing tool, not a reward.
		public override void AddRecipes()
		{
			CreateRecipe().AddIngredient(ItemID.DirtBlock).Register();
		}
	}
}
