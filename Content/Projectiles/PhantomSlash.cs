using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// A cut left hanging in the air by the Katana's Iaijutsu. It lands as it appears and then fades.
	/// ai[0] = size, ai[1] = the angle it lies at.
	/// </summary>
	public class PhantomSlash : ModProjectile
	{
		private const int Lifetime = 30;
		private const int DamageTicks = 6;
		private const float Span = 96f;
		private const float Depth = 30f;

		private static readonly Color Outer = new(120, 180, 255);
		private static readonly Color Core = new(240, 250, 255);

		private float Size => Projectile.ai[0] <= 0f ? 1f : Projectile.ai[0];

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.Katana}";

		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.rotation = Projectile.ai[1];

			// Snaps in over two ticks, holds, then thins away.
			Projectile.Opacity = Utils.GetLerpValue(0f, 2f, Age, true) * Utils.GetLerpValue(0f, 14f, Projectile.timeLeft, true);

			Lighting.AddLight(Projectile.Center, new Vector3(0.25f, 0.4f, 0.7f) * Projectile.Opacity);

			if (!Main.dedServ && Age < 6)
			{
				Vector2 across = (Projectile.rotation + MathHelper.PiOver2).ToRotationVector2();
				Vector2 position = Projectile.Center + across * Span * Size * Main.rand.NextFloat(-0.5f, 0.5f);
				Dust spark = Dust.NewDustPerfect(position, DustID.SilverCoin, across * Main.rand.NextFloat(-2f, 2f), 100, default, 1.1f);
				spark.noGravity = true;
			}
		}

		// The cut only bites as it is drawn; what stays behind is the mark it left.
		public override bool? CanDamage() => Age <= DamageTicks ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			Vector2 across = (Projectile.rotation + MathHelper.PiOver2).ToRotationVector2();
			Vector2 half = across * (Span * Size * 0.5f);
			float _ = 0f;

			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				Projectile.Center - half, Projectile.Center + half, Depth * Size * 0.5f, ref _);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		{
			modifiers.HitDirectionOverride = target.Center.X >= Projectile.Center.X ? 1 : -1;
		}

		public override bool PreDraw(ref Color lightColor)
		{
			float opacity = Projectile.Opacity;

			ArtTextures.DrawCrescent(Projectile.Center, Projectile.rotation, Depth * Size * 1.3f, Span * Size * 1.1f, Outer * (0.6f * opacity));
			ArtTextures.DrawCrescent(Projectile.Center, Projectile.rotation, Depth * Size * 0.6f, Span * Size, Core * opacity);

			return false;
		}
	}
}
