using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Generic art for every spear: hurls a copy of the held spear. The item stays in the inventory.</summary>
	public class ThrowSpear : WeaponArt
	{
		private const float DamageMultiplier = 1.5f;
		private const float KnockbackMultiplier = 1.25f;

		public override bool AppliesTo(Item item)
		{
			return (item.type < ItemID.Sets.Spears.Length && ItemID.Sets.Spears[item.type]) || IsSpearProjectile(item.shoot);
		}

		// Catches modded spears that reuse the vanilla spear AI but were not added to the set.
		private static bool IsSpearProjectile(int type)
		{
			return type > ProjectileID.None
				&& ContentSamples.ProjectilesByType.TryGetValue(type, out Projectile sample)
				&& sample.aiStyle == ProjAIStyleID.Spear;
		}

		/// <summary>The spear projectile to hurl; exclusive spear arts swap in a themed one.</summary>
		protected virtual int ProjectileType => ModContent.ProjectileType<ThrownSpear>();

		public override int GetCooldown(Player player, Item item) => 75;

		public override bool CanActivate(Player player, Item item)
		{
			// One spear in the air at a time.
			return player.ownedProjectileCounts[ProjectileType] == 0;
		}

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			float speed = 12f + item.shootSpeed * 1.5f;
			int damage = (int)(player.GetWeaponDamage(item) * DamageMultiplier);
			float knockback = player.GetWeaponKnockback(item) * KnockbackMultiplier;

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, direction * speed,
				ProjectileType, damage, knockback, player.whoAmI, item.type);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 12);
			SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.3f }, player.Center);
			OnThrow(player, direction);
		}

		protected virtual void OnThrow(Player player, Vector2 direction)
		{
		}
	}
}
