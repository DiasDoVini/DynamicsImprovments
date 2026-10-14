using System;
using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The Influx Waver's Flow Breaking: the player appears at a distance from whatever is closest
	/// and is thrown straight through it, sword first, over and over from a new side each time.
	/// </summary>
	public class FlowBreaking : HeldArtProjectile
	{
		private const int Strikes = 6;
		private const int Interval = 18;
		private const int DashStart = 5;
		private const int DashTicks = 8;
		private const float Approach = 300f;
		private const float Overshoot = 170f;
		private const float Hunt = 1400f;
		private const int Trails = 6;
		private const float TrailLife = 40f;

		// How long the player is left untouchable after the last pass.
		private const int GraceTime = 40;

		private static readonly Color Spectral = new(120, 210, 255);

		// Where the current dash runs from and to, as positions rather than centres.
		private Vector2 dashFrom;
		private Vector2 dashTo;

		// The lines left behind by the last few passes, and how old each one is.
		private readonly Vector2[] trailFrom = new Vector2[Trails];
		private readonly Vector2[] trailTo = new Vector2[Trails];
		private readonly float[] trailAge = new float[Trails];
		private int nextTrail;

		public override int Duration => Strikes * Interval + 16;

		protected override bool TracksCursor => false;

		/// <summary>The blade only bites while the player is being carried through the target.</summary>
		public override bool? CanDamage()
		{
			int phase = ((int)Timer - 1) % Interval;

			return Timer <= Strikes * Interval && phase >= DashStart && phase <= DashStart + DashTicks;
		}

		protected override void UpdateBlade()
		{
			// The timer is already past its first tick when this runs, so the run is counted from zero
			// here: otherwise the first strike never gets set up and the dash reads an empty line.
			int tick = (int)Timer - 1;
			int strike = tick / Interval;
			int phase = tick % Interval;

			if (phase == 0 && strike < Strikes && Projectile.owner == Main.myPlayer)
			{
				Set(strike);
			}

			// Coming out of a dash inside a pack of enemies is a death sentence otherwise.
			Owner.immune = true;
			Owner.immuneTime = System.Math.Max(Owner.immuneTime, Timer >= Duration - 1f ? GraceTime : 2);

			BladeAngle = AimAngle;

			if (phase >= DashStart && phase <= DashStart + DashTicks && dashFrom != Vector2.Zero && Projectile.owner == Main.myPlayer)
			{
				Run((phase - DashStart) / (float)DashTicks);
			}

			// The sword is held out ahead the whole way through: this is a thrust, not a swing.
			Handle = HandPosition + BladeAngle.ToRotationVector2() * 16f;

			for (int i = 0; i < Trails; i++)
			{
				if (trailAge[i] > 0f)
				{
					trailAge[i]++;
				}
			}
		}

		/// <summary>Picks the side to come in from and lines the run up on the target.</summary>
		private void Set(int strike)
		{
			NPC target = ArtTargeting.Nearest(Owner.Center, Hunt);

			if (target == null)
			{
				Projectile.Kill();
				return;
			}

			float around = MathHelper.TwoPi * strike / Strikes + Main.rand.NextFloat(-0.4f, 0.4f);
			Vector2 side = around.ToRotationVector2();

			Vector2 appear = target.Center + side * Approach;
			Vector2 through = target.Center - side * Overshoot;

			dashFrom = appear - Owner.Size * 0.5f;
			dashTo = through - Owner.Size * 0.5f;

			// Neither end of the run may be inside a wall, or the player is left stuck in one.
			Vector2 middle = target.Center - Owner.Size * 0.5f;

			for (int i = 0; i < 8 && Collision.SolidCollision(dashFrom, Owner.width, Owner.height); i++)
			{
				dashFrom = Vector2.Lerp(dashFrom, middle, 0.25f);
			}

			for (int i = 0; i < 8 && Collision.SolidCollision(dashTo, Owner.width, Owner.height); i++)
			{
				dashTo = Vector2.Lerp(dashTo, middle, 0.25f);
			}

			Owner.position = dashFrom;
			Owner.velocity = Vector2.Zero;
			Owner.fallStart = (int)(Owner.position.Y / 16f);

			AimAngle = (through - appear).ToRotation();
			Projectile.netUpdate = true;

			trailFrom[nextTrail] = dashFrom + Owner.Size * 0.5f;
			trailTo[nextTrail] = dashTo + Owner.Size * 0.5f;
			trailAge[nextTrail] = 1f;
			nextTrail = (nextTrail + 1) % Trails;

			SoundEngine.PlaySound(SoundID.Item60 with { Pitch = 0.3f }, appear);
		}

		/// <summary>Carries the player along the line, fastest through the middle of it.</summary>
		private void Run(float progress)
		{
			float eased = progress * progress * (3f - 2f * progress);

			Owner.position = Vector2.Lerp(dashFrom, dashTo, eased);
			Owner.velocity = Vector2.Zero;
			Owner.fallStart = (int)(Owner.position.Y / 16f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 12; i++)
			{
				Dust spark = Dust.NewDustPerfect(target.Center, DustID.Vortex, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.4f);
				spark.noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// The line of light each pass leaves hanging where it went through.
			for (int i = 0; i < Trails; i++)
			{
				if (trailAge[i] <= 0f || trailAge[i] > TrailLife)
				{
					continue;
				}

				float fade = 1f - trailAge[i] / TrailLife;
				Vector2 line = trailTo[i] - trailFrom[i];

				ArtTextures.DrawBlade(trailFrom[i], line.ToRotation(), line.Length(), 14f * fade,
					ArtTextures.Additive(Spectral) * (0.7f * fade));
				ArtTextures.DrawBlade(trailFrom[i], line.ToRotation(), line.Length(), 5f * fade,
					ArtTextures.Additive(Color.White) * (0.8f * fade));
			}

			base.PreDraw(ref lightColor);

			ArtTextures.DrawGlow(Handle + BladeAngle.ToRotationVector2() * BladeLength,
				ArtTextures.Additive(Spectral) * 0.6f, 40f);

			return false;
		}
	}

	/// <summary>
	/// The Death Sickle's Death Cut: a single cut drawn clean across the screen, through walls and
	/// everything standing on the line. ai[0] = the angle it runs at.
	/// </summary>
	public class DeathCut : ModProjectile
	{
		private const int Lifetime = 60;
		private const int CutAt = 20;
		private const int CutWindow = 5;
		private const float Half = 1800f;
		private const float Width = 28f;

		private static readonly Color Gloom = new(90, 40, 120);

		private int Age => Lifetime - Projectile.timeLeft;

		private float Angle => Projectile.ai[0];

		private Vector2 From => Projectile.Center - Angle.ToRotationVector2() * Half;

		private Vector2 To => Projectile.Center + Angle.ToRotationVector2() * Half;

		public override string Texture => $"Terraria/Images/Item_{ItemID.DeathSickle}";

		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;

			if (Age == CutAt)
			{
				SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.3f }, Projectile.Center);
				SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);

				Sever();
			}
		}

		/// <summary>The moment the seam opens: sparks all the way along the line.</summary>
		private void Sever()
		{
			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 90; i++)
			{
				Vector2 at = Vector2.Lerp(From, To, i / 90f);

				Dust tear = Dust.NewDustPerfect(at, DustID.ShadowbeamStaff, Angle.ToRotationVector2().RotatedBy(MathHelper.PiOver2)
					* Main.rand.NextFloat(-3f, 3f), 100, default, 1.5f);
				tear.noGravity = true;
			}
		}

		/// <summary>Nothing is cut until the seam actually opens.</summary>
		public override bool? CanDamage() => Age >= CutAt && Age <= CutAt + CutWindow;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
		{
			float _ = 0f;

			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), From, To, Width, ref _);
		}

		public override bool PreDraw(ref Color lightColor)
		{
			float length = Half * 2f;

			if (Age < CutAt)
			{
				// A hairline in the air, where the cut is about to be.
				float opening = Age / (float)CutAt;

				ArtTextures.DrawBlade(From, Angle, length, 1f + opening * 2f, ArtTextures.Additive(Gloom) * 0.5f);

				return false;
			}

			float fade = MathHelper.Clamp(1f - (Age - CutAt) / (float)(Lifetime - CutAt), 0f, 1f);

			// One line and nothing else: a dark edge along the seam and the bright core inside it.
			ArtTextures.DrawBlade(From, Angle, length, 20f * fade, ArtTextures.Additive(Gloom) * (0.55f * fade));
			ArtTextures.DrawBlade(From, Angle, length, 6f * fade, ArtTextures.Additive(Color.White) * (0.9f * fade));

			return false;
		}
	}

	/// <summary>
	/// The Christmas Tree Sword's list: the sword planted in the ground, handing out presents nobody
	/// wants and coal to whoever is already on the list.
	/// </summary>
	public class ChristmasTreeTotem : ModProjectile
	{
		private const int Lifetime = 20 * 60;
		private const int Pulse = 45;
		private const float Range = 420f;
		private const int DebuffTime = 6 * 60;
		private const float DrawScale = 1.5f;
		private const float CoalSpeed = 9f;

		/// <summary>What is in the sack, none of it good.</summary>
		private static readonly int[] Presents =
		{
			BuffID.Frostburn, BuffID.Poisoned, BuffID.Confused, BuffID.Slow, BuffID.Ichor,
			BuffID.CursedInferno, BuffID.Venom, BuffID.Weak, BuffID.BrokenArmor, BuffID.Midas,
		};

		private int Age => Lifetime - Projectile.timeLeft;

		public override string Texture => $"Terraria/Images/Item_{ItemID.ChristmasTreeSword}";

		public override void SetDefaults()
		{
			Projectile.width = 30;
			Projectile.height = 60;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Lifetime;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 60;
		}

		public override void AI()
		{
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Utils.GetLerpValue(0f, 14f, Age, true) * Utils.GetLerpValue(0f, 30f, Projectile.timeLeft, true);

			Twinkle();

			if (Age % Pulse != 0 || Projectile.owner != Main.myPlayer)
			{
				return;
			}

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (npc.friendly || npc.dontTakeDamage || Vector2.Distance(npc.Center, Projectile.Center) > Range)
				{
					continue;
				}

				Hand(npc);
			}
		}

		/// <summary>A present for the ones not on the list yet, coal for the ones who are.</summary>
		private void Hand(NPC npc)
		{
			bool listed = false;

			foreach (int present in Presents)
			{
				if (npc.HasBuff(present))
				{
					listed = true;
					break;
				}
			}

			if (!listed)
			{
				npc.AddBuff(Presents[Main.rand.Next(Presents.Length)], DebuffTime);
				return;
			}

			Vector2 velocity = (npc.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * CoalSpeed;

			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity,
				ProjectileID.OrnamentFriendly, Projectile.damage, Projectile.knockBack, Projectile.owner);
		}

		/// <summary>The lights on it, which are the only cheerful thing about the whole art.</summary>
		private void Twinkle()
		{
			if (Main.dedServ)
			{
				return;
			}

			Lighting.AddLight(Projectile.Center, 0.4f * Projectile.Opacity, 0.5f * Projectile.Opacity, 0.3f * Projectile.Opacity);

			if (!Main.rand.NextBool(3))
			{
				return;
			}

			Color bulb = Main.rand.Next(3) switch
			{
				0 => Color.Red,
				1 => Color.Gold,
				_ => Color.LightGreen,
			};

			Vector2 at = Projectile.Center + Main.rand.NextVector2Circular(Projectile.width * 0.7f, Projectile.height * 0.6f);

			Dust light = Dust.NewDustPerfect(at, DustID.RainbowMk2, Vector2.Zero, 0, bulb, 1.3f);
			light.noGravity = true;
		}

		public override bool PreDraw(ref Color lightColor)
		{
			// The sword itself, driven into the ground point up. Item sprites lie at a diagonal, so
			// turning it a quarter of the way back stands it upright on its hilt.
			Texture2D sword = TextureAssets.Item[ItemID.ChristmasTreeSword].Value;

			Main.EntitySpriteDraw(sword, Projectile.Bottom - Main.screenPosition, null,
				Projectile.GetAlpha(lightColor), -MathHelper.PiOver4, new Vector2(0f, sword.Height),
				DrawScale, SpriteEffects.None);

			return false;
		}
	}
}
