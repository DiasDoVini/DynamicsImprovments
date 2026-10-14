using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// A burst made only of the shot a gun normally slips in between its bullets, fired hard enough
	/// to throw the shooter backwards.
	/// </summary>
	public abstract class SpecialShotBurst : HeldArtProjectile
	{
		private const int Interval = 5;

		/// <summary>The shot this gun saves for every few rounds; here it is all it fires.</summary>
		protected abstract int SpecialProjectile { get; }

		protected abstract int Shots { get; }

		/// <summary>How hard each shot shoves the player back.</summary>
		protected abstract float Recoil { get; }

		protected virtual float Speed => 14f;

		protected virtual float Spread => 0.1f;

		public override int Duration => Shots * Interval + 10;

		protected override bool TracksCursor => true;

		public override bool? CanDamage() => false;

		// Guns lie flat in the hand, pointing where they shoot.
		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, 0f);

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;

			int tick = (int)Timer - 1;
			bool shooting = tick < Shots * Interval;
			float kick = shooting ? 1f - tick % Interval / (float)Interval : 0f;

			Handle = HandPosition + AimAngle.ToRotationVector2() * (4f - kick * 10f);

			if (shooting && tick % Interval == 0)
			{
				Fire();
			}
		}

		private void Fire()
		{
			SoundEngine.PlaySound(SoundID.Item38 with { Pitch = -0.3f }, Owner.Center);

			Vector2 direction = AimAngle.ToRotationVector2();

			// The shove lands on every client so the player is seen flying the same way.
			if (!IsPhantom)
			{
				Owner.velocity -= direction * Recoil;
				Owner.fallStart = (int)(Owner.position.Y / 16f);
			}

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), HandPosition + direction * 20f,
				direction.RotatedByRandom(Spread) * Speed, SpecialProjectile, Projectile.damage,
				Projectile.knockBack, Projectile.owner);
		}
	}

	/// <summary>The Vortex Beater's KaBum: nothing but rockets, and a shove to match.</summary>
	public class VortexBurst : SpecialShotBurst
	{
		protected override int SpecialProjectile => ProjectileID.VortexBeaterRocket;

		protected override int Shots => 8;

		protected override float Recoil => 7f;

		protected override float Speed => 13f;
	}

	/// <summary>The Onyx Blaster's Onix Obsidian: a burst of its dark shot alone.</summary>
	public class OnyxBurst : SpecialShotBurst
	{
		protected override int SpecialProjectile => ProjectileID.BlackBolt;

		protected override int Shots => 8;

		protected override float Recoil => 5f;

		protected override float Speed => 16f;

		protected override float Spread => 0.14f;
	}
}
