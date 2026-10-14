using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>A quick draw of the katana from the hip; purely visual, the rift does the cutting.</summary>
	public class IaidoDraw : HeldArtProjectile
	{
		// Angles for a player facing right (0 = forward, negative = up); mirrored when facing left.
		private const float StartAngle = MathHelper.PiOver2 + 0.9f; // low, behind the hip
		private const float EndAngle = -0.35f;                      // forward, slightly raised

		public override int Duration => 12;

		private float AngleAt(float time)
		{
			float t = MathHelper.Clamp(time / Duration, 0f, 1f);
			float angle = MathHelper.Lerp(StartAngle, EndAngle, 1f - (1f - t) * (1f - t) * (1f - t));
			return AimDirection == 1 ? angle : MathHelper.Pi - angle;
		}

		protected override void UpdateBlade()
		{
			BladeAngle = AngleAt(Timer);
			Handle = HandPosition;
		}

		public override bool? CanDamage() => false;

		// Rising swing: mirror the sprite so the blade edge leads.
		protected override bool FlipSprite => AimDirection == 1;

		protected override void DrawAfterimages(WeaponSprite sprite, Color color)
		{
			DrawSwingTrail(sprite, color, AngleAt, 0f);
		}
	}
}
