using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.Freeze;
using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Buffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Keybrand's Master Key: the sword is held up and a lock opens outward, catching everything
	/// it reaches. What they take over the next three seconds is paid back to them all at once.
	/// </summary>
	public class MasterKeySwing : HeldArtProjectile
	{
		private const int Raise = 26;
		private const int Turn = 10;
		private const int Hold = 26;
		private const float Radius = 460f;
		private const int LockTime = 3 * 60;

		private static readonly Color Gold = new(255, 220, 130);

		public override int Duration => Raise + Turn + Hold;

		protected override bool TracksCursor => false;

		/// <summary>The blade is a key here, not an edge: it cuts nothing.</summary>
		public override bool? CanDamage() => false;

		/// <summary>How far the lock has opened, from nothing to its full reach.</summary>
		private float Opening => MathHelper.Clamp((Timer - Raise) / Turn, 0f, 1f);

		protected override void UpdateBlade()
		{
			Handle = HandPosition;

			// Straight up, the way a key is held to be seen.
			BladeAngle = MathHelper.Lerp(AimAngle, -MathHelper.PiOver2, MathHelper.Clamp(Timer / Raise, 0f, 1f));

			Lighting.AddLight(Handle, Gold.ToVector3() * (0.4f + 0.6f * Opening));

			if ((int)Timer == Raise)
			{
				Sound();
				TurnTheLock();
			}

			if (!Main.dedServ && Timer < Raise && Main.rand.NextBool(3))
			{
				Vector2 tip = Handle + BladeAngle.ToRotationVector2() * BladeLength;

				Dust spark = Dust.NewDustPerfect(tip + Main.rand.NextVector2Circular(10f, 10f), DustID.Enchanted_Gold,
					Vector2.Zero, 100, default, 1.3f);
				spark.noGravity = true;
			}
		}

		private void Sound()
		{
			SoundEngine.PlaySound(SoundID.Unlock, Owner.Center);
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.5f }, Owner.Center);
		}

		/// <summary>Everything within reach is marked; the lock turns three seconds later.</summary>
		private void TurnTheLock()
		{
			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (npc.friendly || npc.dontTakeDamage || Vector2.Distance(npc.Center, Owner.Center) > Radius)
				{
					continue;
				}

				npc.AddBuff(ModContent.BuffType<Locked>(), LockTime);
				ArtMarkGlobalNPC.Lock(npc, LockTime, Projectile.owner);
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			base.PreDraw(ref lightColor);

			if (Opening <= 0f)
			{
				// Light gathering along the key while it is raised.
				ArtTextures.DrawGlow(Handle + BladeAngle.ToRotationVector2() * BladeLength,
					ArtTextures.Additive(Gold) * (0.3f + 0.5f * (Timer / Raise)), 40f);

				return false;
			}

			// The lock itself: a ring opening outward, with a second one chasing it.
			float fade = 1f - MathHelper.Clamp((Timer - Raise - Turn) / (float)Hold, 0f, 1f);

			ArtTextures.DrawRing(Owner.MountedCenter, ArtTextures.Additive(Gold) * (0.8f * fade), Radius * 2f * Opening);
			ArtTextures.DrawRing(Owner.MountedCenter, ArtTextures.Additive(Color.White) * (0.5f * fade), Radius * 1.4f * Opening);
			ArtTextures.DrawGlow(Owner.MountedCenter, ArtTextures.Additive(Gold) * (0.4f * fade), 160f);

			return false;
		}
	}

	/// <summary>
	/// The Beam Sword's Light Blade: the beam stops leaving the sword and becomes it. Three moves in
	/// a row with a blade far longer than the steel, and the last one throws the beam after all.
	/// </summary>
	public class LightBladeCombo : HeldArtProjectile
	{
		private const int Sweep = 18;
		private const int Rise = 18;
		private const int Smash = 26;
		private const int SmashStrike = 14;
		private const float Blow = 2.2f;
		private const float BeamDamage = 2f;
		private const float BeamSpeed = 15f;

		private static readonly Color Edge = new(150, 230, 255);

		public override int Duration => Sweep + Rise + Smash;

		protected override bool TracksCursor => false;

		// A blade of light goes through what steel would stop at.
		public override void SetDefaults()
		{
			base.SetDefaults();

			Projectile.ownerHitCheck = false;
		}

		/// <summary>Which of the three moves is running, and how far into it.</summary>
		private int Move(out float progress)
		{
			if (Timer <= Sweep)
			{
				progress = Timer / Sweep;
				return 0;
			}

			if (Timer <= Sweep + Rise)
			{
				progress = (Timer - Sweep) / Rise;
				return 1;
			}

			progress = (Timer - Sweep - Rise) / Smash;
			return 2;
		}

		// Rising swings go the other way round, so the edge still leads.
		protected override bool FlipSprite => Move(out _) == 1 ? AimDirection == 1 : AimDirection == -1;

		protected override void UpdateBlade()
		{
			// The blade of light is more than twice the sword, and hits for its whole length.
			Projectile.scale *= Blow;

			Handle = HandPosition;

			int move = Move(out float progress);
			float eased = 1f - (1f - progress) * (1f - progress);
			float side = AimDirection;

			BladeAngle = move switch
			{
				0 => AimAngle + MathHelper.Lerp(-2.2f, 1.1f, eased) * side,
				1 => AimAngle + MathHelper.Lerp(1.4f, -2.4f, eased) * side,
				_ => Overhead(progress, side),
			};

			if (move == 1 && (int)Timer == Sweep + 2 && !IsPhantom)
			{
				// The rising slash carries the player up with it.
				Owner.velocity.Y = -7f;
				Owner.fallStart = (int)(Owner.position.Y / 16f);
			}

			if (move == 2 && (int)Timer == Sweep + Rise + SmashStrike)
			{
				Release();
			}

			Lighting.AddLight(Handle + BladeAngle.ToRotationVector2() * BladeLength * 0.6f, Edge.ToVector3());
		}

		/// <summary>The last move: held overhead, then brought down hard.</summary>
		private float Overhead(float progress, float side)
		{
			float windup = SmashStrike / (float)Smash;

			if (progress <= windup)
			{
				return AimAngle + MathHelper.Lerp(0f, -2.6f, progress / windup) * side;
			}

			float fall = (progress - windup) / (1f - windup);

			return AimAngle + MathHelper.Lerp(-2.6f, 1.3f, fall * fall) * side;
		}

		/// <summary>The beam the sword was holding back, thrown all at once.</summary>
		private void Release()
		{
			SoundEngine.PlaySound(SoundID.Item60 with { Pitch = -0.3f }, Owner.Center);

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Vector2 direction = AimAngle.ToRotationVector2();

			int index = Projectile.NewProjectile(Projectile.GetSource_FromThis(), HandPosition + direction * 30f,
				direction * BeamSpeed, ProjectileID.SwordBeam, (int)(Projectile.damage * BeamDamage),
				Projectile.knockBack * 2f, Projectile.owner);

			ArtEmpowerment.Empower(index, 2.4f, extraPierce: 4);
		}

		protected override void DrawAfterimages(WeaponSprite sprite, Color color)
		{
			DrawSwingTrail(sprite, color, AngleAt, 0f);
		}

		/// <summary>The blade angle at some point in the recent past, for the trail behind the swing.</summary>
		private float AngleAt(float time)
		{
			float side = AimDirection;

			if (time <= Sweep)
			{
				float t = time / Sweep;
				return AimAngle + MathHelper.Lerp(-2.2f, 1.1f, 1f - (1f - t) * (1f - t)) * side;
			}

			if (time <= Sweep + Rise)
			{
				float t = (time - Sweep) / Rise;
				return AimAngle + MathHelper.Lerp(1.4f, -2.4f, 1f - (1f - t) * (1f - t)) * side;
			}

			return Overhead((time - Sweep - Rise) / Smash, side);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			base.PreDraw(ref lightColor);

			// The light the steel is wearing, drawn over the whole length of the swing.
			ArtTextures.DrawBlade(Handle, BladeAngle, BladeLength, 34f, ArtTextures.Additive(Edge) * 0.6f);
			ArtTextures.DrawBlade(Handle, BladeAngle, BladeLength, 14f, ArtTextures.Additive(Color.White) * 0.7f);

			return false;
		}
	}

	/// <summary>
	/// The Frostbrand's Blizzard: a storm that walks with the player instead of being aimed, freezing
	/// what strays into it.
	/// </summary>
	public class BlizzardAura : ModProjectile
	{
		private const int Lifetime = 10 * 60;
		private const float Radius = 210f;
		private const int ChillTime = 240;
		private const int FreezeTime = 45;
		private const int FreezeChance = 6;

		private static readonly Color Cold = new(150, 210, 255);

		private Player Owner => Main.player[Projectile.owner];

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.Frostbrand}";

		public override void SetDefaults()
		{
			Projectile.width = (int)(Radius * 2f);
			Projectile.height = (int)(Radius * 2f);
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI()
		{
			if (!Owner.active || Owner.dead)
			{
				Projectile.Kill();
				return;
			}

			Projectile.Center = Owner.MountedCenter;
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Utils.GetLerpValue(0f, 20f, Age, true) * Utils.GetLerpValue(0f, 40f, Projectile.timeLeft, true);

			Lighting.AddLight(Projectile.Center, Cold.ToVector3() * 0.4f * Projectile.Opacity);

			Snow();
		}

		/// <summary>The storm itself, turning around the player.</summary>
		private void Snow()
		{
			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 5; i++)
			{
				float angle = Main.rand.NextFloat(MathHelper.TwoPi);
				float away = Main.rand.NextFloat(Radius);
				Vector2 at = Projectile.Center + angle.ToRotationVector2() * away;

				Dust flake = Dust.NewDustPerfect(at, Main.rand.NextBool(3) ? DustID.Frost : DustID.SnowBlock,
					angle.ToRotationVector2().RotatedBy(MathHelper.PiOver2) * 4f, 120, default,
					Main.rand.NextFloat(0.9f, 1.6f) * Projectile.Opacity);
				flake.noGravity = true;
			}
		}

		/// <summary>The storm only reaches as far as its own edge, not the corners of its box.</summary>
		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			Vector2 closest = Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight());

			return Vector2.Distance(closest, Projectile.Center) <= Radius;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			target.AddBuff(BuffID.Frostburn2, ChillTime);
			target.AddBuff(BuffID.Chilled, ChillTime);

			if (Main.rand.NextBool(FreezeChance))
			{
				FreezeGlobalNPC.Freeze(target, FreezeTime);
			}
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}

	/// <summary>
	/// The Purple Clubberfish's Home Run: a swing that sends what it hits flying, and the landing is
	/// worse than the hit.
	/// </summary>
	public class ClubberSwing : HeldArtProjectile
	{
		private const int WindUp = 20;
		private const int Swing = 10;
		private const int Recover = 10;
		private const float LaunchSpeed = 34f;
		private const float SlamDamage = 2.5f;

		public override int Duration => WindUp + Swing + Recover;

		/// <summary>The club only counts on the way through.</summary>
		public override bool? CanDamage() => Timer > WindUp && Timer <= WindUp + Swing;

		protected override void UpdateBlade()
		{
			Handle = HandPosition;

			float back = AimAngle - MathHelper.Pi * 0.85f * AimDirection;
			float through = AimAngle + MathHelper.Pi * 0.35f * AimDirection;

			if (Timer <= WindUp)
			{
				// Wound all the way back, like someone waiting on a pitch.
				BladeAngle = MathHelper.Lerp(AimAngle, back, MathHelper.Clamp(Timer / WindUp, 0f, 1f));
				return;
			}

			float progress = MathHelper.Clamp((Timer - WindUp) / Swing, 0f, 1f);

			BladeAngle = MathHelper.Lerp(back, through, progress * progress);

			if ((int)Timer == WindUp + 1)
			{
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.4f }, Owner.Center);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			Vector2 away = (target.Center - Owner.MountedCenter).SafeNormalize(Vector2.UnitX * AimDirection);

			// Up and out: the arc is what makes the landing hurt.
			ArtMarkGlobalNPC.Launch(target, (away + new Vector2(0f, -0.35f)).SafeNormalize(Vector2.UnitX) * LaunchSpeed,
				(int)(damageDone * SlamDamage), Projectile.owner);

			SoundEngine.PlaySound(SoundID.Item116 with { Pitch = -0.2f }, target.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 16; i++)
			{
				Dust splash = Dust.NewDustPerfect(target.Center, DustID.Water, away.RotatedByRandom(0.6f) * Main.rand.NextFloat(3f, 9f),
					100, default, 1.4f);
				splash.noGravity = true;
			}
		}

		protected override void DrawAfterimages(WeaponSprite sprite, Color color)
		{
			if (Timer <= WindUp)
			{
				return;
			}

			float back = AimAngle - MathHelper.Pi * 0.85f * AimDirection;
			float through = AimAngle + MathHelper.Pi * 0.35f * AimDirection;

			DrawSwingTrail(sprite, color, time =>
			{
				float progress = MathHelper.Clamp((time - WindUp) / Swing, 0f, 1f);
				return MathHelper.Lerp(back, through, progress * progress);
			}, WindUp);
		}
	}
}
