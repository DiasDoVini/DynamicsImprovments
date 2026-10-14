using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// Drops the Apocalypse's spears one after another onto the spot it was called at, rather than
	/// all in the same instant. ai[0] = which projectile to drop.
	/// </summary>
	public class SpearRain : ModProjectile
	{
		private const int Interval = 4;
		private const float Spread = 300f;
		private const float Height = 900f;
		private const float Speed = 26f;

		private int SpearType => (int)Projectile.ai[0];

		private int Spears => Projectile.ai[1] <= 0f ? 10 : (int)Projectile.ai[1];

		private int Age => Spears * Interval + 4 - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.DayBreak}";

		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = false;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 4;
		}

		public override void OnSpawn(Terraria.DataStructures.IEntitySource source)
		{
			Projectile.timeLeft = Spears * Interval + 4;
		}

		public override bool? CanDamage() => false;

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;

			if (Age % Interval != 0 || Age / Interval >= Spears || SpearType <= ProjectileID.None)
			{
				return;
			}

			SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.3f, Volume = 0.35f }, Projectile.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Vector2 from = Projectile.Center + new Vector2(Main.rand.NextFloat(-Spread, Spread), -Height - Main.rand.NextFloat(180f));
			Vector2 velocity = (Projectile.Center - from).SafeNormalize(Vector2.UnitY) * Speed;

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, velocity, SpearType,
				Projectile.damage, Projectile.knockBack, Projectile.owner);
		}
	}
}
