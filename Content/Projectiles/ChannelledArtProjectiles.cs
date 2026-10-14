using System;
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
	/// The Charged Blaster Cannon's Siege: the charge is already done, and the beam only bites deeper
	/// the longer it is kept on one place.
	/// </summary>
	public class BlasterBeam : HeldArtProjectile
	{
		private const int MaxTime = 5 * 60;
		private const int MinHoldTime = 10;
		private const float BeamLength = 520f;
		private const float BeamWidth = 30f;
		private const float MaxHeat = 1.5f;
		private const float HeatTime = 150f;

		private static readonly Color Core = new(200, 255, 245);
		private static readonly Color Edge = new(60, 200, 255);

		public override int Duration => MaxTime;

		protected override bool TracksCursor => true;

		/// <summary>How far into the target the beam has burned.</summary>
		private float Heat => MathHelper.Min(MaxHeat, Timer / HeatTime * MaxHeat);

		// The beam stops at the first wall, so it never shows through something it cannot hurt past.
		private Vector2 BeamEnd => ArtTargeting.ClipToWall(Handle, Handle + BladeAngle.ToRotationVector2() * BeamLength);

		// Guns lie flat in the hand, pointing where they shoot.
		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, 0f);

		public override void SetDefaults()
		{
			base.SetDefaults();

			Projectile.DamageType = DamageClass.Magic;
			Projectile.localNPCHitCooldown = 10;
		}

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;
			Handle = HandPosition + AimAngle.ToRotationVector2() * 6f;

			Lighting.AddLight(BeamEnd, Edge.ToVector3() * (0.6f + Heat * 0.3f));

			if (!Main.dedServ && Main.rand.NextBool(2))
			{
				float reach = Vector2.Distance(Handle, BeamEnd);
				Vector2 along = Handle + BladeAngle.ToRotationVector2() * Main.rand.NextFloat(reach);

				Dust spark = Dust.NewDustPerfect(along + Main.rand.NextVector2Circular(10f, 10f), DustID.Vortex,
					Vector2.Zero, 100, default, 1.2f + Heat * 0.4f);
				spark.noGravity = true;
			}

			// The beam holds while the key is held, and no longer.
			if (Projectile.owner == Main.myPlayer && !WeaponArtSystem.Current && Timer >= MinHoldTime)
			{
				Projectile.Kill();
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			float _ = 0f;

			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
				Handle, BeamEnd, BeamWidth, ref _);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		{
			base.ModifyHitNPC(target, ref modifiers);

			modifiers.FinalDamage *= 1f + Heat;
		}

		public override bool PreDraw(ref Color lightColor)
		{
			base.PreDraw(ref lightColor);

			if (Timer <= 0f)
			{
				return false;
			}

			float width = BeamWidth * (0.7f + Heat * 0.5f);
			float length = Vector2.Distance(Handle, BeamEnd);

			ArtTextures.DrawBlade(Handle, BladeAngle, length, width, ArtTextures.Additive(Edge) * 0.8f);
			ArtTextures.DrawBlade(Handle, BladeAngle, length, width * 0.45f, ArtTextures.Additive(Core) * 0.9f);
			ArtTextures.DrawGlow(BeamEnd, ArtTextures.Additive(Edge) * 0.7f, 60f + Heat * 40f);

			return false;
		}
	}

	/// <summary>
	/// The Last Prism's Total Prism: the six beams become twelve, and instead of meeting at one point
	/// each one picks an enemy of its own.
	/// </summary>
	public class TotalPrism : HeldArtProjectile
	{
		private const int MaxTime = 6 * 60;
		private const int MinHoldTime = 10;
		private const int Beams = 12;
		private const float Reach = 760f;
		private const float BeamWidth = 16f;
		private const float SweepSpeed = 0.015f;

		// Where each beam currently ends; the owner works it out and everyone draws it.
		private readonly Vector2[] ends = new Vector2[Beams];

		public override int Duration => MaxTime;

		protected override bool TracksCursor => true;

		// A prism is held out in front, pointing where it is aimed.
		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, 0f);

		public override void SetDefaults()
		{
			base.SetDefaults();

			Projectile.DamageType = DamageClass.Magic;
			Projectile.localNPCHitCooldown = 12;
		}

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;
			Handle = HandPosition + AimAngle.ToRotationVector2() * 10f;

			AimBeams();

			Lighting.AddLight(Handle, 0.9f, 0.9f, 0.9f);

			if (Projectile.owner == Main.myPlayer && !WeaponArtSystem.Current && Timer >= MinHoldTime)
			{
				Projectile.Kill();
			}
		}

		/// <summary>
		/// Each beam takes an enemy of its own; the ones with nobody left to burn fan out around the
		/// aim and sweep slowly, so the prism always looks alive. Every beam stops at the first wall.
		/// </summary>
		private void AimBeams()
		{
			System.Collections.Generic.List<NPC> targets = ArtTargeting.Closest(Handle, Reach, Beams);

			for (int i = 0; i < Beams; i++)
			{
				if (i < targets.Count)
				{
					ends[i] = ArtTargeting.ClipToWall(Handle, targets[i].Center);
					continue;
				}

				float spread = MathHelper.Lerp(-0.6f, 0.6f, i / (float)(Beams - 1));
				float sweep = MathF.Sin(Timer * SweepSpeed + i) * 0.15f;

				ends[i] = ArtTargeting.ClipToWall(Handle, Handle + (BladeAngle + spread + sweep).ToRotationVector2() * Reach);
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			float _ = 0f;

			foreach (Vector2 end in ends)
			{
				if (end != Vector2.Zero && Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(),
					Handle, end, BeamWidth, ref _))
				{
					return true;
				}
			}

			return false;
		}

		public override bool PreDraw(ref Color lightColor)
		{
			base.PreDraw(ref lightColor);

			if (Timer <= 0f)
			{
				return false;
			}

			for (int i = 0; i < Beams; i++)
			{
				if (ends[i] == Vector2.Zero)
				{
					continue;
				}

				// One colour of the spectrum per beam, the way a prism splits it.
				Color tint = Main.hslToRgb(i / (float)Beams, 1f, 0.6f);
				Vector2 toEnd = ends[i] - Handle;

				ArtTextures.DrawBlade(Handle, toEnd.ToRotation(), toEnd.Length(), BeamWidth, ArtTextures.Additive(tint) * 0.75f);
				ArtTextures.DrawBlade(Handle, toEnd.ToRotation(), toEnd.Length(), BeamWidth * 0.4f, ArtTextures.Additive(Color.White) * 0.7f);
			}

			ArtTextures.DrawGlow(Handle, ArtTextures.Additive(Color.White) * 0.9f, 70f);

			return false;
		}
	}

	/// <summary>
	/// The Laser Machinegun's Open Barrel: no spinning up, no mana, and every shot bounces on to
	/// whatever stands closest to what it just hit.
	/// </summary>
	public class OpenBarrel : HeldArtProjectile
	{
		private const int Shots = 40;
		private const int Interval = 3;
		private const int ChainJumps = 2;
		private const float Spread = 0.06f;
		private const float DamageMultiplier = 0.9f;
		private const float ShotSpeed = 16f;

		public override int Duration => Shots * Interval + 8;

		protected override bool TracksCursor => true;

		public override bool? CanDamage() => false;

		// Guns lie flat in the hand, pointing where they shoot.
		protected override WeaponSprite GetSprite() => WeaponSprite.ForItem(ItemType, 0f);

		protected override void UpdateBlade()
		{
			BladeAngle = AimAngle;

			Vector2 direction = BladeAngle.ToRotationVector2();
			int tick = (int)Timer - 1;
			bool firing = tick < Shots * Interval;
			float recoil = firing ? 1f - tick % Interval / (float)Interval : 0f;

			Handle = HandPosition + direction * (6f - recoil * 5f);

			if (firing && tick % Interval == 0)
			{
				Fire(direction);
			}
		}

		private void Fire(Vector2 direction)
		{
			SoundEngine.PlaySound(SoundID.Item157 with { Volume = 0.5f }, Owner.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Vector2 velocity = direction.RotatedByRandom(Spread) * ShotSpeed;

			// The gun's own shoot value is the weapon it holds while channelling, not the shot it fires.
			int index = Projectile.NewProjectile(Projectile.GetSource_FromThis(), Handle, velocity,
				ProjectileID.LaserMachinegunLaser, (int)(Projectile.damage * DamageMultiplier),
				Projectile.knockBack, Projectile.owner);

			ArtEmpowerment.Empower(index, chainJumps: ChainJumps);
		}
	}
}
