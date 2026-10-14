using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Generic art for every shortsword: three quick stabs, the last one stronger.</summary>
	public class TripleStab : WeaponArt
	{
		public override bool AppliesTo(Item item)
		{
			return item.useStyle == ItemUseStyleID.Rapier && item.damage > 0 && item.CountsAsClass(DamageClass.Melee);
		}

		public override int GetCooldown(Player player, Item item) => 60;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<TripleStabProjectile>(player, item, 1f, 1f);
		}
	}
}
