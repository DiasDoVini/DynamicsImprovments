using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// One of the Zenith's brothers, running an orbit around the player like an electron around a
	/// nucleus, until it is let loose.
	/// ai[0] = item type, ai[1] = its place in the set, ai[2] = 1 once it has broken orbit.
	/// </summary>
	public class ZenithBlade : ModProjectile
	{
		/// <summary>Three orbits crossing over the player, each turned a third of the way round.</summary>
		public const int Rings = 3;

		private const float Radius = 260f;

		/// <summary>How flat each orbit is, so it reads as a ring seen edge-on rather than a circle.</summary>
		public const float Flatten = 0.42f;

		/// <summary>One steady pace, the same for every blade: no winding up or braking.</summary>
		private const float Spin = 0.05f;
		private const float FlySpeed = 26f;
		private const int FlyTime = 70;

		private Player Owner => Main.player[Projectile.owner];

		private int ItemType => (int)Projectile.ai[0];

		private int Index => (int)Projectile.ai[1];

		private bool Loose => Projectile.ai[2] == 1f;

		private ref float Age => ref Projectile.localAI[0];

		/// <summary>Which of the three orbits this blade runs, and where it sits along it.</summary>
		private int Ring => Index % Rings;

		private int Slot => Index / Rings;

		// How far around its orbit the blade has travelled, and the way out of it.
		private float travel;
		private float escape;

		public override string Texture => $"Terraria/Images/Item_{ItemID.Zenith}";

		/// <summary>The tilt of one of the orbits.</summary>
		public static float RingTilt(int ring) => MathHelper.Pi * ring / Rings;

		/// <summary>Where a blade of the given orbit sits at that point along it.</summary>
		public static Vector2 Orbit(int ring, float angle)
		{
			Vector2 flat = new(System.MathF.Cos(angle) * Radius, System.MathF.Sin(angle) * Radius * Flatten);

			return flat.RotatedBy(RingTilt(ring));
		}

		public static float OrbitDiameter => Radius * 2f;

		public override void SetDefaults()
		{
			Projectile.width = 28;
			Projectile.height = 28;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = 900;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 18;
		}

		public override void AI()
		{
			Age++;

			if (!Owner.active || Owner.dead)
			{
				Projectile.Kill();
				return;
			}

			if (Loose)
			{
				FlyOff();
				return;
			}

			travel += Spin;

			// Blades sharing an orbit are spread evenly along it.
			float perRing = MathHelper.Max(1f, ZenithCircle.Brothers.Length / (float)Rings);
			// Each ring is also offset a little, so blades from different rings do not bunch together.
			float angle = travel + MathHelper.TwoPi * (Slot / perRing + Ring / (perRing * Rings));
			float grown = MathHelper.Min(1f, Age / 10f);

			Vector2 orbit = Orbit(Ring, angle) * grown;
			Vector2 next = Orbit(Ring, angle + 0.05f) * grown;

			Projectile.Center = Owner.Center + orbit;
			Projectile.velocity = Vector2.Zero;

			// Point away from the player, so every tip faces out of the circle wherever it is on it.
			Projectile.rotation = orbit == Vector2.Zero ? -MathHelper.PiOver2 : orbit.ToRotation();

			// Kept for the moment they break orbit: that is the way they will leave.
			escape = (next - orbit).ToRotation();

			// The far half of an orbit passes behind the player, so it is drawn smaller and dimmer.
			float depth = 0.5f + 0.5f * System.MathF.Sin(angle);
			Projectile.scale = MathHelper.Lerp(0.7f, 1.15f, depth);
			Projectile.Opacity = Utils.GetLerpValue(0f, 6f, Age, true) * MathHelper.Lerp(0.55f, 1f, depth);

			Lighting.AddLight(Projectile.Center, 0.3f, 0.3f, 0.4f);
		}

		/// <summary>Out in a straight line, along whatever way it was travelling.</summary>
		private void FlyOff()
		{
			if (Projectile.velocity == Vector2.Zero)
			{
				Projectile.velocity = escape.ToRotationVector2() * FlySpeed;
				Projectile.timeLeft = FlyTime;
				Projectile.localNPCHitCooldown = -1;
				Projectile.scale = 1f;
			}

			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.Opacity = Utils.GetLerpValue(0f, 14f, Projectile.timeLeft, true);

			if (!Main.dedServ && Main.rand.NextBool(2))
			{
				Dust trail = Dust.NewDustPerfect(Projectile.Center, DustID.SilverCoin, -Projectile.velocity * 0.1f, 120, default, 1.1f);
				trail.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// Upright while they orbit, pointing the way they fly once they are loose.
			WeaponSprite sprite = WeaponSprite.For(ItemType);
			float angle = Projectile.rotation;

			bool flip = System.MathF.Cos(angle) < 0f;

			ArtTextures.DrawGlow(Projectile.Center, new Color(200, 220, 255) * (0.3f * Projectile.Opacity), sprite.Length * Projectile.scale);
			sprite.DrawCentered(Projectile.Center, angle, flip, Projectile.GetAlpha(lightColor), Projectile.scale);

			return false;
		}
	}
}
