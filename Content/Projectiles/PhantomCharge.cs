using System.IO;
using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Phantasm's Phantom Note: hold to gather the shot. The longer it is held the thinner and
	/// harder the beam becomes, and the view slides toward the cursor the way a sniper's does.
	/// </summary>
	public class PhantomCharge : HeldArtProjectile
	{
		private const int MaxChargeTime = 120;
		private const int AutoRelease = MaxChargeTime + 90;
		private const int MinHoldTime = 6;
		private const int FireTime = 14;

		/// <summary>How far the view leans toward the cursor at full charge.</summary>
		private const float ScopeReach = 420f;

		private static readonly Color Vortex = new(80, 210, 230);

		// Owner-driven state, synced through the extra AI.
		private int releaseTime = -1;
		private float charge;

		private bool Released => releaseTime >= 0;

		public override int Duration => Released ? releaseTime + FireTime : int.MaxValue;

		protected override bool TracksCursor => !Released;

		public override bool? CanDamage() => false;

		// A bow stands up in its sprite and is held by the middle, across the shot.
		protected override bool DrawFromCenter => true;

		protected override float SpriteAngle => AimAngle - MathHelper.PiOver2 * AimDirection;

		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, -MathHelper.PiOver2);

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;
			Handle = HandPosition + AimAngle.ToRotationVector2() * 10f;

			if (Released)
			{
				return;
			}

			charge = MathHelper.Min(1f, Timer / MaxChargeTime);

			// The scope: the camera slides out along the aim, opening up the ground ahead.
			if (!IsPhantom && Projectile.owner == Main.myPlayer)
			{
				ArtCamera.Hold(Owner.Center + AimAngle.ToRotationVector2() * ScopeReach * charge);
			}

			Vector2 muzzle = Handle + AimAngle.ToRotationVector2() * BladeLength;
			Lighting.AddLight(muzzle, Vortex.ToVector3() * (0.3f + 0.7f * charge));

			if (Timer == MaxChargeTime)
			{
				SoundEngine.PlaySound(SoundID.MaxMana, Owner.Center);
			}

			if (!Main.dedServ && Main.rand.NextFloat() < 0.3f + 0.7f * charge)
			{
				// Motes drawn into the muzzle, tighter as the shot concentrates.
				Vector2 from = muzzle + Main.rand.NextVector2CircularEdge(80f, 80f) * (1.2f - charge);
				Dust mote = Dust.NewDustPerfect(from, DustID.Vortex, (muzzle - from) * 0.1f, 0, default, 1.1f);
				mote.noGravity = true;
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
			SoundEngine.PlaySound(SoundID.Item122 with { Pitch = 0.2f + 0.4f * charge }, Owner.Center);

			Vector2 direction = AimAngle.ToRotationVector2();

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Handle + direction * BladeLength, direction,
				ModContent.ProjectileType<PhantomLaser>(), Projectile.damage, Projectile.knockBack, Projectile.owner, charge);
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
				// The shot gathering at the muzzle: brighter and smaller as it concentrates.
				Vector2 muzzle = Handle + AimAngle.ToRotationVector2() * BladeLength;
				ArtTextures.DrawGlow(muzzle, Vortex * (0.3f + 0.6f * charge), 70f - 34f * charge);
			}

			return false;
		}
	}
}
