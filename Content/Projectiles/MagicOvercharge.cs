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
	/// The staff art: hold to pour mana into the staff, release to cast an overcharged version of
	/// its own spell — more projectiles, bigger and stronger the longer it was charged.
	/// </summary>
	public class MagicOvercharge : HeldArtProjectile
	{
		private const int MaxChargeTime = 90;
		private const int AutoRelease = MaxChargeTime + 60;
		private const int MinHoldTime = 6;
		private const int ManaInterval = 12;
		private const int CastTime = 10;

		private const float MinDamageMultiplier = 1.5f;
		private const float MaxDamageMultiplier = 3f;
		private const float MinScale = 1.2f;
		private const float MaxScale = 2f;

		private static readonly Color Mana = new(120, 160, 255);

		// Owner-driven state, synced through the extra AI.
		private int releaseTime = -1;
		private float charge;

		private bool Released => releaseTime >= 0;

		public override int Duration => Released ? releaseTime + CastTime : int.MaxValue;

		protected override bool TracksCursor => true;

		public override bool? CanDamage() => false;

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;
			Handle = HandPosition;

			if (Released)
			{
				return;
			}

			charge = MathHelper.Min(1f, Timer / MaxChargeTime);

			Vector2 tip = Handle + BladeAngle.ToRotationVector2() * BladeLength;
			Lighting.AddLight(tip, new Vector3(0.4f, 0.55f, 1f) * (0.3f + 0.7f * charge));

			if (Timer == MaxChargeTime)
			{
				SoundEngine.PlaySound(SoundID.MaxMana, Owner.Center);
			}

			if (!Main.dedServ && Main.rand.NextFloat() < 0.3f + 0.7f * charge)
			{
				Dust mote = Dust.NewDustPerfect(tip + Main.rand.NextVector2Circular(10f, 10f), DustID.BlueTorch, Main.rand.NextVector2Circular(1.5f, 1.5f), 0, default, 1.1f);
				mote.noGravity = true;
			}

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			// Keeps drawing mana while held; running dry lets the spell go as it is.
			// A clone casts on its own borrowed power: only the real staff drinks the player's mana.
			bool outOfMana = !IsPhantom && (int)Timer % ManaInterval == 0 && !Owner.CheckMana(ArtItem, pay: true);

			if (outOfMana || (!WeaponArtSystem.Current && Timer >= MinHoldTime) || Timer >= AutoRelease)
			{
				releaseTime = (int)Timer;
				Projectile.netUpdate = true;
				Cast();
			}
		}

		private void Cast()
		{
			Item item = ArtItem;
			Vector2 direction = AimAngle.ToRotationVector2();
			Vector2 origin = Handle + direction * BladeLength * 0.8f;

			int shots = 1 + (int)(charge * 2f);
			int damage = (int)(Owner.GetWeaponDamage(item) * MathHelper.Lerp(MinDamageMultiplier, MaxDamageMultiplier, charge));
			float scale = MathHelper.Lerp(MinScale, MaxScale, charge);
			float speed = item.shootSpeed <= 0f ? 10f : item.shootSpeed;

			SoundEngine.PlaySound(item.UseSound, Owner.Center);

			for (int i = 0; i < shots; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (shots - 1) / 2f) * 0.14f) * speed;
				int index = Projectile.NewProjectile(Owner.GetSource_ItemUse(item), origin, velocity, item.shoot,
					damage, Owner.GetWeaponKnockback(item) * 1.5f, Projectile.owner);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].scale *= scale;
					Main.projectile[index].netUpdate = true;
				}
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
				Vector2 tip = Handle + BladeAngle.ToRotationVector2() * BladeLength;
				ArtTextures.DrawGlow(tip, Mana * (0.3f + 0.6f * charge), 24f + 46f * charge);
			}

			return false;
		}
	}
}
