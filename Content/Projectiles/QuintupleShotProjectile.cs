using Microsoft.Xna.Framework;
using DynamicsImprovments.Common.WeaponArts;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>The bow held up and fired five times in quick succession, following the cursor.</summary>
	public class QuintupleShotProjectile : RepeatingShotProjectile
	{
		protected override int Shots => 5;

		protected override int Interval => 5;

		// Bows are drawn standing up in their sprite and held by the middle, across the shot.
		protected override bool DrawFromCenter => true;

		protected override float SpriteAngle => AimAngle - MathHelper.PiOver2 * AimDirection;

		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, -MathHelper.PiOver2);
	}
}
