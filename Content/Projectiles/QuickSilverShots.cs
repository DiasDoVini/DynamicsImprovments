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
	/// The Revolver's Quick Silver: hold to steady the aim, then six shots in a row. The steadier the
	/// hold the tighter they group, and a full hold puts a guaranteed critical in the last one.
	/// </summary>
	public class QuickSilverShots : HeldArtProjectile
	{
		private const int MaxChargeTime = 90;
		private const int AutoRelease = MaxChargeTime + 90;
		private const int MinHoldTime = 6;
		private const int Shots = 6;
		private const int Interval = 6;

		private const float LooseSpread = 0.13f;
		private const float SteadySpread = 0.005f;

		private static readonly Color Silver = new(220, 230, 245);

		// Owner-driven state, synced through the extra AI.
		private int releaseTime = -1;
		private float charge;

		private bool Released => releaseTime >= 0;

		public override int Duration => Released ? releaseTime + Shots * Interval + 8 : int.MaxValue;

		protected override bool TracksCursor => true;

		public override bool? CanDamage() => false;

		// Guns lie flat in the hand, pointing where they shoot.
		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, 0f);

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;

			// The recoil kicks the revolver back a little with every shot.
			int sinceRelease = Released ? (int)Timer - releaseTime - 1 : -1;
			float recoil = sinceRelease >= 0 && sinceRelease < Shots * Interval ? 1f - sinceRelease % Interval / (float)Interval : 0f;
			Handle = HandPosition + AimAngle.ToRotationVector2() * (4f - recoil * 6f);

			if (Released)
			{
				if (sinceRelease >= 0 && sinceRelease < Shots * Interval && sinceRelease % Interval == 0)
				{
					Fire(sinceRelease / Interval);
				}

				return;
			}

			charge = MathHelper.Min(1f, Timer / MaxChargeTime);

			if (Timer == MaxChargeTime)
			{
				SoundEngine.PlaySound(SoundID.MaxMana with { Volume = 0.6f }, Owner.Center);
			}

			if (!Main.dedServ && charge >= 1f && Main.rand.NextBool(3))
			{
				// A glint on the barrel once it is dead steady.
				Vector2 muzzle = Handle + AimAngle.ToRotationVector2() * BladeLength;
				Dust glint = Dust.NewDustPerfect(muzzle + Main.rand.NextVector2Circular(8f, 8f), DustID.SilverCoin, Vector2.Zero, 100, default, 1.1f);
				glint.noGravity = true;
			}

			if (Projectile.owner == Main.myPlayer && ((!WeaponArtSystem.Current && Timer >= MinHoldTime) || Timer >= AutoRelease))
			{
				releaseTime = (int)Timer;
				Projectile.netUpdate = true;
			}
		}

		private void Fire(int shot)
		{
			SoundEngine.PlaySound(ArtItem.UseSound, Owner.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			if (!Owner.PickAmmo(ArtItem, out int type, out float speed, out int damage, out float knockback, out int ammo, IsPhantom))
			{
				Projectile.Kill();
				return;
			}

			float spread = MathHelper.Lerp(LooseSpread, SteadySpread, charge);
			Vector2 velocity = AimAngle.ToRotationVector2().RotatedByRandom(spread) * speed;

			int index = Projectile.NewProjectile(Owner.GetSource_ItemUse_WithPotentialAmmo(ArtItem, ammo), HandPosition,
				velocity, type, damage, knockback, Projectile.owner);

			// The last shot of a full hold lands as a crit, every time.
			if (index < Main.maxProjectiles && charge >= 1f && shot == Shots - 1)
			{
				Main.projectile[index].CritChance = 100;
				Main.projectile[index].netUpdate = true;

				SoundEngine.PlaySound(SoundID.Item41 with { Pitch = 0.4f }, Owner.Center);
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
				// The aim tightening: a ring closing onto the barrel as the hold steadies.
				Vector2 muzzle = Handle + AimAngle.ToRotationVector2() * BladeLength;
				ArtTextures.DrawRing(muzzle, Silver * (0.3f + 0.4f * charge), MathHelper.Lerp(90f, 26f, charge));
			}

			return false;
		}
	}
}
