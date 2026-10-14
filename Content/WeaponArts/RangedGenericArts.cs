using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Generic art for rapid-fire guns: a long burst that spends no ammo.</summary>
	public class SuppressingFire : WeaponArt
	{
		// Anything that fires this fast counts as a machine gun.
		private const int MaxUseTime = 12;

		/// <summary>Slower guns that earn the burst anyway, by name rather than by fire rate.</summary>
		private static readonly int[] Invited =
		{
			ItemID.FlintlockPistol,
			ItemID.Musket,
			ItemID.Handgun,
			ItemID.PhoenixBlaster,
			ItemID.Shotgun,
			ItemID.TacticalShotgun,
			ItemID.TheUndertaker,
			ItemID.Boomstick,
			ItemID.SniperRifle,
			ItemID.RedRyder,
			ItemID.PewMaticHorn,
		};

		public override bool AppliesTo(Item item)
		{
			return item.useAmmo == AmmoID.Bullet
				&& item.useStyle == ItemUseStyleID.Shoot
				&& (item.useTime <= MaxUseTime || System.Array.IndexOf(Invited, item.type) >= 0)
				&& item.damage > 0
				&& item.CountsAsClass(DamageClass.Ranged)
				&& !item.channel && !item.noUseGraphic;
		}

		public override bool CanActivate(Player player, Item item) => player.HasAmmo(item);

		public override int GetCooldown(Player player, Item item) => 480;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<SuppressingFireProjectile>(player, item, 1f, 1f);
		}
	}

	/// <summary>Generic art for rocket launchers: blow yourself in the opposite direction.</summary>
	public class RocketJump : WeaponArt
	{
		private const float LaunchSpeed = 18f;
		private const float DamageMultiplier = 1.5f;
		private const float BlastRadius = 120f;

		public override bool AppliesTo(Item item)
		{
			return item.useAmmo == AmmoID.Rocket && item.damage > 0 && item.CountsAsClass(DamageClass.Ranged);
		}

		public override int GetCooldown(Player player, Item item) => 180;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);

			// The blast goes where the cursor points, and the player flies the other way. Only one launch
			// per press, so extra copies just add their blast.
			if (!IsPhantomActivation)
			{
				player.velocity = -direction * LaunchSpeed;
				player.fallStart = (int)(player.position.Y / 16f);
				player.ChangeDir(direction.X >= 0f ? 1 : -1);
			}

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.Center + direction * 24f, Vector2.Zero,
				ModContent.ProjectileType<LightBurst>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item) * 2f, player.whoAmI, BlastRadius, 1f);

			SoundEngine.PlaySound(SoundID.Item62 with { Pitch = -0.2f }, player.Center);
		}
	}
}
