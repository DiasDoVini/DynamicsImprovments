using AstralFx.Systems;
using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>The umbrella's gale: a short whirlwind at the player's feet that throws them skyward.</summary>
	public class WindGust : ModProjectile
	{
		private const int Lifetime = 34;
		private const float Radius = 70f;

		private static readonly Color Gust = new(200, 225, 255);

		private Player Owner => Main.player[Projectile.owner];

		private int Age => Lifetime - Projectile.timeLeft;

		private float Progress => Age / (float)Lifetime;

		public override string Texture => $"Terraria/Images/Item_{ItemID.Umbrella}";

		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
		}

		public override bool? CanDamage() => false;

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;

			if (Age == 1)
			{
				SoundEngine.PlaySound(SoundID.Item45 with { Pitch = -0.2f }, Projectile.Center);
			}

			if (Main.dedServ)
			{
				return;
			}

			// A gentle swirl of air, not a screen-eating vortex.
			DistortionSystem.Add(Projectile.Center, Radius * (0.6f + Progress), 0.25f * (1f - Progress),
				DistortionKind.Swirl, Progress, Gust, 0.15f);

			for (int i = 0; i < 3; i++)
			{
				float angle = Main.rand.NextFloat(MathHelper.TwoPi);
				Vector2 position = Projectile.Center + angle.ToRotationVector2() * Radius * Main.rand.NextFloat(0.3f, 1f);
				Dust swirl = Dust.NewDustPerfect(position, DustID.Cloud, (angle + MathHelper.PiOver2).ToRotationVector2() * 4f - Vector2.UnitY * 3f, 120, default, 1.3f);
				swirl.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			float fade = 1f - Progress;

			ArtTextures.DrawGlow(Owner.Bottom, Gust * (0.35f * fade), Radius * 2.2f);
			ArtTextures.DrawRing(Owner.Bottom, Gust * (0.5f * fade), Radius * (1.2f + Progress * 1.6f));

			return false;
		}
	}
}
