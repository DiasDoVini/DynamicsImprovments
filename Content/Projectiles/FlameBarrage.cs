using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Flameburst towers' Barrage: for a few seconds every tower the player owns stops waiting
	/// between shots and pours fire at the cursor. With no tower standing, the staff does it itself.
	/// </summary>
	public class FlameBarrage : HeldArtProjectile
	{
		private const int Shots = 30;
		private const int Interval = 4;
		private const float ShotSpeed = 11f;
		private const float Spread = 0.08f;

		// The three tower tiers, each of which fires the projectile right after it in the ids.
		private static readonly int[] Towers =
		{
			ProjectileID.DD2FlameBurstTowerT1, ProjectileID.DD2FlameBurstTowerT2, ProjectileID.DD2FlameBurstTowerT3,
		};

		public override int Duration => Shots * Interval + 10;

		protected override bool TracksCursor => true;

		public override bool? CanDamage() => false;

		// The staff is held up while the towers do the work.
		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, -MathHelper.PiOver4);

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;
			Handle = HandPosition + new Vector2(6f * AimDirection, -10f);

			int tick = (int)Timer - 1;

			if (tick < Shots * Interval && tick % Interval == 0)
			{
				Volley();
			}
		}

		private void Volley()
		{
			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			bool anyTower = false;

			foreach (Projectile tower in Main.ActiveProjectiles)
			{
				if (tower.owner != Projectile.owner || System.Array.IndexOf(Towers, tower.type) < 0)
				{
					continue;
				}

				anyTower = true;
				Fire(tower.Center, tower.type + 1);
			}

			// Without a tower standing, the staff answers for them.
			if (!anyTower)
			{
				Fire(Handle, ProjectileID.DD2FlameBurstTowerT1 + 1);
			}

			SoundEngine.PlaySound(SoundID.DD2_FlameburstTowerShot with { Volume = 0.5f }, Owner.Center);
		}

		private void Fire(Vector2 from, int shot)
		{
			Vector2 velocity = (Main.MouseWorld - from).SafeNormalize(Vector2.UnitX).RotatedByRandom(Spread) * ShotSpeed;

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, velocity, shot,
				Projectile.damage, Projectile.knockBack, Projectile.owner);
		}
	}
}
