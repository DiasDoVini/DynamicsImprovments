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
	/// Excalibur's Sacred Treasure X-Calibur. While the art key is held the sword is raised and
	/// gathers light; on release it swings down from overhead and a blade of light, as long and wide
	/// as the charge allows, sweeps along with it.
	/// </summary>
	public class ExcaliburSlash : HeldArtProjectile
	{
		private const int MaxChargeTime = 120;
		private const int AutoRelease = MaxChargeTime + 90;
		private const int SwingTime = 16;
		private const int LingerTime = 16;

		private const float MinLength = 280f;
		private const float MaxLength = 1100f;
		private const float MinWidth = 26f;
		private const float MaxWidth = 90f;
		private const float MinDamageMultiplier = 2f;
		private const float MaxDamageMultiplier = 5f;

		// Angles for a player facing right (0 = forward, negative = up); mirrored when facing left.
		private const float RaisedAngle = -MathHelper.PiOver2 - 0.25f; // straight up, slightly behind
		private const float EndAngle = 0.6f;                           // forward and down

		protected static readonly Color Gold = new(255, 200, 90);
		protected static readonly Color Core = new(255, 250, 225);

		/// <summary>The blade of light's colours; the True version mixes the cosmic sky into them.</summary>
		protected virtual Color OuterColor => Gold;

		protected virtual Color InnerColor => Core;

		/// <summary>How much longer and wider the blade is than Excalibur's.</summary>
		protected virtual float SizeMultiplier => 1f;

		/// <summary>True for a blade that needs no charge: it swings at full power at once.</summary>
		protected virtual bool InstantRelease => false;

		/// <summary>Where the blade is held while it gathers, for a player facing right.</summary>
		protected virtual float ChargeAngle => RaisedAngle;

		/// <summary>Ticks to a full charge.</summary>
		protected virtual int ChargeTime => MaxChargeTime;

		/// <summary>True for a blade that lets go by itself the moment it is full.</summary>
		protected virtual bool ReleaseWhenCharged => false;

		/// <summary>How far along the gathering is, from 0 to 1.</summary>
		protected float ChargeAmount => charge;

		/// <summary>Extra light drawn while the blade gathers, on top of its glow.</summary>
		protected virtual void DrawChargeEffect()
		{
		}

		/// <summary>A speck of light thrown off the beam as it sweeps.</summary>
		protected virtual void SpawnBeamDust(Vector2 position)
		{
			Dust spark = Dust.NewDustPerfect(position, DustID.GoldFlame, Main.rand.NextVector2Circular(2f, 2f), 0, default, 1.3f);
			spark.noGravity = true;
		}

		// Owner-driven state, synced through the extra AI.
		private int releaseTime = -1;
		private float charge;

		private bool Released => releaseTime >= 0;

		public override int Duration => Released ? releaseTime + SwingTime + LingerTime : int.MaxValue;

		// Turn to face the cursor while charging; the swing itself keeps its direction.
		protected override bool TracksCursor => !Released;

		private float BeamLength => MathHelper.Lerp(MinLength, MaxLength, charge) * SizeMultiplier;

		private float BeamWidth => MathHelper.Lerp(MinWidth, MaxWidth, charge) * SizeMultiplier;

		private float BeamFade
		{
			get
			{
				if (!Released)
				{
					return 0f;
				}

				float afterSwing = Timer - releaseTime - SwingTime;
				return afterSwing <= 0f ? 1f : 1f - afterSwing / LingerTime;
			}
		}

		public override void SetDefaults()
		{
			base.SetDefaults();

			// A blade of light: it cuts through walls.
			Projectile.ownerHitCheck = false;
		}

		private float AngleAt(float time)
		{
			float angle = ChargeAngle;

			if (Released && time > releaseTime)
			{
				float t = MathHelper.Clamp((time - releaseTime) / SwingTime, 0f, 1f);
				angle = MathHelper.Lerp(ChargeAngle, EndAngle, 1f - (1f - t) * (1f - t) * (1f - t));
			}

			return AimDirection == 1 ? angle : MathHelper.Pi - angle;
		}

		protected override void UpdateBlade()
		{
			Handle = HandPosition;

			if (!Released)
			{
				UpdateCharge();
				return;
			}

			BladeAngle = AngleAt(Timer);

			if (Timer == releaseTime + 1)
			{
				SoundEngine.PlaySound(SoundID.Item60 with { Pitch = -0.3f, Volume = 0.8f + 0.4f * charge }, Owner.Center);
				SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.3f, Volume = 0.4f + 0.4f * charge }, Owner.Center);
			}

			LightUpBeam();
		}

		private void UpdateCharge()
		{
			charge = InstantRelease ? 1f : MathHelper.Min(1f, Timer / ChargeTime);

			if (InstantRelease && Projectile.owner == Main.myPlayer)
			{
				// No gathering: the swing starts the moment the art does.
				releaseTime = (int)Timer;
				Projectile.netUpdate = true;
				return;
			}

			// The blade trembles a little once it holds enough power.
			BladeAngle = AngleAt(Timer) + System.MathF.Sin(Timer * 1.3f) * 0.025f * charge;

			// Rooted in place while gathering light; a clone has nobody to root.
			if (!IsPhantom)
			{
				Owner.velocity.X *= 0.9f;
			}

			if (Timer == ChargeTime)
			{
				SoundEngine.PlaySound(SoundID.MaxMana, Owner.Center);
			}

			if (!Main.dedServ && Main.rand.NextFloat() < 0.35f + 0.65f * charge)
			{
				// Motes of light drawn in toward the blade.
				Vector2 target = Handle + BladeAngle.ToRotationVector2() * BladeLength * Main.rand.NextFloat(0.3f, 1f);
				Vector2 from = target + Main.rand.NextVector2CircularEdge(90f, 90f);
				Dust mote = Dust.NewDustPerfect(from, DustID.GoldFlame, (target - from) * 0.08f, 0, default, 1.1f);
				mote.noGravity = true;
			}

			Lighting.AddLight(Handle, new Vector3(1f, 0.8f, 0.4f) * (0.3f + 0.7f * charge));

			bool full = ReleaseWhenCharged && charge >= 1f;

			if (Projectile.owner == Main.myPlayer && (full || !WeaponArtSystem.Current || Timer >= AutoRelease))
			{
				releaseTime = (int)Timer;
				Projectile.netUpdate = true;
			}
		}

		private void LightUpBeam()
		{
			Vector2 direction = BladeAngle.ToRotationVector2();
			float fade = BeamFade;

			for (float along = 0f; along < BeamLength; along += 64f)
			{
				Lighting.AddLight(Handle + direction * along, new Vector3(1f, 0.85f, 0.5f) * fade);
			}

			if (!Main.dedServ && Timer <= releaseTime + SwingTime)
			{
				for (int i = 0; i < 3; i++)
				{
					Vector2 position = Handle + direction * BeamLength * Main.rand.NextFloat() + Main.rand.NextVector2Circular(BeamWidth * 0.5f, BeamWidth * 0.5f);
					SpawnBeamDust(position);
				}
			}
		}

		public override bool? CanDamage() => Released && Timer > releaseTime && Timer <= releaseTime + SwingTime + 2 ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			// The sweep is fast, so also check halfway since last tick to not skip over enemies.
			return BeamHits(targetHitbox, BladeAngle) || BeamHits(targetHitbox, AngleAt(Timer - 0.5f));
		}

		private bool BeamHits(Rectangle targetHitbox, float angle)
		{
			float _ = 0f;

			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				Handle, Handle + angle.ToRotationVector2() * BeamLength, BeamWidth, ref _);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		{
			base.ModifyHitNPC(target, ref modifiers);
			modifiers.SourceDamage *= MathHelper.Lerp(MinDamageMultiplier, MaxDamageMultiplier, charge);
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

		protected override void DrawAfterimages(WeaponSprite sprite, Color color)
		{
			if (Released)
			{
				DrawSwingTrail(sprite, color, AngleAt, releaseTime);
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			base.PreDraw(ref lightColor);

			if (Timer <= 0f)
			{
				return false;
			}

			if (!Released)
			{
				// The blade fills with light as it charges.
				Vector2 bladeCenter = Handle + BladeAngle.ToRotationVector2() * (BladeLength * 0.5f);
				ArtTextures.DrawGlow(bladeCenter, OuterColor * (0.25f + 0.5f * charge), BladeLength * (1f + charge));
				ArtTextures.DrawBlade(Handle, BladeAngle, BladeLength * 1.15f, 8f + 14f * charge, InnerColor * (0.8f * charge));
				DrawChargeEffect();
				return false;
			}

			// The blade of light, with fading copies along the recent sweep.
			float fade = BeamFade;

			for (int i = 4; i >= 0; i--)
			{
				float time = Timer - i * 0.8f;

				if (time <= releaseTime)
				{
					continue;
				}

				float angle = AngleAt(time);
				float strength = fade * (i == 0 ? 1f : 0.35f * (1f - i / 5f));

				ArtTextures.DrawBlade(Handle, angle, BeamLength, BeamWidth * 1.6f, OuterColor * (0.55f * strength));
				ArtTextures.DrawBlade(Handle, angle, BeamLength, BeamWidth * 0.55f, InnerColor * strength);
			}

			ArtTextures.DrawGlow(Handle + BladeAngle.ToRotationVector2() * BeamLength, OuterColor * (0.6f * fade), BeamWidth * 2.5f);
			ArtTextures.DrawGlow(Handle, InnerColor * fade, BeamWidth * 2f);

			return false;
		}
	}
}
