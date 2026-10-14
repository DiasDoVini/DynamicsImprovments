using System.IO;
using DynamicsImprovments.Common.Effects;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;

namespace DynamicsImprovments.Common.WeaponArts
{
	/// <summary>
	/// Base for arts that hold a ranged weapon up, build a charge while the key is held and let it
	/// go on release. Subclasses only say what leaves the barrel, in <see cref="Fire"/>.
	/// </summary>
	public abstract class ChargedShotProjectile : HeldArtProjectile
	{
		/// <summary>Ticks to reach a full charge.</summary>
		protected virtual int MaxChargeTime => 90;

		/// <summary>Ticks before letting go counts, so the press itself does not fire.</summary>
		protected virtual int MinHoldTime => 6;

		/// <summary>Ticks the weapon stays up after firing.</summary>
		protected virtual int FireTime => 16;

		protected virtual Color ChargeColor => new(255, 220, 150);

		protected virtual int ChargeDustType => DustID.Torch;

		/// <summary>How far the shot throws the weapon back.</summary>
		protected virtual float Recoil => 14f;

		// Owner-driven state, synced through the extra AI.
		private int releaseTime = -1;
		private float charge;

		/// <summary>How full the charge was when it went off, from 0 to 1.</summary>
		protected float Charge => charge;

		protected bool Released => releaseTime >= 0;

		/// <summary>Where the shot leaves the weapon.</summary>
		protected Vector2 Muzzle => Handle + AimAngle.ToRotationVector2() * BladeLength;

		public override int Duration => Released ? releaseTime + FireTime : int.MaxValue;

		protected override bool TracksCursor => !Released;

		public override bool? CanDamage() => false;

		// Guns lie flat in the hand, pointing where they shoot.
		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, 0f);

		/// <summary>Runs on the owning client alone, the moment the charge is let go.</summary>
		protected abstract void Fire();

		/// <summary>Extra work while the charge builds, on every client.</summary>
		protected virtual void WhileCharging()
		{
		}

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;

			float kick = Released ? MathHelper.Clamp(1f - ((int)Timer - releaseTime) / 8f, 0f, 1f) : 0f;
			Handle = HandPosition + AimAngle.ToRotationVector2() * (4f - kick * Recoil);

			if (Released)
			{
				return;
			}

			charge = MathHelper.Min(1f, Timer / MaxChargeTime);

			Lighting.AddLight(Muzzle, ChargeColor.ToVector3() * (0.2f + 0.5f * charge));

			if (Timer == MaxChargeTime)
			{
				SoundEngine.PlaySound(SoundID.MaxMana with { Volume = 0.6f }, Owner.Center);
			}

			if (!Main.dedServ && Main.rand.NextFloat() < 0.15f + 0.5f * charge)
			{
				Dust spark = Dust.NewDustPerfect(Muzzle + Main.rand.NextVector2Circular(10f, 10f), ChargeDustType,
					Main.rand.NextVector2Circular(1.2f, 1.2f), 0, default, 1f + charge);
				spark.noGravity = true;
			}

			WhileCharging();

			// Letting go early still fires; holding well past the top fires on its own.
			if (Projectile.owner == Main.myPlayer && ((!WeaponArtSystem.Current && Timer >= MinHoldTime) || Timer >= MaxChargeTime + 90))
			{
				releaseTime = (int)Timer;
				Projectile.netUpdate = true;

				SoundEngine.PlaySound(ArtItem.UseSound, Owner.Center);
				Fire();
			}
		}

		/// <summary>One round out of the pouch, or false when it is empty. A clone never spends ammo.</summary>
		protected bool TakeAmmo(out int type, out float speed, out int damage, out float knockback, out int ammo)
		{
			return Owner.PickAmmo(ArtItem, out type, out speed, out damage, out knockback, out ammo, IsPhantom);
		}

		/// <summary>Pays for a shot worth several rounds.</summary>
		protected void SpendAmmo(int rounds)
		{
			for (int i = 0; i < rounds; i++)
			{
				if (!TakeAmmo(out _, out _, out _, out _, out _))
				{
					return;
				}
			}
		}

		protected IEntitySource Source(int ammo) => Owner.GetSource_ItemUse_WithPotentialAmmo(ArtItem, ammo);

		/// <summary>The puff of smoke and sparks a heavy shot leaves at the muzzle.</summary>
		protected void MuzzleBlast(int dustType, int count = 16, float spread = 0.5f)
		{
			if (Main.dedServ)
			{
				return;
			}

			Vector2 direction = AimAngle.ToRotationVector2();

			for (int i = 0; i < count; i++)
			{
				Dust puff = Dust.NewDustPerfect(Muzzle, dustType, direction.RotatedByRandom(spread) * Main.rand.NextFloat(3f, 10f),
					100, default, 1.2f + Charge);
				puff.noGravity = true;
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
				// A light gathering at the muzzle, with a ring closing in as it tops out.
				ArtTextures.DrawGlow(Muzzle, ChargeColor * (0.25f + 0.5f * charge), 26f + 44f * charge);
				ArtTextures.DrawRing(Muzzle, ChargeColor * (0.15f + 0.35f * charge), MathHelper.Lerp(84f, 24f, charge));
			}

			return false;
		}
	}
}
