using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// Scarlet Rain: an invisible caller that keeps dropping vampire knives out of the sky over the
	/// area it was aimed at.
	/// </summary>
	public class KnifeRain : ModProjectile
	{
		private const int Lifetime = 90;
		private const int Interval = 3;
		private const float Spread = 520f;
		private const float DropHeight = 700f;
		private const float Speed = 15f;

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.VampireKnives}";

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

			if (Age % Interval != 0)
			{
				return;
			}

			SoundEngine.PlaySound(SoundID.Item17 with { Pitch = 0.4f, Volume = 0.35f }, Projectile.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			// Each knife falls from a random point of the sky above the target area, leaning inward.
			Vector2 from = Projectile.Center + new Vector2(Main.rand.NextFloat(-Spread, Spread), -DropHeight);
			Vector2 velocity = (Projectile.Center - from).SafeNormalize(Vector2.UnitY).RotatedByRandom(0.25f) * Speed;

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, velocity,
				ProjectileID.VampireKnife, Projectile.damage, Projectile.knockBack, Projectile.owner);
		}
	}
}
