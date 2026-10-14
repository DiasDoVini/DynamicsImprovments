using System.IO;
using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Quad-Barrel Shotgun's Charged Shot: hold to pack the barrels, then let go for a wall of
	/// pellets that spreads wide, hits far harder and nearly knocks the shooter off their feet.
	/// </summary>
	public class ChargedShot : HeldArtProjectile
	{
		private const int MaxChargeTime = 100;
		private const int AutoRelease = MaxChargeTime + 90;
		private const int MinHoldTime = 6;
		private const int FireTime = 14;

		private const int MinPellets = 8;
		private const int MaxPellets = 20;
		private const float MinSpread = 0.25f;
		private const float MaxSpread = 0.6f;
		private const float MinDamage = 1.5f;
		private const float MaxDamage = 3f;
		private const float MaxRecoil = 26f;

		private static readonly Color Powder = new(255, 190, 120);

		// Owner-driven state, synced through the extra AI.
		private int releaseTime = -1;
		private float charge;

		private bool Released => releaseTime >= 0;

		public override int Duration => Released ? releaseTime + FireTime : int.MaxValue;

		protected override bool TracksCursor => !Released;

		public override bool? CanDamage() => false;

		// Guns lie flat in the hand, pointing where they shoot.
		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, 0f);

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;

			float kick = Released ? MathHelper.Clamp(1f - (Timer - releaseTime) / 8f, 0f, 1f) : 0f;
			Handle = HandPosition + AimAngle.ToRotationVector2() * (4f - kick * 16f);

			if (Released)
			{
				return;
			}

			charge = MathHelper.Min(1f, Timer / MaxChargeTime);

			Vector2 muzzle = Handle + AimAngle.ToRotationVector2() * BladeLength;
			Lighting.AddLight(muzzle, Powder.ToVector3() * (0.2f + 0.5f * charge));

			if (Timer == MaxChargeTime)
			{
				SoundEngine.PlaySound(SoundID.MaxMana with { Volume = 0.6f }, Owner.Center);
			}

			if (!Main.dedServ && Main.rand.NextFloat() < 0.2f + 0.6f * charge)
			{
				Dust spark = Dust.NewDustPerfect(muzzle + Main.rand.NextVector2Circular(10f, 10f), DustID.Torch,
					Main.rand.NextVector2Circular(1.2f, 1.2f), 0, default, 1f + charge);
				spark.noGravity = true;
			}

			if (Projectile.owner == Main.myPlayer && ((!WeaponArtSystem.Current && Timer >= MinHoldTime) || Timer >= AutoRelease))
			{
				releaseTime = (int)Timer;
				Projectile.netUpdate = true;
				Fire();
			}
		}

		private void Fire()
		{
			SoundEngine.PlaySound(SoundID.Item36 with { Pitch = -0.5f, Volume = 1f }, Owner.Center);
			SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.2f, Volume = 0.4f + 0.4f * charge }, Owner.Center);

			Vector2 direction = AimAngle.ToRotationVector2();

			// Being thrown backwards is part of the deal.
			if (!IsPhantom)
			{
				Owner.velocity -= direction * MathHelper.Lerp(MaxRecoil * 0.4f, MaxRecoil, charge);
				Owner.fallStart = (int)(Owner.position.Y / 16f);
			}

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			if (!Owner.PickAmmo(ArtItem, out int type, out float speed, out int damage, out float knockback, out int ammo, IsPhantom))
			{
				return;
			}

			int pellets = (int)MathHelper.Lerp(MinPellets, MaxPellets, charge);
			float spread = MathHelper.Lerp(MinSpread, MaxSpread, charge);
			int shotDamage = (int)(damage * MathHelper.Lerp(MinDamage, MaxDamage, charge));

			for (int i = 0; i < pellets; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(spread) * speed * Main.rand.NextFloat(0.85f, 1.15f);

				Projectile.NewProjectile(Owner.GetSource_ItemUse_WithPotentialAmmo(ArtItem, ammo), HandPosition,
					velocity, type, shotDamage, knockback * 1.5f, Projectile.owner);
			}

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 22; i++)
			{
				Dust smoke = Dust.NewDustPerfect(HandPosition + direction * 24f, DustID.Smoke,
					direction.RotatedByRandom(spread) * Main.rand.NextFloat(3f, 9f), 120, default, 1.6f);
				smoke.noGravity = true;
			}
		}

		public override void SendExtraAI(BinaryWriter writer)
		{
			base.SendExtraAI(writer);
			writer.Write(releaseTime);
			writer.Write(charge);
		}

		public override void ReceiveExtraAI(BinaryReader reader)
		{
			base.ReceiveExtraAI(reader);
			releaseTime = reader.ReadInt32();
			charge = reader.ReadSingle();
		}

		public override bool PreDraw(ref Color lightColor)
		{
			base.PreDraw(ref lightColor);

			if (!Released && Timer > 0f)
			{
				Vector2 muzzle = Handle + AimAngle.ToRotationVector2() * BladeLength;
				ArtTextures.DrawGlow(muzzle, Powder * (0.25f + 0.55f * charge), 30f + 50f * charge);
			}

			return false;
		}
	}
}
