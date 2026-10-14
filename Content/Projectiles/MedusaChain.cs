using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// Medusa: the chained guillotines keep striking from below and above, over and over, for as long
	/// as the art key is held.
	/// </summary>
	public class MedusaChain : HeldArtProjectile
	{
		private const int StrikeInterval = 15;
		private const int MaxTime = 600;
		private const int MinHoldTime = 6;
		private const float StrikeDamageMultiplier = 0.7f;

		// The blade is swung low in front while the chains do the work.
		private const float HoldAngle = 0.9f;

		private int strikes;

		public override int Duration => MaxTime;

		protected override bool TracksCursor => true;

		public override bool? CanDamage() => false;

		protected override void UpdateBlade()
		{
			BladeAngle = AimDirection == 1 ? HoldAngle : MathHelper.Pi - HoldAngle;
			Handle = HandPosition;

			if ((int)Timer % StrikeInterval == 1)
			{
				Strike();
			}

			// Letting go ends it; the art is a channel, not a fixed burst.
			if (Projectile.owner == Main.myPlayer && !WeaponArtSystem.Current && Timer >= MinHoldTime)
			{
				Timer = Duration;
			}
		}

		private void Strike()
		{
			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			// Alternating: one comes up from under them, the next drops from over them.
			float direction = strikes++ % 2 == 0 ? 1f : -1f;

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), HandPosition, Vector2.Zero,
				ModContent.ProjectileType<ChainStrike>(), (int)(Projectile.damage * StrikeDamageMultiplier),
				Projectile.knockBack, Projectile.owner, ItemType, direction);
		}
	}
}
