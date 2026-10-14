using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Terragrim's Flying Slashes: it keeps throwing its own cuts at the cursor for as long as the
	/// art key is held.
	/// </summary>
	public class TerragrimFlurry : HeldArtProjectile
	{
		private const int Interval = 5;
		private const int MaxTime = 480;
		private const int MinHoldTime = 6;
		private const float SlashSpeed = 20f;
		private const float Spread = 0.18f;

		public override int Duration => MaxTime;

		protected override bool TracksCursor => true;

		public override bool? CanDamage() => false;

		protected override void UpdateBlade()
		{
			// The weapon is held pointing at the cursor while it spits out cuts.
			BladeAngle = AimAngle;
			Handle = HandPosition;

			if ((int)Timer % Interval == 1)
			{
				Throw();
			}

			if (Projectile.owner == Main.myPlayer && !WeaponArtSystem.Current && Timer >= MinHoldTime)
			{
				Timer = Duration;
			}
		}

		private void Throw()
		{
			SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.6f, Volume = 0.5f }, Owner.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			// Each cut wears the weapon's own slash sprite.
			int sprite = ContentSamples.ItemsByType.TryGetValue(ItemType, out Item sample) ? sample.shoot : ProjectileID.None;
			Vector2 velocity = AimAngle.ToRotationVector2().RotatedByRandom(Spread) * SlashSpeed;

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), HandPosition, velocity,
				ModContent.ProjectileType<FlyingSlash>(), Projectile.damage, Projectile.knockBack, Projectile.owner, sprite);
		}
	}

	/// <summary>
	/// The Shadowflame Knife's Swarm: eight knives thrown one after another, each hunting down
	/// whatever is closest.
	/// </summary>
	public class ShadowflameVolley : HeldArtProjectile
	{
		private const int Knives = 8;
		private const int Interval = 5;
		private const float KnifeSpeed = 15f;
		private const float Spread = 0.3f;

		public override int Duration => Knives * Interval + 8;

		protected override bool TracksCursor => true;

		public override bool? CanDamage() => false;

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;
			Handle = HandPosition;

			int tick = (int)Timer - 1;

			if (tick < Knives * Interval && tick % Interval == 0)
			{
				Throw();
			}
		}

		private void Throw()
		{
			SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.3f, Volume = 0.6f }, Owner.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Vector2 velocity = AimAngle.ToRotationVector2().RotatedByRandom(Spread) * KnifeSpeed;

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), HandPosition, velocity,
				ModContent.ProjectileType<HomingKnife>(), Projectile.damage, Projectile.knockBack, Projectile.owner, ItemType);
		}
	}
}
