using DynamicsImprovments.Common.WeaponArts;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>A long burst of fire that spends no ammo, sprayed in a loose cone at the cursor.</summary>
	public class SuppressingFireProjectile : RepeatingShotProjectile
	{
		protected override int Shots => 20;

		protected override int Interval => 3;

		protected override bool ConsumesAmmo => false;

		protected override float Spread => 0.12f;

		protected override float RecoilDistance => 7f;

		// Gun sprites lie flat, pointing right, and are held at the grip.
		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, 0f);
	}
}
