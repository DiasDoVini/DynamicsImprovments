using System;
using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Generic art for every longsword: a rising slash from the ground up, together with a jump.</summary>
	public class UppercutSlash : WeaponArt
	{
		private const float JumpSpeed = 11.5f;

		public override bool AppliesTo(Item item)
		{
			return item.useStyle == ItemUseStyleID.Swing
				&& item.damage > 0
				&& item.CountsAsClass(DamageClass.Melee)
				&& item.pick == 0 && item.axe == 0 && item.hammer == 0
				&& !item.noMelee && !item.noUseGraphic && !item.channel && !item.consumable;
		}

		public override int GetCooldown(Player player, Item item) => 90;

		public override void Activate(Player player, Item item)
		{
			// A clone jumps on its own; the player stays put.
			if (!player.mount.Active && !IsPhantomActivation)
			{
				player.velocity.Y = Math.Min(player.velocity.Y, -JumpSpeed);

				// Count the fall from the jump's starting height, so landing back doesn't hurt.
				player.fallStart = (int)(player.position.Y / 16f);
			}

			StartHeldArt<UppercutSlashProjectile>(player, item, 1.75f, 1.5f);
		}
	}
}
