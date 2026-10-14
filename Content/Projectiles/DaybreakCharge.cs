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
	/// The Daybreak's Apocalypse, while it is being wound up: the spear burns brighter the longer it
	/// is held, and the rain it calls down grows with it.
	/// </summary>
	public class DaybreakCharge : HeldArtProjectile
	{
		private const int MaxChargeTime = 120;
		private const int AutoRelease = MaxChargeTime + 60;
		private const int MinHoldTime = 6;
		private const int ThrowTime = 10;
		private const float ThrowSpeed = 22f;

		private static readonly Color Sun = new(255, 190, 70);

		// Owner-driven state, synced through the extra AI.
		private int releaseTime = -1;
		private float charge;

		private bool Released => releaseTime >= 0;

		public override int Duration => Released ? releaseTime + ThrowTime : int.MaxValue;

		protected override bool TracksCursor => !Released;

		public override bool? CanDamage() => false;

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;

			// Cocked back over the shoulder, further the fuller it gets.
			Handle = HandPosition - AimAngle.ToRotationVector2() * (BladeLength * (0.3f + 0.25f * charge));

			if (Released)
			{
				return;
			}

			charge = MathHelper.Min(1f, Timer / MaxChargeTime);

			Vector2 tip = Handle + AimAngle.ToRotationVector2() * BladeLength;
			Lighting.AddLight(tip, Sun.ToVector3() * (0.4f + 0.6f * charge));

			if (Timer == MaxChargeTime)
			{
				SoundEngine.PlaySound(SoundID.MaxMana, Owner.Center);
			}

			if (!Main.dedServ && Main.rand.NextFloat() < 0.3f + 0.7f * charge)
			{
				Dust flame = Dust.NewDustPerfect(tip + Main.rand.NextVector2Circular(14f, 14f), DustID.SolarFlare,
					Main.rand.NextVector2Circular(1.5f, 1.5f), 0, default, 1f + charge);
				flame.noGravity = true;
			}

			if (Projectile.owner == Main.myPlayer && ((!WeaponArtSystem.Current && Timer >= MinHoldTime) || Timer >= AutoRelease))
			{
				releaseTime = (int)Timer;
				Projectile.netUpdate = true;
				Throw();
			}
		}

		private void Throw()
		{
			SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.4f }, Owner.Center);

			Vector2 direction = AimAngle.ToRotationVector2();

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), HandPosition, direction * ThrowSpeed,
				ModContent.ProjectileType<ApocalypseSpear>(), Projectile.damage, Projectile.knockBack,
				Projectile.owner, ItemType, 0f, charge);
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
			// Once thrown, the spear is drawn by ApocalypseSpear instead.
			if (Released)
			{
				DrawPhantom();
				return false;
			}

			base.PreDraw(ref lightColor);

			if (Timer > 0f)
			{
				Vector2 tip = Handle + BladeAngle.ToRotationVector2() * BladeLength;
				ArtTextures.DrawGlow(tip, Sun * (0.3f + 0.6f * charge), 40f + 70f * charge);
			}

			return false;
		}
	}
}
