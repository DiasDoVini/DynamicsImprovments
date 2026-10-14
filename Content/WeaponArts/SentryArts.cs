using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>
	/// Generic art for every sentry staff: three of the thing at once, over the usual limit, hitting
	/// half again as hard but only standing for half a minute.
	/// </summary>
	public class Battery : WeaponArt
	{
		private const int Copies = 3;
		private const float DamageMultiplier = 1.5f;
		private const float Spacing = 80f;

		/// <summary>A staff that plants something and leaves it standing there.</summary>
		internal static bool IsSentryStaff(Item item)
		{
			return item.sentry && item.damage > 0 && item.shoot > ProjectileID.None;
		}

		public override bool AppliesTo(Item item) => IsSentryStaff(item);

		public override bool CanActivate(Player player, Item item) => item.mana <= 0 || player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 480;

		public override void Activate(Player player, Item item)
		{
			if (item.mana > 0)
			{
				player.CheckMana(item, pay: true);
			}

			for (int i = 0; i < Copies; i++)
			{
				Vector2 spot = Main.MouseWorld + new Vector2((i - (Copies - 1) / 2f) * Spacing, 0f);

				SentryArts.Plant(player, item, spot, DamageMultiplier);
			}

			SoundEngine.PlaySound(SoundID.Item44, player.Center);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(SentryArts.AimOf(player), 16);
		}
	}

	/// <summary>
	/// Explosive Trap: five of them laid in a line, and the moment one goes off the whole line does.
	/// </summary>
	public class TrapChain : WeaponArt
	{
		private const int Traps = 5;
		private const float Spacing = 60f;
		private const float DamageMultiplier = 1.3f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item)
		{
			return item.type == ItemID.DD2ExplosiveTrapT1Popper
				|| item.type == ItemID.DD2ExplosiveTrapT2Popper
				|| item.type == ItemID.DD2ExplosiveTrapT3Popper;
		}

		public override bool CanActivate(Player player, Item item) => item.mana <= 0 || player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 480;

		public override void Activate(Player player, Item item)
		{
			if (item.mana > 0)
			{
				player.CheckMana(item, pay: true);
			}

			// One number shared by the whole line, so they know each other when one goes off.
			int group = Main.rand.Next(1, 100000);

			for (int i = 0; i < Traps; i++)
			{
				Vector2 spot = Main.MouseWorld + new Vector2((i - (Traps - 1) / 2f) * Spacing, 0f);
				int index = SentryArts.Plant(player, item, spot, DamageMultiplier);

				ArtEmpowerment.Empower(index, 1.2f, chainGroup: group);
			}

			SoundEngine.PlaySound(SoundID.Item44, player.Center);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(SentryArts.AimOf(player), 16);
		}
	}

	/// <summary>Lightning Aura: one ring, far wider than it has any right to be, and it electrifies.</summary>
	public class Storm : WeaponArt
	{
		private const float DamageMultiplier = 2f;
		private const float Size = 2.5f;
		private const int ShockTime = 300;

		public override int Priority => 1;

		public override bool AppliesTo(Item item)
		{
			return item.type == ItemID.DD2LightningAuraT1Popper
				|| item.type == ItemID.DD2LightningAuraT2Popper
				|| item.type == ItemID.DD2LightningAuraT3Popper;
		}

		public override bool CanActivate(Player player, Item item) => item.mana <= 0 || player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 480;

		public override void Activate(Player player, Item item)
		{
			if (item.mana > 0)
			{
				player.CheckMana(item, pay: true);
			}

			int index = SentryArts.Plant(player, item, Main.MouseWorld, DamageMultiplier);

			ArtEmpowerment.Empower(index, Size, buffOnHit: BuffID.Electrified, buffOnHitTime: ShockTime);

			SoundEngine.PlaySound(SoundID.Item122, player.Center);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(SentryArts.AimOf(player), 16);
		}
	}

	/// <summary>Ballista: three of them planted together, and a volley loosed the moment they land.</summary>
	public class BallistaVolley : WeaponArt
	{
		private const int Ballistas = 3;
		private const float Spacing = 70f;
		private const float DamageMultiplier = 1.4f;
		private const float BoltSpeed = 16f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item)
		{
			return item.type == ItemID.DD2BallistraTowerT1Popper
				|| item.type == ItemID.DD2BallistraTowerT2Popper
				|| item.type == ItemID.DD2BallistraTowerT3Popper;
		}

		public override bool CanActivate(Player player, Item item) => item.mana <= 0 || player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 480;

		public override void Activate(Player player, Item item)
		{
			if (item.mana > 0)
			{
				player.CheckMana(item, pay: true);
			}

			int damage = (int)(player.GetWeaponDamage(item) * DamageMultiplier);

			for (int i = 0; i < Ballistas; i++)
			{
				Vector2 spot = Main.MouseWorld + new Vector2((i - (Ballistas - 1) / 2f) * Spacing, 0f);

				SentryArts.Plant(player, item, spot, DamageMultiplier);

				// They do not wait for a target: the first bolt is already in the air.
				Vector2 velocity = (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX) * BoltSpeed;

				int index = Projectile.NewProjectile(player.GetSource_ItemUse(item), spot - velocity * 6f, velocity,
					ProjectileID.DD2BallistraProj, damage, player.GetWeaponKnockback(item), player.whoAmI);

				ArtEmpowerment.Empower(index, 1.3f, extraPierce: 3);
			}

			SoundEngine.PlaySound(SoundID.Item44, player.Center);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(SentryArts.AimOf(player), 16);
		}
	}

	/// <summary>Flameburst: for a few seconds the towers stop waiting between shots.</summary>
	public class Barrage : WeaponArt
	{
		private const float DamageMultiplier = 1.2f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item)
		{
			return item.type == ItemID.DD2FlameburstTowerT1Popper
				|| item.type == ItemID.DD2FlameburstTowerT2Popper
				|| item.type == ItemID.DD2FlameburstTowerT3Popper;
		}

		public override int GetCooldown(Player player, Item item) => 480;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<FlameBarrage>(player, item, DamageMultiplier, 1f);
		}
	}

	/// <summary>Queen Spider Staff: the nest planted, and the brood let out with it.</summary>
	public class Brood : WeaponArt
	{
		private const int Spiderlings = 8;
		private const float DamageMultiplier = 1.4f;
		private const float Spread = 0.5f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.QueenSpiderStaff;

		public override bool CanActivate(Player player, Item item) => item.mana <= 0 || player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			if (item.mana > 0)
			{
				player.CheckMana(item, pay: true);
			}

			SentryArts.Plant(player, item, Main.MouseWorld, DamageMultiplier);

			Vector2 direction = SentryArts.AimOf(player);
			int damage = (int)(player.GetWeaponDamage(item) * DamageMultiplier);

			for (int i = 0; i < Spiderlings; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(Spread) * Main.rand.NextFloat(6f, 11f);

				Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, velocity,
					ProjectileID.SpiderEgg, damage, player.GetWeaponKnockback(item), player.whoAmI);
			}

			SoundEngine.PlaySound(SoundID.Item44, player.Center);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 16);
		}
	}

	/// <summary>Staff of the Frost Hydra: three heads on the same spot, which is three of everything.</summary>
	public class ThreeHeads : WeaponArt
	{
		private const int Heads = 3;
		private const float DamageMultiplier = 1.5f;
		private const float Spacing = 18f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.StaffoftheFrostHydra;

		public override bool CanActivate(Player player, Item item) => item.mana <= 0 || player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 540;

		public override void Activate(Player player, Item item)
		{
			if (item.mana > 0)
			{
				player.CheckMana(item, pay: true);
			}

			for (int i = 0; i < Heads; i++)
			{
				Vector2 spot = Main.MouseWorld + new Vector2((i - (Heads - 1) / 2f) * Spacing, 0f);

				SentryArts.Plant(player, item, spot, DamageMultiplier);
			}

			SoundEngine.PlaySound(SoundID.Item120, player.Center);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(SentryArts.AimOf(player), 16);
		}
	}

	/// <summary>Rainbow Crystal Staff: the crystal planted, and the spectrum let go across the ground.</summary>
	public class CrystalPrism : WeaponArt
	{
		private const int Bursts = 6;
		private const float Step = 90f;
		private const float DamageMultiplier = 1.4f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.RainbowCrystalStaff;

		public override bool CanActivate(Player player, Item item) => item.mana <= 0 || player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 540;

		public override void Activate(Player player, Item item)
		{
			if (item.mana > 0)
			{
				player.CheckMana(item, pay: true);
			}

			SentryArts.Plant(player, item, Main.MouseWorld, DamageMultiplier);

			Vector2 direction = SentryArts.AimOf(player);
			int damage = (int)(player.GetWeaponDamage(item) * DamageMultiplier);

			// The burst walks away from the crystal, sweeping whatever stands in that direction.
			for (int i = 0; i < Bursts; i++)
			{
				Vector2 spot = Main.MouseWorld + direction * (i * Step);

				Projectile.NewProjectile(player.GetSource_ItemUse(item), spot, Vector2.Zero,
					ProjectileID.RainbowCrystalExplosion, damage, player.GetWeaponKnockback(item), player.whoAmI);
			}

			SoundEngine.PlaySound(SoundID.Item122, player.Center);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 16);
		}
	}

	/// <summary>Lunar Portal Staff: a second portal, so both ends of the sky answer at once.</summary>
	public class TwinPortals : WeaponArt
	{
		private const int Portals = 2;
		private const float Spacing = 160f;
		private const float DamageMultiplier = 1.4f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.MoonlordTurretStaff;

		public override bool CanActivate(Player player, Item item) => item.mana <= 0 || player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 540;

		public override void Activate(Player player, Item item)
		{
			if (item.mana > 0)
			{
				player.CheckMana(item, pay: true);
			}

			for (int i = 0; i < Portals; i++)
			{
				Vector2 spot = Main.MouseWorld + new Vector2((i - (Portals - 1) / 2f) * Spacing, 0f);

				SentryArts.Plant(player, item, spot, DamageMultiplier);
			}

			SoundEngine.PlaySound(SoundID.Item122, player.Center);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(SentryArts.AimOf(player), 16);
		}
	}

	/// <summary>Houndius Shootius: two of them, twice the size, watching twice as hard.</summary>
	public class WatchfulEye : WeaponArt
	{
		private const int Eyes = 2;
		private const float Spacing = 120f;
		private const float DamageMultiplier = 2f;
		private const float Size = 1.8f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.HoundiusShootius;

		public override bool CanActivate(Player player, Item item) => item.mana <= 0 || player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 480;

		public override void Activate(Player player, Item item)
		{
			if (item.mana > 0)
			{
				player.CheckMana(item, pay: true);
			}

			for (int i = 0; i < Eyes; i++)
			{
				Vector2 spot = Main.MouseWorld + new Vector2((i - (Eyes - 1) / 2f) * Spacing, 0f);
				int index = SentryArts.Plant(player, item, spot, DamageMultiplier);

				ArtEmpowerment.Empower(index, Size);
			}

			SoundEngine.PlaySound(SoundID.Item44, player.Center);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(SentryArts.AimOf(player), 16);
		}
	}

	/// <summary>Shared by the sentry arts, which all plant the same kind of thing.</summary>
	internal static class SentryArts
	{
		/// <summary>How long a sentry the art planted stands: a fraction of a real one.</summary>
		private const int Lifetime = 30 * 60;

		private const int GroundSearch = 14;

		/// <summary>Plants the staff's own sentry at a spot, standing on whatever floor is under it.</summary>
		internal static int Plant(Player player, Item item, Vector2 spot, float damageMultiplier)
		{
			int index = Projectile.NewProjectile(player.GetSource_ItemUse(item), OnGround(spot), Vector2.Zero,
				item.shoot, (int)(player.GetWeaponDamage(item) * damageMultiplier),
				player.GetWeaponKnockback(item), player.whoAmI);

			if (index < Main.maxProjectiles)
			{
				// The extras are borrowed, not kept: they go before the ones placed by hand.
				Main.projectile[index].timeLeft = Lifetime;
				Main.projectile[index].netUpdate = true;
			}

			return index;
		}

		/// <summary>The floor under a spot, so a sentry does not hang in the air.</summary>
		private static Vector2 OnGround(Vector2 spot)
		{
			Point tile = spot.ToTileCoordinates();

			for (int step = 0; step < GroundSearch; step++)
			{
				int y = tile.Y + step;

				if (WorldGen.InWorld(tile.X, y, 5) && WorldGen.SolidTile(tile.X, y))
				{
					return new Vector2(spot.X, y * 16f - 16f);
				}
			}

			return spot;
		}

		internal static Vector2 AimOf(Player player)
		{
			return (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction);
		}
	}
}
