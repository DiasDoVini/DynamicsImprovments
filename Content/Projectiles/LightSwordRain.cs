using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>The five seconds of falling light swords that close the Zenith's art.</summary>
	public class LightSwordRain : ModProjectile
	{
		private const int Lifetime = 300; // 5 seconds
		private const int Interval = 6;
		private const float Spread = 700f;
		private const float DropHeight = 800f;
		private const float Speed = 22f;
		private const float SwordDamageMultiplier = 0.6f;

		private Player Owner => Main.player[Projectile.owner];

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.Zenith}";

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
			Projectile.Center = Owner.Center;

			if (Age % Interval != 0 || Projectile.owner != Main.myPlayer)
			{
				return;
			}

			// They fall all around the player, leaning slightly inward.
			Vector2 target = Owner.Center + new Vector2(Main.rand.NextFloat(-Spread, Spread), Main.rand.NextFloat(-120f, 220f));
			Vector2 from = target - new Vector2(Main.rand.NextFloat(-200f, 200f), DropHeight);
			Vector2 velocity = (target - from).SafeNormalize(Vector2.UnitY) * Speed;

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, velocity,
				ModContent.ProjectileType<LightSword>(), (int)(Projectile.damage * SwordDamageMultiplier),
				Projectile.knockBack, Projectile.owner, Main.rand.NextFloat());
		}
	}

	/// <summary>One falling sword of light, which bursts where it lands. ai[0] = item type.</summary>
	public class LightSword : ModProjectile
	{
		private const float BurstRadius = 190f;
		private const float BurstDamageMultiplier = 0.7f;

		private static readonly Color Light = new(235, 245, 255);

		/// <summary>Each falling blade takes its own colour, the way the Empress' own do.</summary>
		private Color Tint => Main.hslToRgb(Projectile.ai[0] % 1f, 0.7f, 0.8f);

		public override string Texture => $"Terraria/Images/Item_{ItemID.Zenith}";

		public override void SetDefaults()
		{
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 1;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 240;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation();
			Lighting.AddLight(Projectile.Center, Light.ToVector3() * 0.5f);

			if (!Main.dedServ && Main.rand.NextBool(2))
			{
				Dust spark = Dust.NewDustPerfect(Projectile.Center, DustID.SilverCoin, -Projectile.velocity * 0.1f, 120, default, 1.1f);
				spark.noGravity = true;
			}
		}

		public override void OnKill(int timeLeft)
		{
			SoundEngine.PlaySound(SoundID.Item10 with { Pitch = 0.4f, Volume = 0.5f }, Projectile.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
				ModContent.ProjectileType<LightBurst>(), (int)(Projectile.damage * BurstDamageMultiplier),
				Projectile.knockBack, Projectile.owner, BurstRadius);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// The Empress of Light's white blade, tinted, falling point first.
			WeaponSprite sprite = WeaponSprite.Projectile(ProjectileID.EmpressBlade, 0f);

			ArtTextures.DrawGlow(Projectile.Center, Tint * 0.6f, sprite.Length * 1.6f);
			sprite.DrawCentered(Projectile.Center, Projectile.rotation, false, Tint, 1.1f);

			return false;
		}
	}
}
