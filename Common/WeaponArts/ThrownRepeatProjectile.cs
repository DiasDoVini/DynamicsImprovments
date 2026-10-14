using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace DynamicsImprovments.Common.WeaponArts
{
	/// <summary>
	/// Base for arts that throw the consumable in hand over and over, following the cursor. Each
	/// throw comes out of the stack, and the art ends the moment it runs out.
	/// </summary>
	public abstract class ThrownRepeatProjectile : HeldArtProjectile
	{
		protected abstract int Throws { get; }

		protected abstract int Interval { get; }

		protected virtual float Spread => 0.08f;

		protected virtual float DamageMultiplier => 1f;

		protected virtual float SpeedMultiplier => 1.2f;

		public override int Duration => Throws * Interval + 8;

		protected override bool TracksCursor => true;

		public override bool? CanDamage() => false;

		// Thrown weapons are drawn from their item sprite, which points up and to the right.
		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, -MathHelper.PiOver4);

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;

			int tick = (int)Timer - 1;
			bool throwing = tick < Throws * Interval;

			// The hand winds back between throws and snaps forward on each one.
			float wind = throwing ? 1f - tick % Interval / (float)Interval : 0f;
			Handle = HandPosition + AimAngle.ToRotationVector2() * (10f - wind * 16f);

			if (throwing && tick % Interval == 0)
			{
				ThrowOne();
			}
		}

		private void ThrowOne()
		{
			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Item item = Owner.HeldItem;

			if (item.type != ItemType || item.IsAir)
			{
				Projectile.Kill();
				return;
			}

			SoundEngine.PlaySound(item.UseSound ?? SoundID.Item1, Owner.Center);

			Vector2 velocity = AimAngle.ToRotationVector2().RotatedByRandom(Spread) * item.shootSpeed * SpeedMultiplier;
			int index = ThrownWeapons.Throw(Owner, item, HandPosition, velocity, DamageMultiplier, IsPhantom);

			if (index < 0)
			{
				Projectile.Kill();
				return;
			}

			OnThrow(index);
		}

		/// <summary>Hands the copy that just left the hand whatever the art adds to it.</summary>
		protected virtual void OnThrow(int index)
		{
		}
	}
}
