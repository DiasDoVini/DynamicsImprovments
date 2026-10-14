using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The generic Charged Shot for weapons that feed on something other than bullets, arrows or
	/// rockets. Whatever the weapon would normally fire leaves the barrel instead: bigger, heavier
	/// and faster, so it works the same for a star, a dart, a nail or a pumpkin.
	/// </summary>
	public class SpecialChargedShot : ChargedShotProjectile
	{
		private const float MinDamage = 1.4f;
		private const float MaxDamage = 3f;
		private const float MinScale = 1.3f;
		private const float MaxScale = 2.2f;

		protected override void Fire()
		{
			if (!TakeAmmo(out int type, out float speed, out int damage, out float knockback, out int ammo))
			{
				Projectile.Kill();
				return;
			}

			Vector2 velocity = AimAngle.ToRotationVector2() * speed * MathHelper.Lerp(1f, 1.3f, Charge);

			int index = Projectile.NewProjectile(Source(ammo), Muzzle, velocity, type,
				(int)(damage * MathHelper.Lerp(MinDamage, MaxDamage, Charge)), knockback * 1.5f, Projectile.owner);

			ArtEmpowerment.Empower(index, MathHelper.Lerp(MinScale, MaxScale, Charge), extraPierce: 1 + (int)(Charge * 3f));

			MuzzleBlast(DustID.Smoke, 14, 0.35f);
		}
	}

	/// <summary>
	/// The blowguns' Piercing Dart: one dart packed until it runs straight through everything in its
	/// path, and whatever the dart was tipped with sticks around far longer.
	/// </summary>
	public class PiercingDart : ChargedShotProjectile
	{
		private const float MinDamage = 1.5f;
		private const float MaxDamage = 3.5f;

		protected override Color ChargeColor => new(150, 245, 160);

		protected override int ChargeDustType => DustID.JungleSpore;

		protected override void Fire()
		{
			if (!TakeAmmo(out int type, out float speed, out int damage, out float knockback, out int ammo))
			{
				Projectile.Kill();
				return;
			}

			Vector2 velocity = AimAngle.ToRotationVector2() * speed * MathHelper.Lerp(1.2f, 1.8f, Charge);

			int index = Projectile.NewProjectile(Source(ammo), Muzzle, velocity, type,
				(int)(damage * MathHelper.Lerp(MinDamage, MaxDamage, Charge)), knockback, Projectile.owner);

			// A line of enemies is one target as far as this dart is concerned.
			ArtEmpowerment.Empower(index, MathHelper.Lerp(1.4f, 2.4f, Charge),
				debuffMultiplier: MathHelper.Lerp(1.5f, 3f, Charge), extraPierce: 4 + (int)(Charge * 8f));

			MuzzleBlast(DustID.JungleSpore, 10, 0.2f);
		}
	}

	/// <summary>
	/// The Stake Launcher's Stake Through the Heart: a stake driven hard enough to finish anything
	/// that is already bleeding out.
	/// </summary>
	public class HeartStake : ChargedShotProjectile
	{
		private const float MinDamage = 1.5f;
		private const float MaxDamage = 3f;

		protected override Color ChargeColor => new(220, 70, 70);

		protected override int ChargeDustType => DustID.Blood;

		protected override void Fire()
		{
			if (!TakeAmmo(out int type, out float speed, out int damage, out float knockback, out int ammo))
			{
				Projectile.Kill();
				return;
			}

			Vector2 velocity = AimAngle.ToRotationVector2() * speed * MathHelper.Lerp(1.1f, 1.6f, Charge);

			int index = Projectile.NewProjectile(Source(ammo), Muzzle, velocity, type,
				(int)(damage * MathHelper.Lerp(MinDamage, MaxDamage, Charge)), knockback * 2f, Projectile.owner);

			ArtEmpowerment.Empower(index, MathHelper.Lerp(1.3f, 2.1f, Charge),
				executionBonus: MathHelper.Lerp(0.5f, 1.5f, Charge), extraPierce: 2 + (int)(Charge * 3f));

			MuzzleBlast(DustID.Blood, 14, 0.3f);
		}
	}

	/// <summary>The Stynger's Cluster Bomb: an arcing bolt that comes apart into a storm of shrapnel.</summary>
	public class ClusterBombShot : ChargedShotProjectile
	{
		private const int MinShrapnel = 12;
		private const int MaxShrapnel = 22;

		protected override Color ChargeColor => new(255, 170, 90);

		protected override void Fire()
		{
			if (!TakeAmmo(out int type, out float speed, out int damage, out float knockback, out int ammo))
			{
				Projectile.Kill();
				return;
			}

			Vector2 velocity = AimAngle.ToRotationVector2() * speed * 1.2f;
			int shrapnel = (int)MathHelper.Lerp(MinShrapnel, MaxShrapnel, Charge);

			Projectile.NewProjectile(Source(ammo), Muzzle, velocity, ModContent.ProjectileType<ClusterBolt>(),
				(int)(damage * MathHelper.Lerp(1.3f, 2.4f, Charge)), knockback, Projectile.owner, shrapnel, type);

			MuzzleBlast(DustID.Smoke, 18, 0.4f);
		}
	}

	/// <summary>
	/// The flamethrowers' Backdraft: pressure held in the tank and let go at once, as a wide gout of
	/// fire that leaves the ground ahead burning.
	/// </summary>
	public class BackdraftBurst : ChargedShotProjectile
	{
		private const int MinFlames = 16;
		private const int MaxFlames = 34;
		private const float Cone = 0.5f;
		private const float CarpetStep = 90f;

		protected override Color ChargeColor => new(255, 140, 50);

		protected override int FireTime => 22;

		protected override void Fire()
		{
			if (!TakeAmmo(out int type, out float speed, out int damage, out float knockback, out int ammo))
			{
				Projectile.Kill();
				return;
			}

			// A burst this size burns through the tank.
			SpendAmmo(4 + (int)(Charge * 8f));

			Vector2 direction = AimAngle.ToRotationVector2();
			int flames = (int)MathHelper.Lerp(MinFlames, MaxFlames, Charge);
			int flameDamage = (int)(damage * MathHelper.Lerp(1.5f, 2.5f, Charge));

			for (int i = 0; i < flames; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(Cone) * speed * Main.rand.NextFloat(0.7f, 1.6f);

				int index = Projectile.NewProjectile(Source(ammo), Muzzle, velocity, type, flameDamage, knockback, Projectile.owner);

				ArtEmpowerment.Empower(index, Main.rand.NextFloat(1.2f, 1.8f));
			}

			LayCarpet(direction, flameDamage);

			MuzzleBlast(DustID.Torch, 24, 0.5f);
		}

		/// <summary>Pools of fire left along the ground in front, where the gout washed over it.</summary>
		private void LayCarpet(Vector2 direction, int damage)
		{
			int pools = 2 + (int)(Charge * 3f);

			for (int i = 1; i <= pools; i++)
			{
				Vector2 ahead = Muzzle + direction * (i * CarpetStep);

				if (FindGround(ahead) is not Vector2 ground)
				{
					continue;
				}

				Projectile.NewProjectile(Projectile.GetSource_FromThis(), ground, Vector2.Zero,
					ModContent.ProjectileType<FlameCarpet>(), damage, 0f, Projectile.owner);
			}
		}

		/// <summary>The floor under a point, if there is one within a few tiles.</summary>
		private static Vector2? FindGround(Vector2 from, int maxTiles = 12)
		{
			Point tile = from.ToTileCoordinates();

			for (int step = 0; step < maxTiles; step++)
			{
				int y = tile.Y + step;

				if (WorldGen.InWorld(tile.X, y, 5) && WorldGen.SolidTile(tile.X, y))
				{
					return new Vector2(from.X, y * 16f);
				}
			}

			return null;
		}
	}
}
