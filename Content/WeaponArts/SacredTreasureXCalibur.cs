using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Terraria;
using Terraria.ID;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Excalibur: hold to gather light, release for a sweeping blade of light.</summary>
	public class SacredTreasureXCalibur : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Excalibur;

		public override int GetCooldown(Player player, Item item) => 150;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<ExcaliburSlash>(player, item, 1f, 2f);
		}
	}
}
