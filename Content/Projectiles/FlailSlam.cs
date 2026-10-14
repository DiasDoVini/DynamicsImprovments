using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The flail art: spin the flail overhead, then slam it down, sending a shockwave along the
	/// ground to either side.
	/// </summary>
	public class FlailSlam : HeldArtProjectile
	{
		private const int SpinTime = 20;
		private const int SlamTime = 10;
		private const int SlamTick = SpinTime + 3;
		private const float SpinTurns = 2.5f;
		private const float WaveDamageMultiplier = 1.25f;

		public override int Duration => SpinTime + SlamTime;

		private bool Spinning => Timer <= SpinTime;

		// The spin goes counter-clockwise; mirror the sprite so the head leads.
		protected override bool FlipSprite => Spinning ? AimDirection == 1 : AimDirection == -1;

		private float AngleAt(float time)
		{
			float angle;

			if (time <= SpinTime)
			{
				angle = -MathHelper.PiOver2 - MathHelper.TwoPi * SpinTurns * (time / SpinTime);
			}
			else
			{
				float t = MathHelper.Clamp((time - SpinTime) / SlamTime, 0f, 1f);
				angle = MathHelper.Lerp(-MathHelper.PiOver2, MathHelper.PiOver2 - 0.2f, 1f - (1f - t) * (1f - t) * (1f - t));
			}

			return AimDirection == 1 ? angle : MathHelper.Pi - angle;
		}

		protected override void UpdateBlade()
		{
			BladeAngle = AngleAt(Timer);
			Handle = HandPosition;

			if (Spinning && (int)Timer % 5 == 0)
			{
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.5f, Volume = 0.4f }, Owner.Center);
			}

			if (Timer == SlamTick)
			{
				Slam();
			}
		}

		private void Slam()
		{
			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.4f }, Owner.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			// A wave to either side, running along whatever ground is under the player.
			for (int direction = -1; direction <= 1; direction += 2)
			{
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Owner.Bottom, new Vector2(direction, 0f),
					ModContent.ProjectileType<SeismicWave>(), (int)(Projectile.damage * WaveDamageMultiplier),
					Projectile.knockBack, Projectile.owner);
			}
		}

		protected override void DrawAfterimages(WeaponSprite sprite, Color color)
		{
			DrawSwingTrail(sprite, color, AngleAt, 0f);
		}
	}
}
