using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace DynamicsImprovments.Content.Projectiles
{
	public class UppercutSlashProjectile : HeldArtProjectile
	{
		private const int Windup = 3;
		private const int Swing = 16;

		// Angles for a player facing right (0 = forward, negative = up); mirrored when facing left.
		private const float StartAngle = 0.3f;                          // held forward
		private const float LowAngle = MathHelper.PiOver2 - 0.1f;       // lowered, pointing at the ground
		private const float EndAngle = -MathHelper.PiOver2 - 0.7f;      // above and behind the head

		public override int Duration => Windup + Swing;

		private bool Swinging => Timer > Windup;

		private float AngleAt(float time)
		{
			float angle;

			if (time <= Windup)
			{
				angle = MathHelper.Lerp(StartAngle, LowAngle, EaseOut(time / Windup));
			}
			else
			{
				angle = MathHelper.Lerp(LowAngle, EndAngle, EaseOut((time - Windup) / Swing));
			}

			return AimDirection == 1 ? angle : MathHelper.Pi - angle;
		}

		private static float EaseOut(float t)
		{
			t = MathHelper.Clamp(t, 0f, 1f);
			return 1f - (1f - t) * (1f - t) * (1f - t);
		}

		protected override void UpdateBlade()
		{
			BladeAngle = AngleAt(Timer);
			Handle = HandPosition;

			if (Timer == Windup + 1)
			{
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.4f, Volume = 1.2f }, Owner.Center);
			}

			if (Swinging && !Main.dedServ)
			{
				Vector2 tip = Handle + BladeAngle.ToRotationVector2() * BladeLength * Main.rand.NextFloat(0.5f, 1f);
				Dust dust = Dust.NewDustPerfect(tip, DustID.SilverCoin, Vector2.Zero, 120, default, 1f);
				dust.noGravity = true;
			}
		}

		// Only the upward swing hurts; the windup is just the sword being lowered.
		public override bool? CanDamage() => Swinging ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			// The swing is fast, so also check halfway since last tick to not skip over small enemies.
			return BladeHits(targetHitbox, BladeAngle) || BladeHits(targetHitbox, AngleAt(Timer - 0.5f));
		}

		// Rising swing: mirror the sprite so the blade edge leads.
		protected override bool FlipSprite => AimDirection == 1;

		protected override void DrawAfterimages(WeaponSprite sprite, Color color)
		{
			DrawSwingTrail(sprite, color, AngleAt, Windup);
		}
	}
}
