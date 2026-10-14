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
	/// Gungnir's Forceful Throw, while the art key is held: the player rises, stops in mid-air,
	/// leans forward and draws the spear back. On release the spear (<see cref="GungnirSpear"/>) is
	/// hurled at the cursor, faster and stronger the longer it was charged.
	/// </summary>
	public class GungnirCharge : HeldArtProjectile
	{
		private const int MaxChargeTime = 90;
		private const int AutoRelease = MaxChargeTime + 90;
		private const int MinHoldTime = 6;
		private const int RiseTime = 26;
		private const float RiseSpeed = 12f;
		private const int ThrowTime = 12;
		private const float LeanAngle = 0.22f;

		private const float MinSpeed = 20f;
		private const float MaxSpeed = 44f;
		private const float MinDamageMultiplier = 2f;
		private const float MaxDamageMultiplier = 5f;

		private static readonly Color Light = new(255, 225, 140);

		// Owner-driven state, synced through the extra AI.
		private int releaseTime = -1;
		private float charge;

		// Owner only: the height the player hovers at once the rise is over.
		private float? hoverY;

		private bool Released => releaseTime >= 0;

		public override int Duration => Released ? releaseTime + ThrowTime : int.MaxValue;

		protected override bool TracksCursor => !Released;

		public override bool? CanDamage() => false;

		protected override void UpdateBlade()
		{
			Vector2 direction = AimAngle.ToRotationVector2();
			BladeAngle = AimAngle;

			// A clone neither floats the player nor leans their body.
			if (!IsPhantom)
			{
				Hover();

				// Lean into the throw: forward while charging, a little more as the spear leaves.
				float lean = LeanAngle * MathHelper.Min(1f, Timer / RiseTime) * (Released ? 1.4f : 1f);
				Owner.fullRotation = lean * AimDirection;
				Owner.fullRotationOrigin = Owner.Size * 0.5f;
			}

			if (Released)
			{
				// The empty hand follows through toward the target.
				Handle = HandPosition;
				return;
			}

			charge = MathHelper.Min(1f, Timer / MaxChargeTime);

			// Spear held over the shoulder, drawn further back as the charge builds.
			Handle = HandPosition - direction * BladeLength * (0.55f + 0.2f * charge);

			if (Timer == MaxChargeTime)
			{
				SoundEngine.PlaySound(SoundID.MaxMana, Owner.Center);
			}

			Vector2 tip = Handle + direction * BladeLength;
			Lighting.AddLight(tip, new Vector3(1f, 0.85f, 0.5f) * (0.3f + 0.7f * charge));

			if (!Main.dedServ && Main.rand.NextFloat() < 0.2f + 0.6f * charge)
			{
				Dust spark = Dust.NewDustPerfect(tip + Main.rand.NextVector2Circular(8f, 8f), DustID.GoldFlame, Main.rand.NextVector2Circular(1.5f, 1.5f), 0, default, 1f);
				spark.noGravity = true;
			}

			if (Projectile.owner == Main.myPlayer && ((!WeaponArtSystem.Current && Timer >= MinHoldTime) || Timer >= AutoRelease))
			{
				releaseTime = (int)Timer;
				Projectile.netUpdate = true;
				Throw(direction);
			}
		}

		/// <summary>Rise for a moment, then hold still in mid-air until the throw is over. Owner only; position syncs.</summary>
		private void Hover()
		{
			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			if (Timer <= RiseTime && !Released)
			{
				Owner.velocity = new Vector2(0f, -RiseSpeed * (1f - Timer / RiseTime));
			}
			else
			{
				hoverY ??= Owner.position.Y;
				Owner.velocity = Vector2.Zero;
				Owner.position.Y = hoverY.Value;
			}

			// No fall damage from the height the art lifted the player to.
			Owner.fallStart = (int)(Owner.position.Y / 16f);
		}

		private void Throw(Vector2 direction)
		{
			float speed = MathHelper.Lerp(MinSpeed, MaxSpeed, charge);
			int damage = (int)(Owner.GetWeaponDamage(ArtItem) * MathHelper.Lerp(MinDamageMultiplier, MaxDamageMultiplier, charge));

			Projectile.NewProjectile(Owner.GetSource_ItemUse(ArtItem), HandPosition, direction * (speed / GungnirSpear.Updates),
				ModContent.ProjectileType<GungnirSpear>(), damage, Owner.GetWeaponKnockback(ArtItem) * 2f, Projectile.owner, ItemType, charge);
		}

		public override void OnKill(int timeLeft)
		{
			if (!IsPhantom)
			{
				Owner.fullRotation = 0f;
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
			// Once thrown, the spear is drawn by GungnirSpear instead.
			if (Released)
			{
				DrawPhantom();
				return false;
			}

			base.PreDraw(ref lightColor);

			if (Timer > 0f)
			{
				Vector2 tip = Handle + BladeAngle.ToRotationVector2() * BladeLength;
				ArtTextures.DrawGlow(tip, Light * (0.3f + 0.6f * charge), 30f + 50f * charge);
			}

			return false;
		}
	}
}
