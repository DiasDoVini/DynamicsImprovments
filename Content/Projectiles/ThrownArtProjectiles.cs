using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Shuriken's Steel Storm: stars thrown faster than the hand should manage, for as long as
	/// the stack holds out.
	/// </summary>
	public class SteelStorm : ThrownRepeatProjectile
	{
		protected override int Throws => 20;

		protected override int Interval => 3;

		protected override float Spread => 0.14f;

		protected override float DamageMultiplier => 1.2f;

		protected override float SpeedMultiplier => 1.5f;

		protected override void OnThrow(int index)
		{
			ArtEmpowerment.Empower(index, 1.2f, extraPierce: 1);
		}
	}

	/// <summary>
	/// The Frost Daggerfish's Freezing School: a whole shoal thrown one after another, each cold
	/// enough to lock what it hits in place.
	/// </summary>
	public class FrostSchool : ThrownRepeatProjectile
	{
		private const int FreezeTime = 90;

		protected override int Throws => 14;

		protected override int Interval => 4;

		protected override float Spread => 0.1f;

		protected override float DamageMultiplier => 1.3f;

		protected override void OnThrow(int index)
		{
			ArtEmpowerment.Empower(index, 1.25f, extraPierce: 1, freezeTime: FreezeTime);
		}
	}

	/// <summary>
	/// The Molotov Cocktail's bottle, thrown by the Sea of Flames: it breaks where it lands and
	/// leaves the ground burning.
	/// </summary>
	public class FireBottle : ModProjectile
	{
		private const float Gravity = 0.3f;
		private const float MaxFall = 16f;
		private const float FireDamage = 0.6f;

		public override string Texture => $"Terraria/Images/Item_{ItemID.MolotovCocktail}";

		public override void SetDefaults()
		{
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = false;
			Projectile.timeLeft = 300;
		}

		public override void AI()
		{
			Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + Gravity, MaxFall);
			Projectile.rotation += 0.3f * (Projectile.velocity.X < 0f ? -1f : 1f);

			Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.1f);

			if (!Main.dedServ && Main.rand.NextBool(2))
			{
				Dust ember = Dust.NewDustPerfect(Projectile.Center, DustID.Torch, -Projectile.velocity * 0.1f, 100, default, 1.2f);
				ember.noGravity = true;
			}
		}

		public override void OnKill(int timeLeft)
		{
			SoundEngine.PlaySound(SoundID.Shatter, Projectile.Center);
			SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.6f }, Projectile.Center);

			if (Projectile.owner == Main.myPlayer)
			{
				// The bottle breaks and the fire stays where it broke.
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Bottom - new Vector2(0f, 24f), Vector2.Zero,
					ModContent.ProjectileType<FlameCarpet>(), (int)(Projectile.damage * FireDamage), 0f, Projectile.owner);

				for (int i = 0; i < 6; i++)
				{
					Vector2 velocity = new Vector2(Main.rand.NextFloat(-5f, 5f), Main.rand.NextFloat(-6f, -2f));

					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity,
						ProjectileID.MolotovFire, Projectile.damage, 0f, Projectile.owner);
				}
			}

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 24; i++)
			{
				Dust splash = Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.6f);
				splash.noGravity = true;
			}
		}
	}
}
