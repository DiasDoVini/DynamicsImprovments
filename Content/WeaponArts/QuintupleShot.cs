using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Generic art for every bow (and repeater): five shots in quick succession.</summary>
	public class QuintupleShot : WeaponArt
	{
		public override bool AppliesTo(Item item)
		{
			return item.useAmmo == AmmoID.Arrow
				&& item.useStyle == ItemUseStyleID.Shoot
				&& item.damage > 0
				&& item.CountsAsClass(DamageClass.Ranged)
				&& !item.channel && !item.noUseGraphic;
		}

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 120;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<QuintupleShotProjectile>(player, item, 1f, 1f);
		}
	}
}
