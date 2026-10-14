using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// A pillar of the Terra Blade's green light: it shoots up out of the ground, then swells
	/// sideways before fading. ai[0] = how tall it grows.
	/// </summary>
	public class TerraGroundBeam : ModProjectile
	{
		private const int RiseTime = 6;
		private const int Lifetime = 50;
		private const int DamageTicks = 22;
		private const float Width = 54f;

		// The sword's own colours: a pale green core inside a deeper leaf green.
		private static readonly Color Outer = new(90, 230, 130);
		private static readonly Color Core = new(225, 255, 230);

		private float Height => Projectile.ai[0] <= 0f ? 600f : Projectile.ai[0];

		private int Age => Lifetime - Projectile.timeLeft;

		/// <summary>Shoots up almost instantly, easing into its full height.</summary>
		private float Rise
		{
			get
			{
				float t = MathHelper.Clamp(Age / (float)RiseTime, 0f, 1f);
				return 1f - (1f - t) * (1f - t) * (1f - t);
			}
		}

		/// <summary>Once it is up, the pillar swells outward as it burns out.</summary>
		private float Spread => 1f + 1.6f * MathHelper.Clamp((Age - RiseTime) / (float)(Lifetime - RiseTime), 0f, 1f);

		public override string Texture => $"Terraria/Images/Item_{ItemID.TerraBlade}";

		public override void SetDefaults()
		{
			Projectile.width = (int)Width;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 14;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Utils.GetLerpValue(0f, 3f, Age, true) * Utils.GetLerpValue(0f, 20f, Projectile.timeLeft, true);

			// Lights the whole column, not just its foot.
			for (float along = 0f; along < Height * Rise; along += 90f)
			{
				Lighting.AddLight(Projectile.Bottom - Vector2.UnitY * along, Outer.ToVector3() * 0.5f * Projectile.Opacity);
			}

			if (Age == 1)
			{
				SoundEngine.PlaySound(SoundID.Item60 with { Pitch = 0.2f, Volume = 0.5f }, Projectile.Center);
			}

			if (Main.dedServ)
			{
				return;
			}

			// Sparks racing up the pillar, and leaves kicked off its foot when it bursts out.
			for (int i = 0; i < 3; i++)
			{
				Vector2 position = Projectile.Bottom - Vector2.UnitY * Main.rand.NextFloat(Height * Rise)
					+ Vector2.UnitX * Main.rand.NextFloat(-Width, Width) * 0.5f * Spread;
				Dust spark = Dust.NewDustPerfect(position, DustID.TerraBlade, Vector2.UnitY * Main.rand.NextFloat(-9f, -3f), 0, default, 1.3f);
				spark.noGravity = true;
			}

			if (Age <= RiseTime)
			{
				for (int i = 0; i < 4; i++)
				{
					Dust blade = Dust.NewDustPerfect(Projectile.Bottom, DustID.GrassBlades,
						new Vector2(Main.rand.NextFloat(-4f, 4f), Main.rand.NextFloat(-7f, -2f)), 0, default, 1.4f);
					blade.noGravity = true;
				}
			}
		}

		public override bool? CanDamage() => Age <= DamageTicks ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			Vector2 bottom = Projectile.Bottom;
			float _ = 0f;

			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				bottom, bottom - Vector2.UnitY * Height * Rise, Width * Spread, ref _);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			float opacity = Projectile.Opacity;
			float height = Height * Rise;
			float width = Width * Spread;
			Vector2 bottom = Projectile.Bottom;

			// Three stacked columns: a wide halo, the body, and a bright core up the middle.
			ArtTextures.DrawBlade(bottom, -MathHelper.PiOver2, height, width * 2.2f, Outer * (0.3f * opacity));
			ArtTextures.DrawBlade(bottom, -MathHelper.PiOver2, height, width, Outer * (0.6f * opacity));
			ArtTextures.DrawBlade(bottom, -MathHelper.PiOver2, height, width * 0.35f, Core * opacity);

			ArtTextures.DrawGlow(bottom, Outer * (0.7f * opacity), width * 3f);
			ArtTextures.DrawRing(bottom, Core * (0.5f * opacity), width * (1.5f + Spread));

			return false;
		}
	}
}
