using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;

namespace DynamicsImprovments.Common.WeaponArts
{
	/// <summary>
	/// Base for arts that hold a ranged weapon up and fire it several times in a row, following the
	/// cursor. Ammo is picked exactly like a normal shot, so arrow and bullet types apply.
	/// </summary>
	public abstract class RepeatingShotProjectile : HeldArtProjectile
	{
		protected abstract int Shots { get; }

		protected abstract int Interval { get; }

		/// <summary>False for arts that fire without spending the player's ammo.</summary>
		protected virtual bool ConsumesAmmo => true;

		/// <summary>Random spread applied to each shot, in radians.</summary>
		protected virtual float Spread => 0f;

		protected virtual float RecoilDistance => 5f;

		public override int Duration => Shots * Interval + 8;

		protected override bool TracksCursor => true;

		public override bool? CanDamage() => false;

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;
			Vector2 direction = BladeAngle.ToRotationVector2();

			int tick = (int)Timer - 1;
			bool shooting = tick < Shots * Interval;

			// Kicks back right after each shot and settles before the next.
			float recoil = shooting ? 1f - tick % Interval / (float)Interval : 0f;

			// The weapon is held centred just ahead of the hand.
			Handle = HandPosition + direction * (6f - recoil * RecoilDistance - BladeLength * 0.5f);

			if (shooting && tick % Interval == 0)
			{
				Shoot(direction);
			}
		}

		/// <summary>Hands the shot that just left the weapon whatever the art adds to it.</summary>
		protected virtual void OnShot(int index)
		{
		}

		private void Shoot(Vector2 direction)
		{
			SoundEngine.PlaySound(ArtItem.UseSound, Owner.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			// A clone fires borrowed shots: it never eats the player's ammo.
			if (!Owner.PickAmmo(ArtItem, out int type, out float speed, out int damage, out float knockback, out int ammo, !ConsumesAmmo || IsPhantom))
			{
				Projectile.Kill();
				return;
			}

			if (Spread > 0f)
			{
				direction = direction.RotatedByRandom(Spread);
			}

			int index = Projectile.NewProjectile(Owner.GetSource_ItemUse_WithPotentialAmmo(ArtItem, ammo), HandPosition,
				direction * speed, type, damage, knockback, Projectile.owner);

			OnShot(index);
		}
	}
}
