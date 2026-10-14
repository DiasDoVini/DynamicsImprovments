using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// A crescent of light sent flying by Hero's Combo. ai[0] = size, ai[1] = tilt of the crescent
	/// relative to its flight, so slashes from different swings lean different ways.
	/// </summary>
	public class HeroSlash : ModProjectile
	{
		private const int Lifetime = 60; // in updates; extraUpdates = 1, so ~30 ticks
		private const float Span = 72f;
		private const float Depth = 38f;

		private static readonly Color Outer = new(110, 190, 255);
		private static readonly Color Inner = new(235, 250, 255);

		private float Size => Projectile.ai[0] <= 0f ? 1f : Projectile.ai[0];

		private float Tilt => Projectile.ai[1];

		public override string Texture => $"Terraria/Images/Item_{ItemID.EnchantedSword}";

		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 4;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.extraUpdates = 1;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + Tilt;
			Projectile.velocity *= 0.985f;

			int age = Lifetime - Projectile.timeLeft;
			Projectile.Opacity = Utils.GetLerpValue(0f, 4f, age, true) * Utils.GetLerpValue(0f, 18f, Projectile.timeLeft, true);

			Lighting.AddLight(Projectile.Center, new Vector3(0.3f, 0.55f, 0.9f) * Projectile.Opacity * Size);

			if (!Main.dedServ && Main.rand.NextBool(3))
			{
				Vector2 across = (Projectile.rotation + MathHelper.PiOver2).ToRotationVector2();
				Vector2 position = Projectile.Center + across * Span * Size * Main.rand.NextFloat(-0.4f, 0.4f);
				Dust spark = Dust.NewDustPerfect(position, DustID.BlueTorch, -Projectile.velocity * 0.2f, 0, default, 1.1f * Size);
				spark.noGravity = true;
			}
		}

		// Hits along the crescent, from horn to horn.
		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			Vector2 forward = Projectile.rotation.ToRotationVector2();
			Vector2 across = (Projectile.rotation + MathHelper.PiOver2).ToRotationVector2();
			Vector2 middle = Projectile.Center + forward * (Depth * Size * 0.2f);
			Vector2 half = across * (Span * Size * 0.45f);
			float _ = 0f;

			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				middle - half, middle + half, Depth * Size * 0.5f, ref _);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			float opacity = Projectile.Opacity;

			ArtTextures.DrawCrescent(Projectile.Center, Projectile.rotation, Depth * Size * 1.2f, Span * Size * 1.1f, Outer * (0.7f * opacity));
			ArtTextures.DrawCrescent(Projectile.Center, Projectile.rotation, Depth * Size * 0.7f, Span * Size, Inner * opacity);

			return false;
		}
	}
}
