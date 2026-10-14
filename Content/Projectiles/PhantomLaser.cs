using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Phantom Note's shot: a vortex-blue beam that lands all at once and fades. The more it was
	/// charged the thinner and harder it is. ai[0] = charge, from 0 to 1.
	/// </summary>
	public class PhantomLaser : ModProjectile
	{
		private const int Lifetime = 22;
		private const int DamageTicks = 6;
		private const float Length = 1600f;
		private const float WideWidth = 46f;
		private const float TightWidth = 14f;
		private const float TightDamageBonus = 1.5f;
		private const float MuzzleOffset = 32f;

		private static readonly Color Vortex = new(80, 210, 230);
		private static readonly Color Core = new(235, 255, 255);

		private Player Owner => Main.player[Projectile.owner];

		private float Charge => MathHelper.Clamp(Projectile.ai[0], 0f, 1f);

		private float Width => MathHelper.Lerp(WideWidth, TightWidth, Charge);

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.Phantasm}";

		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI()
		{
			// It is a line, not a traveller: it hangs off the bow and sweeps with the cursor.
			if (Projectile.velocity != Vector2.Zero)
			{
				Projectile.rotation = Projectile.velocity.ToRotation();
				Projectile.velocity = Vector2.Zero;
			}

			if (Projectile.owner == Main.myPlayer)
			{
				float aim = (Main.MouseWorld - Owner.MountedCenter).ToRotation();

				if (System.MathF.Abs(MathHelper.WrapAngle(aim - Projectile.rotation)) > 0.01f)
				{
					Projectile.rotation = aim;
					Projectile.netUpdate = true;
				}
			}

			Projectile.Center = Owner.MountedCenter + Projectile.rotation.ToRotationVector2() * MuzzleOffset;
			Projectile.Opacity = Utils.GetLerpValue(0f, 2f, Age, true) * Utils.GetLerpValue(0f, 12f, Projectile.timeLeft, true);

			for (float along = 0f; along < Length; along += 120f)
			{
				Lighting.AddLight(Projectile.Center + Projectile.rotation.ToRotationVector2() * along, Vortex.ToVector3() * 0.4f * Projectile.Opacity);
			}

			if (Main.dedServ || !Main.rand.NextBool(2))
			{
				return;
			}

			Vector2 position = Projectile.Center + Projectile.rotation.ToRotationVector2() * Main.rand.NextFloat(Length);
			Dust spark = Dust.NewDustPerfect(position, DustID.Vortex, Main.rand.NextVector2Circular(2f, 2f), 0, default, 1.1f);
			spark.noGravity = true;
		}

		public override bool? CanDamage() => Age <= DamageTicks ? null : false;

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		{
			// A tighter shot bites deeper.
			modifiers.SourceDamage *= 1f + TightDamageBonus * Charge;
			modifiers.HitDirectionOverride = System.MathF.Cos(Projectile.rotation) < 0f ? -1 : 1;
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			float _ = 0f;

			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				Projectile.Center, Projectile.Center + Projectile.rotation.ToRotationVector2() * Length, Width, ref _);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			float opacity = Projectile.Opacity;

			ArtTextures.DrawBlade(Projectile.Center, Projectile.rotation, Length, Width * 2f, Vortex * (0.4f * opacity));
			ArtTextures.DrawBlade(Projectile.Center, Projectile.rotation, Length, Width, Vortex * (0.7f * opacity));
			ArtTextures.DrawBlade(Projectile.Center, Projectile.rotation, Length, Width * 0.3f, Core * opacity);
			ArtTextures.DrawGlow(Projectile.Center, Vortex * (0.7f * opacity), Width * 4f);

			return false;
		}
	}
}
