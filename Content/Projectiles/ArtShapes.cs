using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The three shapes every family art is built out of. None of them knows which weapon threw it:
	/// they read a family from <c>ai[0]</c> and take their colours from it, so one class serves
	/// dozens of arts instead of one file each.
	/// </summary>
	public abstract class ArtShape : ModProjectile
	{
		protected ArtPalette Palette => ArtPalette.FromAi(Projectile.ai[0]);

		/// <summary>Nothing here draws from a sheet; the shapes are light.</summary>
		public override string Texture => $"Terraria/Images/Item_{ItemID.FallenStar}";
	}

	/// <summary>
	/// A cut thrown through the air: a crescent that flies where it was pointed and cuts what it
	/// passes. ai[0] = family, ai[1] = how wide across, in pixels.
	/// </summary>
	public class ArtSlash : ArtShape
	{
		private const int Lifetime = 48;
		private const float DefaultSpan = 90f;

		private float Span => Projectile.ai[1] <= 0f ? DefaultSpan : Projectile.ai[1];

		private int Age => Lifetime - Projectile.timeLeft;

		private float Fade => Utils.GetLerpValue(0f, 5f, Age, true) * Utils.GetLerpValue(0f, 18f, Projectile.timeLeft, true);

		public override void SetDefaults()
		{
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 3;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.velocity *= 0.985f;

			Lighting.AddLight(Projectile.Center, Palette.Hot.ToVector3() * 0.5f * Fade);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			float _ = 0f;
			Vector2 across = (Projectile.rotation + MathHelper.PiOver2).ToRotationVector2() * (Span * 0.5f);

			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				Projectile.Center - across, Projectile.Center + across, 18f, ref _);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// The cut is an arc facing the way it travels, leaning into the turn.
			SlashRibbon.DrawCrescent(Projectile.Center - Projectile.rotation.ToRotationVector2() * Span * 0.45f,
				Span * 0.75f, Projectile.rotation, 1.5f, Span * 0.22f, Palette, Fade);

			return false;
		}
	}

	/// <summary>
	/// A shot of the family's own light. ai[0] = family, ai[1] = how it behaves, ai[2] = a debuff it
	/// leaves behind, or zero.
	/// </summary>
	public class ArtBolt : ArtShape
	{
		/// <summary>Straight on, chases the nearest enemy, falls, or bounces off the world.</summary>
		private const float Straight = 0f;
		private const float Chasing = 1f;
		private const float Falling = 2f;
		private const float Bouncing = 3f;

		private const int Lifetime = 240;
		private const float TurnRate = 0.08f;
		private const float SeekRange = 700f;
		private const int DebuffTime = 240;

		private float Behaviour => Projectile.ai[1];

		private int Debuff => (int)Projectile.ai[2];

		public override void SetDefaults()
		{
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 2;
			Projectile.tileCollide = true;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;

			// Without this a shot that pierces forever hits the same enemy six times a second.
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI()
		{
			if (Behaviour == Chasing)
			{
				Chase();
			}
			else if (Behaviour == Falling)
			{
				Projectile.velocity.Y = MathHelper.Min(Projectile.velocity.Y + 0.3f, 16f);
			}

			Projectile.rotation = Projectile.velocity.ToRotation();

			Lighting.AddLight(Projectile.Center, Palette.Hot.ToVector3() * 0.4f);
		}

		private void Chase()
		{
			NPC target = Common.WeaponArts.ArtTargeting.Nearest(Projectile.Center, SeekRange, Projectile);

			if (target == null)
			{
				return;
			}

			Vector2 wanted = (target.Center - Projectile.Center).SafeNormalize(Projectile.velocity) * Projectile.velocity.Length();

			Projectile.velocity = Vector2.Lerp(Projectile.velocity, wanted, TurnRate);
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			if (Behaviour != Bouncing)
			{
				return true;
			}

			Projectile.velocity = new Vector2(
				Projectile.velocity.X != oldVelocity.X ? -oldVelocity.X * 0.8f : oldVelocity.X,
				Projectile.velocity.Y != oldVelocity.Y ? -oldVelocity.Y * 0.8f : oldVelocity.Y);

			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (Debuff > 0)
			{
				target.AddBuff(Debuff, DebuffTime);
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// A head of light with the family's colours, and the last of its path behind it.
			Vector2 back = Projectile.Center - Projectile.velocity;

			SlashRibbon.DrawCut(Vector2.Lerp(Projectile.Center, back, 0.5f), Projectile.rotation,
				Projectile.velocity.Length() * 2.2f, 11f, Palette, 0.8f);

			ArtTextures.DrawGlow(Projectile.Center, ArtTextures.Additive(Palette.Hot) * 0.7f, 34f);
			ArtTextures.DrawGlow(Projectile.Center, ArtTextures.Additive(Palette.Core) * 0.8f, 16f);

			return false;
		}
	}

	/// <summary>
	/// A patch of the family's own weather, left standing where it was put. ai[0] = family,
	/// ai[1] = how far it reaches, ai[2] = a debuff it leaves, or zero.
	/// </summary>
	public class ArtZone : ArtShape
	{
		private const int Lifetime = 240;
		private const float DefaultRadius = 130f;
		private const int DebuffTime = 240;

		private float Radius => Projectile.ai[1] <= 0f ? DefaultRadius : Projectile.ai[1];

		private int Debuff => (int)Projectile.ai[2];

		private int Age => Lifetime - Projectile.timeLeft;

		private float Fade => Utils.GetLerpValue(0f, 14f, Age, true) * Utils.GetLerpValue(0f, 40f, Projectile.timeLeft, true);

		public override void SetDefaults()
		{
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 45;
		}

		public override void AI()
		{
			Projectile.velocity *= 0.92f;

			Lighting.AddLight(Projectile.Center, Palette.Hot.ToVector3() * 0.5f * Fade);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 3; i++)
			{
				float angle = Main.rand.NextFloat(MathHelper.TwoPi);
				Vector2 at = Projectile.Center + angle.ToRotationVector2() * Main.rand.NextFloat(Radius);

				Dust mote = Dust.NewDustPerfect(at, DustID.AncientLight, angle.ToRotationVector2() * 2f,
					100, Palette.Hot, 1.1f * Fade);
				mote.noGravity = true;
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			Vector2 closest = Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight());

			return Vector2.Distance(closest, Projectile.Center) <= Radius;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (Debuff > 0)
			{
				target.AddBuff(Debuff, DebuffTime);
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			float breath = 1f + 0.05f * System.MathF.Sin(Main.GlobalTimeWrappedHourly * 4f);

			ArtTextures.DrawGlow(Projectile.Center, ArtTextures.Additive(Palette.Cool) * (0.35f * Fade), Radius * 2f * breath);
			ArtTextures.DrawRing(Projectile.Center, ArtTextures.Additive(Palette.Hot) * (0.5f * Fade), Radius * 1.9f * breath);

			return false;
		}
	}
}
